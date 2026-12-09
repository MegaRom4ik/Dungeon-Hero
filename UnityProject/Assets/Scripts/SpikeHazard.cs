using UnityEngine;
namespace DungeoHero {
    public sealed class SpikeHazard : MonoBehaviour {
        public float width=1.1f;
        public void Tick(HeroController hero) {
            var p=hero.transform.position;
            if(Mathf.Abs(p.x-transform.position.x)<width/2+0.23f && p.y<0.35f && p.y> -0.8f) hero.TrapDamage(transform.position.x);
        }
    }
}
