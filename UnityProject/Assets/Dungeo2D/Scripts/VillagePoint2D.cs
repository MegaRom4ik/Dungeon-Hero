using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class VillagePoint2D : MonoBehaviour {
        public enum Activity {Home,Well,Training,Dungeon}
        public Activity activity;
        public string caption;
        public bool Near(HeroPlayer2D hero)=>hero && Mathf.Abs(hero.transform.position.x-transform.position.x)<1.6f && Mathf.Abs(hero.transform.position.y-transform.position.y)<2.2f;
        public void Use(HeroPlayer2D hero) {
            var game=Dungeo2DGame.Instance;
            if(!game || !game.Village || !game.Running || !Near(hero))return;
            switch(activity) {
                case Activity.Home:game.Notify("Тихий Брод · Ваш дом. За восточными воротами начинается путь к реликвиям.");break;
                case Activity.Well:
                    DungeonScore2D.Play(DungeonScore2D.Effect.Water);
                    int healed=0;while(hero.Data.Stats.Health<hero.Data.Stats.MaxHealth){int n=hero.Data.Rest();if(n==0)break;healed+=n;}
                    game.Notify(healed>0?"Вода из колодца · здоровье восстановлено":"Можно отправляться в путь · здоровье полное");break;
                case Activity.Training:game.Notify("Тренировка · J / ЛКМ — удар, Space — прыжок. Подойдите к манекену и ударьте.");break;
                case Activity.Dungeon:game.EnterDungeon();break;
            }
        }
    }
}
