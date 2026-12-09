using System;
using System.IO;
using UnityEngine;
namespace DungeoHero.TwoD {
    // Explicitly opt-in player verification. Not installed during a normal game launch.
    public sealed class StoryStandaloneSmoke040 : MonoBehaviour {
        int phase;double started,phaseAt;string screenshots;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install(){
            var args=Environment.GetCommandLineArgs();if(Application.isEditor || Array.IndexOf(args,"-dungeo-story-smoke-test")<0)return;
            var go=new GameObject("Story player verification");DontDestroyOnLoad(go);var driver=go.AddComponent<StoryStandaloneSmoke040>();
            int capture=Array.IndexOf(args,"-dungeo-story-captures");if(capture>=0 && capture+1<args.Length){driver.screenshots=args[capture+1];Directory.CreateDirectory(driver.screenshots);}
        }
        void Awake(){started=phaseAt=Time.realtimeSinceStartupAsDouble;}
        void Next(int p){phase=p;phaseAt=Time.realtimeSinceStartupAsDouble;}
        void Capture(string file){if(!string.IsNullOrEmpty(screenshots))ScreenCapture.CaptureScreenshot(Path.Combine(screenshots,file));}
        static void Close(StoryPrologue2D story){for(int i=0;i<30 && story.DialogueOpen;i++)story.AdvanceDialogue();}
        static void Place(HeroPlayer2D hero,float x){hero.Body.position=new Vector2(x,-.052f);hero.transform.position=new Vector3(x,-.052f,0);hero.Body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
        void Update(){
            if(Time.realtimeSinceStartupAsDouble-started>90){Fail("timeout");return;}
            var game=Dungeo2DGame.Instance;if(!game || !game.Story || !game.Hero || game.Hero.Data==null)return;
            var story=game.Story;story.Automated=true;game.PreviewInput=true;
            if(game.State==Dungeo2DGame.GameState.Error || game.State==Dungeo2DGame.GameState.Lost){Fail("game state "+game.State);return;}
            double elapsed=Time.realtimeSinceStartupAsDouble-phaseAt;
            if(phase==0 && elapsed>2){Capture("Prologue040-intro-player.png");Next(1);}
            else if(phase==1 && elapsed>1){
                story.SkipIntro();Close(story);Place(game.Hero,18f);story.Inspect(StoryPoint2D.PointKind.Stefan);Next(2);
            }else if(phase==2 && elapsed>1){Capture("Prologue040-dialogue-player.png");Next(3);}
            else if(phase==3 && elapsed>1){Close(story);Place(game.Hero,10.8f);Next(4);}
            else if(phase==4 && story.DialogueOpen){Close(story);game.PreviewInput=false;game.TestInput=true;Next(5);}
            else if(phase==5){
                game.PreviewInput=false;
                if(elapsed>1 && elapsed<1.1)Capture("Prologue040-combat-player.png");
                if(story.Stage==StoryPrologue2D.ChapterStage.SearchLoot){
                    game.TestInput=false;game.PreviewInput=true;Close(story);
                    if(game.LivingEnemies!=0 || game.Hero.Data.Stats.Experience!=0){Fail("native combat outcome");return;}
                    Place(game.Hero,7.1f);story.Inspect(StoryPoint2D.PointKind.Loot);Next(6);
                }
            }else if(phase==6 && elapsed>1){Capture("Prologue040-discovery-player.png");Next(7);}
            else if(phase==7 && elapsed>1){Close(story);Place(game.Hero,1.6f);story.Inspect(StoryPoint2D.PointKind.Exit);
                if(story.Stage!=StoryPrologue2D.ChapterStage.Complete){Fail("chapter not complete");return;}Capture("Prologue040-complete-player.png");Next(8);
            }else if(phase==8 && elapsed>1){Debug.Log("DUNGEO_STORY_STANDALONE_PLAYTHROUGH_PASSED");game.Restart();Next(9);}
            else if(phase==9 && story.IntroPlaying && elapsed>.5){
                if(story.ClueCount!=0 || game.Hero.Data.Stats.Experience!=0 || game.Hero.Data.Stats.Health!=100 || NativeActor.dh_active_handles()!=2){Fail("restart");return;}
                Debug.Log("DUNGEO_STORY_STANDALONE_RESTART_PASSED");enabled=false;Application.Quit(0);
            }
        }
        void Fail(string reason){Debug.LogError("DUNGEO_STORY_STANDALONE_FAILED "+reason);enabled=false;Application.Quit(8);}
    }
}
