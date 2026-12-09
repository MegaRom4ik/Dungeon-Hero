using UnityEngine;
namespace DungeoHero.TwoD {
    // Own artwork over the existing, tested native-combat body. Poses share a foot anchor.
    [RequireComponent(typeof(EnemyGuard2D))]
    public sealed class GoblinArtwork2D : MonoBehaviour {
        public Sprite[] poses;
        SpriteRenderer source,visible;EnemyGuard2D actor;float diedAt=-1;
        public int PoseIndex {get;private set;}
        void Awake(){Initialize();}
        public void Initialize(){
            actor=GetComponent<EnemyGuard2D>();source=GetComponent<SpriteRenderer>();source.forceRenderingOff=true;
            var child=transform.Find("Goblin artwork");if(!child){child=new GameObject("Goblin artwork").transform;child.SetParent(transform,false);}
            visible=child.GetComponent<SpriteRenderer>();if(!visible)visible=child.gameObject.AddComponent<SpriteRenderer>();
            visible.sortingOrder=11;visible.transform.localPosition=Vector3.zero;visible.transform.localScale=Vector3.one*.72f;
            ApplyPose(0);
        }
        public void ApplyPose(int pose){if(!visible || poses==null || poses.Length<8)return;PoseIndex=pose;visible.sprite=poses[pose];visible.flipX=actor && actor.Facing>0;}
        void LateUpdate(){
            if(!actor || actor.Data==null || !source || !visible)return;
            int pose=0;
            if(!actor.Alive){if(diedAt<0)diedAt=Time.time;pose=Time.time-diedAt<0.22f?6:7;}
            else {
                var animator=GetComponent<Animator>();var state=animator.GetCurrentAnimatorStateInfo(0);
                if(state.IsName("Hurt"))pose=5;
                else if(actor.Warning)pose=3;
                else if(state.IsName("Attack"))pose=4;
                else if(actor.Body && Mathf.Abs(actor.Body.linearVelocity.x)>0.1f)pose=1+((int)(Time.time*7)%2);
            }
            ApplyPose(pose);visible.color=source.color;
        }
        void OnDisable(){if(source)source.forceRenderingOff=false;if(visible)visible.enabled=false;}
    }
}
