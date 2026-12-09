using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
[InitializeOnLoad]
public static class LightForestCrossingChecks340 {
    const string Key="Crossing340";static readonly Stack<IEnumerator> steps=new Stack<IEnumerator>();static Dungeo2DGame game;static HeroPlayer2D hero;static EditorWindow view;
    static LightForestCrossingChecks340(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    public static void Run(){LightForestCrossingSetup340.Apply();LightForestStoneSurface380.Apply();SessionState.SetInt(Key,1);SessionState.SetFloat(Key+"End",(float)EditorApplication.timeSinceStartup+120);SessionState.SetBool("DungeoStartMainMenu240",false);SessionState.SetBool("DungeoStartForest",false);SessionState.SetBool("DungeoStartLightForest",true);Dungeo2DSetup.SetPlayScene();EditorApplication.isPlaying=true;}
    static void Require(bool value,string why){if(!value)throw new Exception("CROSSING340: "+why);}
    static void Tick(){if(SessionState.GetInt(Key,0)!=1||!EditorApplication.isPlaying||!Dungeo2DGame.Instance)return;try{Require(EditorApplication.timeSinceStartup<SessionState.GetFloat(Key+"End",0),"timeout");EditorApplication.QueuePlayerLoopUpdate();if(view)view.Repaint();if(steps.Count==0)steps.Push(Check());for(int i=0;i<16;i++){var s=steps.Peek();if(!s.MoveNext()){steps.Pop();if(steps.Count==0){SessionState.SetInt(Key,2);EditorApplication.isPlaying=false;return;}continue;}if(s.Current is IEnumerator child){steps.Push(child);continue;}return;}}catch(Exception e){Debug.LogException(e);SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;}}
    static void Changed(PlayModeStateChange state){if(state==PlayModeStateChange.EnteredEditMode&&SessionState.GetInt(Key,0)>=2){int result=SessionState.GetInt(Key,0);SessionState.SetInt(Key,0);EditorApplication.Exit(result==2?0:9);}}
    static IEnumerator Wait(float seconds){float end=Time.time+seconds;while(Time.time<end)yield return null;}
    static void Place(float x,float y){hero.Tick(0,false,false,false);hero.Body.position=new Vector2(x,y);hero.transform.position=new Vector3(x,y,0);hero.Body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static IEnumerator Walk(float x,float y){Place(x,y);yield return Wait(.25f);Require(hero.Grounded,"walk starts unsupported");float end=Time.time+2;while(Time.time<end&&hero.transform.position.y>-.4f){hero.Tick(1,false,false,false);yield return null;}Require(hero.transform.position.y<-.4f&&!hero.Grounded,"gap can be walked without falling from "+x);hero.Tick(0,false,false,false);Debug.Log("CROSSING340_WALK_FALL_PASS start="+x);}
    static IEnumerator Jump(float x,float y,float min,float max){Place(x,y);yield return Wait(.25f);Require(hero.Grounded,"jump starts unsupported");hero.Tick(1,true,false,false);bool airborne=false;float end=Time.time+1.3f;while(Time.time<end){hero.Tick(1,false,false,false);if(!hero.Grounded&&hero.Body.linearVelocity.y>1)airborne=true;if(airborne&&hero.Grounded&&hero.Body.linearVelocity.y<=.1f)break;yield return null;}hero.Tick(0,false,false,false);Require(airborne&&hero.Grounded&&hero.transform.position.x>=min&&hero.transform.position.x<=max,"Jump not landable start="+x+" landing="+hero.transform.position);Debug.Log("CROSSING340_JUMP_PASS start="+x+" landing="+hero.transform.position.x);}
    static IEnumerator Landing(float start,float y,float target,float surface,string label){
        Place(start,y);yield return Wait(.25f);Require(hero.Grounded,"Landing jump starts unsupported");hero.Tick(1,true,false,false);bool airborne=false;float end=Time.time+1.8f;
        while(Time.time<end){hero.Tick(hero.transform.position.x<target?1:0,false,false,false);if(!hero.Grounded&&hero.Body.linearVelocity.y>1)airborne=true;if(airborne&&hero.Grounded&&hero.Body.linearVelocity.y<=.1f)break;yield return null;}
        end=Time.time+.2f;while(Time.time<end){hero.Tick(0,false,false,false);yield return null;}
        Require(airborne&&hero.Grounded&&Mathf.Abs(hero.GetComponent<BoxCollider2D>().bounds.min.y-surface)<.025f,"Feet do not contact stone "+label);
        var camera=Camera.main;camera.GetComponent<SideCamera2D>().enabled=false;camera.transform.position=new Vector3(107.2f,1.5f,-10);camera.orthographicSize=2.8f;
        if(!view){view=EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor"));view.Show();typeof(HealthHudChecks260).GetField("gameView",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,view);typeof(HealthHudChecks260).GetMethod("ConfigureResolution",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);}
        yield return Wait(.3f);ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(System.IO.Path.GetTempPath(),"dungeon-hero-stone-landing-")+label+".png");yield return Wait(.3f);
        Debug.Log("STONE380_LANDING_PASSED "+label+" feet="+hero.GetComponent<BoxCollider2D>().bounds.min.y+" surface="+surface);
    }
    static IEnumerator Check(){yield return Wait(.2f);game=Dungeo2DGame.Instance;Require(game.LightForest,"wrong scene");game.PreviewInput=true;game.LightForest.Automated=true;while(game.LightForest.DialogueOpen)game.LightForest.AdvanceDialogue();game.enabled=false;game.LightForest.enabled=false;hero=game.Hero;hero.SetSimulation(true);foreach(var enemy in game.Enemies)enemy.SetSimulation(false);
        foreach(float midpoint in new[]{43.8f,47.1f,50.4f})Require(!Physics2D.Raycast(new Vector2(midpoint,.4f),Vector2.down,1.4f,hero.groundMask),"Invisible support in gap "+midpoint);
        yield return Walk(42.4f,0);yield return Walk(LightForestCrossing340.First,.15f);yield return Walk(LightForestCrossing340.Second,.15f);
        yield return Jump(42.2f,0,44.5f,46.6f);yield return Jump(LightForestCrossing340.First,.15f,47.7f,49.9f);yield return Jump(LightForestCrossing340.Second,.15f,51.2f,54f);
        yield return Landing(104.5f,0,105.5f,LightForestCrossing340.LowLedgeTop,"lower");
        yield return Landing(105.5f,.5f,108,LightForestCrossing340.HighLedgeTop,"higher");
        hero.Data.Rest();int rescues=game.LightForest.StreamRescues;game.LightForest.enabled=true;Place(50.4f,-1.2f);yield return Wait(.2f);Require(game.LightForest.StreamRescues==rescues+1&&hero.transform.position.x<43,"Expanded right gap has no rescue");while(game.LightForest.DialogueOpen)game.LightForest.AdvanceDialogue();game.LightForest.enabled=false;
        Place(42,0);hero.SetSimulation(false);var camera=Camera.main;camera.GetComponent<SideCamera2D>().enabled=false;camera.transform.position=new Vector3(47.1f,1.5f,-10);camera.orthographicSize=3.7f;
        view=EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor"));view.Show();typeof(HealthHudChecks260).GetField("gameView",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,view);typeof(HealthHudChecks260).GetMethod("ConfigureResolution",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
        yield return Wait(.5f);ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(System.IO.Path.GetTempPath(),"dungeon-hero-light-forest-parkour.png"));yield return Wait(.5f);
        Debug.Log("LIGHT_FOREST340_PASSED all_three_gaps_require_jumps=true all_three_jumps_landable=true no_invisible_support=true expanded_rescue=true");
    }
}
