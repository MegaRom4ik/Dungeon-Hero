using System;
using System.Collections;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class InteractionGravityChecks {
    const string Key="InteractionGravityChecks";
    static IEnumerator routine;
    static double started;
    static Dungeo2DGame game;
    static StoryPrologue2D story;
    static HeroPlayer2D hero;
    static InteractionGravityChecks(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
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
            Require(EditorApplication.timeSinceStartup-started<30,"Regression timeout");
            if(!routine.MoveNext()){Debug.Log("DUNGEO_INTERACTION_GRAVITY_PASSED dialogue_rising=true dialogue_falling=true journal=true early_resume=true pause=true intro=true");SessionState.SetInt(Key,2);EditorApplication.isPlaying=false;}
        }catch(Exception error){Debug.LogException(error);SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;}
    }
    static void Close(){while(story.DialogueOpen)story.AdvanceDialogue();}
    static void Airborne(float velocity){
        hero.Body.position=new Vector2(16.7f,1.6f);hero.transform.position=new Vector3(16.7f,1.6f,0);
        hero.Body.linearVelocity=new Vector2(4,velocity);Physics2D.SyncTransforms();
    }
    static IEnumerator Check(){
        yield return null;
        game=Dungeo2DGame.Instance;story=game.Story;hero=game.Hero;game.PreviewInput=true;story.Automated=true;
        Require(story.IntroPlaying&&!hero.Body.simulated,"Intro physics changed");story.SkipIntro();Close();
        foreach(float velocity in new[]{6f,-4f}){
            Airborne(velocity);hero.Tick(1,true,true,false);
            Require(story.Inspect(StoryPoint2D.PointKind.Stefan),"Stefan interaction unavailable");
            Require(hero.Body.simulated&&!game.Running,"Dialogue disabled gravity or controls remained active");
            Require(Mathf.Abs(hero.Body.linearVelocity.y-velocity)<.01f,"Interaction reset vertical momentum");
            float x=hero.Body.position.x;float until=Time.time+1.6f;
            while(Time.time<until)yield return null;
            Require(hero.Grounded&&hero.Body.position.y<.1f,"Hero did not land during dialogue");
            Require(Mathf.Abs(hero.Body.position.x-x)<.03f,"Hero moved sideways during dialogue");
            Close();until=Time.time+.2f;while(Time.time<until)yield return null;
            Require(hero.Grounded,"Buffered jump fired after dialogue");
        }
        Airborne(-3);story.ToggleJournal();float end=Time.time+1.3f;
        while(Time.time<end)yield return null;
        Require(story.JournalOpen&&hero.Grounded&&hero.Body.simulated,"Hero did not land with journal open");story.ToggleJournal();
        Airborne(-3);story.ToggleJournal();story.ToggleJournal();
        Require(hero.Body.linearVelocity.y< -2.9f,"Early resume reset falling momentum");
        story.ToggleJournal();game.TogglePause();var position=hero.Body.position;double pauseEnd=EditorApplication.timeSinceStartup+.25;
        while(EditorApplication.timeSinceStartup<pauseEnd)yield return null;
        Require(hero.Body.position==position,"Pause advanced physics");game.TogglePause();story.ToggleJournal();
    }
}
