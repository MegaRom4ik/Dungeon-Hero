using System;
using System.Collections;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class PrologueOrderChecks {
    const string Key="PrologueOrderChecks";
    static IEnumerator routine;
    static double started;
    static Dungeo2DGame game;
    static StoryPrologue2D story;
    static HeroPlayer2D hero;
    static PrologueOrderChecks(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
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
            Require(EditorApplication.timeSinceStartup-started<60,"Story order timeout");
            if(!routine.MoveNext()){Debug.Log("DUNGEO_PROLOGUE_ORDER_PASSED early_encounter=true native_combat=true stefan_required=true loot_gated=true no_repeat=true");SessionState.SetInt(Key,2);EditorApplication.isPlaying=false;}
        }catch(Exception error){Debug.LogException(error);SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;}
    }
    static void Close(){while(story.DialogueOpen)story.AdvanceDialogue();}
    static void Place(float x){
        hero.Body.position=new Vector2(x,-.052f);hero.transform.position=new Vector3(x,-.052f,0);
        hero.Body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();
    }
    static IEnumerator Check(){
        yield return null;
        game=Dungeo2DGame.Instance;story=game.Story;hero=game.Hero;game.PreviewInput=true;story.Automated=true;
        story.SkipIntro();Close();Require(!story.StefanSpoken,"Stefan marked spoken initially");
        Place(10.8f);yield return null;yield return null;
        Require(story.DialogueOpen&&story.CurrentSpeaker=="ГОБЛИН-МАРОДЁР","Early goblin dialogue missing");Close();
        Require(story.EnemyAwake&&game.Enemies[0].Body.simulated&&!story.StefanSpoken,"Early fight not activated");
        game.PreviewInput=false;game.TestInput=true;
        while(!story.MarauderDefeated){Require(game.State==Dungeo2DGame.GameState.Playing,"Hero died");yield return null;}
        game.TestInput=false;game.PreviewInput=true;Close();
        Require(story.Stage==StoryPrologue2D.ChapterStage.FindStefan&&!story.StefanSpoken,"Return to Stefan not required");
        Require(story.Objective.Contains("Вернитесь")&&game.LivingEnemies==0&&hero.Data.Stats.Experience==0,"Wrong objective/combat state");
        Place(7.1f);Require(story.Inspect(StoryPoint2D.PointKind.Loot),"Loot interaction missing");Close();
        Require(story.Stage==StoryPrologue2D.ChapterStage.FindStefan,"Loot bypassed Stefan");
        Place(1.6f);story.Inspect(StoryPoint2D.PointKind.Exit);Close();
        Require(story.Stage!=StoryPrologue2D.ChapterStage.Complete,"Exit bypassed Stefan");
        float end=Time.time+.2f;while(Time.time<end)yield return null;
        Require(!story.DialogueOpen&&!story.EnemyAwake,"Defeated goblin triggered again");
        Place(16.7f);Require(story.Inspect(StoryPoint2D.PointKind.Stefan),"Post-battle Stefan missing");
        Require(story.CurrentText.Contains("Вы живы"),"Full Stefan dialogue skipped");Close();
        Require(story.StefanSpoken&&story.Stage==StoryPrologue2D.ChapterStage.SearchLoot,"Stefan did not unlock loot");
        story.Inspect(StoryPoint2D.PointKind.Stefan);Close();Require(story.Stage==StoryPrologue2D.ChapterStage.SearchLoot,"Repeated Stefan reset progress");
        Place(7.1f);story.Inspect(StoryPoint2D.PointKind.Loot);Close();
        Require(story.Stage==StoryPrologue2D.ChapterStage.LeaveVillage,"Loot did not unlock exit");
        end=Time.time+.2f;while(Time.time<end)yield return null;
        Require(!story.DialogueOpen&&!story.EnemyAwake&&hero.Data.Stats.Experience==0,"Encounter or experience changed");
        Place(1.6f);story.Inspect(StoryPoint2D.PointKind.Exit);
        Require(story.Stage==StoryPrologue2D.ChapterStage.Complete,"Alternate route cannot finish");
    }
}
