using UnityEngine;
namespace DungeoHero {
    public sealed class Collectible : MonoBehaviour {
        public bool potion;
        public bool Collected {get;private set;}
        Vector3 origin;
        void Start() {origin=transform.position;}
        public void Tick(HeroController hero) {
            if(Collected) return;
            transform.position=origin+Vector3.up*Mathf.Sin(Time.time*2+origin.x)*0.12f;
            transform.Rotate(0,50*Time.deltaTime,0,Space.World);
            if(Vector3.Distance(hero.transform.position+Vector3.up*0.9f,transform.position)<1) {
                if(potion && !hero.Data.AddPotion()) return;
                Collected=true;gameObject.SetActive(false);
                if(potion) DungeoGame.Instance.Notify("Найдено лечебное зелье",true);
                else DungeoGame.Instance.CollectRelic();
            }
        }
    }
}
