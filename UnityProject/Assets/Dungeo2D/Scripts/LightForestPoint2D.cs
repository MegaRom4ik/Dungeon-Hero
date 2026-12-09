using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class LightForestPoint2D : MonoBehaviour {
        public enum Kind {Tracks,Herb,ShrineA,ShrineB,Spring,Note,Cache,Kyle,Exit}
        public Kind kind;public string caption;public SpriteRenderer signal;
        public bool Read {get;set;}
        public bool Near(HeroPlayer2D hero)=>hero && Mathf.Abs(hero.transform.position.x-transform.position.x)<1.6f && Mathf.Abs(hero.transform.position.y+.65f-transform.position.y)<1.1f;
    }
}
