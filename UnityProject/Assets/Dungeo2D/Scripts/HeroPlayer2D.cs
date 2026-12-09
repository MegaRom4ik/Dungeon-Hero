using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class HeroPlayer2D : ActorBody2D {
        float jumpQueuedUntil=-10, lastGrounded=-10, nextAttack, strikeAt, attackUntil, immuneUntil;
        bool pendingHit, deadShown;
        // Block input without suspending gravity or discarding vertical momentum.
        public void SetInteractionBlocked(bool blocked) {
            if(!Body)return;
            if(blocked){desiredMove=shove=0;pendingHit=false;jumpQueuedUntil=lastGrounded=-10;}
            Body.simulated=Alive;
            Body.linearVelocity=new Vector2(0,Body.linearVelocity.y);
        }
        public void ReturnToCheckpoint(Vector2 position) {
            SetInteractionBlocked(true);
            attackUntil=0;
            Body.linearVelocity=Vector2.zero;
            Body.position=position;
            transform.position=new Vector3(position.x,position.y,transform.position.z);
            Physics2D.SyncTransforms();
            Art.ResetHeroPose(Facing);
        }
        public void PlayStoryFall(){desiredMove=0;pendingHit=false;Art.Motion(1,-8,false,Facing);}
        public void PlayStoryMotion(float speed,int facing){desiredMove=0;pendingHit=false;Facing=facing;Art.Motion(speed,0,true,Facing);}
        public void PlayStoryStrike(Vector3 target){desiredMove=0;pendingHit=false;Facing=target.x>=transform.position.x?1:-1;Art.Motion(0,0,true,Facing);Art.Attack();}
        public void Tick(float move,bool jump,bool attack,bool potion) {
            if(!Alive)return;
            desiredMove=Mathf.Clamp(move,-1,1);
            if(Mathf.Abs(move)>0.01f)Facing=move>0?1:-1;
            if(jump)jumpQueuedUntil=Time.time+0.12f;
            if(attack && Time.time>=nextAttack) {
                nextAttack=Time.time+0.5f;strikeAt=Time.time+0.16f;attackUntil=Time.time+0.35f;pendingHit=true;Art.Attack();
            }
            if(potion) {
                int healed=Data.Drink();
                if(healed>0)DungeonScore2D.Play(DungeonScore2D.Effect.Potion);
                Dungeo2DGame.Instance.Notify(healed>0?"Зелье: +"+healed+" HP":"Зелье сейчас недоступно");
            }
            if(pendingHit && Time.time>=strikeAt) {
                pendingHit=false;
                var finale=Dungeo2DGame.Instance.Field?Dungeo2DGame.Instance.Field.Finale:null;
                if(finale&&finale.InBattle)finale.ReceiveSword(this);
                if(Dungeo2DGame.Instance.Village)foreach(var dummy in FindObjectsByType<TrainingDummy2D>(FindObjectsSortMode.None)) {
                    Vector2 offset=dummy.transform.position-transform.position;
                    if(offset.x*Facing>=-0.08f && Mathf.Abs(offset.x)<1.65f && Mathf.Abs(offset.y)<1.0f)dummy.Hit();
                }
                foreach(var winch in FindObjectsByType<CastleDrawbridge2D>(FindObjectsSortMode.None))winch.TrySword(this);
                foreach(var enemy in Dungeo2DGame.Instance.Enemies) {
                    if(!enemy.Alive)continue;
                    Vector2 delta=enemy.transform.position-transform.position;
                    if(delta.x*Facing>=-0.08f && Mathf.Abs(delta.x)<1.65f && Mathf.Abs(delta.y)<0.95f && !WallBetween(enemy)) {
                        int damage=enemy.Redcliff?enemy.Redcliff.ReceiveSword(Data):enemy.Boss?enemy.Boss.ReceiveSword(Data):Data.Strike(enemy.Data);
                        if(damage>0) {enemy.Hit(Facing);Dungeo2DGame.Instance.Notify("Попадание: "+damage+" урона");}
                        if(!enemy.Alive) {
                            Dungeo2DGame.Instance.Notify(enemy.Redcliff?"Редклифф повержен":enemy.Boss?"Бронн повержен":"Страж повержен");
                        }
                    }
                }
            }
            Animate();
            if(transform.position.y< -5.5f&&Dungeo2DGame.Instance.Dungeon){Dungeo2DGame.Instance.Dungeon.Rescue();return;}
            if(transform.position.y< -5.5f){Data.Damage(10000);ShowDeath();Dungeo2DGame.Instance.CheckState();}
        }
        void FixedUpdate() {
            var game=Dungeo2DGame.Instance;
            if(!Alive || !game || !Body.simulated || game.State!=Dungeo2DGame.GameState.Playing)return;
            if(!game.Running) {
                desiredMove=shove=0;pendingHit=false;jumpQueuedUntil=lastGrounded=-10;
                Body.linearVelocity=new Vector2(0,Body.linearVelocity.y);
                Animate();
                return;
            }
            if(Grounded && Body.linearVelocity.y<=0.1f)lastGrounded=Time.time;
            Drive(Time.time<attackUntil?3.6f:5.3f);
            if(Time.time<=jumpQueuedUntil && Time.time-lastGrounded<0.10f) {
                jumpQueuedUntil=-10;lastGrounded=-10;
                Body.linearVelocity=new Vector2(Body.linearVelocity.x,8.7f);Art.Jump();
            }
        }
        public void ReceiveDragonStrike(int damage,float sourceX) {
            if(!Alive||Time.time<immuneUntil)return;
            if(Data.Damage(DifficultyRules250.Current.Damage(damage))>0)Hurt(sourceX);
        }
        public void Receive(EnemyGuard2D enemy)=>ReceiveBossStrike(enemy,100);
        public void ReceiveBossStrike(EnemyGuard2D enemy,int percent) {
            if(!Alive || Time.time<immuneUntil)return;
            if(!enemy||!enemy.Alive||!Dungeo2DGame.Instance.Running)return;
            if(Data.Damage(DifficultyRules250.EnemyDamage(enemy,percent))>0)Hurt(enemy.transform.position.x);
        }
        public void Trap(float x) {
            if(!Alive || Time.time<immuneUntil)return;
            if(Data.Damage(15)>0)Hurt(x);
        }
        void Hurt(float x) {
            immuneUntil=Time.time+0.8f;shove=transform.position.x>=x?2.5f:-2.5f;
            Art.Hurt();Dungeo2DGame.Instance.Notify("Герой ранен · H — лечебное зелье");ShowDeath();Dungeo2DGame.Instance.CheckState();
        }
        void ShowDeath(){if(!Alive && !deadShown){deadShown=true;Art.Die();}}
    }
}
