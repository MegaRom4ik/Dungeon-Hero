using UnityEngine;
namespace DungeoHero.TwoD {
    [RequireComponent(typeof(EnemyGuard2D))]
    public sealed class SwampCreatureArtwork2D : MonoBehaviour {
        public Sprite[] poses;
        public float artworkScale=1;
        public Vector2[] poseOffsets;
        SpriteRenderer source,visible;EnemyGuard2D actor;
        public void Initialize(){
            actor=GetComponent<EnemyGuard2D>();source=GetComponent<SpriteRenderer>();source.forceRenderingOff=true;
            var child=transform.Find("Swamp creature artwork");if(!child){child=new GameObject("Swamp creature artwork").transform;child.SetParent(transform,false);}
            visible=child.GetComponent<SpriteRenderer>();if(!visible)visible=child.gameObject.AddComponent<SpriteRenderer>();
            visible.sortingOrder=11;visible.transform.localScale=Vector3.one*artworkScale;ApplyPose(0);
        }
        void Awake(){Initialize();}
        public void ApplyPose(int pose){if(visible&&poses!=null&&poses.Length==4)visible.sprite=poses[Mathf.Clamp(pose,0,3)];}
        void LateUpdate(){
            if(!actor||!source||!visible||actor.Data==null)return;
            source.forceRenderingOff=true;
            bool moving=actor.Body&&Mathf.Abs(actor.Body.linearVelocity.x)>.1f;
            int pose=!actor.Alive?3:actor.Striking?2:moving?((int)(Time.time*7)%2):0;
            ApplyPose(pose);visible.flipX=actor.Facing>0;
            var anim=GetComponent<Animator>();bool hurt=anim&&anim.GetCurrentAnimatorStateInfo(0).IsName("Hurt");
            visible.color=hurt?new Color(1,.52f,.46f):actor.Warning?new Color(1,.83f,.61f):source.color;
            Vector2 offset=poseOffsets!=null&&poseOffsets.Length==4?poseOffsets[pose]*artworkScale:Vector2.zero;
            visible.transform.localPosition=new Vector3(offset.x,offset.y+(actor.Alive&&moving?Mathf.Abs(Mathf.Sin(Time.time*11))*.025f:0),0);
        }
    }
}
