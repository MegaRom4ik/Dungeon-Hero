using UnityEngine;
namespace DungeoHero.TwoD {
    [RequireComponent(typeof(EnemyGuard2D))]
    public sealed class MartialBoss2D : MonoBehaviour {
        public enum Stage {Dormant,Approach,Windup,Attack,Airborne,Recover,Defeated}
        public Stage State {get;private set;}
        public bool Active {get;private set;}
        public int Phase {get;private set;}=1;
        public bool Vulnerable=>State==Stage.Recover;
        public float MoveSpeed {get;private set;}=2.35f;
        public float HurtFlashUntil {get;private set;}
        public int Pattern {get;private set;}
        public float AnimationProgress {get;private set;}
        public string AnimationMove {get;private set;}="Idle";
        public float RecoveryDuration {get;private set;}
        public float arenaMin=261,arenaMax=285;
        EnemyGuard2D actor;HeroPlayer2D hero;float began,until,windup,hitTime,jumpTarget;int sequence;bool hit,followUp;float runCycle;
        const int RunningSlash=4, SpinningSlash=5;
        static readonly int[] HardFirst={0,RunningSlash,1,2};
        static readonly int[] HardSecond={0,SpinningSlash,3,RunningSlash,2,1};
        static readonly Color SteelGreen=new Color(.66f,.90f,.53f);
        static readonly Color WarmSteel=new Color(.96f,.77f,.43f);
        DuelAttackEffects2D specialEffects;
        bool RunningCut=>Pattern==RunningSlash;
        bool SpinningCut=>Pattern==SpinningSlash;
        bool SpecialMove=>RunningCut||SpinningCut;
        Color SpecialColor=>RunningCut?SteelGreen:WarmSteel;

        void Awake(){actor=GetComponent<EnemyGuard2D>();}
        public void Activate(){if(!actor)actor=GetComponent<EnemyGuard2D>();Active=true;State=Stage.Approach;sequence=0;runCycle=0;actor.SetSimulation(true);}
        public int ReceiveSword(DungeoHero.NativeActor attacker)=>attacker.StrikeScaled(actor.Data,Vulnerable?160:60);
        public void OnSwordHit(){HurtFlashUntil=Time.time+.12f;if(!actor.Alive){State=Stage.Defeated;Active=false;if(specialEffects)specialEffects.Clear();} }
        public void Tick(HeroPlayer2D target){
            if(!actor)actor=GetComponent<EnemyGuard2D>();hero=target;
            if(!actor.Alive){if(specialEffects)specialEffects.Clear();State=Stage.Defeated;AnimationMove="Death";AnimationProgress=1;actor.BossMotion(0,actor.Facing);return;}
            if(!Active){AnimationMove="Idle";return;}
            if(Phase==1&&actor.Data.Stats.Health<=actor.Data.Stats.MaxHealth/2){if(specialEffects)specialEffects.Clear();Phase=2;sequence=0;Recover(.95f);}
            float dx=hero.transform.position.x-actor.transform.position.x;
            if(State==Stage.Approach){
                int face=dx>=0?1:-1;MoveSpeed=2.35f*DifficultyRules250.Current.MoveMultiplier;AnimationMove=Mathf.Abs(dx)>2.05f?"Run":"Idle";if(AnimationMove=="Run")runCycle=Mathf.Repeat(runCycle+Time.deltaTime*1.5f*Mathf.Clamp01(Mathf.Abs(actor.Body.linearVelocity.x)/MoveSpeed),1);AnimationProgress=runCycle;
                actor.BossMotion(Mathf.Abs(dx)>2.05f?face:0,face);
                if(Mathf.Abs(dx)<=2.05f)SelectAttack();
            }else if(State==Stage.Windup){
                actor.BossMotion(0,actor.Facing);
                AnimationMove=Pattern==1||SpinningCut?"Attack2":"Attack1";
                float progress=Mathf.Clamp01((Time.time-began)/windup);
                AnimationProgress=progress*.667f;
                if(Time.time>=until){
                    State=Stage.Attack;
                    began=Time.time;
                    until=Time.time+(SpecialMove?.42f:.30f);
                    hitTime=Time.time+(RunningCut?.25f:SpinningCut?.18f:Pattern==2?.18f:.11f);
                    hit=false;
                }
            }else if(State==Stage.Attack){
                MoveSpeed=RunningCut?6.4f:5.2f;
                float elapsed=Time.time-began;
                bool moving=(RunningCut&&elapsed<.25f)||(Pattern==2&&elapsed<.21f);
                actor.BossMotion(moving?actor.Facing:0,actor.Facing);
                AnimationMove=Pattern==1||SpinningCut?"Attack2":"Attack1";
                AnimationProgress=.667f+Mathf.Clamp01(elapsed/(SpecialMove?.42f:.3f))*.333f;
                if(!hit&&Time.time>=hitTime){
                    hit=true;
                    if(SpecialMove)ReleaseSpecial();
                    else Strike(Pattern==2?1.85f:2.2f);
                }
                if(Time.time>=until){
                    if(followUp){followUp=false;Pattern=1;Windup(.55f);}
                    else Recover(SpecialMove?1.2f:Pattern==3?1.35f:Phase==2?.85f:1.15f);
                }
            }else if(State==Stage.Airborne){
                MoveSpeed=3.6f;float offset=jumpTarget-actor.transform.position.x;actor.BossMotion(Mathf.Abs(offset)>.15f?Mathf.Sign(offset):0,actor.Facing);
                AnimationMove=actor.Body.linearVelocity.y>0?"Jump":"Fall";AnimationProgress=Mathf.Clamp01((Time.time-began)/.8f);
                if(Time.time-began>.28f&&actor.Grounded){Pattern=1;followUp=false;Windup(.22f);}
            }else if(State==Stage.Recover){
                actor.BossMotion(0,actor.Facing);AnimationMove="Idle";AnimationProgress=0;
                if(Time.time>=until)State=Stage.Approach;
            }
            if(actor.transform.position.x<arenaMin&&actor.Body.linearVelocity.x<0||actor.transform.position.x>arenaMax&&actor.Body.linearVelocity.x>0)actor.BossMotion(0,actor.Facing);
        }
        void SelectAttack(){
            int n=sequence++%4;
            if(DifficultyRules250.HardMode){
                var pattern=Phase==2?HardSecond:HardFirst;
                Pattern=pattern[(sequence-1)%pattern.Length];
            }else Pattern=Phase==2?(n==1?3:n==2?2:0):(n==1?1:n==2?2:0);

            followUp=Phase==2&&!SpecialMove&&n%2==0;
            if(Pattern==3){Jump();return;}
            Windup(RunningCut?.83f:SpinningCut?.95f:Pattern==1?.52f:Pattern==2?.45f:.72f);
        }

