using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class EnemyGuard2D : ActorBody2D {
        public enum SwampArchetype {None,ReedStalker,DrownedAnchor,ThornWraith,RuneWarden}
        public int kind=1;
        public MartialBoss2D Boss {get;private set;}
        public RedcliffBoss170 Redcliff {get;private set;}
        void Awake(){Boss=GetComponent<MartialBoss2D>();Redcliff=GetComponent<RedcliffBoss170>();}
        public void BossMotion(float move,int facing){desiredMove=move;Facing=facing;Animate();}
        public SwampArchetype swampArchetype;
        bool LungingType=>swampArchetype==SwampArchetype.ReedStalker||swampArchetype==SwampArchetype.ThornWraith;
        bool HeavyType=>swampArchetype==SwampArchetype.DrownedAnchor||swampArchetype==SwampArchetype.RuneWarden;
        public bool Warning {get;private set;}
        public bool Striking=>Time.time<attackVisibleUntil;
        public float HealthBarHeight=>kind>=5?2.5f:swampArchetype!=SwampArchetype.None?1.9f:1.75f;
        public float BaseWindup=>swampArchetype==SwampArchetype.ThornWraith?.58f:swampArchetype==SwampArchetype.RuneWarden?.88f:HeavyType?1.05f:LungingType?.48f:.6f;
        public float BaseRecovery=>swampArchetype==SwampArchetype.ThornWraith?1.1f:swampArchetype==SwampArchetype.RuneWarden?1.4f:HeavyType?1.65f:LungingType?1.25f:1.1f;
        public float Windup=>BaseWindup*DifficultyRules250.Current.WindupMultiplier;
        public float Recovery=>BaseRecovery*DifficultyRules250.Current.RecoveryMultiplier;
        public bool RangedWarning=>rangedWindup&&Warning;
        public int Throws {get;private set;}
        public float MoveSpeed=>(Time.time<lungeUntil?5.2f:LungingType?2.1f:HeavyType?1.1f:1.55f)*DifficultyRules250.Current.MoveMultiplier;
        public float AttackReach=>HeavyType?2.15f:1.55f;
        float home,strikeAt,recoverUntil,stunUntil,hitAt,lungeUntil,attackVisibleUntil;
        bool deadShown,pendingStrike,rangedWindup;float rangedReady;Vector2 throwAim;
        public void CancelRangedAttack(){if(!rangedWindup)return;rangedWindup=false;Warning=false;recoverUntil=Mathf.Max(recoverUntil,Time.time+.4f);}
        public float AlertUntil {get;private set;}
        public bool Engaged=>Alive&&Time.time<AlertUntil;
        public int MeleeAttacks {get;private set;}
        EnemyTraversal270 traversal;
        public void HearFight(float until){AlertUntil=Mathf.Max(AlertUntil,until);}
        public void Sense(HeroPlayer2D hero){
            Vector2 delta=hero.transform.position-transform.position;
            if(Mathf.Abs(delta.x)<DifficultyRules250.Current.AggroRange&&Mathf.Abs(delta.y)<3.2f)HearFight(Time.time+6);
        }
        public void SetHome(){home=transform.position.x;Facing=-1;AlertUntil=0;traversal=null;}

        public void Hit(int direction) {
            if(Redcliff){Redcliff.OnSwordHit();return;}
            if(Boss){Boss.OnSwordHit();if(Alive)return;}
            if(Alive)HearFight(Time.time+6);
            // A committed attack survives nonlethal hits, including its lunge and damage timing.
            if(Alive && (Warning || pendingStrike || Striking)){Art.Hurt(false);return;}
            shove=direction*2;stunUntil=Time.time+.18f;Warning=false;pendingStrike=false;lungeUntil=0;attackVisibleUntil=0;
            rangedWindup=false;recoverUntil=Mathf.Max(recoverUntil,Time.time+.3f);
            if(!Alive){Dungeo2DGame.Instance.Projectiles.CancelOwner(this);if(!deadShown){deadShown=true;Art.Die();Body.linearVelocity=Vector2.zero;Body.simulated=false;}}else Art.Hurt();
        }
        public void Tick(HeroPlayer2D hero) {
            if(Redcliff){Redcliff.Tick(hero);return;}
            if(Boss){Boss.Tick(hero);return;}
            if(!Alive)return;
            Vector2 delta=hero.transform.position-transform.position;
            float dx=Mathf.Abs(delta.x);desiredMove=0;
            float trigger=LungingType?2.7f:HeavyType?1.85f:1.2f;
            Sense(hero);
            if(Engaged){
                // Lock the attack direction so the player can evade the committed strike.
                if(!rangedWindup&&(swampArchetype==SwampArchetype.None||(!Warning&&!pendingStrike)))Facing=delta.x>=0?1:-1;
                if(!Warning&&!pendingStrike&&Time.time>=recoverUntil&&Time.time>=stunUntil){
                    if(DifficultyRules250.CanThrow(this)&&Time.time>=rangedReady&&dx>=3.4f&&dx<=7.6f&&Mathf.Abs(delta.y)<1.8f&&!WallBetween(hero)){Warning=true;rangedWindup=true;strikeAt=Time.time+(kind==7?1.1f:.75f);throwAim=(Vector2)hero.transform.position+Vector2.up*.75f;}
                    else if((traversal==null||!traversal.InFlight)&&dx<trigger&&Mathf.Abs(delta.y)<.8f&&!WallBetween(hero)){Warning=true;strikeAt=Time.time+Windup;}
                    else if(dx>1.05f||WallBetween(hero))desiredMove=Facing;
                }
            }else if(!Warning&&!pendingStrike){
                if(transform.position.x<home-.65f)Facing=1;
                if(transform.position.x>home+.65f)Facing=-1;
                desiredMove=Facing*.35f;
            }
            if(Warning&&Time.time>=strikeAt){
                Warning=false;recoverUntil=Time.time+Recovery;Art.Attack();attackVisibleUntil=Time.time+.34f;
                if(rangedWindup){rangedWindup=false;if(Dungeo2DGame.Instance.Projectiles.Launch(this,throwAim)){Throws++;rangedReady=Time.time+(kind==7?4.2f:3.2f);}}
                else if(LungingType){pendingStrike=true;hitAt=Time.time+.24f;lungeUntil=Time.time+.26f;}
                else Strike(hero);
            }
            if(pendingStrike){
                if(Time.time<lungeUntil)desiredMove=Facing;
                if(Time.time>=hitAt){pendingStrike=false;Strike(hero);}
            }
            if(Time.time<stunUntil)desiredMove=0;
            Animate();
        }
        void Strike(HeroPlayer2D hero){
            MeleeAttacks++;
            Vector2 delta=hero.transform.position-transform.position;
            if(Mathf.Abs(delta.x)<AttackReach&&Mathf.Abs(delta.y)<.9f&&(swampArchetype==SwampArchetype.None||delta.x*Facing>=-.1f)&&!WallBetween(hero))hero.Receive(this);
        }
        void FixedUpdate(){if(Redcliff){if(Redcliff.State==RedcliffBoss170.Stage.Approach){if(!Body||!Body.simulated||!Alive||!Dungeo2DGame.Instance||!Dungeo2DGame.Instance.Running)return;Body.linearVelocity=new Vector2(Mathf.MoveTowards(Body.linearVelocity.x,desiredMove*Redcliff.Speed,14*Time.fixedDeltaTime),Body.linearVelocity.y);}else Drive(Redcliff.Speed);return;}if(Boss){
            if(Boss.State==MartialBoss2D.Stage.Approach){
                if(!Body || !Body.simulated || !Alive || !Dungeo2DGame.Instance || !Dungeo2DGame.Instance.Running)return;
                float target=desiredMove*Boss.MoveSpeed;
                Body.linearVelocity=new Vector2(Mathf.MoveTowards(Body.linearVelocity.x,target,14f*Time.fixedDeltaTime),Body.linearVelocity.y);
            }else Drive(Boss.MoveSpeed);
            return;}
            var game=Dungeo2DGame.Instance;
            if(!Body||!Body.simulated||!Alive||!game||!game.Running)return;
            if(traversal==null)traversal=new EnemyTraversal270(this);
            float move=traversal.Move(desiredMove,!Warning&&!pendingStrike&&!Striking&&Time.time>=stunUntil);
            Drive(MoveSpeed);
            Body.linearVelocity=new Vector2(move+shove,Body.linearVelocity.y);
        }
    }
}
