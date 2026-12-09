using UnityEngine;
namespace DungeoHero {
    [RequireComponent(typeof(CharacterController))]
    public sealed class EnemyController : MonoBehaviour {
        public int kind=1;
        public KnightVisual visual;
        public NativeActor Data {get;private set;}
        public bool Alive => Data!=null && Data.Stats.Health>0;
        public bool WindingUp {get;private set;}
        CharacterController motor;
        float homeX, vertical, strikeAt, recoverUntil, stunUntil, shove;
        int facing=-1;
        bool deathHandled;
        public void Initialize() {Data=new NativeActor(kind);motor=GetComponent<CharacterController>();homeX=transform.position.x;}
        public void Hit(int direction) {
            visual.Flash();stunUntil=Time.time+0.20f;shove=direction*2;
            WindingUp=false;recoverUntil=Mathf.Max(recoverUntil,Time.time+0.35f);
            if(!Alive && !deathHandled) {
                deathHandled=true;motor.enabled=false;
                visual.transform.localRotation=Quaternion.Euler(0,0,85);
            }
        }
        public void Tick(HeroController hero) {
            if(!Alive) return;
            float dt=Time.deltaTime;
            Vector3 delta=hero.transform.position-transform.position;
            float distance=Mathf.Abs(delta.x);
            float move=0;
            if(distance<7) {
                facing=delta.x>=0?1:-1;
                if(!WindingUp && Time.time>=recoverUntil && Time.time>=stunUntil) {
                    if(distance<=1.5f && Mathf.Abs(delta.y)<1) {WindingUp=true;strikeAt=Time.time+0.65f;visual.Attack();}
                    else if(distance>1.3f) move=facing*1.75f;
                }
            } else {
                if(transform.position.x<homeX-0.8f) facing=1;
                if(transform.position.x>homeX+0.8f) facing=-1;
                move=facing*0.6f;
            }
            if(WindingUp && Time.time>=strikeAt) {
                WindingUp=false;recoverUntil=Time.time+1.15f;visual.Attack();
                bool blocked=Physics.Linecast(transform.position+Vector3.up,hero.transform.position+Vector3.up,1);
                if(distance<1.8f && Mathf.Abs(delta.y)<1.2f && !blocked) hero.Receive(this);
            }
            if(motor.isGrounded && vertical<0) vertical=-2;
            vertical-=25*dt;
            if(Time.time<stunUntil) move=0;
            // Never step into a pit while pursuing the player.
            if(!Physics.Raycast(transform.position+Vector3.up*0.5f+Vector3.right*Mathf.Sign(move)*0.65f,Vector3.down,1.2f,1)) move=0;
            motor.Move(new Vector3(move+shove,vertical,0)*dt);
            shove=Mathf.MoveTowards(shove,0,15*dt);
            visual.Face(facing);visual.Animate(move);
        }
        void OnDestroy() {Data?.Dispose();}
    }
}
