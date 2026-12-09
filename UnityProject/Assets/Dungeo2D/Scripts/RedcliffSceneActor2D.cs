using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class RedcliffSceneActor2D : MonoBehaviour {
        public CharacterSkin2D skin;
        public const float Height=1.77f;
        SpriteRenderer artwork;Transform gait;bool walking;float step,blend;int facing=-1;
        void Awake(){Initialize();}
        public void Initialize(){
            if(gait)return;
            artwork=GetComponent<SpriteRenderer>();float scale=HumanProportions2D.ScaleFor(skin,1)*1.18f;
            transform.localScale=new Vector3(scale*1.12f,scale,scale);
            gait=transform.Find("Redcliffe smooth gait");if(!gait){gait=new GameObject("Redcliffe smooth gait").transform;gait.SetParent(transform,false);}
            var visible=gait.GetComponent<SpriteRenderer>();if(!visible)visible=gait.gameObject.AddComponent<SpriteRenderer>();visible.sortingOrder=artwork.sortingOrder;visible.sharedMaterial=artwork.sharedMaterial;
            artwork.forceRenderingOff=true;Pose(false,-1);
        }
        public void Pose(bool move,int direction){walking=move;facing=direction;Apply();}
        public void SetVisible(bool visible){if(!gait)Initialize();artwork.enabled=visible;gait.gameObject.SetActive(visible);}
        void Apply(){if(!gait||!skin)return;var visible=gait.GetComponent<SpriteRenderer>();visible.sprite=skin.detailedFrames[walking?1:0];visible.flipX=facing>0;visible.color=artwork.color;}
        void Update(){if(Time.timeScale==0||!gait)return;blend=Mathf.MoveTowards(blend,walking?1:0,Time.deltaTime*5);step+=Time.deltaTime*11;gait.localPosition=new Vector3(0,(1-Mathf.Cos(step*2))*.008f*blend,0);gait.localRotation=Quaternion.Euler(0,0,(-facing*2+Mathf.Sin(step)*1.3f)*blend);Apply();}
    }
}