        void ReleaseSpecial(){
            if(!specialEffects)specialEffects=gameObject.AddComponent<DuelAttackEffects2D>();
            var ground=new Vector3(actor.transform.position.x,.075f);
            specialEffects.Play(RunningCut?DuelAttackEffects2D.Shape.Lunge:DuelAttackEffects2D.Shape.Spin,
                ground,RunningCut?1.85f:2.15f,actor.Facing,SpecialColor);
            DungeonScore2D.Play(RunningCut?DungeonScore2D.Effect.Metal:DungeonScore2D.Effect.Stone,.5f);
            Strike(RunningCut?1.85f:2.15f,RunningCut?110:120,SpinningCut);
        }

        void Windup(float duration){duration=DifficultyRules250.Current.BossWindup(duration);State=Stage.Windup;began=Time.time;windup=duration;until=began+duration;}
        void Recover(float duration){duration=DifficultyRules250.Current.BossRecovery(duration);RecoveryDuration=duration;State=Stage.Recover;began=Time.time;until=Time.time+duration;actor.BossMotion(0,actor.Facing);}
        void Jump(){State=Stage.Airborne;began=Time.time;jumpTarget=Mathf.Clamp(hero.transform.position.x,arenaMin+.6f,arenaMax-.6f);actor.Body.linearVelocity=new Vector2(0,8.7f);AnimationMove="Jump";}
        void Strike(float reach,int percent=100,bool bothSides=false){Vector2 d=hero.transform.position-actor.transform.position;if((bothSides||d.x*actor.Facing>=-.1f)&&Mathf.Abs(d.x)<reach&&Mathf.Abs(d.y)<(bothSides?.65f:.9f)&&!Physics2D.Linecast((Vector2)actor.transform.position+Vector2.up*.65f,(Vector2)hero.transform.position+Vector2.up*.65f,actor.groundMask))hero.ReceiveBossStrike(actor,percent);}
    }
}
