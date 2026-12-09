using UnityEngine;

namespace DungeoHero.TwoD {
    public sealed partial class Dungeo2DGame {
        const float DepartureFadeTime=.42f, ArrivalFadeTime=.38f;
        string nextChapter;
        float travelElapsed, entryDuration;
        Vector3 entryStart, entryEnd;

        public bool Arriving {get;private set;}
        internal bool TravelInProgress=>State!=GameState.Error&&(Arriving||nextChapter!=null);

        string CompletedChapterDestination() {
            if(Story&&Story.Stage==StoryPrologue2D.ChapterStage.Complete)return "ForestRoad2D";
            if(Forest&&Forest.Stage==ForestRoad2D.RoadStage.Complete)return "LightForest2D";
            if(LightForest&&LightForest.Complete)return "SwampMarsh2D";
            if(Swamp&&Swamp.Complete)return "DarkForest2D";
            if(DarkForest&&DarkForest.Complete)return "CastleCourtyard2D";
            if(Castle&&Castle.Complete)return "ThroneHall2D";
            if(Throne&&Throne.Complete)return "DungeonDepths2D";
            if(Dungeon&&Dungeon.Complete)return "CastleField2D";
            return null;
        }

        bool UpdateCampaignTravel() {
            if(State!=GameState.Playing)return TravelInProgress;
            if(Arriving){
                UpdateArrival();
                return true;
            }
            if(nextChapter==null){
                if(TestInput||PreviewInput)return false;
                nextChapter=CompletedChapterDestination();
                if(nextChapter==null)return false;
                HeroJournal290.Capture(this);
                CampaignSave2D.SaveNextChapter(this, nextChapter);
                travelElapsed=0;
            }

            travelElapsed+=Time.deltaTime;
            if(travelElapsed>=DepartureFadeTime)
                LoadWithPotions(nextChapter,Hero.Data.Stats.Potions,campaignArrival:true);
            return true;
        }

        internal static float ArrivalStartX(Camera camera,float destinationX) {
            float leftEdge=camera?camera.transform.position.x-camera.orthographicSize*camera.aspect:destinationX;
            return Mathf.Min(destinationX-2.6f,leftEdge-1.25f);
        }

        void UpdateArrival() {
            // The throne room already choreographs its walk and camera.
            if(Throne){
                travelElapsed+=Time.deltaTime;
                if(travelElapsed>=ArrivalFadeTime){
                    Arriving=false;
                    travelElapsed=0;
                }
                return;
            }

            if(entryDuration<=0){
                var camera=Camera.main;
                entryEnd=Hero.transform.position;
                if(camera){
                    float leftEdge=camera.transform.position.x-camera.orthographicSize*camera.aspect;
                    entryEnd.x=Mathf.Max(entryEnd.x,leftEdge+1.1f);
                }
                entryStart=entryEnd;
                entryStart.x=ArrivalStartX(camera,entryEnd.x);
                entryDuration=Mathf.Clamp((entryEnd.x-entryStart.x)/3.6f,.95f,1.9f);
                Hero.SetSimulation(false);
            }

            travelElapsed+=Time.deltaTime;
            float progress=Mathf.Clamp01(travelElapsed/entryDuration);
            float walk=Mathf.SmoothStep(0,1,progress);
            Vector3 position=Vector3.Lerp(entryStart,entryEnd,walk);
            Hero.Body.position=position;
            Hero.transform.position=position;
            Hero.PlayStoryMotion(progress<1?2.5f:0,1);
            if(progress<1)return;

            Hero.SetSimulation(true);
            Physics2D.SyncTransforms();
            Arriving=false;
            travelElapsed=0;
        }

        void DrawTravelFade() {
            float progress=Arriving?1-travelElapsed/ArrivalFadeTime:travelElapsed/DepartureFadeTime;
            float opacity=Mathf.SmoothStep(0,1,Mathf.Clamp01(progress));
            if(opacity<=0)return;
            var matrix=GUI.matrix;
            GUI.matrix=Matrix4x4.identity;
            Panel(new Rect(0,0,Screen.width,Screen.height),new Color(0,0,0,opacity));
            GUI.matrix=matrix;
        }
    }
}
