using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class SpikeTrap2D : MonoBehaviour {
        public float width=0.9f;
        public void Tick(HeroPlayer2D hero) {
            Vector2 p=hero.transform.position;
            if(Mathf.Abs(p.x-transform.position.x)<width/2+0.23f && p.y<0.24f && p.y> -0.8f)hero.Trap(transform.position.x);
        }
    }
}
