using UnityEngine;
namespace DungeoHero.TwoD {
    // Visual animation only: no lights, physics or gameplay state are modified.
    public sealed class WorldTorch2D : MonoBehaviour {
        public Transform flame;
        public SpriteRenderer halo;
        public float phase;
        void Update(){
            float flicker=0.94f+0.045f*Mathf.Sin(Time.time*6.7f+phase)+0.035f*Mathf.Sin(Time.time*15.3f+phase*2);
            if(flame)flame.localScale=new Vector3(flicker,1.02f+(flicker-0.94f)*2,1);
            if(halo){var color=halo.color;color.a=0.19f*flicker;halo.color=color;}
        }
    }
}
