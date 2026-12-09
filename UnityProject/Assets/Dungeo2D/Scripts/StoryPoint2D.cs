using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class StoryPoint2D : MonoBehaviour {
        public enum PointKind {Arch,Forge,Toy,Bucket,Home,Stefan,Loot,Exit}
        public PointKind kind;
        public string caption;
        public bool Read {get;set;}
        public bool Near(HeroPlayer2D hero)=>hero && Mathf.Abs(hero.transform.position.x-transform.position.x)<1.6f && Mathf.Abs(hero.transform.position.y-transform.position.y)<1.8f;
    }
}
