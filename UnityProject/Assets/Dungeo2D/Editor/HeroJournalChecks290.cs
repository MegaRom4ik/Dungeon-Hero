using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
[InitializeOnLoad]
public static class HeroJournalChecks290 {
    const string Key="Journal290Checks";static readonly Stack<IEnumerator> steps=new Stack<IEnumerator>();static EditorWindow view;
    static HeroJournalChecks290(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    public static void Run(){SessionState.SetInt(Key,1);SessionState.SetFloat(Key+"End",(float)EditorApplication.timeSinceStartup+90);SessionState.SetBool("DungeoStartMainMenu240",false);EditorSceneManager.OpenScene(PrologueSetup040.ScenePath);Dungeo2DSetup.SetPlayScene();EditorApplication.isPlaying=true;}
    static void Require(bool value,string why){if(!value)throw new Exception("JOURNAL290: "+why);}
    static IEnumerator Wait(float seconds){double end=EditorApplication.timeSinceStartup+seconds;while(EditorApplication.timeSinceStartup<end)yield return null;}
    static void Tick(){if(SessionState.GetInt(Key,0)!=1||!EditorApplication.isPlaying||!Dungeo2DGame.Instance)return;try{Require(EditorApplication.timeSinceStartup<SessionState.GetFloat(Key+"End",0),"timeout");if(view)view.Repaint();EditorApplication.QueuePlayerLoopUpdate();if(steps.Count==0)steps.Push(Check());for(int i=0;i<16;i++){var step=steps.Peek();if(!step.MoveNext()){steps.Pop();if(steps.Count==0){SessionState.SetInt(Key,2);EditorApplication.isPlaying=false;return;}continue;}if(step.Current is IEnumerator child){steps.Push(child);continue;}return;}}catch(Exception e){Debug.LogException(e);SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;}}
    static void Changed(PlayModeStateChange state){if(state!=PlayModeStateChange.EnteredEditMode||SessionState.GetInt(Key,0)<2)return;int result=SessionState.GetInt(Key,0);SessionState.SetInt(Key,0);EditorApplication.Exit(result==2?0:9);}
    static IEnumerator Check(){yield return Wait(.2f);var game=Dungeo2DGame.Instance;game.PreviewInput=true;game.Story.Automated=true;var journal=HeroJournal290.Instance;
        Require(journal&&!journal.Toggle(),"Journal interrupts intro");game.Story.SkipIntro();while(game.Story.DialogueOpen)game.Story.AdvanceDialogue();
        Require(HeroJournal290.Entries.Count==1&&!HeroJournal290.Entries[0].Finished,"Future entries leaked");
        game.Hero.Body.position=new Vector2(20.5f,0);game.Hero.transform.position=new Vector3(20.5f,0,0);
        Require(game.Story.Inspect(StoryPoint2D.PointKind.Toy),"Cannot inspect toy fixture");while(game.Story.DialogueOpen)game.Story.AdvanceDialogue();HeroJournal290.Capture(game);
        Require(HeroJournal290.Entries[0].Notes.Count==1,"Inspection missing from journal");
        Require(journal.Toggle()&&HeroJournal290.IsOpen&&Time.timeScale==0&&game.State==Dungeo2DGame.GameState.Paused,"Journal does not own pause");
        float elapsed=game.Story.ElapsedSeconds;Vector2 position=game.Hero.Body.position;int health=game.Hero.Data.Stats.Health;yield return Wait(.3f);
        Require(game.Story.ElapsedSeconds==elapsed&&game.Hero.Body.position==position&&game.Hero.Data.Stats.Health==health,"World advances while reading");
        journal.Close();Require(Time.timeScale==1&&game.State==Dungeo2DGame.GameState.Playing&&HeroJournal290.BlockInput,"Close did not restore pause or block same-frame input");yield return Wait(.1f);
        typeof(StoryPrologue2D).GetProperty("Stage").SetValue(game.Story,StoryPrologue2D.ChapterStage.LeaveVillage);
        game.Hero.Body.position=new Vector2(1.6f,0);game.Hero.transform.position=new Vector3(1.6f,0,0);
        Require(game.Story.Inspect(StoryPoint2D.PointKind.Exit)&&HeroJournal290.Entries[0].Finished,"Real chapter completion did not record entry");
        HeroJournal290.Complete(0);Require(HeroJournal290.Entries.Count==1,"Replay duplicated entry");game.Story.EnterForest();
        while(!Dungeo2DGame.Instance||!Dungeo2DGame.Instance.Forest)yield return null;yield return Wait(.2f);game=Dungeo2DGame.Instance;game.PreviewInput=true;game.Forest.Automated=true;while(game.Forest.DialogueOpen)game.Forest.AdvanceDialogue();
        Require(HeroJournal290.Instance==journal&&HeroJournal290.Entries[0].Finished&&HeroJournal290.Entries[0].Notes.Count==1,"Scene transition lost notes");
        Require(HeroJournal290.Entries.Count==2&&!HeroJournal290.Entries[1].Finished,"New chapter revealed future reflections");
        CampaignChoices2D.DecideKyle(true,false);HeroJournal290.Complete(2);Require(HeroJournal290.Entries[2].Reflection.Contains("пощадил"),"Spared choice missing");CampaignChoices2D.ResetKyle();CampaignChoices2D.DecideKyle(false,false);HeroJournal290.Complete(2);Require(HeroJournal290.Entries[2].Reflection.Contains("мёртв")&&!HeroJournal290.Entries[2].Reflection.Contains("пощадил"),"Choice snapshot stale");
        for(int i=3;i<=7;i++)HeroJournal290.Complete(i);
        Require(journal.Toggle(),"Journal cannot open in forest");typeof(HeroJournal290).GetField("selected",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(journal,5);
        view=EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor"));view.Show();typeof(HealthHudChecks260).GetField("gameView",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,view);typeof(HealthHudChecks260).GetMethod("ConfigureResolution",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
        yield return Wait(.7f);ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(System.IO.Path.GetTempPath(),"dungeon-hero-journal-preview.png"));yield return Wait(.7f);
        journal.Close();game.TogglePause();Require(!journal.Toggle()&&game.State==Dungeo2DGame.GameState.Paused,"Journal steals existing pause");game.TogglePause();
        CampaignChoices2D.ResetCampaign();Require(HeroJournal290.Entries.Count==0,"New campaign retained old journal");
        Debug.Log("JOURNAL290_PASSED actual_chapter_hook=true notes_preserved=true no_future_spoilers=true scene_persistence=true choice_variants=true pause_freezes_world=true clean_close=true reset=true");
    }
}
