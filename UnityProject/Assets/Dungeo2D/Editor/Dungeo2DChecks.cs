using System;
using DungeoHero;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class Dungeo2DChecks {
    const string Key="Dungeo2DCheckPhase";
    static double start,pausedAt,nextTrace;
    static Vector3 pausedPosition;
    static bool initialized;
    static Dungeo2DChecks(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    public static void Run() {SessionState.SetBool("DungeoStartField",false);SessionState.SetBool("DungeoStartDungeon",false);SessionState.SetBool("DungeoStartThrone",false);SessionState.SetBool("DungeoStartCastle",false);SessionState.SetBool("DungeoStartDark",false);
        SessionState.SetBool("DungeoDungeonChecksOnly",true);
        Dungeo2DSetup.Create();SessionState.SetInt(Key,1);start=EditorApplication.timeSinceStartup;
        EditorApplication.isPlaying=true;
    }
    // Batch-only regression: Play must start the game even with an empty editing scene.
    public static void RunFromEmptyScene() {
        SessionState.SetBool("DungeoDungeonChecksOnly",true);
        Dungeo2DSetup.SetPlayScene();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        if(AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene)!=Dungeo2DSetup.ScenePath)
            throw new Exception("Play button is not configured for the 2D level");
        Debug.Log("DUNGEO_2D_PLAY_FROM_EMPTY_SCENE");
        SessionState.SetInt(Key,1);start=EditorApplication.timeSinceStartup;
        EditorApplication.isPlaying=true;
    }
    public static void RunBandits() {
        Dungeo2DSetup.UpgradeBandits();
        ValidateBanditAnimations();
        RunFromEmptyScene();
    }
    static void ValidateBanditAnimations() {
        foreach(var enemy in UnityEngine.Object.FindObjectsByType<EnemyGuard2D>(FindObjectsSortMode.None)) {
            var art=enemy.GetComponent<KnightAnimator2D>();var anim=enemy.GetComponent<Animator>();
            anim.cullingMode=AnimatorCullingMode.AlwaysAnimate;art.Initialize();
            art.Motion(-1,0,true,-1);anim.Update(0.1f);
            if(enemy.GetComponent<SpriteRenderer>().flipX || anim.GetInteger("AnimState")!=2)throw new Exception("Bandit left/run profile");
            art.Motion(1,0,true,1);anim.Update(0.1f);
            if(!enemy.GetComponent<SpriteRenderer>().flipX)throw new Exception("Bandit right profile");
            art.Attack();anim.Update(0.01f);anim.Update(0.2f);
            if(!anim.GetCurrentAnimatorStateInfo(0).IsName("Attack"))throw new Exception("Bandit attack transition");
            art.Hurt();anim.Update(0.01f);anim.Update(0.2f);
            if(!anim.GetCurrentAnimatorStateInfo(0).IsName("Hurt"))throw new Exception("Bandit hurt transition");
            art.Die();anim.Update(0.01f);anim.Update(0.2f);
            if(!anim.GetCurrentAnimatorStateInfo(0).IsName("Death"))throw new Exception("Bandit death transition");
        }
        Debug.Log("DUNGEO_2D_BANDIT_ANIMATIONS_PASSED");
    }
    static void Changed(PlayModeStateChange state) {
        if(state==PlayModeStateChange.EnteredEditMode && SessionState.GetInt(Key,0)==5) {
            bool clean=NativeActor.dh_active_handles()==0;SessionState.SetInt(Key,0);SessionState.SetBool("DungeoDungeonChecksOnly",false);Dungeo2DSetup.SetPlayScene();
            Debug.Log(clean?"DUNGEO_2D_HANDLES_RELEASED":"DUNGEO_2D_HANDLE_LEAK");EditorApplication.Exit(clean?0:6);
        }
    }
    static void Tick() {
        int phase=SessionState.GetInt(Key,0);if(phase==0 || !EditorApplication.isPlaying)return;
        if(!initialized){initialized=true;start=EditorApplication.timeSinceStartup;}
        var game=Dungeo2DGame.Instance;if(!game || !game.Hero || game.Hero.Data==null)return;
        if(EditorApplication.timeSinceStartup-start>85){Fail("timeout x="+game.Hero.transform.position.x+" relics="+game.Relics);return;}
        if(game.State==Dungeo2DGame.GameState.Error){Fail("native load failure");return;}
        if(phase==3 && EditorApplication.timeSinceStartup>nextTrace) {
            nextTrace=EditorApplication.timeSinceStartup+2;
            string enemies="";foreach(var e in game.Enemies)enemies+=" ["+e.transform.position.ToString("F2")+":"+e.Data.Stats.Health+"]";
            Debug.Log("DUNGEO_2D_TRACE hero="+game.Hero.transform.position.ToString("F2")+" hp="+game.Hero.Data.Stats.Health+" relics="+game.Relics+enemies);
        }
        if(phase==1) {
            game.TestInput=true;game.Begin();game.TogglePause();pausedPosition=game.Hero.transform.position;pausedAt=EditorApplication.timeSinceStartup;SessionState.SetInt(Key,2);
        }else if(phase==2 && EditorApplication.timeSinceStartup-pausedAt>0.2) {
            if(game.State!=Dungeo2DGame.GameState.Paused || Vector3.Distance(pausedPosition,game.Hero.transform.position)>0.01f){Fail("pause");return;}
            game.TogglePause();Debug.Log("DUNGEO_2D_PAUSE_PASSED");SessionState.SetInt(Key,3);
        }else if(phase==3) {
            if(game.State==Dungeo2DGame.GameState.Lost){Fail("hero died x="+game.Hero.transform.position.x);return;}
            if(game.State!=Dungeo2DGame.GameState.Won)return;
            if(game.Relics!=3 || game.LivingEnemies!=0 || game.Hero.Data.Stats.Level!=1 || game.Hero.Data.Stats.Experience!=0){Fail("victory state");return;}
            Debug.Log("DUNGEO_2D_PLAYTHROUGH_PASSED fixed_stats=true");
            SessionState.SetInt(Key,4);game.Restart();
        }else if(phase==4 && game.State==Dungeo2DGame.GameState.Title) {
            var stats=game.Hero.Data.Stats;
            if(stats.Health!=100 || stats.Experience!=0 || stats.Potions!=3 || game.Relics!=0 || NativeActor.dh_active_handles()!=4){Fail("restart state");return;}
            Debug.Log("DUNGEO_2D_RESTART_PASSED");SessionState.SetInt(Key,5);EditorApplication.isPlaying=false;
        }
    }
    static void Fail(string reason){SessionState.SetBool("DungeoDungeonChecksOnly",false);Debug.LogError("DUNGEO_2D_CHECK_FAILED "+reason);SessionState.SetInt(Key,0);EditorApplication.Exit(7);}
}
