using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
[InitializeOnLoad]
public static class GateDepthChecks350 {
    const string Key="Gate350Checks";static readonly Stack<IEnumerator> steps=new Stack<IEnumerator>();static EditorWindow view;static Dungeo2DGame game;
    static GateDepthChecks350(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    public static void Run(){SessionState.SetInt(Key,1);SessionState.SetFloat(Key+"End",(float)EditorApplication.timeSinceStartup+90);SessionState.SetBool("DungeoStartMainMenu240",false);SessionState.SetBool("DungeoStartForest",false);SessionState.SetBool("DungeoStartLightForest",true);EditorSceneManager.OpenScene(LightForestSetup060.ScenePath);Dungeo2DSetup.SetPlayScene();EditorApplication.isPlaying=true;}
    static void Require(bool yes,string text){if(!yes)throw new Exception("GATE350: "+text);}
    static IEnumerator Wait(float seconds){float end=Time.time+seconds;while(Time.time<end)yield return null;}
    static IEnumerator RealWait(float seconds){double end=EditorApplication.timeSinceStartup+seconds;while(EditorApplication.timeSinceStartup<end)yield return null;}
    static void Tick(){if(SessionState.GetInt(Key,0)!=1||!EditorApplication.isPlaying||!Dungeo2DGame.Instance)return;try{Require(EditorApplication.timeSinceStartup<SessionState.GetFloat(Key+"End",0),"timeout");EditorApplication.QueuePlayerLoopUpdate();if(view)view.Repaint();if(steps.Count==0)steps.Push(Check());for(int i=0;i<16;i++){var s=steps.Peek();if(!s.MoveNext()){steps.Pop();if(steps.Count==0){SessionState.SetInt(Key,2);EditorApplication.isPlaying=false;return;}continue;}if(s.Current is IEnumerator child){steps.Push(child);continue;}return;}}catch(Exception e){Debug.LogException(e);SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;}}
    static void Changed(PlayModeStateChange state){if(state==PlayModeStateChange.EnteredEditMode&&SessionState.GetInt(Key,0)>=2){int result=SessionState.GetInt(Key,0);SessionState.SetInt(Key,0);EditorApplication.Exit(result==2?0:9);}}
    static void Place(float x){var hero=game.Hero;hero.Tick(0,false,false,false);hero.Body.position=new Vector2(x,0);hero.transform.position=new Vector3(x,0,0);hero.Body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static IEnumerator Check(){yield return Wait(.2f);game=Dungeo2DGame.Instance;game.PreviewInput=true;game.LightForest.Automated=true;while(game.LightForest.DialogueOpen)game.LightForest.AdvanceDialogue();game.enabled=false;game.LightForest.enabled=false;foreach(var enemy in game.Enemies)enemy.SetSimulation(false);
        var gate=game.LightForest.gate;var depth=gate.GetComponent<GateDepth350>();Require(depth&&depth.Grille&&depth.Grille.sharedMaterial.shader.isSupported,"Detailed gate missing or shader unsupported");int heroOrder=game.Hero.GetComponent<SpriteRenderer>().sortingOrder;Require(depth.Rear.sortingOrder<heroOrder&&depth.Front.sortingOrder>heroOrder,"Hero not between arch layers");Require(!gate.bars.GetComponentsInChildren<SpriteRenderer>().Any(r=>r!=depth.Grille&&r.enabled),"Old flat bars still visible");
        var camera=Camera.main;camera.GetComponent<SideCamera2D>().enabled=false;camera.transform.position=new Vector3(91,1.8f,-10);camera.orthographicSize=2.8f;
        view=EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor"));view.Show();typeof(HealthHudChecks260).GetField("gameView",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,view);typeof(HealthHudChecks260).GetMethod("ConfigureResolution",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
        Place(89);game.Hero.SetSimulation(true);float end=Time.time+.7f;while(Time.time<end){game.Hero.Tick(1,false,false,false);yield return null;}game.Hero.Tick(0,false,false,false);Require(game.Hero.transform.position.x<90.7f,"Closed gate does not block");
        yield return Wait(.2f);ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(System.IO.Path.GetTempPath(),"dungeon-hero-gate-closed.png"));yield return Wait(.3f);
        Require(gate.Begin(),"Gate does not lift");yield return Wait(.4f);game.TogglePause();Vector3 paused=gate.bars.position;yield return RealWait(.25f);Require(gate.bars.position==paused,"Gate moves during pause");game.TogglePause();yield return Wait(1);
        Require(gate.Open&&!gate.barrier.enabled&&!gate.bars.gameObject.activeSelf,"Raised gate still blocks or shows above arch");Place(91.8f);yield return Wait(.2f);ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(System.IO.Path.GetTempPath(),"dungeon-hero-gate-passage.png"));yield return Wait(.3f);
        Place(89);end=Time.time+1;while(Time.time<end){game.Hero.Tick(1,false,false,false);yield return null;}game.Hero.Tick(0,false,false,false);Require(game.Hero.transform.position.x>92.5f,"Open arch not traversable");Require(!gate.Begin(),"Gate starts twice");
        Debug.Log("GATE350_PASSED detailed_grille=true hero_between_stone_layers=true closed_blocks=true raised_traversable=true pause=true clipped_lift=true");
    }
}
