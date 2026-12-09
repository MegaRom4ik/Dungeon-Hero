using UnityEngine;
namespace DungeoHero.TwoD {
    [RequireComponent(typeof(Rigidbody2D),typeof(BoxCollider2D),typeof(KnightAnimator2D))]
    public abstract class ActorBody2D : MonoBehaviour {
        public LayerMask groundMask;
        public NativeActor Data {get;private set;}
        public Rigidbody2D Body {get;private set;}
        public KnightAnimator2D Art {get;private set;}
        public bool Alive => Data!=null && Data.Stats.Health>0;
        public int Facing {get;protected set;}=1;
        protected float desiredMove, shove;
        BoxCollider2D shape;
        readonly ContactPoint2D[] groundContacts=new ContactPoint2D[16];
        readonly RaycastHit2D[] groundProbes=new RaycastHit2D[8];
        public bool Grounded=>ActorPhysics2D.IsGrounded(shape,groundMask,groundContacts,groundProbes);
        public void Initialize(int kind) {
            Data=new NativeActor(kind);Body=GetComponent<Rigidbody2D>();shape=GetComponent<BoxCollider2D>();
            foreach(var collider in GetComponents<Collider2D>())if(!collider.isTrigger)ActorPhysics2D.Apply(collider);
            Art=GetComponent<KnightAnimator2D>();Art.Initialize();Body.simulated=false;
        }
        public void SetSimulation(bool enabled) {
            if(!Body)return;
            Body.linearVelocity=Vector2.zero;Body.simulated=enabled && Alive;
        }
        protected void Drive(float speed) {
            if(!Body || !Alive || !Dungeo2DGame.Instance || !Dungeo2DGame.Instance.Running)return;
            Body.linearVelocity=new Vector2(desiredMove*speed+shove,Body.linearVelocity.y);
            shove=Mathf.MoveTowards(shove,0,16*Time.fixedDeltaTime);
        }
        protected bool WallBetween(ActorBody2D other) {
            return Physics2D.Linecast((Vector2)transform.position+Vector2.up*0.65f,(Vector2)other.transform.position+Vector2.up*0.65f,groundMask).collider;
        }
        protected void Animate() {Art.Motion(Body.linearVelocity.x,Body.linearVelocity.y,Grounded,Facing);}
        protected virtual void OnDestroy() {Data?.Dispose();}
    }
}
