using UnityEngine;

namespace DungeoHero.TwoD {
    public sealed partial class FinaleChapter230 {
        const float PrisonApproachEnd=1.65f, PrisonExitStep=3.40f, DoomPrisonCut=2.35f;
        const double EndingReadTime=10;
        const float KeyDropStart=1.04f, KeyDropEnd=1.62f;
        const float KeyReachX=FinaleWorld230.PrisonLockX-.37f;
        const float DawnCameraX=1.9f, DawnCameraHeight=2.22f, DawnCameraSize=4f;
        HeroDetailRenderer2D endingHero;
        Sprite stowPose, holdKeyPose, turnKeyPose, currentEndingPose;
        Vector3 departureStart;
        SpriteRenderer droppedKey, endingHeroSource;
        int endingHeroOrder;
        double endingMenuAt;

        bool CanAdvanceRescue=>clock>(Page==0?6.3f:1f);

        void ShowEnding(bool rescued){
            State=rescued?Stage.Hope:Stage.Doom;
            clock=0;
            endingMenuAt=Time.unscaledTimeAsDouble+EndingReadTime;
            CampaignChoices2D.FinishFinale(rescued);
            if(rescued)HeroJournal290.Complete(9);
            CampaignSave2D.Finish();
        }

        void ShowEndingHeroPose(Sprite pose){
            if(!endingHero||pose==currentEndingPose)return;
            currentEndingPose=pose;
            endingHero.ShowPose(pose);
        }

        void UpdateRescue(float previousTime){
            world.PoseRescue(clock);
            if(Page==0){
                float approach=Mathf.SmoothStep(0,1,clock/PrisonApproachEnd);
                float stepAside=Mathf.SmoothStep(0,1,Mathf.InverseLerp(PrisonExitStep,4.65f,clock));
                bool approaching=clock<PrisonApproachEnd;
                bool steppingAside=clock>PrisonExitStep&&clock<4.65f;
                float stepY=clock>=PrisonApproachEnd&&clock<PrisonExitStep?-.052f:-.095f;
                PositionHero(Mathf.Lerp(-4.3f,KeyReachX,approach)-1.70f*stepAside,stepY);
                game.Hero.PlayStoryMotion(approaching||steppingAside?2.2f:0,steppingAside?-1:1);

                Sprite pose=null;
                if(clock>=PrisonApproachEnd&&clock<PrisonExitStep){
                    pose=clock<1.91f?stowPose:clock<2.62f?holdKeyPose:turnKeyPose;
                }
                endingHeroSource.sortingOrder=pose?17:endingHeroOrder;
                ShowEndingHeroPose(pose);
                if(previousTime<FinaleWorld230.PrisonUnlockTime&&clock>=FinaleWorld230.PrisonUnlockTime)
                    DungeonScore2D.Play(DungeonScore2D.Effect.Key,.67f);
                if(previousTime<FinaleWorld230.PrisonGateOpensAt&&clock>=FinaleWorld230.PrisonGateOpensAt){
                    DungeonScore2D.Play(DungeonScore2D.Effect.Gate,.61f);
                    world.Emit(new Vector3(FinaleWorld230.Origin+FinaleWorld230.PrisonLockX,2.60f,0),
                        13,new Color(.78f,.65f,.49f,.40f),.45f,.65f);
                }
            }else if(Page==1){
                PositionHero(3.08f+clock*.53f);
                game.Hero.PlayStoryMotion(2,1);
            }else{
                float joining=Mathf.SmoothStep(0,1,clock/3);
                PositionHero(Mathf.Lerp(-2.8f,.40f,joining));
                game.Hero.PlayStoryMotion(joining<1?2:0,1);
            }
            if(clock>=9)NextRescue();
        }

        void UpdateDeparture(float previousTime){
            float walk=Mathf.Max(0,clock-KeyDropEnd)*1.85f;
            Vector3 position=departureStart+Vector3.right*walk;
            game.Hero.transform.position=position;
            game.Hero.Body.position=position;
            game.Hero.PlayStoryMotion(walk>0?2:0,1);
            ShowEndingHeroPose(clock<.38f?stowPose:clock<KeyDropStart?holdKeyPose:null);

            if(droppedKey){
                float falling=Mathf.InverseLerp(KeyDropStart,KeyDropEnd,clock);
                droppedKey.enabled=clock>=.38f;
                droppedKey.transform.position=departureStart+
                    new Vector3(.34f+.20f*falling,Mathf.Lerp(.82f,.07f,falling*falling),0);
                droppedKey.transform.rotation=Quaternion.Euler(0,0,-190*falling);
            }
            if(previousTime<KeyDropEnd&&clock>=KeyDropEnd)
                DungeonScore2D.Play(DungeonScore2D.Effect.Metal,.60f);
            if(clock<3.45f)return;

            HideField();
            world.ShowDragon();
            PositionHero(-5.4f);
            State=Stage.Descent;
            clock=0;
        }

        void UpdateDefeat(){
            if(clock<DoomPrisonCut){
                world.PoseDragon(clock,1,1);
                world.SetSky(1);
                return;
            }
            if(!doomShot){
                doomShot=true;
                world.ShowRescue(0);
                game.Hero.GetComponent<SpriteRenderer>().enabled=false;
                DungeonScore2D.Play(DungeonScore2D.Effect.Water,.28f);
            }
            world.PosePrison(clock-DoomPrisonCut,false);
            if(clock>=6.45f)ShowEnding(false);
        }

        void UseEndingCamera(ref float size,ref float y,ref float pan){
            if(State==Stage.Rescue){
                if(Page==0){
                    float close=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.6f,2.45f,clock))*
                        (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(3.45f,6.9f,clock)));
                    pan=Mathf.Lerp(-1.15f,-.52f,close);
                    size=Mathf.Lerp(3.2f,2.26f,close);
                    y=Mathf.Lerp(1.65f,1.22f,close);
                }else if(Page==1){
                    pan=.45f+clock*.53f;
                    size=3.85f;
                    y=2.25f;
                }else{
                    pan=Mathf.SmoothStep(.55f,DawnCameraX,clock/9);
                    size=Mathf.SmoothStep(3.78f,DawnCameraSize,clock/9);
                    y=Mathf.SmoothStep(2.10f,DawnCameraHeight,clock/9);
                }
            }else if(State==Stage.Hope){
                pan=DawnCameraX;
                size=DawnCameraSize;
                y=DawnCameraHeight;
            }else if(doomShot){
                pan=.71f;
                size=2.87f;
                y=1.52f;
            }
        }

        void DrawEndingCaption(string title,string text,bool advance=false){
            float width=advance?870:1020;
            Panel(new Rect(32,649,width,112),new Color(.02f,.025f,.04f,.88f));
            Panel(new Rect(32,649,3,112),Gold);
            GUI.Label(new Rect(55,662,width-36,25),title,small);
            GUI.Label(new Rect(55,690,width-42,62),text,body);
            if(advance&&GUI.Button(new Rect(1049,708,187,48),"Далее [E]",advanceButton))Advance();
        }

        void DrawEndingFade(float opacity){
            if(opacity<=0)return;
            var matrix=GUI.matrix;
            GUI.matrix=Matrix4x4.identity;
            Panel(new Rect(0,0,Screen.width,Screen.height),new Color(0,0,0,Mathf.Clamp01(opacity)));
            GUI.matrix=matrix;
        }
    }
}
