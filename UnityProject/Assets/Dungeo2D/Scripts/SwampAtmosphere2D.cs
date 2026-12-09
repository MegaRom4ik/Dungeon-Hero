using UnityEngine;
namespace DungeoHero.TwoD {
    // Apply after parallax, adding the complete drift instead of only its frame delta.
    [DefaultExecutionOrder(110)]
    public sealed class SwampAtmosphere2D : MonoBehaviour {
        public float speed=.22f,amplitude=.12f,phase;
        Vector3 origin;ParallaxForestLayer2D layer;
        void Awake(){origin=transform.position;layer=GetComponent<ParallaxForestLayer2D>();}
        void LateUpdate(){float t=Time.time+phase;var offset=new Vector3(Mathf.Sin(t*speed)*2.8f,Mathf.Sin(t*.45f)*amplitude,0);transform.position=(layer&&layer.enabled?transform.position:origin)+offset;}
    }
}
