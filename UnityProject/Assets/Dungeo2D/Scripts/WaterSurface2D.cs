using UnityEngine;
namespace DungeoHero.TwoD {
    [ExecuteAlways,RequireComponent(typeof(SpriteRenderer))]
    public sealed class WaterSurface2D : MonoBehaviour {
        public bool marsh;
        public float currentSpeed=1;
        SpriteRenderer art;MaterialPropertyBlock properties;
        void OnEnable(){Refresh();}
        void OnValidate(){Refresh();}
        public void Refresh(){
            if(!art)art=GetComponent<SpriteRenderer>();if(!art||!art.sprite)return;
            if(properties==null)properties=new MaterialPropertyBlock();
            art.GetPropertyBlock(properties);
            var size=Vector2.Scale(art.sprite.bounds.size,new Vector2(Mathf.Abs(transform.lossyScale.x),Mathf.Abs(transform.lossyScale.y)));
            properties.SetVector("_WaterSize",new Vector4(size.x,size.y,0,0));
            properties.SetFloat("_Marsh",marsh?1:0);properties.SetFloat("_FlowSpeed",currentSpeed);
            art.SetPropertyBlock(properties);
        }
    }
}
