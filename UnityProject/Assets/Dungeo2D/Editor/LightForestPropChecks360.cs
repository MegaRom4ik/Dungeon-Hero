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
public static class LightForestPropChecks360 {
    const string Key="Props360";static readonly Stack<IEnumerator> steps=new Stack<IEnumerator>();static EditorWindow view;
    static LightForestPropChecks360(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    public static void Run(){EditorSceneManager.OpenScene(LightForestSetup060.ScenePath);var cache=GameObject.Find("Traveller's hidden cache");cache.transform.position=new Vector3(111,-.03f,0);var herb=UnityEngine.Object.FindObjectsByType<LightForestPoint2D>(FindObjectsSortMode.None).SingleOrDefault(p=>p.kind==LightForestPoint2D.Kind.Herb&&Mathf.Abs(p.transform.position.x-108)<.1f);if(herb){if(herb.signal)UnityEngine.Object.DestroyImmediate(herb.signal.gameObject);UnityEngine.Object.DestroyImmediate(herb.gameObject);}EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());SessionState.SetBool("DungeoStartMainMenu240",false);SessionState.SetBool("DungeoStartForest",false);SessionState.SetBool("DungeoStartLightForest",true);SessionState.SetInt(Key,1);SessionState.SetFloat(Key+"End",(float)EditorApplication.timeSinceStartup+90);Dungeo2DSetup.SetPlayScene();EditorApplication.isPlaying=true;}
    static void Require(bool yes,string text){if(!yes)throw new Exception("PROPS360: "+text);}
    static IEnumerator Wait(float seconds){float end=Time.time+seconds;while(Time.time<end)yield return null;}
    static void Tick(){if(SessionState.GetInt(Key,0)!=1||!EditorApplication.isPlaying||!Dungeo2DGame.Instance)return;try{Require(EditorApplication.timeSinceStartup<SessionState.GetFloat(Key+"End",0),"timeout");EditorApplication.QueuePlayerLoopUpdate();if(view)view.Repaint();if(steps.Count==0)steps.Push(Check());for(int i=0;i<16;i++){var s=steps.Peek();if(!s.MoveNext()){steps.Pop();if(steps.Count==0){SessionState.SetInt(Key,2);EditorApplication.isPlaying=false;return;}continue;}if(s.Current is IEnumerator child){steps.Push(child);continue;}return;}}catch(Exception e){Debug.LogException(e);SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;}}
    static void Changed(PlayModeStateChange state){if(state==PlayModeStateChange.EnteredEditMode&&SessionState.GetInt(Key,0)>=2){int result=SessionState.GetInt(Key,0);SessionState.SetInt(Key,0);EditorApplication.Exit(result==2?0:9);}}
    static void Place(HeroPlayer2D hero,float x,float y){hero.Tick(0,false,false,false);hero.Body.position=new Vector2(x,y);hero.transform.position=new Vector3(x,y,0);hero.Body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static IEnumerator Check(){yield return Wait(.2f);var game=Dungeo2DGame.Instance;game.PreviewInput=true;game.LightForest.Automated=true;while(game.LightForest.DialogueOpen)game.LightForest.AdvanceDialogue();game.enabled=false;game.LightForest.enabled=false;foreach(var e in game.Enemies)e.SetSimulation(false);
        Require(game.LightForest.Points.Count(p=>p.kind==LightForestPoint2D.Kind.Herb)==2,"Wrong flower count");
        foreach(var herb in game.LightForest.Points.Where(p=>p.kind==LightForestPoint2D.Kind.Herb)){Place(game.Hero,herb.transform.position.x,0);yield return Wait(.2f);Require(game.LightForest.Interact(herb),"Remaining herb inaccessible");while(game.LightForest.DialogueOpen)game.LightForest.AdvanceDialogue();}
        Require(game.LightForest.Herbs==LightForestChapter2D.RequiredHerbs,"Not enough herbs for aid");
        typeof(LightForestChapter2D).GetProperty("Choosing").SetValue(game.LightForest,true);Require(game.LightForest.ResolveKyle(true)&&CampaignChoices2D.KyleHelped&&game.LightForest.Herbs==0,"Kyle cannot be helped");while(game.LightForest.DialogueOpen)game.LightForest.AdvanceDialogue();
        Place(game.Hero,111,0);yield return Wait(.25f);var point=game.LightForest.Points.Single(p=>p.kind==LightForestPoint2D.Kind.Cache);Require(game.LightForest.Interact(point)&&game.LightForest.CacheUsed,"Cache cannot be opened from ground");
        Debug.Log("LIGHT_FOREST360_PASSED cache_grounded=true floating_herb_removed=true remaining_herbs_collectable=true kyle_aid=true cache_interaction=true");
    }
}
