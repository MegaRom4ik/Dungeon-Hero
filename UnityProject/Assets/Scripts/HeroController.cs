using UnityEngine;
namespace DungeoHero {
    [RequireComponent(typeof(CharacterController))]
    public sealed class HeroController : MonoBehaviour {
        public KnightVisual visual;
        public NativeActor Data {get;private set;}
        public int Facing {get;private set;}=1;
        public bool Grounded => motor && motor.isGrounded;
        CharacterController motor;
        float vertical, nextAttack, attackStart, invulnerableUntil, shove;
        bool attacking, hitDone;
        public void Initialize() { Data=new NativeActor(0);motor=GetComponent<CharacterController>(); }
        public void Tick(float move,bool jump,bool attack,bool potion) {
            if(Data==null || Data.Stats.Health<=0) return;
            float dt=Time.deltaTime;
            if(Mathf.Abs(move)>0.01f) Facing=move>0?1:-1;
            if(motor.isGrounded && vertical<0) vertical=-2;
            if(jump && motor.isGrounded) vertical=9.1f;
            vertical-=25*dt;
            if(attack && Time.time>=nextAttack) {
                nextAttack=Time.time+0.42f;attackStart=Time.time;attacking=true;hitDone=false;visual.Attack();
            }
            if(potion) {
                int healed=Data.Drink();
                DungeoGame.Instance.Notify(healed>0?"Зелье: +"+healed+" HP":"Зелье сейчас недоступно",healed>0);
            }
            float speed=(attacking?3.8f:5.7f)*move+shove;
            motor.Move(new Vector3(speed,vertical,0)*dt);
            shove=Mathf.MoveTowards(shove,0,18*dt);
            if(attacking && !hitDone && Time.time-attackStart>=0.10f) {
                hitDone=true;
                foreach(var enemy in DungeoGame.Instance.Enemies) {
                    if(!enemy.Alive) continue;
                    Vector3 delta=enemy.transform.position-transform.position;
                    bool blocked=Physics.Linecast(transform.position+Vector3.up,enemy.transform.position+Vector3.up,1);
                    if(delta.x*Facing>=-0.15f && Mathf.Abs(delta.x)<=1.85f && Mathf.Abs(delta.y)<1.25f && !blocked) {
                        int dealt=Data.Strike(enemy.Data);
                        if(dealt>0) {enemy.Hit(Facing);DungeoGame.Instance.SpawnText(enemy.transform.position+Vector3.up*2,"−"+dealt,new Color(1,0.76f,0.37f));}
                        if(!enemy.Alive) {
                            DungeoGame.Instance.Notify("Страж повержен",true);
                        }
                    }
                }
            }
            if(attacking && Time.time-attackStart>0.28f) attacking=false;
            visual.Face(Facing);visual.Animate(move);
            if(transform.position.y< -6) {Data.Damage(10000);DungeoGame.Instance.CheckState();}
        }
        public void Receive(EnemyController attacker) {
            if(Time.time<invulnerableUntil || Data.Stats.Health<=0) return;
            int dealt=attacker.Data.Strike(Data);
            if(dealt>0) HurtFeedback(attacker.transform.position.x);
        }
        public void TrapDamage(float sourceX) {
            if(Time.time<invulnerableUntil || Data.Stats.Health<=0) return;
            if(Data.Damage(15)>0) HurtFeedback(sourceX);
        }
        void HurtFeedback(float sourceX) {
            invulnerableUntil=Time.time+0.8f;visual.Flash();
            shove=transform.position.x>=sourceX?3:-3;
            DungeoGame.Instance.SpawnText(transform.position+Vector3.up*2,"УРОН",new Color(1,0.4f,0.4f));
            DungeoGame.Instance.CheckState();
        }
        void OnDestroy() { Data?.Dispose(); }
    }
}
