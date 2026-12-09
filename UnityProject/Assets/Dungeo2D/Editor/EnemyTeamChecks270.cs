using System;
using System.Collections;
using System.Collections.Generic;
using DungeoHero;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
[InitializeOnLoad]
public static class EnemyTeamChecks270 {
    const string Key="EnemyTeam270";
    static readonly Stack<IEnumerator> stack=new Stack<IEnumerator>();
    static Dungeo2DGame game;static EnemyGuard2D a,b;static GameDifficulty240 original;
    static readonly List<GameObject> fixtures=new List<GameObject>();
    static EnemyTeamChecks270(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    public static void Run(){SessionState.SetBool("DungeoDungeonChecksOnly",true);SessionState.SetBool("DungeoStartMainMenu240",false);EditorSceneManager.OpenScene(Dungeo2DSetup.ScenePath);Dungeo2DSetup.SetPlayScene();SessionState.SetInt(Key,1);SessionState.SetFloat(Key+"Deadline",(float)EditorApplication.timeSinceStartup+150);EditorApplication.isPlaying=true;}
    static void Require(bool condition,string why){if(!condition)throw new Exception("TEAM270: "+why);}
    static void Tick(){if(SessionState.GetInt(Key,0)!=1||!EditorApplication.isPlaying||!Dungeo2DGame.Instance)return;try{Require(EditorApplication.timeSinceStartup<SessionState.GetFloat(Key+"Deadline",0),"timeout");if(stack.Count==0)stack.Push(Check());for(int i=0;i<16;i++){var s=stack.Peek();if(!s.MoveNext()){stack.Pop();if(stack.Count==0){SessionState.SetInt(Key,2);EditorApplication.isPlaying=false;return;}continue;}if(s.Current is IEnumerator child){stack.Push(child);continue;}return;}}catch(Exception e){Debug.LogException(e);SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;}}
    static void Changed(PlayModeStateChange state){if(state!=PlayModeStateChange.EnteredEditMode)return;int result=SessionState.GetInt(Key,0);if(result<2)return;SessionState.SetInt(Key,0);SessionState.SetBool("DungeoDungeonChecksOnly",false);EditorApplication.Exit(result==2&&NativeActor.dh_active_handles()==0?0:9);}
    static void Place(ActorBody2D actor,float x,float y=0){actor.Body.position=new Vector2(x,y);actor.transform.position=new Vector3(x,y,0);actor.Body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Solid(float x,float y,float w,float h){var go=new GameObject("Traversal fixture");go.layer=FirstLayer(a.groundMask);go.transform.position=new Vector3(x,y,0);go.AddComponent<BoxCollider2D>().size=new Vector2(w,h);fixtures.Add(go);Physics2D.SyncTransforms();}
    static int FirstLayer(int mask){for(int i=0;i<32;i++)if((mask&(1<<i))!=0)return i;return 0;}
    static void Clear(){foreach(var go in fixtures)UnityEngine.Object.DestroyImmediate(go);fixtures.Clear();a.SetSimulation(false);b.SetSimulation(false);a.SetHome();b.SetHome();}
    static IEnumerator Wait(float seconds,bool tick=false){float end=Time.time+seconds;while(Time.time<end){if(tick){a.Tick(game.Hero);game.Hero.Data.Rest();}yield return null;}}
    static IEnumerator Check(){yield return null;game=Dungeo2DGame.Instance;game.enabled=false;game.PreviewInput=true;game.Begin();game.Hero.SetSimulation(false);foreach(var enemy in game.Enemies)enemy.SetSimulation(false);a=game.Enemies[0];b=game.Enemies[1];original=GameMenu240.Instance.Preferences.Difficulty;GameMenu240.Instance.Preferences.Difficulty=GameDifficulty240.Easy;
        Solid(1005,-1,30,2);Place(a,1004);Place(b,1007);Place(game.Hero,1000);a.SetHome();b.SetHome();var squad=new EnemySquad270();squad.Refresh(game);Require(a.Engaged&&b.Engaged,"nearby guard did not join outside personal range");Require(Mathf.Abs(a.AlertUntil-b.AlertUntil)<.01f,"alarm lifetime copied incorrectly");
        Place(game.Hero,1100);yield return Wait(6.2f);squad.Refresh(game);Require(!a.Engaged&&!b.Engaged,"alarms echoed forever");
        Place(game.Hero,1005);Place(a,1004);Place(b,1006);a.SetSimulation(true);b.SetSimulation(true);int ac=a.MeleeAttacks,bc=b.MeleeAttacks;float end=Time.time+4;while(Time.time<end){squad.Refresh(game);a.Tick(game.Hero);b.Tick(game.Hero);game.Hero.Data.Rest();yield return null;}Require(a.MeleeAttacks>ac&&b.MeleeAttacks>bc,"both enemies did not attack independently");Debug.Log("TEAM270_GROUP_PASS attacks="+(a.MeleeAttacks-ac)+","+(b.MeleeAttacks-bc));
        foreach(float height in new[]{.4f,.9f,1.2f}){yield return Obstacle(height,1);yield return Obstacle(height,-1);}
        Clear();Solid(998,-1,4,2);Solid(1003,-1,3,2);Place(a,998);Place(game.Hero,1003);a.SetHome();a.HearFight(Time.time+10);a.SetSimulation(true);yield return Wait(4,true);Require(a.transform.position.x>1001.5f&&a.Grounded,"safe gap not crossed x="+a.transform.position.x);Debug.Log("TEAM270_GAP_PASS");
        Clear();Solid(998,-1,4,2);Place(a,998);Place(game.Hero,1005);a.SetHome();a.HearFight(Time.time+10);a.SetSimulation(true);yield return Wait(3,true);Require(a.transform.position.x<1000&&a.transform.position.y>-.3f,"unsafe cliff entered");Debug.Log("TEAM270_CLIFF_PASS");
        Clear();Solid(1002,-1,14,2);Solid(1001, .45f,1,.9f);Solid(1001,2.05f,5,.2f);Place(a,999);Place(game.Hero,1004);a.SetHome();a.HearFight(Time.time+10);a.SetSimulation(true);yield return Wait(3,true);Require(a.transform.position.x<1000.5f&&a.transform.position.y<.3f,"jump attempted under low ceiling");Debug.Log("TEAM270_CEILING_PASS");
        Clear();
        SceneManager.LoadScene("DarkForest2D");while(!Dungeo2DGame.Instance||!Dungeo2DGame.Instance.DarkForest)yield return null;
        yield return Wait(.1f);game=Dungeo2DGame.Instance;game.PreviewInput=true;game.DarkForest.Automated=true;
        while(game.DarkForest.DialogueOpen)game.DarkForest.AdvanceDialogue();Place(game.Hero,25);yield return Wait(.15f);
        while(game.DarkForest.DialogueOpen)game.DarkForest.AdvanceDialogue();
        Require(game.DarkForest.EngagedWaves==1,"wave fixture not engaged");game.enabled=false;game.DarkForest.enabled=false;
        a=game.Enemies[0];b=game.Enemies[game.Enemies.Length-2];
        Place(a,30);Place(b,31);Place(game.Hero,29);a.SetHome();b.SetHome();
        new EnemySquad270().Refresh(game);Require(a.Engaged&&!b.Engaged,"future encounter woke from nearby shout");
        Debug.Log("TEAM270_FUTURE_WAVE_PASS");
        GameMenu240.Instance.Preferences.Difficulty=original;Debug.Log("TEAM270_PASSED group=true alarm_expires=true obstacles_both_directions=true safe_gap=true cliff=true ceiling=true");
    }
    static IEnumerator Obstacle(float height,int direction){Clear();Solid(1002,-1,18,2);Solid(1002,height/2,1,height);Place(a,1002-direction*2.4f);Place(game.Hero,1002+direction*3);a.SetHome();a.HearFight(Time.time+10);a.SetSimulation(true);yield return Wait(5,true);Require((a.transform.position.x-1002)*direction>1&&a.transform.position.y<.15f,"obstacle "+height+" direction "+direction+" failed x="+a.transform.position.x+" y="+a.transform.position.y);Debug.Log("TEAM270_OBSTACLE_PASS height="+height+" direction="+direction);}
}
