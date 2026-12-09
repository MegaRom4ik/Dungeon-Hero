using System;
using System.IO;
using UnityEngine;
namespace DungeoHero.TwoD {
    // Opt-in integration driver shared by batch editor checks and the packaged player.
    public sealed class ForestPlaythrough050 : MonoBehaviour {
        public bool ContinueIntoLightForest;
        int phase;double started,phaseAt,nextTrace;string captures;Action<bool> finished;
        bool tracks,camp,letter,waterChecked,sawJump,bridgeCapture,entryCapture;
        int waterHealth;float cameraOrigin;Vector3 farOrigin,midOrigin;
        ParallaxForestLayer2D far,mid;RelicPickup2D cache;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install(){var args=Environment.GetCommandLineArgs();if(Application.isEditor || Array.IndexOf(args,"-dungeo-forest-smoke-test")<0)return;var go=new GameObject("Forest playthrough verification");DontDestroyOnLoad(go);var driver=go.AddComponent<ForestPlaythrough050>();int i=Array.IndexOf(args,"-dungeo-forest-captures");driver.Configure(i>=0 && i+1<args.Length?args[i+1]:null,success=>Application.Quit(success?0:9));}
        public void Configure(string folder,Action<bool> completion){captures=folder;finished=completion;started=phaseAt=Time.realtimeSinceStartupAsDouble;if(!string.IsNullOrEmpty(captures))Directory.CreateDirectory(captures);}
        void Next(int value){phase=value;phaseAt=Time.realtimeSinceStartupAsDouble;}
        void Require(bool value,string text){if(!value)throw new Exception(text);}
        void Capture(string name){if(!string.IsNullOrEmpty(captures))ScreenCapture.CaptureScreenshot(Path.Combine(captures,name));}
        static void Place(HeroPlayer2D hero,float x,float y=-.052f){hero.Body.position=new Vector2(x,y);hero.transform.position=new Vector3(x,y,0);hero.Body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
        static void Close(StoryPrologue2D story){for(int i=0;i<30 && story.DialogueOpen;i++)story.AdvanceDialogue();}
        static void Close(ForestRoad2D forest){for(int i=0;i<30 && forest.DialogueOpen;i++)forest.AdvanceDialogue();}
        void Update(){
            if(finished==null)return;
            try {
                Require(Time.realtimeSinceStartupAsDouble-started<150,"forest playthrough timeout phase="+phase);
                var game=Dungeo2DGame.Instance;if(!game || !game.Hero || game.Hero.Data==null)return;
                if(Time.realtimeSinceStartupAsDouble>nextTrace){nextTrace=Time.realtimeSinceStartupAsDouble+10;Debug.Log("DUNGEO_FOREST_TRACE phase="+phase+" pos="+game.Hero.transform.position+" running="+game.Running+" simulation="+game.Hero.Body.simulated+" velocity="+game.Hero.Body.linearVelocity);}
                Require(game.State!=Dungeo2DGame.GameState.Error && game.State!=Dungeo2DGame.GameState.Lost,"game failed phase="+phase);
                if(phase==0 && game.Story){
                    game.Story.Automated=true;game.PreviewInput=true;if(game.Story.IntroPlaying)game.Story.SkipIntro();Close(game.Story);Place(game.Hero,16.7f);game.Story.Inspect(StoryPoint2D.PointKind.Stefan);Close(game.Story);Place(game.Hero,10.8f);Next(1);return;
                }
                if(phase==1 && game.Story && game.Story.DialogueOpen){Close(game.Story);game.PreviewInput=false;game.TestInput=true;Next(2);return;}
                if(phase==2 && game.Story && game.Story.Stage==StoryPrologue2D.ChapterStage.SearchLoot){game.TestInput=false;game.PreviewInput=true;Close(game.Story);Place(game.Hero,7.1f);game.Story.Inspect(StoryPoint2D.PointKind.Loot);Close(game.Story);Place(game.Hero,1.6f);game.Story.Inspect(StoryPoint2D.PointKind.Exit);game.Story.EnterForest();Next(3);return;}
                if(!game.Forest)return;var forest=game.Forest;forest.Automated=true;
                if(phase<=3){
                    Require(game.Hero.transform.position.x<4,"hero must spawn on left");Require(NativeActor.dh_active_handles()==5,"forest native actors");Require(!forest.bridge.Open && !forest.bridge.crossing.enabled,"bridge should start closed");
                    Close(forest);Require(!forest.Interact(ForestPoint2D.Kind.Winch),"remote winch must fail");Require(!forest.Interact(ForestPoint2D.Kind.Chest),"remote chest must fail");
                    Place(game.Hero,94.3f);forest.Interact(ForestPoint2D.Kind.Exit);Close(forest);Require(forest.Stage==ForestRoad2D.RoadStage.EnterRoad,"early exit bypassed wagon");Place(game.Hero,2.5f);
                    forest.ToggleJournal();Require(forest.JournalOpen && !game.Running && !game.Hero.Body.simulated,"journal must freeze player");forest.ToggleJournal();
                    far=Array.Find(FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None),p=>p.followRatio>.8f);mid=Array.Find(FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None),p=>Mathf.Abs(p.followRatio-.5f)<.01f);
                    cameraOrigin=Camera.main.transform.position.x;farOrigin=far.transform.position;midOrigin=mid.transform.position;cache=FindFirstObjectByType<RelicPickup2D>();game.TestInput=true;game.PreviewInput=false;Next(10);Debug.Log("DUNGEO_FOREST_TRANSITION_LEFT_SPAWN_GATES_PASSED");return;
                }
                if(phase==10){
                    game.TestInput=true;game.PreviewInput=false;
                    if(game.Hero.transform.position.y>.6f)sawJump=true;
                    if(!entryCapture && game.Hero.transform.position.x>7){Capture("Forest050-entry-player.png");entryCapture=true;}
                    if(forest.DialogueOpen){Close(forest);return;}
                    if(forest.bridge.Lowering)return;
                    float x=game.Hero.transform.position.x;
                    if(!tracks && Mathf.Abs(x-8)<1.5f){Require(forest.Interact(ForestPoint2D.Kind.Tracks),"tracks interaction");Close(forest);int count=forest.ClueCount;forest.Interact(ForestPoint2D.Kind.Tracks);Close(forest);Require(forest.ClueCount==count,"duplicate journal entry");tracks=true;}
                    if(!camp && forest.Stage==ForestRoad2D.RoadStage.FollowWheels && Mathf.Abs(x-36.5f)<1.5f && game.Hero.transform.position.y<1.7f){int before=game.Hero.Data.Stats.Potions;Require(forest.Interact(ForestPoint2D.Kind.Camp),"camp interaction");Close(forest);Require(game.Hero.Data.Stats.Potions==before+1,"camp potion reward");int after=game.Hero.Data.Stats.Potions;forest.Interact(ForestPoint2D.Kind.Camp);Close(forest);Require(game.Hero.Data.Stats.Potions==after,"camp reward duplicated");camp=true;Debug.Log("DUNGEO_FOREST_CAMP_AND_JOURNAL_PASSED");}
                    if(forest.Stage==ForestRoad2D.RoadStage.FollowWheels && x>40.8f && !forest.bridge.Open){
                        Require(sawJump,"logs were not jumped");
                        if(!waterChecked){waterHealth=game.Hero.Data.Stats.Health;game.TestInput=false;game.PreviewInput=true;Place(game.Hero,46.5f,-1.2f);Next(11);return;}
                        Require(forest.Interact(ForestPoint2D.Kind.Winch),"winch unavailable");return;
                    }
                    if(forest.bridge.Open && !bridgeCapture){Capture("Forest050-bridge-player.png");bridgeCapture=true;Debug.Log("DUNGEO_FOREST_PHYSICAL_BRIDGE_PASSED");}
                    if(x>52 && far){float cameraDelta=Camera.main.transform.position.x-cameraOrigin;Require(cameraDelta>20,"camera did not follow");float farRelative=Mathf.Abs((far.transform.position.x-farOrigin.x)-cameraDelta);float midRelative=Mathf.Abs((mid.transform.position.x-midOrigin.x)-cameraDelta);Require(farRelative<midRelative*.5f,"parallax depth ordering");far=null;Debug.Log("DUNGEO_FOREST_PARALLAX_DEPTH_PASSED");}
                    if(forest.Stage==ForestRoad2D.RoadStage.SearchWagon && Mathf.Abs(x-69.8f)<1.5f && game.Hero.transform.position.y<1.7f){Require(game.LivingEnemies==0 && game.Hero.Data.Stats.Experience==0,"native combat outcome");Require(forest.Interact(ForestPoint2D.Kind.Chest),"chest unavailable after guards");Capture("Forest050-wagon-player.png");game.TestInput=false;game.PreviewInput=true;Next(12);return;}
                    if(forest.Stage==ForestRoad2D.RoadStage.LeaveRoad && !letter && Mathf.Abs(x-83)<1.5f && game.Hero.transform.position.y<1.7f){forest.Interact(ForestPoint2D.Kind.Letter);Close(forest);letter=true;}
                    if(forest.Stage==ForestRoad2D.RoadStage.LeaveRoad && x>93){Require(forest.Interact(ForestPoint2D.Kind.Exit),"final exit");Require(forest.Stage==ForestRoad2D.RoadStage.Complete,"completion state");Require(tracks && camp && letter && sawJump && waterChecked && bridgeCapture,"route interactions incomplete");Require(!cache,"removed raised potion returned");Capture("Forest050-complete-player.png");Debug.Log("DUNGEO_FOREST_JUMPS_NATIVE_COMBAT_INTERACTIONS_PASSED");Next(13);return;}
                }else if(phase==11 && forest.StreamRescues==1){
                    Require(game.Hero.transform.position.x<43 && game.Hero.Data.Stats.Health==waterHealth-10,"stream rescue penalty");Close(forest);waterChecked=true;game.TestInput=true;game.PreviewInput=false;Next(10);Debug.Log("DUNGEO_FOREST_STREAM_RESCUE_PASSED");
                }else if(phase==12 && Time.realtimeSinceStartupAsDouble-phaseAt>1){Close(forest);Require(forest.WagonSearched && forest.Stage==ForestRoad2D.RoadStage.LeaveRoad,"chest progression");game.TestInput=true;game.PreviewInput=false;Next(10);}
                else if(phase==13 && Time.realtimeSinceStartupAsDouble-phaseAt>1){if(ContinueIntoLightForest){game.Forest.EnterLightForest();enabled=false;var done=finished;finished=null;done?.Invoke(true);}else{game.Restart();Next(14);}}
                else if(phase==14 && forest.DialogueOpen){Require(forest.Stage==ForestRoad2D.RoadStage.EnterRoad && !forest.bridge.Open && !forest.CampUsed && !forest.WagonSearched && forest.ClueCount==0,"restart world state");Require(game.Hero.Data.Stats.Health==100 && NativeActor.dh_active_handles()==5,"restart native state");Debug.Log("DUNGEO_FOREST_RESTART_PASSED");enabled=false;var done=finished;finished=null;done(true);}
            }catch(Exception error){Debug.LogError("DUNGEO_FOREST_CHECK_FAILED "+error);enabled=false;var done=finished;finished=null;done?.Invoke(false);}
        }
    }
}
