using System;
using UnityEngine;

namespace DungeoHero.TwoD {
    public sealed partial class DungeonChapter160 {
        enum WeightMotion {None,PickUp,Drop,Place}

        const float LiftStart=.58f, LiftEnd=.96f, PutDownTime=.56f;
        const float Reach=.39f;
        static readonly string[] WeightFrames={"Stow","Reach","Grab","Lift","Carry","Step"};
        // Rock pivot is at its bottom edge, so these offsets sit below the gloves.
        static readonly Vector2 LiftGrip=new Vector2(.255f,.665f);
        static readonly Vector2 CarryGrip=new Vector2(.235f,.80f);
        static readonly Vector2 StepGrip=new Vector2(.225f,.81f);

        HeroDetailRenderer2D weightHeroArt;
        SpriteRenderer weightRockArt;
        Sprite[] weightFrames;
        DungeonMechanism160 weightPoint,socketPoint;
        Vector3 weightHome,rockTarget;
        int weightOrder,weightHeldOrder,weightFacing;
        float weightElapsed,approachStart,approachEnd;
        WeightMotion weightMotion;
        public bool WeightAnimating=>weightMotion!=WeightMotion.None;

        void InitializeWeight(){
            weightHeroArt=game.Hero.GetComponent<HeroDetailRenderer2D>();
            weightRockArt=carriedStone.GetComponent<SpriteRenderer>();
            weightOrder=weightRockArt.sortingOrder;
            weightHeldOrder=game.Hero.GetComponent<SpriteRenderer>().sortingOrder+1;
            weightHome=carriedStone.position;
            weightPoint=Array.Find(Points,p=>p.kind==DungeonMechanism160.Kind.Weight);
            socketPoint=Array.Find(Points,p=>p.kind==DungeonMechanism160.Kind.Socket);
            weightFrames=Array.ConvertAll(WeightFrames,name=>Resources.Load<Sprite>("DungeonCarry/"+name));
        }

        void BeginWeightMotion(WeightMotion motion){
            var hero=game.Hero;
            weightMotion=motion;
            weightElapsed=0;
            approachStart=hero.transform.position.x;
            float targetX=motion==WeightMotion.Place?socketPoint.transform.position.x:
                motion==WeightMotion.Drop?approachStart+hero.Facing*Reach:carriedStone.position.x;
            weightFacing=Mathf.Abs(targetX-approachStart)<.05f?hero.Facing:targetX>approachStart?1:-1;
            approachEnd=motion==WeightMotion.Drop?approachStart:targetX-weightFacing*Reach;
            rockTarget=new Vector3(targetX,motion==WeightMotion.Place?.10f:weightHome.y,weightHome.z);
            hero.SetInteractionBlocked(true);
            hero.PlayStoryMotion(0,weightFacing);
            ShowWeightFrame(motion==WeightMotion.PickUp?0:4);
        }

        void UpdateWeight(){
            var hero=game.Hero;
            if(!WeightAnimating){
                if(!Carrying)return;
                bool stepping=Mathf.Abs(hero.Body.linearVelocity.x)>.15f&&Mathf.FloorToInt(Time.time*7)%2!=0;
                ShowWeightFrame(stepping?5:4);
                CarryRock(Grip(stepping?StepGrip:CarryGrip,hero.Facing));
                return;
            }

            weightElapsed+=Time.deltaTime;
            hero.PlayStoryMotion(0,weightFacing);
            float alignment=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.24f,weightElapsed));
            var position=hero.Body.position;
            position.x=Mathf.Lerp(approachStart,approachEnd,alignment);
            hero.Body.position=position;
            hero.transform.position=position;

            if(weightMotion==WeightMotion.PickUp){
                if(weightElapsed<LiftStart){
                    ShowWeightFrame(weightElapsed<.27f?0:weightElapsed<.43f?1:2);
                    return;
                }
                float lift=Mathf.InverseLerp(LiftStart,LiftEnd,weightElapsed);
                if(lift<.26f){
                    ShowWeightFrame(2);
                    return;
                }
                if(weightRockArt.sortingOrder!=weightHeldOrder)DungeonScore2D.Play(DungeonScore2D.Effect.WeightLift);
                bool upright=lift>=.71f;
                ShowWeightFrame(upright?4:3);
                CarryRock(Grip(upright?CarryGrip:LiftGrip,weightFacing));
                if(lift<1)return;
                weightMotion=WeightMotion.None;
                Carrying=true;
                Say("Каменный груз тяжёлый: с ним нельзя прыгать. Отнесите его к чаше справа.");
                return;
            }

            if(weightElapsed<PutDownTime){
                float lower=Mathf.InverseLerp(.12f,PutDownTime,weightElapsed);
                int frame=lower<.32f?4:lower<.69f?3:2;
                ShowWeightFrame(frame);
                if(frame==2)SetWeightDown();
                else CarryRock(Grip(frame==4?CarryGrip:LiftGrip,weightFacing));
                return;
            }

            SetWeightDown();
            Carrying=false;
            ShowWeightFrame(weightElapsed<.69f?1:0);
            if(weightElapsed<.85f)return;
            if(weightMotion==WeightMotion.Place){
                WeightPlaced=true;
                Record("Груз удерживает первую плиту. Нажмите вторую плиту у фонаря.");
            }else{
                MoveWeightPrompt(rockTarget.x);
                Say("Груз оставлен. Его можно взять снова.");
            }
            weightMotion=WeightMotion.None;
            ShowWeightFrame(-1);
        }

        Vector3 Grip(Vector2 offset,int facing){
            var position=game.Hero.transform.position;
            return new Vector3(position.x+offset.x*facing,position.y+offset.y,weightHome.z);
        }

        void SetWeightDown(){
            if(weightRockArt.sortingOrder==weightHeldOrder)DungeonScore2D.Play(DungeonScore2D.Effect.WeightSet);
            carriedStone.position=rockTarget;
            weightRockArt.sortingOrder=weightOrder;
        }

        void CarryRock(Vector3 position){
            carriedStone.position=position;
            // Draw the rock in front of the forearms. The cupped palms extend below its base.
            weightRockArt.sortingOrder=weightHeldOrder;
        }

        void ShowWeightFrame(int frame){
            if(weightHeroArt)weightHeroArt.ShowPose(frame<0?null:weightFrames[frame]);
        }

        void MoveWeightPrompt(float x){
            var position=weightPoint.transform.position;
            position.x=x;
            weightPoint.transform.position=position;
        }

        void ResetWeightAfterFall(){
            weightMotion=WeightMotion.None;
            Carrying=false;
            ShowWeightFrame(-1);
            weightRockArt.sortingOrder=weightOrder;
            if(!WeightPlaced){
                carriedStone.position=weightHome;
                MoveWeightPrompt(weightHome.x);
            }
        }
    }
}
