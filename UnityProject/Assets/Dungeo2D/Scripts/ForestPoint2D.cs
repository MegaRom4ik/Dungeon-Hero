using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class ForestPoint2D : MonoBehaviour {
        public enum Kind {Tracks,Camp,Winch,Chest,Letter,Exit}
        public Kind kind;public string caption;
        public bool Read {get;set;}
        public bool Near(HeroPlayer2D hero)=>hero && Mathf.Abs(transform.position.x-hero.transform.position.x)<1.65f && Mathf.Abs(transform.position.y-hero.transform.position.y)<1.8f;
    }
}
