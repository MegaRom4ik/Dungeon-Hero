using System;
using DungeoHero;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
[InitializeOnLoad]
public static class PrologueChecks040 {
    const string Key="Prologue040CheckPhase";
    static double started,phaseAt;static Vector3 frozen;
    static PrologueChecks040(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    // This batch entry point exits the editor when finished. Never run in an interactive session.
    public static void Run(){
        if(!Application.isBatchMode)throw new Exception("Run prologue checks in batch mode only");
        EditorSceneManager.OpenScene(PrologueSetup040.ScenePath);SessionState.SetInt(Key,1);EditorApplication.isPlaying=true;
    }
    static void Changed(PlayModeStateChange state){
        if(state==PlayModeStateChange.EnteredPlayMode)started=EditorApplication.timeSinceStartup;
        if(state==PlayModeStateChange.EnteredEditMode && SessionState.GetInt(Key,0)==20){
            SessionState.SetInt(Key,0);bool clean=NativeActor.dh_active_handles()==0;
            Debug.Log(clean?"DUNGEO_STORY_NATIVE_CLEANUP_PASSED":"DUNGEO_STORY_NATIVE_LEAK");EditorApplication.Exit(clean?0:9);
        }
    }
    static void Next(int phase){SessionState.SetInt(Key,phase);phaseAt=EditorApplication.timeSinceStartup;}
    static void Require(bool value,string message){if(!value)throw new Exception(message);}
    static void Place(HeroPlayer2D hero,float x){hero.Body.position=new Vector2(x,-.052f);hero.transform.position=new Vector3(x,-.052f,0);hero.Body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Close(StoryPrologue2D story){for(int i=0;i<25 && story.DialogueOpen;i++)story.AdvanceDialogue();Require(!story.DialogueOpen,"dialogue did not close");}
    static void Tick(){
        int phase=SessionState.GetInt(Key,0);if(phase==0 || !EditorApplication.isPlaying)return;
        try {
            Require(EditorApplication.timeSinceStartup-started<90,"story test timeout");
            var game=Dungeo2DGame.Instance;if(!game || !game.Hero || game.Hero.Data==null)return;
            if(phase==8 && game.Village){Require(!game.Story && NativeActor.dh_active_handles()==1,"original village return");Debug.Log("DUNGEO_STORY_ORIGINAL_VILLAGE_PASSED");Next(20);EditorApplication.isPlaying=false;return;}
            if(!game.Story)return;
            Require(game.State!=Dungeo2DGame.GameState.Error && game.State!=Dungeo2DGame.GameState.Lost,"game failed");
            var story=game.Story;var hero=game.Hero;story.Automated=true;game.PreviewInput=true;
            if(phase==1 && game.State==Dungeo2DGame.GameState.Playing){
                Require(story.IntroPlaying && !game.Running && !hero.Body.simulated,"intro must freeze controls");
                Require(NativeActor.dh_active_handles()==2,"story should have two native actors");
                story.SkipIntro();Require(story.DialogueOpen && hero.Body.simulated,"intro handoff");Close(story);
                Require(game.Running && hero.Body.simulated && !game.Enemies[0].Body.simulated,"story control handoff");
                Require(!story.Inspect(StoryPoint2D.PointKind.Stefan),"remote dialogue must be rejected");
                Place(hero,1.6f);story.Inspect(StoryPoint2D.PointKind.Exit);Close(story);
                Require(story.Stage==StoryPrologue2D.ChapterStage.FindStefan,"exit unlocked before meeting Stefan");
                Place(hero,29.4f);story.Inspect(StoryPoint2D.PointKind.Arch);Close(story);
                story.Inspect(StoryPoint2D.PointKind.Arch);Close(story);Require(story.ClueCount==1,"duplicate evidence");
                story.ToggleJournal();Require(story.JournalOpen && !game.Running && hero.Body.simulated,"journal blocks controls with gravity");story.ToggleJournal();
                game.TogglePause();frozen=hero.transform.position;Next(2);Debug.Log("DUNGEO_STORY_INTRO_GATES_JOURNAL_PASSED");
            }else if(phase==2 && EditorApplication.timeSinceStartup-phaseAt>.3){
                Require(game.State==Dungeo2DGame.GameState.Paused && Vector3.Distance(frozen,hero.transform.position)<.01f,"pause simulation");game.TogglePause();
                Place(hero,26.2f);hero.Tick(-1,true,false,false);Next(3);
            }else if(phase==3 && EditorApplication.timeSinceStartup-phaseAt>.2){
                Require(hero.transform.position.y>.3f,"jump did not lift player");Next(4);
            }else if(phase==4 && EditorApplication.timeSinceStartup-phaseAt>.9){
                var kinds=new[]{StoryPoint2D.PointKind.Forge,StoryPoint2D.PointKind.Toy,StoryPoint2D.PointKind.Bucket,StoryPoint2D.PointKind.Home};
                var positions=new[]{23.1f,20.5f,18.6f,5.2f};
                for(int i=0;i<kinds.Length;i++){Place(hero,positions[i]);Require(story.Inspect(kinds[i]),"inspection missing");Close(story);}
                Require(story.ClueCount==5,"all evidence must be discoverable");
                Place(hero,7.1f);story.Inspect(StoryPoint2D.PointKind.Loot);Close(story);
                Require(story.Stage==StoryPrologue2D.ChapterStage.FindStefan,"loot bypassed story");
                Place(hero,16.7f);Require(story.Inspect(StoryPoint2D.PointKind.Stefan),"Stefan unavailable");
                Require(!game.Running && hero.Body.simulated,"dialogue blocks controls with gravity");Close(story);
                Require(story.Stage==StoryPrologue2D.ChapterStage.FollowTrail,"Stefan progression");
                Place(hero,10.8f);Next(5);Debug.Log("DUNGEO_STORY_INSPECTIONS_MOVEMENT_PASSED");
            }else if(phase==5 && story.DialogueOpen){
                Close(story);Require(story.Stage==StoryPrologue2D.ChapterStage.FightMarauder,"encounter dialogue progression");
                Require(game.Enemies[0].Body.simulated,"marauder not activated");game.PreviewInput=false;game.TestInput=true;Next(6);
            }else if(phase==6){
                game.PreviewInput=false;
                if(story.Stage==StoryPrologue2D.ChapterStage.SearchLoot){
                    game.TestInput=false;game.PreviewInput=true;Close(story);
                    Require(game.LivingEnemies==0 && hero.Data.Stats.Experience==0,"native melee outcome");
                    Place(hero,1.6f);story.Inspect(StoryPoint2D.PointKind.Exit);Close(story);
                    Require(story.Stage==StoryPrologue2D.ChapterStage.SearchLoot,"exit bypassed loot");
                    Place(hero,7.1f);story.Inspect(StoryPoint2D.PointKind.Loot);Close(story);
                    Require(story.Stage==StoryPrologue2D.ChapterStage.LeaveVillage,"loot progression");
                    Place(hero,1.6f);story.Inspect(StoryPoint2D.PointKind.Exit);
                    Require(story.Stage==StoryPrologue2D.ChapterStage.Complete && !game.Running,"chapter completion");
                    Debug.Log("DUNGEO_STORY_NATIVE_COMBAT_AND_COMPLETION_PASSED");game.Restart();Next(7);
                }
            }else if(phase==7 && story.IntroPlaying){
                Require(story.Stage==StoryPrologue2D.ChapterStage.FindStefan && story.ClueCount==0 && NativeActor.dh_active_handles()==2,"restart did not reset story");
                Require(hero.Data.Stats.Health==100 && hero.Data.Stats.Experience==0,"restart native player");
                Debug.Log("DUNGEO_STORY_RESTART_PASSED");game.ReturnToVillage();Next(8);
            }else if(phase==8 && game.Village){
                Require(!game.Story && NativeActor.dh_active_handles()==1,"original village return");
                Debug.Log("DUNGEO_STORY_ORIGINAL_VILLAGE_PASSED");Next(20);EditorApplication.isPlaying=false;
            }
        }catch(Exception e){Debug.LogError("DUNGEO_STORY_CHECK_FAILED "+e);SessionState.SetInt(Key,0);EditorApplication.Exit(9);}
    }
}
