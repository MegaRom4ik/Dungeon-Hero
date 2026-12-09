using System.Collections.Generic;
using UnityEngine;
namespace DungeoHero.TwoD {
    [DisallowMultipleComponent]
    public sealed class HealthHud260 : MonoBehaviour {
        readonly Dictionary<ActorBody2D,HealthVisual260> states=new Dictionary<ActorBody2D,HealthVisual260>();
        readonly List<Rect> occupied=new List<Rect>();
        Dungeo2DGame game;FinaleChapter230 dragonOwner;HealthVisual260 dragon;
        public int DrawnEnemies {get;private set;}
        public string DrawnBoss {get;private set;}
        public bool DrewHero {get;private set;}
        void Awake(){game=GetComponent<Dungeo2DGame>();}
        public HealthVisual260 StateFor(ActorBody2D actor){if(!states.TryGetValue(actor,out var value)){value=new HealthVisual260();states.Add(actor,value);if(actor.Data!=null){var s=actor.Data.Stats;value.Observe(s.Health,s.MaxHealth,0);}}return value;}
        public void Sample(float dt){if(!game||!game.Hero||game.Hero.Data==null)return;var hero=game.Hero.Data.Stats;StateFor(game.Hero).Observe(hero.Health,hero.MaxHealth,dt);if(game.Enemies!=null)foreach(var enemy in game.Enemies)if(enemy&&enemy.Data!=null){var stats=enemy.Data.Stats;StateFor(enemy).Observe(stats.Health,stats.MaxHealth,dt);}if(game.Field&&game.Field.Finale){var current=game.Field.Finale;if(current!=dragonOwner){dragonOwner=current;dragon=new HealthVisual260();}dragon.Observe(current.DragonHealth,999999,dt);}}
        void LateUpdate(){Sample(game&&game.State==Dungeo2DGame.GameState.Paused?0:Time.deltaTime);}
        public void DrawGUI(){DrawnEnemies=0;DrawnBoss=null;DrewHero=false;if(!game||!game.Hero||game.Hero.Data==null||(game.State!=Dungeo2DGame.GameState.Playing&&game.State!=Dungeo2DGame.GameState.Title))return;if(game.Throne||game.Story&&game.Story.IntroPlaying)return;var finale=game.Field?game.Field.Finale:null;if(finale&&finale.Active&&!finale.InBattle)return;
            var matrix=GUI.matrix;var color=GUI.color;GUI.color=Color.white;float scale=Mathf.Min(Screen.width/1280f,Screen.height/800f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-800*scale)/2,0),Quaternion.identity,Vector3.one*scale);
            HealthBars260.Hero(new Rect(936,8,324,finale&&finale.InBattle?82:86),StateFor(game.Hero),"ЗЕЛЬЯ "+game.Hero.Data.Stats.Potions);DrewHero=true;
            if(game.Running){DrawEnemies(scale);if(game.DarkForest&&game.DarkForest.BossStarted&&!game.DarkForest.BossDefeated){var boss=game.DarkForest.boss;DrawnBoss="БРОНН";HealthBars260.Boss(new Rect(330,113,620,72),StateFor(boss.GetComponent<EnemyGuard2D>()),DrawnBoss,boss.Phase,2);}
                if(game.Field&&game.Field.State==FieldChapter170.Stage.Fight&&(!finale||!finale.Active)){var boss=game.Field.boss;DrawnBoss="РЕДКЛИФФ";HealthBars260.Boss(new Rect(180,670,920,72),StateFor(boss.GetComponent<EnemyGuard2D>()),DrawnBoss,boss.Phase,2);}
                if(finale&&finale.InBattle){DrawnBoss="ДРАКОН";if(dragon==null){dragon=new HealthVisual260();dragon.Observe(finale.DragonHealth,999999,0);}HealthBars260.Boss(new Rect(240,712,800,72),dragon,DrawnBoss,0,0,ancient:true);}}
            GUI.matrix=matrix;GUI.color=color;
        }
        void DrawEnemies(float scale){var camera=Camera.main;if(!camera||game.Enemies==null)return;occupied.Clear();foreach(var enemy in game.Enemies){if(!enemy||!enemy.isActiveAndEnabled||enemy.Boss||enemy.Redcliff||!game.CanEnemyFight(enemy))continue;var point=camera.WorldToScreenPoint(enemy.transform.position+Vector3.up*(enemy.HealthBarHeight+.12f));if(point.z<=0||point.x<0||point.x>Screen.width||point.y<0||point.y>Screen.height)continue;float x=(point.x-(Screen.width-1280*scale)/2)/scale,y=(Screen.height-point.y-(Screen.height-800*scale)/2)/scale;var rect=new Rect(Mathf.Clamp(x-43,12,1182),Mathf.Clamp(y,115,695),86,9);float stackDirection=rect.y<270?32:-32;for(int pass=0;pass<4;pass++){bool overlaps=false;foreach(var other in occupied)if(new Rect(rect.x-6,rect.y-5,98,31).Overlaps(other)){overlaps=true;break;}if(!overlaps)break;rect.y+=stackDirection;}occupied.Add(new Rect(rect.x-6,rect.y-5,98,31));HealthBars260.Enemy(rect,StateFor(enemy),enemy.Warning,enemy.kind==3);DrawnEnemies++;}}
        void OnDestroy(){states.Clear();occupied.Clear();}
    }
}
