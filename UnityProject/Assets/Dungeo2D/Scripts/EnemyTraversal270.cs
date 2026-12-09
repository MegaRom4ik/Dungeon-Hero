using UnityEngine;
namespace DungeoHero.TwoD {
    // Test the whole collider along a ballistic arc, including the landing surface.
    public sealed class EnemyTraversal270 {
        readonly EnemyGuard2D actor;
        readonly BoxCollider2D shape;
        float airborneUntil,cooldown,horizontal;
        bool jumping;
        public bool InFlight=>jumping;
        public int Jumps {get;private set;}
        public EnemyTraversal270(EnemyGuard2D actor){this.actor=actor;shape=actor.GetComponent<BoxCollider2D>();}
        public float Move(float desired,bool canJump){
            bool grounded=actor.Grounded;
            if(jumping){
                if(Time.time>=airborneUntil&&grounded){jumping=false;cooldown=Time.time+.25f;}
                else if(Time.time<airborneUntil+1.4f)return horizontal;
                else jumping=false;
            }
            float velocity=desired*actor.MoveSpeed;
            if(!grounded||Mathf.Abs(desired)<.01f)return velocity;
            var bounds=shape.bounds;float direction=Mathf.Sign(desired);
            Vector2 ahead=new Vector2(bounds.center.x+direction*(bounds.extents.x+.4f),bounds.min.y+.25f);
            bool floor=Physics2D.Raycast(ahead,Vector2.down,1.6f,actor.groundMask);
            bool blocked=Physics2D.BoxCast(bounds.center,(Vector2)bounds.size-new Vector2(.08f,.08f),0,Vector2.right*direction,.85f,actor.groundMask);
            if(floor&&!blocked)return velocity;
            if(canJump&&Time.time>=cooldown){
                float gravity=-Physics2D.gravity.y*actor.Body.gravityScale;
                if(gravity>0)for(int attempt=0;attempt<3;attempt++){
                    float speed=3.5f+attempt,up=8.5f;
                    if(!SafeArc(bounds,direction*speed,up,gravity))continue;
                    horizontal=direction*speed;jumping=true;airborneUntil=Time.time+.12f;Jumps++;
                    actor.Body.linearVelocity=new Vector2(horizontal,up);
                    actor.Art.Jump();
                    return horizontal;
                }
            }
            return 0;
        }
        bool SafeArc(Bounds bounds,float speed,float up,float gravity){
            Vector2 start=bounds.center,previous=start;
            Vector2 size=(Vector2)bounds.size-new Vector2(.08f,.08f);
            for(float t=.025f;t<=1.25f;t+=.025f){
                Vector2 next=start+new Vector2(speed*t,up*t-.5f*gravity*t*t);
                Vector2 step=next-previous;
                var hit=Physics2D.BoxCast(previous,size,0,step.normalized,step.magnitude,actor.groundMask);
                if(hit){
                    float distance=Mathf.Abs(hit.centroid.x-start.x);
                    float rise=hit.point.y-bounds.min.y;
                    return up-gravity*t<0&&hit.normal.y>.65f&&distance>.7f&&distance<3.5f&&rise<=1.25f&&rise>=-.8f;
                }
                if(Mathf.Abs(next.x-start.x)>3.5f||next.y<start.y-.9f)return false;
                previous=next;
            }
            return false;
        }
    }
}
