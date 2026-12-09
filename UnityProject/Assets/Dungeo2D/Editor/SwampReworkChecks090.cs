using System;
using System.Linq;
using DungeoHero;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
[InitializeOnLoad]
public static class SwampReworkChecks090 {
    const string Key="SwampRework090Checks";
    static int phase;static float started,initialX;static int health;static Dungeo2DGame game;static EnemyGuard2D stalker,heavy;
    static SwampReworkChecks090(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    public static void Run(){SessionState.SetBool("DungeoStartField",false);SessionState.SetBool("DungeoStartDungeon",false);SessionState.SetBool("DungeoStartThrone",false);SessionState.SetBool("DungeoStartCastle",false);SessionState.SetBool("DungeoStartDark",false);
        if(!Application.isBatchMode)throw new Exception("Run in a separate batch project");
        SessionState.SetInt(Key,1);SessionState.SetFloat(Key+"Deadline",(float)EditorApplication.timeSinceStartup+70);
        SessionState.SetBool("DungeoStartLightForest",false);SessionState.SetBool("DungeoStartForest",false);SessionState.SetBool("DungeoStartSwamp",true);
        EditorSceneManager.OpenScene(SwampMarshSetup070.ScenePath);Dungeo2DSetup.SetPlayScene();EditorApplication.isPlaying=true;
    }
    static void Require(bool value,string reason){if(!value)throw new Exception(reason);}
    static void Place(ActorBody2D actor,float x){actor.Body.position=new Vector2(x,-.052f);actor.transform.position=new Vector3(x,-.052f,0);actor.Body.linearVelocity=Vector2.zero;}
    static void Tick(){
        if(SessionState.GetInt(Key,0)!=1)return;
        try {
            if(EditorApplication.timeSinceStartup>SessionState.GetFloat(Key+"Deadline",0))throw new Exception("Swamp combat check timeout");
            if(!EditorApplication.isPlaying||!Dungeo2DGame.Instance)return;
            if(phase==0){
                game=Dungeo2DGame.Instance;Require(game.State!=Dungeo2DGame.GameState.Error,"Native combat failed to start");
                Require(UnityEngine.Object.FindObjectsByType<SwampPoint2D>(FindObjectsSortMode.None).Count(p=>p.kind==SwampPoint2D.Kind.Bell)==3,"Missing bell interaction");
                Require(game.Swamp&&game.Swamp.gate&&game.Swamp.gate.barrier,"Missing gate linkage");
                game.PreviewInput=true;game.enabled=false;UnityEngine.Object.Destroy(game.Swamp);phase=1;started=Time.time;return;
            }
            if(phase==1){
                if(Time.time-started<.15f)return;
                Require(game.Enemies.Length==10,"Expected ten new creatures");
                Require(game.Enemies.All(e=>e.GetComponent<SwampCreatureArtwork2D>()&&e.GetComponent<SwampCreatureArtwork2D>().poses.All(p=>p)),"Missing creature pose");
                Require(game.Enemies.All(e=>!e.GetComponent<BanditDetailRenderer2D>()),"Old bandit visuals remain");
                game.Begin();foreach(var e in game.Enemies)e.SetSimulation(false);
                stalker=game.Enemies.First(e=>e.swampArchetype==EnemyGuard2D.SwampArchetype.ReedStalker);heavy=game.Enemies.First(e=>e.swampArchetype==EnemyGuard2D.SwampArchetype.DrownedAnchor);
                game.Hero.SetSimulation(true);stalker.SetSimulation(true);Place(game.Hero,30);Place(stalker,27.6f);health=game.Hero.Data.Stats.Health;initialX=stalker.Body.position.x;
                stalker.Tick(game.Hero);Require(stalker.Warning,"Predator failed to prepare lunge");Require(stalker.Facing==1,"Predator initial direction");
                Place(game.Hero,26);phase=2;started=Time.time;return;
            }
            if(phase==2){
                stalker.Tick(game.Hero);float elapsed=Time.time-started;
                if(elapsed<stalker.Windup)Require(stalker.Facing==1,"Windup tracks player behind creature");
                if(elapsed<.95f)return;
                Require(stalker.Body.position.x>initialX+.5f,"Predator did not physically lunge");Require(game.Hero.Data.Stats.Health==health,"Evaded lunge hit player behind attacker");Require(!stalker.Warning,"Predator ignored recovery");
                stalker.SetSimulation(false);heavy.SetSimulation(true);Place(heavy,30);Place(game.Hero,28.5f);heavy.Tick(game.Hero);Require(heavy.Warning,"Heavy failed to wind up");phase=3;started=Time.time;return;
            }
            if(phase==3){
                heavy.Tick(game.Hero);float elapsed=Time.time-started;
                if(elapsed<.9f){Require(game.Hero.Data.Stats.Health==health,"Heavy attack applied damage before readable windup");return;}
                if(elapsed<1.2f)return;
                Require(game.Hero.Data.Stats.Health<health,"Heavy attack failed to apply native combat damage");phase=4;return;
            }
            if(phase==4){
                heavy.Tick(game.Hero);if(Time.time-started<1.9f)return;
                Require(!heavy.Warning,"Heavy recovery too short");heavy.Hit(1);Require(!heavy.Warning&&!heavy.Striking,"Hit did not cancel attack state");
                heavy.swampArchetype=EnemyGuard2D.SwampArchetype.None;Require(Mathf.Approximately(heavy.Windup,.6f)&&Mathf.Approximately(heavy.Recovery,1.1f),"Standard bandit timings changed");
                heavy.SetSimulation(false);stalker.SetSimulation(true);Place(game.Hero,30);Place(stalker,27.6f);health=game.Hero.Data.Stats.Health;stalker.Tick(game.Hero);Require(stalker.Warning,"Frontal lunge failed to prepare");phase=5;started=Time.time;return;
            }
            if(phase==5){
                stalker.Tick(game.Hero);if(Time.time-started<.95f)return;
                Require(game.Hero.Data.Stats.Health<health,"Frontal lunge did not apply native damage");
                Debug.Log("DUNGEO_SWAMP090_COMBAT_PASSED lunge=true dodge=true frontal_lunge_native_damage=true heavy_native_damage=true recovery=true old_profile_unchanged=true");
                SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;
            }
        }catch(Exception e){Debug.LogException(e);SessionState.SetInt(Key,4);if(EditorApplication.isPlaying)EditorApplication.isPlaying=false;else EditorApplication.Exit(9);}
    }
    static void Changed(PlayModeStateChange state){
        if(state!=PlayModeStateChange.EnteredEditMode)return;int result=SessionState.GetInt(Key,0);if(result!=3&&result!=4)return;
        bool clean=NativeActor.dh_active_handles()==0;Debug.Log("DUNGEO_SWAMP090_NATIVE_CLEANUP "+clean);SessionState.SetInt(Key,0);EditorApplication.Exit(result==3&&clean?0:9);
    }
}
