using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class SwampPoint2D : MonoBehaviour {
        public enum Kind {Bell,Cache,Note,Rescue,Exit}
        public Kind kind;
        public string caption;
        public SpriteRenderer signal;
        public bool Used {get;set;}
        public bool Near(HeroPlayer2D hero)=>hero && Mathf.Abs(hero.transform.position.x-transform.position.x)<1.65f && Mathf.Abs(hero.transform.position.y+.65f-transform.position.y)<1.25f;
    }
}
