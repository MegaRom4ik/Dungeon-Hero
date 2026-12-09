using UnityEngine;
namespace DungeoHero.TwoD {
    [RequireComponent(typeof(EnemyGuard2D))]
    public sealed class RedcliffBoss170 : MonoBehaviour {
        public enum Stage {Dormant,Approach,Windup,Strike,Leap,Recover,Transition,Defeated}
        public Stage State {get;private set;}
        public RedcliffMove170 Move {get;private set;}
        public int Phase {get;private set;}=1;public int Transitions {get;private set;}
        public float Speed {get;private set;}=2.6f;public bool Active {get;private set;}
        public bool Vulnerable=>State==Stage.Recover;public float Progress=>Mathf.Clamp01((Time.time-began)/Mathf.Max(.01f,duration));
        public float HurtUntil {get;private set;}public float LandingX {get;private set;}public float arenaMin=36.3f,arenaMax=47.7f;
        public BattleEffects170 effects;EnemyGuard2D actor;HeroPlayer2D hero;float began,duration,runCycle;int sequence,hitCount;bool landed;
        DuelAttackEffects2D specialEffects;
        Vector3 specialGround;
        float specialRadius;
        static readonly Color StormBlue=new Color(.43f,.76f,1);
        static readonly Color EmberGold=new Color(1,.49f,.16f);

        bool SpecialMove=>Move==RedcliffMove170.ThunderSeal||Move==RedcliffMove170.BurningFissure;
        public float RunCycle=>runCycle;
        static bool NormalDifficulty=>GameMenu240.Difficulty==GameDifficulty240.Normal;
        public bool KneelsDuringRecovery=>GameMenu240.Difficulty==GameDifficulty240.Easy;
        public float StageDuration=>duration;
        void Awake(){actor=GetComponent<EnemyGuard2D>();}
        void Change(Stage stage,float seconds){
            var difficulty=DifficultyRules250.Current;
            State=stage;
            began=Time.time;
            duration=seconds;
            if(stage==Stage.Recover)duration=difficulty.BossRecovery(NormalDifficulty?seconds*.78f:seconds);
            else if(stage==Stage.Windup)duration=difficulty.BossWindup(seconds);
            hitCount=0;
            if(stage!=Stage.Windup&&specialEffects)specialEffects.HideWarning();
        }
        public void Activate(){if(!actor)actor=GetComponent<EnemyGuard2D>();Active=true;Phase=1;sequence=0;actor.SetSimulation(true);Change(Stage.Approach,.25f);}
        public int ReceiveSword(DungeoHero.NativeActor attacker){if(!Active||State==Stage.Transition||State==Stage.Defeated)return 0;return attacker.StrikeScaled(actor.Data,Vulnerable?(Phase==1?180:200):40);}
        public void OnSwordHit(){HurtUntil=Time.time+.11f;effects.Burst(transform.position+Vector3.up*.9f,Vulnerable?new Color(1,.75f,.3f):new Color(.6f,.85f,1),Vulnerable?18:9);if(!actor.Alive){Active=false;Change(Stage.Defeated,1);actor.BossMotion(0,actor.Facing);actor.SetSimulation(false);effects.ClearWaves();if(specialEffects)specialEffects.Clear();effects.Shake(.18f);}}
        public void Tick(HeroPlayer2D target){if(!actor)actor=GetComponent<EnemyGuard2D>();hero=target;if(!Active||!actor.Alive)return;
            if(Phase==1&&RedcliffRules170.Phase(actor.Data.Stats.Health,actor.Data.Stats.MaxHealth)==2){Phase=2;Transitions++;sequence=0;actor.BossMotion(0,actor.Facing);Change(Stage.Transition,1.2f);effects.PhaseBurst(transform.position);return;}
            float dx=hero.transform.position.x-transform.position.x;
            if(State==Stage.Transition){actor.BossMotion(0,actor.Facing);if(Progress>=1)Change(Stage.Approach,.2f);return;}
            if(State==Stage.Approach){int facing=dx>=0?1:-1;Speed=(Phase==1?2.6f:3.2f)*DifficultyRules250.Current.MoveMultiplier;bool chase=Mathf.Abs(dx)>2.15f;actor.BossMotion(chase?facing:0,facing);runCycle=Mathf.Repeat(runCycle+Time.deltaTime*Mathf.Abs(actor.Body.linearVelocity.x)*.6f,1);if(!chase&&Time.time-began>(NormalDifficulty?.14f:.18f)){Move=RedcliffRules170.Pattern(Phase,sequence++,DifficultyRules250.HardMode);LandingX=Mathf.Clamp(hero.transform.position.x,arenaMin+.5f,arenaMax-.5f);Change(Stage.Windup,RedcliffRules170.Windup(Move));actor.BossMotion(0,facing);if(SpecialMove)PrepareSpecial();}}
            else if(State==Stage.Windup){
                actor.BossMotion(0,actor.Facing);
                if(SpecialMove)specialEffects.Warn(specialGround,specialRadius,Progress,
                    Move==RedcliffMove170.ThunderSeal?StormBlue:EmberGold);
                else effects.Warn(Move==RedcliffMove170.Leap?LandingX:transform.position.x+actor.Facing*1.1f,
                    Move==RedcliffMove170.Leap?2.4f:2.9f,Progress);
                if(Progress>=1){
                    if(Move==RedcliffMove170.Leap){
                        Change(Stage.Leap,1.2f);landed=false;
                        actor.Body.linearVelocity=new Vector2(0,8.7f);
                    }else{
                        effects.HideWarning();
                        Change(Stage.Strike,Move==RedcliffMove170.Combo?1.22f:Move==RedcliffMove170.Dash?.65f:.4f);
                    }
                }
            }
            else if(State==Stage.Strike){float t=Time.time-began;Speed=Move==RedcliffMove170.Dash?8:Move==RedcliffMove170.Thrust?4.5f:2.5f;float advance=Move==RedcliffMove170.Dash?actor.Facing:Move==RedcliffMove170.Thrust&&t<.25f?actor.Facing:0;actor.BossMotion(advance,actor.Facing);
                if(Move==RedcliffMove170.Combo){float[] times={.13f,.55f,1.0f};if(hitCount<3&&t>=times[hitCount]){hitCount++;Slash(2.6f,Phase==2?130:100);}}
                else if(Move==RedcliffMove170.Dash){if(hitCount==0){effects.Burst(transform.position+Vector3.up*.12f,new Color(.8f,.63f,.4f),15);hitCount++;}Strike(1.7f,130);effects.Trail(transform.position+Vector3.up*.8f,actor.Facing);}
                else if(hitCount==0&&t>=.12f){hitCount++;if(SpecialMove)ReleaseSpecial();else if(Move==RedcliffMove170.Shockwave){effects.Waves(transform.position,actor);effects.Shake(.12f);effects.Burst(transform.position+Vector3.up*.1f,new Color(1,.5f,.24f),24);}else Slash(Move==RedcliffMove170.Thrust?2.9f:2.5f,Phase==2?130:100);}
                if(Progress>=1){actor.BossMotion(0,actor.Facing);Change(Stage.Recover,Phase==1?1.2f:1.05f);}}
            else if(State==Stage.Leap){effects.Warn(LandingX,2.4f,1);float t=Time.time-began;Speed=5;float offset=LandingX-transform.position.x;actor.BossMotion(Mathf.Abs(offset)>.12f?Mathf.Clamp(offset*2,-1,1):0,actor.Facing);if(t>.3f&&actor.Grounded&&!landed){landed=true;actor.BossMotion(0,actor.Facing);effects.HideWarning();effects.Burst(transform.position+Vector3.up*.1f,new Color(.9f,.7f,.4f),25);effects.Shake(.12f);Strike(1.75f,Phase==2?140:110);if(Phase==2)effects.Waves(transform.position,actor);Change(Stage.Recover,1.35f);}else if(t>1.6f){actor.BossMotion(0,actor.Facing);Change(Stage.Recover,1.35f);}}
            else if(State==Stage.Recover){actor.BossMotion(0,actor.Facing);if(Progress>=1)Change(Stage.Approach,.18f);}
            if(transform.position.x<arenaMin&&actor.Body.linearVelocity.x<0||transform.position.x>arenaMax&&actor.Body.linearVelocity.x>0)actor.BossMotion(0,actor.Facing);
        }
        void PrepareSpecial(){
            if(!specialEffects)specialEffects=gameObject.AddComponent<DuelAttackEffects2D>();
            float left,right;
            if(Move==RedcliffMove170.ThunderSeal){
                left=Mathf.Max(arenaMin,LandingX-.95f);
                right=Mathf.Min(arenaMax,LandingX+.95f);
            }else{
                float start=Mathf.Clamp(transform.position.x,arenaMin,arenaMax);
                float end=Mathf.Clamp(start+actor.Facing*4.25f,arenaMin,arenaMax);
                left=Mathf.Min(start,end);
                right=Mathf.Max(start,end);
            }
            specialRadius=(right-left)*.5f;
            specialGround=new Vector3((left+right)*.5f,.075f,0);
        }

