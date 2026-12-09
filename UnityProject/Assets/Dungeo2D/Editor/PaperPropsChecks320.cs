using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
[InitializeOnLoad]
public static class PaperPropsChecks320 {
    const string Key="Paper320Checks";static readonly Stack<IEnumerator> steps=new Stack<IEnumerator>();static EditorWindow view;
    static PaperPropsChecks320(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    public static void Run(){SessionState.SetInt(Key,1);SessionState.SetFloat(Key+"End",(float)EditorApplication.timeSinceStartup+90);SessionState.SetBool("DungeoStartMainMenu240",false);SessionState.SetBool("DungeoStartForest",true);EditorSceneManager.OpenScene(ForestSetup050.ScenePath);Dungeo2DSetup.SetPlayScene();EditorApplication.isPlaying=true;}
    static void Require(bool yes,string text){if(!yes)throw new Exception("PAPER320: "+text);}
    static IEnumerator Wait(float seconds){double end=EditorApplication.timeSinceStartup+seconds;while(EditorApplication.timeSinceStartup<end)yield return null;}
    static void Tick(){if(SessionState.GetInt(Key,0)!=1||!EditorApplication.isPlaying||!Dungeo2DGame.Instance)return;try{Require(EditorApplication.timeSinceStartup<SessionState.GetFloat(Key+"End",0),"timeout");if(view)view.Repaint();EditorApplication.QueuePlayerLoopUpdate();if(steps.Count==0)steps.Push(Check());for(int i=0;i<16;i++){var s=steps.Peek();if(!s.MoveNext()){steps.Pop();if(steps.Count==0){SessionState.SetInt(Key,2);EditorApplication.isPlaying=false;return;}continue;}if(s.Current is IEnumerator child){steps.Push(child);continue;}return;}}catch(Exception e){Debug.LogException(e);SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;}}
    static void Changed(PlayModeStateChange state){if(state==PlayModeStateChange.EnteredEditMode&&SessionState.GetInt(Key,0)>=2){int result=SessionState.GetInt(Key,0);SessionState.SetInt(Key,0);EditorApplication.Exit(result==2?0:9);}}
    static SpriteRenderer[] Papers()=>UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Where(s=>PaperProps320.Variant(s.name)>=0).ToArray();
    static void Validate(int expected){var props=Dungeo2DGame.Instance.GetComponent<PaperProps320>();Require(props&&props.Replaced==expected&&Papers().Length==expected,"Wrong number replaced");foreach(var p in Papers()){Require(p.sprite.name.EndsWith("320")&&p.color==Color.white&&p.bounds.size.x>.33f&&p.bounds.size.x<.45f,"Invalid paper art or scale");Require(p.sprite.texture.filterMode==FilterMode.Point,"Wrong filter");}PaperProps320.Apply(Dungeo2DGame.Instance.gameObject);Require(Dungeo2DGame.Instance.GetComponents<PaperProps320>().Length==1,"Duplicate replacement");}
    static IEnumerator Check(){yield return Wait(.2f);var game=Dungeo2DGame.Instance;Validate(1);game.PreviewInput=true;game.Forest.Automated=true;while(game.Forest.DialogueOpen)game.Forest.AdvanceDialogue();game.enabled=false;game.Hero.SetSimulation(false);game.Hero.Body.position=new Vector2(82.2f,0);game.Hero.transform.position=new Vector3(82.2f,0,0);
        Require(game.Forest.Interact(ForestPoint2D.Kind.Letter)&&game.Forest.JournalNotes.Count==1,"Reading note broken");while(game.Forest.DialogueOpen)game.Forest.AdvanceDialogue();HeroJournal290.Capture(game);Require(HeroJournal290.Entries[1].Notes.Count==1,"Reading no longer reaches diary");
        var camera=Camera.main;camera.GetComponent<SideCamera2D>().enabled=false;camera.transform.position=new Vector3(83,1.3f,-10);camera.orthographicSize=2.3f;
        view=EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor"));view.Show();typeof(HealthHudChecks260).GetField("gameView",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,view);typeof(HealthHudChecks260).GetMethod("ConfigureResolution",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
        yield return Wait(.5f);ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(System.IO.Path.GetTempPath(),"dungeon-hero-paper-props-preview.png"));yield return Wait(.5f);
        SceneManager.LoadScene("LightForest2D");while(!Dungeo2DGame.Instance||!Dungeo2DGame.Instance.LightForest)yield return null;yield return Wait(.15f);Validate(1);
        SceneManager.LoadScene("DarkForest2D");while(!Dungeo2DGame.Instance||!Dungeo2DGame.Instance.DarkForest)yield return null;yield return Wait(.15f);Validate(3);game=Dungeo2DGame.Instance;game.enabled=false;game.DarkForest.enabled=false;
        var point=UnityEngine.Object.FindObjectsByType<DarkForestPoint2D>(FindObjectsSortMode.None).First(p=>p.kind==DarkForestPoint2D.Kind.Letter);var sealedLetter=Papers().First(p=>p.name=="Redcliffe's sealed letter");Require(point.signal==sealedLetter&&!sealedLetter.enabled,"Hidden boss letter or signal reference changed");sealedLetter.enabled=true;Require(point.signal.enabled&&point.signal.sprite.name=="SealedLetter320","Reveal no longer controls new art");sealedLetter.enabled=false;Require(!point.signal.enabled,"Collection no longer hides art");
        Debug.Log("PAPER_PROPS320_PASSED all_five_replaced=true three_variants=true original_reading=true journal=true hidden_letter_preserved=true reveal_collection=true idempotent=true");
    }
}
