using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class RedcliffArtwork170 : MonoBehaviour {
        public int PoseIndex {get;private set;}
        public CharacterSkin2D skin;SpriteRenderer source,visible;RedcliffBoss170 boss;EnemyGuard2D actor;float scale;
        public void Initialize(){source=GetComponent<SpriteRenderer>();boss=GetComponent<RedcliffBoss170>();actor=GetComponent<EnemyGuard2D>();var child=transform.Find("Redcliffe duel artwork");if(!child){child=new GameObject("Redcliffe duel artwork").transform;child.SetParent(transform,false);}visible=child.GetComponent<SpriteRenderer>();if(!visible)visible=child.gameObject.AddComponent<SpriteRenderer>();visible.sortingOrder=12;scale=HumanProportions2D.ScaleFor(skin,transform.lossyScale.y)*1.18f;child.localScale=new Vector3(scale*1.12f,scale,1);source.forceRenderingOff=true;Apply(0);}
        void Awake(){Initialize();}
        public void Apply(int frame){if(!visible)Initialize();PoseIndex=Mathf.Clamp(frame,0,7);visible.sprite=skin.detailedFrames[PoseIndex];visible.flipX=actor&&actor.Facing>0;}
        int StrikePose(){
            if(boss.Move==RedcliffMove170.ThunderSeal&&boss.Progress<.32f)return 3;
            return boss.Move==RedcliffMove170.Dash||boss.Move==RedcliffMove170.BurningFissure?5:4;
        }
        void LateUpdate(){if(!visible||!boss)return;int frame=boss.State==RedcliffBoss170.Stage.Defeated?7:boss.State==RedcliffBoss170.Stage.Recover?(boss.KneelsDuringRecovery?6:3):boss.State==RedcliffBoss170.Stage.Windup||boss.State==RedcliffBoss170.Stage.Transition?3:boss.State==RedcliffBoss170.Stage.Strike?StrikePose():boss.State==RedcliffBoss170.Stage.Leap?5:boss.State==RedcliffBoss170.Stage.Approach&&Mathf.Abs(actor.Body.linearVelocity.x)>.2f?1:0;Apply(frame);visible.color=Time.time<boss.HurtUntil?Color.white:boss.Phase==2?new Color(1,.83f,.78f):Color.white;var child=visible.transform;child.localPosition=Vector3.up*(frame==1?(1-Mathf.Cos(boss.RunCycle*Mathf.PI*4))*.012f:0);child.localRotation=Quaternion.Euler(0,0,frame==1?Mathf.Sin(boss.RunCycle*Mathf.PI*2)*1.5f:0);}
    }
}
