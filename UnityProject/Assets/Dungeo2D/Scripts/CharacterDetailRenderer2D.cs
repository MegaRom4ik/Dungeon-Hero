using System.Collections.Generic;
using UnityEngine;
namespace DungeoHero.TwoD {
    [RequireComponent(typeof(SpriteRenderer))]
    public abstract class CharacterDetailRenderer2D : MonoBehaviour {
        public CharacterSkin2D skin;
        protected abstract string ArtworkName {get;}
        protected virtual float ArtworkScale=>1f;
        protected virtual float ArtworkVerticalOffset=>0f;
        protected virtual Sprite PoseOverride=>null;
        SpriteRenderer source,visible;
        Dictionary<Sprite,int> indices;
        readonly HashSet<Sprite> observed=new HashSet<Sprite>();
        public float VisualScale=>ArtworkScale;
        public int Swaps {get;private set;}
        public int SeenPoseCount=>observed.Count;
        public Sprite VisibleSprite=>visible?visible.sprite:null;
        protected virtual void Awake(){Initialize();}
        protected virtual void OnEnable(){if(source && skin){Initialize();ApplyCurrentFrame();}}
        public void Initialize(){
            source=GetComponent<SpriteRenderer>();indices=new Dictionary<Sprite,int>();
            if(!skin)return;
            for(int i=0;i<skin.sourceFrames.Length;i++)indices[skin.sourceFrames[i]]=i;
            var child=transform.Find(ArtworkName);
            if(!child){child=new GameObject(ArtworkName).transform;child.SetParent(transform,false);}
            visible=child.GetComponent<SpriteRenderer>();if(!visible)visible=child.gameObject.AddComponent<SpriteRenderer>();
            visible.sharedMaterial=source.sharedMaterial;child.gameObject.SetActive(true);source.forceRenderingOff=true;
        }
        protected virtual void OnDisable(){if(source)source.forceRenderingOff=false;if(visible)visible.gameObject.SetActive(false);}
        protected virtual void LateUpdate(){ApplyCurrentFrame();}
        public void ApplyCurrentFrame(){
            if(!source || !visible || !source.sprite || indices==null)return;
            Vector2 offset=Vector2.zero,scale=Vector2.one;
            Sprite frame=PoseOverride;
            float artScale=ArtworkScale;
            if(frame)artScale=1/Mathf.Abs(transform.lossyScale.y);
            else{
                frame=source.sprite;
                if(indices.TryGetValue(source.sprite,out int i)){frame=skin.detailedFrames[i];offset=skin.offsets[i];scale=skin.scales[i];}
            }
            // Optional, not-yet-used animation states keep their original artwork instead of freezing.
            visible.sprite=frame;visible.color=source.color;visible.flipX=source.flipX;visible.flipY=source.flipY;visible.enabled=source.enabled;
            visible.sortingLayerID=source.sortingLayerID;visible.sortingOrder=source.sortingOrder;
            visible.transform.localPosition=new Vector3(source.flipX?-offset.x:offset.x,source.flipY?-offset.y:offset.y,0)*artScale+Vector3.up*ArtworkVerticalOffset;
            visible.transform.localScale=new Vector3(scale.x*artScale,scale.y*artScale,1);observed.Add(frame);++Swaps;
        }
    }
}
