using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace DungeoHero.TwoD {
    public sealed class LightForestPlaythrough060 : MonoBehaviour {
        Action<bool> finished;string captures;double started,nextTrace,holdUntil;int pass,phase;
        bool entered,priorInstalled,kyleDialogueCaptured,choiceCaptured,gateCaptured,entryCaptured,sawJump;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Install(){var args=Environment.GetCommandLineArgs();if(Application.isEditor || Array.IndexOf(args,"-dungeo-light-smoke-test")<0)return;var go=new GameObject("Light forest integration driver");DontDestroyOnLoad(go);var driver=go.AddComponent<LightForestPlaythrough060>();int i=Array.IndexOf(args,"-dungeo-light-captures");driver.Configure(i>=0 && i+1<args.Length?args[i+1]:null,ok=>Application.Quit(ok?0:9));}
        public void Configure(string folder,Action<bool> complete){captures=folder;finished=complete;started=Time.realtimeSinceStartupAsDouble;if(!string.IsNullOrEmpty(captures))Directory.CreateDirectory(captures);}
        void Require(bool condition,string reason){if(!condition)throw new Exception(reason);}
        void Capture(string name){if(!string.IsNullOrEmpty(captures))ScreenCapture.CaptureScreenshot(Path.Combine(captures,name));}
        static void Place(HeroPlayer2D hero,float x){hero.Body.position=new Vector2(x,-.052f);hero.transform.position=new Vector3(x,-.052f,0);hero.Body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
        static void Close(LightForestChapter2D chapter){for(int i=0;i<30 && chapter.DialogueOpen;i++)chapter.AdvanceDialogue();}
        void ResetRun(){entered=false;kyleDialogueCaptured=false;choiceCaptured=false;gateCaptured=false;entryCaptured=false;sawJump=false;holdUntil=0;}
        void Update(){
            if(finished==null)return;
            try {
                Require(Time.realtimeSinceStartupAsDouble-started<300,"light forest timeout");var game=Dungeo2DGame.Instance;if(!game || !game.Hero || game.Hero.Data==null)return;
                Require(game.State!=Dungeo2DGame.GameState.Error && game.State!=Dungeo2DGame.GameState.Lost,"game failed");
                if(phase==20 && game.Forest){
                    Require(CampaignChoices2D.Kyle==CampaignChoices2D.KyleFate.Spared && CampaignChoices2D.KyleHelped && CampaignChoices2D.BronnWeaknessKnown,"spare choice lost across scenes");Require(NativeActor.dh_active_handles()==5,"forest return handles");
                    Debug.Log("DUNGEO_LIGHT_SPARE_PERSISTENCE_PASSED");pass=1;phase=0;ResetRun();SceneManager.LoadScene("LightForest2D");return;
                }
                if(phase==21 && game.Forest){Require(CampaignChoices2D.Kyle==CampaignChoices2D.KyleFate.Killed && !CampaignChoices2D.BronnWeaknessKnown && !CampaignChoices2D.KyleHelped,"kill choice lost across scenes");Debug.Log("DUNGEO_LIGHT_KILL_PERSISTENCE_PASSED");Succeed();return;}
                if(!game.LightForest){
                    if(!priorInstalled && phase==0){priorInstalled=true;var prior=new GameObject("Earlier chapters transition check");DontDestroyOnLoad(prior);var driver=prior.AddComponent<ForestPlaythrough050>();driver.ContinueIntoLightForest=true;driver.Configure(null,ok=>{Destroy(prior);if(!ok)Fail("earlier chapters failed");});}return;
                }
                var chapter=game.LightForest;chapter.Automated=true;
                if(Time.realtimeSinceStartupAsDouble>nextTrace){nextTrace=Time.realtimeSinceStartupAsDouble+10;Debug.Log("DUNGEO_LIGHT_TRACE pass="+pass+" pos="+game.Hero.transform.position+" herbs="+chapter.HerbsFound+" sigils="+chapter.Sigils+" waves="+chapter.ClearedWaves+" running="+game.Running);}
                if(!entered){
                    Require(game.Hero.transform.position.x<4 && NativeActor.dh_active_handles()==7,"left spawn / native ownership");Require(!chapter.gate.Open && chapter.Sigils==0 && chapter.Herbs==0 && CampaignChoices2D.Kyle==CampaignChoices2D.KyleFate.Unresolved,"fresh chapter state");
                    Close(chapter);Require(!chapter.ResolveKyle(true),"decision outside choice screen");var kyle=Array.Find(chapter.Points,p=>p.kind==LightForestPoint2D.Kind.Kyle);Require(!chapter.Interact(kyle),"remote NPC interaction");
                    Place(game.Hero,142.2f);chapter.Interact(Array.Find(chapter.Points,p=>p.kind==LightForestPoint2D.Kind.Exit));Close(chapter);Require(!chapter.Complete,"early exit bypass");Place(game.Hero,2.5f);
                    chapter.ToggleJournal();Require(chapter.JournalOpen && !game.Running && !game.Hero.Body.simulated,"journal control freeze");chapter.ToggleJournal();entered=true;Debug.Log("DUNGEO_LIGHT_INITIAL_GATES_PASSED pass="+pass);
                }
                if(phase==10 && Time.realtimeSinceStartupAsDouble>holdUntil){phase=pass==0?20:21;SceneManager.LoadScene("ForestRoad2D");return;}
                if(phase!=0)return;
                if(chapter.Complete){
                    Require(game.LivingEnemies==0 && game.Hero.Data.Stats.Level==1 && game.Hero.Data.Stats.Experience==0,"native combat / fixed hero stats");Require(chapter.HerbsFound==LightForestChapter2D.RequiredHerbs && chapter.Sigils==2 && chapter.gate.Open && chapter.SpringUsed && chapter.CacheUsed && sawJump,"activities missing");Require(chapter.StreamRescues<=3,"river crossing repeatedly failed");
                    Capture(pass==0?"Light060-spare-ending.png":"Light060-kill-ending.png");Debug.Log("DUNGEO_LIGHT_FULL_ROUTE_PASSED pass="+pass+" rescues="+chapter.StreamRescues);phase=10;holdUntil=Time.realtimeSinceStartupAsDouble+1;return;
                }
                if(chapter.Choosing){
                    if(!choiceCaptured){Require(chapter.Herbs==LightForestChapter2D.RequiredHerbs,"herbs unavailable for aid choice");game.TogglePause();Require(!chapter.ResolveKyle(true),"decision accepted while paused");game.TogglePause();Capture(pass==0?"Light060-choice-player.png":"Light060-choice-second.png");choiceCaptured=true;holdUntil=Time.realtimeSinceStartupAsDouble+.5;return;}
                    if(Time.realtimeSinceStartupAsDouble<holdUntil)return;
                    Require(chapter.ResolveKyle(pass==0),"choice not applied");int pots=game.Hero.Data.Stats.Potions;Require(!chapter.ResolveKyle(pass!=0) && pots==game.Hero.Data.Stats.Potions,"choice/reward repeated");
                    Require(CampaignChoices2D.BronnWeaknessKnown==(pass==0) && CampaignChoices2D.KyleHelped==(pass==0),"choice consequences");Require(chapter.Herbs==(pass==0?0:LightForestChapter2D.RequiredHerbs),"herb consumption");Debug.Log("DUNGEO_LIGHT_CHOICE_RULES_PASSED pass="+pass);return;
                }
                if(chapter.DialogueOpen){
                    if(!kyleDialogueCaptured && chapter.CurrentText.StartsWith("Нет... Ты?!")){
                        if(holdUntil==0){holdUntil=Time.realtimeSinceStartupAsDouble+1;return;}if(Time.realtimeSinceStartupAsDouble<holdUntil)return;Capture("Light060-kyle-player.png");kyleDialogueCaptured=true;holdUntil=0;return;
                    }
                    Close(chapter);return;
                }
                if(chapter.gate.Moving || chapter.FateAnimationPlaying)return;
                game.TestInput=true;game.PreviewInput=false;if(game.Hero.transform.position.y>.6f)sawJump=true;
                if(!entryCaptured && game.Hero.transform.position.x>7){Capture("Light060-entry-player.png");entryCaptured=true;}
                if(chapter.gate.Open && !gateCaptured){Capture("Light060-open-gate-player.png");gateCaptured=true;Debug.Log("DUNGEO_LIGHT_GATE_TRAVERSAL_READY");}
                foreach(var point in chapter.Points)if(!point.Read && point.Near(game.Hero)){
                    if(point.kind==LightForestPoint2D.Kind.Exit && CampaignChoices2D.Kyle==CampaignChoices2D.KyleFate.Unresolved)continue;
                    if(chapter.Interact(point))return;
                }
            }catch(Exception error){Fail(error.ToString());}
        }
        void Succeed(){enabled=false;var done=finished;finished=null;done?.Invoke(true);}
        void Fail(string reason){Debug.LogError("DUNGEO_LIGHT_CHECK_FAILED "+reason);enabled=false;var done=finished;finished=null;done?.Invoke(false);}
    }
}
