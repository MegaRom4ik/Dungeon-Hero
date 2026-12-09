using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class DarkForestPoint2D : MonoBehaviour {
        public enum Kind {Tracks,Relic,Cache,Switch,Camp,Note,Key,Letter,Exit}
        public Kind kind;public string caption;public SpriteRenderer signal;
        public bool Read {get;set;}
        public bool Near(HeroPlayer2D h)=>h&&Mathf.Abs(h.transform.position.x-transform.position.x)<1.65f&&Mathf.Abs(h.transform.position.y+.65f-transform.position.y)<1.2f;
    }
}
