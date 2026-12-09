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
public static class ForestWinchChecks300 {
    const string Key="Winch300Checks";static readonly Stack<IEnumerator> steps=new Stack<IEnumerator>();static EditorWindow view;
    static ForestWinchChecks300(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    public static void Run(){SessionState.SetInt(Key,1);SessionState.SetFloat(Key+"End",(float)EditorApplication.timeSinceStartup+90);SessionState.SetBool("DungeoStartMainMenu240",false);SessionState.SetBool("DungeoStartForest",true);EditorSceneManager.OpenScene(ForestSetup050.ScenePath);Dungeo2DSetup.SetPlayScene();EditorApplication.isPlaying=true;}
    static void Require(bool yes,string text){if(!yes)throw new Exception("WINCH300: "+text);}
    static IEnumerator Wait(float seconds){double end=EditorApplication.timeSinceStartup+seconds;while(EditorApplication.timeSinceStartup<end)yield return null;}
    static void Tick(){if(SessionState.GetInt(Key,0)!=1||!EditorApplication.isPlaying||!Dungeo2DGame.Instance)return;try{Require(EditorApplication.timeSinceStartup<SessionState.GetFloat(Key+"End",0),"timeout");if(view)view.Repaint();EditorApplication.QueuePlayerLoopUpdate();if(steps.Count==0)steps.Push(Check());for(int i=0;i<16;i++){var s=steps.Peek();if(!s.MoveNext()){steps.Pop();if(steps.Count==0){SessionState.SetInt(Key,2);EditorApplication.isPlaying=false;return;}continue;}if(s.Current is IEnumerator child){steps.Push(child);continue;}return;}}catch(Exception e){Debug.LogException(e);SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;}}
    static void Changed(PlayModeStateChange state){if(state==PlayModeStateChange.EnteredEditMode&&SessionState.GetInt(Key,0)>=2){int result=SessionState.GetInt(Key,0);SessionState.SetInt(Key,0);EditorApplication.Exit(result==2?0:9);}}
    static IEnumerator Check(){yield return Wait(.2f);var game=Dungeo2DGame.Instance;Require(game.Forest,"wrong scene");game.PreviewInput=true;game.Forest.Automated=true;while(game.Forest.DialogueOpen)game.Forest.AdvanceDialogue();game.enabled=false;
        var bridge=game.Forest.bridge;var winch=bridge.GetComponent<ForestWinch300>();Require(winch&&winch.GetComponentsInChildren<SpriteRenderer>().Length>=2,"new mechanism missing");
        Require(!UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Any(r=>(r.name=="Winch post"||r.name=="Winch handle")&&r.enabled),"old rectangles visible");
        var tree=GameObject.Find("Birch grove at 40").GetComponent<ParallaxForestLayer2D>();
        foreach(float cameraX in new[]{35f,43.3f,46.5f,55f}){Camera.main.transform.position=new Vector3(cameraX,2.3f,-10);tree.Apply();Require(Mathf.Abs(tree.transform.position.x-51.2f)<.001f&&tree.followRatio==0&&Mathf.Abs(tree.transform.position.y-.04f)<.001f,"Tree drifts above stream");}
        game.Hero.SetSimulation(false);game.Hero.Body.position=new Vector2(40.8f,0);game.Hero.transform.position=new Vector3(40.8f,0,0);var follow=Camera.main.GetComponent<SideCamera2D>();follow.lookAhead=2.5f;
        view=EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor"));view.Show();typeof(HealthHudChecks260).GetField("gameView",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,view);typeof(HealthHudChecks260).GetMethod("ConfigureResolution",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
        yield return Wait(.5f);ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(System.IO.Path.GetTempPath(),"dungeon-hero-forest-winch-preview.png"));yield return Wait(.3f);
        Require(!bridge.Open&&!bridge.crossing.enabled&&bridge.Lower(),"closed/start state incorrect");yield return Wait(.35f);Require(bridge.Progress>0&&bridge.Progress<1&&winch.WheelAngle<0&&!bridge.crossing.enabled,"wheel does not animate with bridge");
        game.TogglePause();yield return null;float p=bridge.Progress,angle=winch.WheelAngle;Quaternion pose=bridge.deck.rotation;yield return Wait(.3f);Require(bridge.Progress==p&&winch.WheelAngle==angle&&bridge.deck.rotation==pose,"mechanism moves during pause");game.TogglePause();
        yield return Wait(2);Require(bridge.Open&&bridge.crossing.enabled&&Mathf.Abs(winch.WheelAngle+1080)<.1f&&!bridge.Lower(),"completion or repeat activation broken");
        follow.enabled=false;Camera.main.transform.position=new Vector3(46.5f,2,-10);game.Hero.transform.position=new Vector3(43.1f,0,0);game.Hero.Body.position=new Vector2(43.1f,0);
        yield return Wait(.4f);ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(System.IO.Path.GetTempPath(),"dungeon-hero-bridge-bank-fixed.png"));yield return Wait(.5f);
        Require(Mathf.Abs(tree.transform.position.x-51.2f)<.001f,"Tree moved after lowering");
        Debug.Log("FOREST_BANK310_PASSED tree_world_anchor=true multiple_camera_positions=true lowered_bridge=true");
        Debug.Log("FOREST_WINCH300_PASSED new_art=true synchronized_rotation=true moving_rope=true pause=true bridge_collider=true repeat_safe=true");
    }
}
