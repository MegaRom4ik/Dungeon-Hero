using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DungeoHero;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
[InitializeOnLoad]
public static class SwampBoundaryChecks111 {
    const string Key="SwampBoundary111Checks";static readonly Stack<IEnumerator> steps=new Stack<IEnumerator>();static Dungeo2DGame game;static SwampChapter2D chapter;
    static SwampBoundaryChecks111(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    public static void Run(){if(!Application.isBatchMode)throw new Exception("Separate batch project required");SessionState.SetInt(Key,1);SessionState.SetFloat(Key+"Deadline",(float)EditorApplication.timeSinceStartup+65);SessionState.SetBool("DungeoStartField",false);SessionState.SetBool("DungeoStartDungeon",false);SessionState.SetBool("DungeoStartThrone",false);SessionState.SetBool("DungeoStartCastle",false);SessionState.SetBool("DungeoStartDark",false);SessionState.SetBool("DungeoStartSwamp",true);SessionState.SetBool("DungeoStartLightForest",false);SessionState.SetBool("DungeoStartForest",false);EditorSceneManager.OpenScene(SwampMarshSetup070.ScenePath);Dungeo2DSetup.SetPlayScene();EditorApplication.isPlaying=true;}
    static void Require(bool value,string reason){if(!value)throw new Exception(reason);}
    static void Tick(){if(SessionState.GetInt(Key,0)!=1)return;try{if(EditorApplication.timeSinceStartup>SessionState.GetFloat(Key+"Deadline",0))throw new Exception("Boundary test timeout");if(!EditorApplication.isPlaying||!Dungeo2DGame.Instance)return;if(steps.Count==0)steps.Push(Check());for(int i=0;i<20&&steps.Count>0;i++){var top=steps.Peek();if(!top.MoveNext()){steps.Pop();if(steps.Count==0){SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;return;}continue;}if(top.Current is IEnumerator nested){steps.Push(nested);continue;}return;}}catch(Exception e){Debug.LogException(e);SessionState.SetInt(Key,4);if(EditorApplication.isPlaying)EditorApplication.isPlaying=false;else EditorApplication.Exit(9);}}
    static void Place(float x){game.Hero.Body.position=new Vector2(x,-.052f);game.Hero.transform.position=new Vector3(x,-.052f,0);game.Hero.Body.linearVelocity=Vector2.zero;}
    static IEnumerator Wait(float seconds){float end=Time.time+seconds;while(Time.time<end)yield return null;}
    static IEnumerator Check(){
        yield return null;game=Dungeo2DGame.Instance;chapter=game.Swamp;Require(chapter&&game.State!=Dungeo2DGame.GameState.Error,"Initialization failed");game.enabled=false;game.PreviewInput=true;chapter.Automated=false;
        while(chapter.DialogueOpen){chapter.AdvanceDialogue();yield return null;}
        chapter.enabled=false;game.Begin();foreach(var enemy in game.Enemies)enemy.SetSimulation(false);int health=game.Hero.Data.Stats.Health;
        Require(!chapter.ReadyToLeave&&!chapter.Complete,"Incomplete chapter exit should remain locked");
        foreach(int direction in new[]{1,-1}){
            Place(direction>0?214:1);float end=Time.time+2.3f,nextJump=0;while(Time.time<end){bool jump=game.Hero.Grounded&&Time.time>=nextJump;if(jump)nextJump=Time.time+.3f;game.Hero.Tick(direction,jump,false,false);Require(game.Hero.transform.position.x>=0&&game.Hero.transform.position.x<216,"Hero escaped physical boundary");Require(game.Hero.transform.position.y>-.35f,"Hero fell through end of floor");yield return null;}
        }
        Require(game.Hero.Data.Stats.Health==health,"End boundary caused damage");game.Hero.Tick(0,false,false,false);
        foreach(var enemy in game.Enemies){enemy.Data.Damage(10000);enemy.Hit(1);}
        foreach(var point in UnityEngine.Object.FindObjectsByType<SwampPoint2D>(FindObjectsSortMode.None).Where(p=>p.kind==SwampPoint2D.Kind.Bell)){
            Place(point.transform.position.x);Require(chapter.Interact(point),"Bell fixture failed");while(chapter.DialogueOpen){chapter.AdvanceDialogue();yield return null;}
        }
        yield return Wait(1.3f);Require(chapter.ReadyToLeave,"Ready exit conditions not recognized");Place(210);chapter.enabled=true;
        float settle=Time.time+1.3f;while(Time.time<settle){if(chapter.DialogueOpen)chapter.AdvanceDialogue();yield return null;}
        Require(!chapter.Blocking,"Fixture failed to settle after all waves");
        Place(212.5f);game.Hero.SetSimulation(true);float deadline=Time.time+1.5f;while(!chapter.Complete&&Time.time<deadline){game.Hero.Tick(1,false,false,false);yield return null;}
        Require(chapter.Complete&&game.State==Dungeo2DGame.GameState.Playing,"Running past exit without E did not complete chapter");Require(game.Hero.transform.position.x<216,"Exit completed too late");
        game.Restart();yield return Wait(.2f);game=Dungeo2DGame.Instance;Require(game.Swamp&&!game.Swamp.Complete&&game.Swamp.Bells==0,"Restart did not reset completion");Require(GameObject.Find("Marsh east safety boundary")&&GameObject.Find("Marsh west safety boundary"),"Restart lost boundaries");
        Debug.Log("DUNGEO_SWAMP111_BOUNDARY_PASSED east_run_and_jump=true west_run_and_jump=true no_fall_or_damage=true automatic_exit_without_E=true restart=true");
    }
    static void Changed(PlayModeStateChange state){if(state!=PlayModeStateChange.EnteredEditMode)return;int result=SessionState.GetInt(Key,0);if(result!=3&&result!=4)return;bool clean=NativeActor.dh_active_handles()==0;Debug.Log("DUNGEO_SWAMP111_NATIVE_CLEANUP "+clean);SessionState.SetInt(Key,0);EditorApplication.Exit(result==3&&clean?0:9);}
}
