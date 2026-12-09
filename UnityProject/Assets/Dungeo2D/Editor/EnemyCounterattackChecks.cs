using System;
using System.Collections;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class EnemyCounterattackChecks {
    const string Key="EnemyCounterattackChecks";
    static IEnumerator routine;
    static double started;
    static Dungeo2DGame game;
    static StoryPrologue2D story;
    static HeroPlayer2D hero;
    static EnemyCounterattackChecks(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    public static void Run(){
        if(!Application.isBatchMode)throw new Exception("Use a separate batch project.");
        EditorSceneManager.OpenScene("Assets/Scenes/AshVillage2D.unity");
        SessionState.SetInt(Key,1);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state){
        if(state==PlayModeStateChange.EnteredEditMode && SessionState.GetInt(Key,0)>=2){
            bool passed=SessionState.GetInt(Key,0)==2;SessionState.SetInt(Key,0);EditorApplication.Exit(passed?0:9);
        }
    }
    static void Require(bool condition,string message){if(!condition)throw new Exception(message);}
    static void Tick(){
        if(SessionState.GetInt(Key,0)!=1 || !EditorApplication.isPlaying)return;
        try {
            if(routine==null){if(!Dungeo2DGame.Instance || !Dungeo2DGame.Instance.Story)return;started=EditorApplication.timeSinceStartup;routine=Check();}
            Require(EditorApplication.timeSinceStartup-started<60,"Counterattack timeout");
            if(!routine.MoveNext()){Debug.Log("DUNGEO_COUNTERATTACK_PASSED five_archetypes=true repeated_hits=true damage_and_animation_preserved=true lethal_cancels=true evasion=true");SessionState.SetInt(Key,2);EditorApplication.isPlaying=false;}
        }catch(Exception error){Debug.LogException(error);SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;}
    }
    static void Close(){while(story.DialogueOpen)story.AdvanceDialogue();}
    static EnemyGuard2D template;
    static void Place(ActorBody2D actor,float x){
        actor.Body.position=new Vector2(x,-.052f);actor.transform.position=new Vector3(x,-.052f,0);
        actor.Body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();
    }
    static EnemyGuard2D Spawn(EnemyGuard2D.SwampArchetype type){
        var enemy=UnityEngine.Object.Instantiate(template);
        enemy.swampArchetype=type;enemy.kind=5;enemy.Initialize(5);enemy.SetHome();enemy.SetSimulation(true);
        Place(enemy,26);Place(hero,25);return enemy;
    }
    static IEnumerator Check(){
        yield return null;
        game=Dungeo2DGame.Instance;story=game.Story;hero=game.Hero;game.PreviewInput=true;story.Automated=true;
        story.SkipIntro();Close();game.enabled=false;story.enabled=false;template=game.Enemies[0];
        foreach(var enemy in game.Enemies)enemy.SetSimulation(false);
        foreach(EnemyGuard2D.SwampArchetype type in Enum.GetValues(typeof(EnemyGuard2D.SwampArchetype))){
            hero.Data.Rest();float end=Time.time+.9f;while(Time.time<end)yield return null;
            var enemy=Spawn(type);enemy.Tick(hero);Require(enemy.Warning,"No windup for "+type);
            int monsterHp=enemy.Data.Stats.Health;enemy.Data.Damage(1);enemy.Hit(1);
            Require(enemy.Warning&&enemy.Data.Stats.Health==monsterHp-1,"Hit cancelled windup or damage for "+type);
            int hp=hero.Data.Stats.Health;end=Time.time+enemy.Windup+.6f;float nextHit=Time.time+.08f;
            while(hero.Data.Stats.Health==hp&&Time.time<end){
                Place(hero,enemy.Body.position.x+enemy.Facing*.9f);
                enemy.Tick(hero);
                if(Time.time>=nextHit){enemy.Data.Damage(1);enemy.Hit(1);nextHit=Time.time+.08f;}
                Require(!enemy.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Hurt"),"Hurt animation interrupted attack for "+type);
                yield return null;
            }
            Require(hero.Data.Stats.Health<hp,"Repeated hits suppressed counterattack for "+type);
            Require(enemy.Striking,"Counterattack animation was cleared for "+type);
            enemy.Data.Damage(1);enemy.Hit(1);Require(enemy.Striking,"Hit cancelled visible strike for "+type);
            enemy.Data.Damage(10000);enemy.Hit(1);
            Require(!enemy.Body.simulated&&!enemy.Warning&&!enemy.Striking,"Lethal hit left attack active for "+type);
            UnityEngine.Object.Destroy(enemy.gameObject);
        }
        hero.Data.Rest();float wait=Time.time+.9f;while(Time.time<wait)yield return null;
        var evaded=Spawn(EnemyGuard2D.SwampArchetype.None);evaded.Tick(hero);Require(evaded.Warning,"Evasion windup missing");
        evaded.Data.Damage(1);evaded.Hit(1);Place(hero,30);int before=hero.Data.Stats.Health;
        float until=Time.time+evaded.Windup+.2f;while(Time.time<until){evaded.Tick(hero);yield return null;}
        Require(hero.Data.Stats.Health==before,"Evaded strike dealt damage outside reach");
        UnityEngine.Object.Destroy(evaded.gameObject);
    }
}
