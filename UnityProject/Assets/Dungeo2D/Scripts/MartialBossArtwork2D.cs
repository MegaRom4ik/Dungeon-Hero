using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class MartialBossArtwork2D : MonoBehaviour {
        public MartialMoveset2D moveset;
        public int SourceFrameIndex {get;private set;}
        public int DetailPose {get;private set;}
        SpriteRenderer visible;EnemyGuard2D actor;MartialBoss2D boss;
        void Awake(){Initialize();}
        public void Initialize(){actor=GetComponent<EnemyGuard2D>();boss=GetComponent<MartialBoss2D>();GetComponent<SpriteRenderer>().enabled=false;var t=transform.Find("Detailed Martial artwork");if(!t){t=new GameObject("Detailed Martial artwork").transform;t.SetParent(transform,false);}visible=t.GetComponent<SpriteRenderer>();if(!visible)visible=t.gameObject.AddComponent<SpriteRenderer>();visible.sortingOrder=12;t.localScale=Vector3.one*(moveset?moveset.artworkScale:1);Apply("Idle",0);}
        public void Apply(string move,float progress){if(!moveset||!visible)return;var frames=moveset.Frames(move);if(frames==null||frames.Length==0)return;SourceFrameIndex=Mathf.Clamp((int)(Mathf.Clamp01(progress)*frames.Length),0,frames.Length-1);
            int pose=move=="Run"?(SourceFrameIndex<frames.Length/2?1:2):move=="Jump"?3:move=="Fall"?10:move=="Hurt"?7:move=="Death"?11:move=="Attack1"?(SourceFrameIndex<4?4:SourceFrameIndex==4?5:6):move=="Attack2"?(SourceFrameIndex<4?8:SourceFrameIndex==4?9:10):0;
            DetailPose=pose;visible.transform.localPosition=moveset.detailOffsets!=null&&moveset.detailOffsets.Length==12?(Vector3)(moveset.detailOffsets[pose]*moveset.artworkScale):Vector3.zero;visible.sprite=moveset.detailed!=null&&moveset.detailed.Length==12?moveset.detailed[pose]:frames[SourceFrameIndex];visible.flipX=actor&&actor.Facing<0;
        }
        void LateUpdate(){if(!actor||!boss||actor.Data==null)return;Apply(!actor.Alive?"Death":boss.AnimationMove,boss.AnimationProgress);visible.color=Time.time<boss.HurtFlashUntil?new Color(1,.55f,.48f):boss.Vulnerable&&CampaignChoices2D.BronnWeaknessKnown?new Color(.83f,.93f,1):Color.white;}
    }
}
