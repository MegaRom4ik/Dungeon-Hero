using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class RelicPickup2D : MonoBehaviour {
        public bool potion;
        public bool Collected {get;private set;}
        Vector3 origin;
        void Start(){origin=transform.position;}
        public void Tick(HeroPlayer2D hero) {
            if(Collected)return;
            transform.position=origin+Vector3.up*Mathf.Sin(Time.time*2+origin.x)*0.07f;
            if(Vector2.Distance(hero.transform.position+Vector3.up*0.65f,transform.position)>0.75f)return;
            if(potion && !hero.Data.AddPotion())return;
            Collected=true;gameObject.SetActive(false);
            DungeonScore2D.Play(potion?DungeonScore2D.Effect.Vial:DungeonScore2D.Effect.Rune);
            if(potion)Dungeo2DGame.Instance.Notify("Найдено лечебное зелье");else Dungeo2DGame.Instance.Collect();
        }
    }
}