        void ReleaseSpecial(){
            bool thunder=Move==RedcliffMove170.ThunderSeal;
            var color=thunder?StormBlue:EmberGold;
            specialEffects.Play(thunder?DuelAttackEffects2D.Shape.Lightning:DuelAttackEffects2D.Shape.Fissure,
                specialGround,specialRadius,actor.Facing,color);
            effects.Burst(specialGround+Vector3.up*.15f,color,thunder?30:24);
            effects.Shake(thunder?.18f:.12f);
            DungeonScore2D.Play(thunder?DungeonScore2D.Effect.Rune:DungeonScore2D.Effect.FloorCrack,.6f);
            var target=hero.transform.position;
            if(Mathf.Abs(target.x-specialGround.x)<=specialRadius&&(thunder||target.y<.60f))
                hero.ReceiveBossStrike(actor,thunder?115:130);
        }

        void Slash(float reach,int percent){effects.Arc(transform.position+Vector3.up*.9f,actor.Facing,reach*.65f,Phase==2?new Color(1,.42f,.25f):new Color(1,.86f,.5f));Strike(reach,percent);}
        void Strike(float reach,int percent){Vector2 d=hero.transform.position-transform.position;if(d.x*actor.Facing>=-.15f&&Mathf.Abs(d.x)<reach&&Mathf.Abs(d.y)<1.1f&&!Physics2D.Linecast((Vector2)transform.position+Vector2.up*.7f,(Vector2)hero.transform.position+Vector2.up*.7f,actor.groundMask))hero.ReceiveBossStrike(actor,percent);}
    }
}
