using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class MarshFirefly2D : MonoBehaviour {
        public float phase;
        Vector3 origin;SpriteRenderer art;
        void Awake(){origin=transform.localPosition;art=GetComponent<SpriteRenderer>();}
        void Update(){float t=Time.time*.7f+phase;transform.localPosition=origin+new Vector3(Mathf.Sin(t)*.22f,Mathf.Cos(t*.83f)*.16f,0);if(art)art.color=new Color(.65f,.94f,.55f,.35f+.55f*Mathf.Pow(Mathf.Sin(t),2));}
    }
}
