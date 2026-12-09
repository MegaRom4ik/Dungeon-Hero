using System;
using UnityEngine;
namespace DungeoHero.TwoD {
    // Opt-in verification for packaged players; normal launches have no test driver.
    public sealed class StandaloneSmoke2D : MonoBehaviour {
        double started;int phase;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install() {
            if(Application.isEditor || Array.IndexOf(Environment.GetCommandLineArgs(),"-dungeo-smoke-test")<0)return;
            var go=new GameObject("Standalone build verification");DontDestroyOnLoad(go);go.AddComponent<StandaloneSmoke2D>();
        }
        void Awake(){started=Time.realtimeSinceStartupAsDouble;}
        void Update() {
            if(Time.realtimeSinceStartupAsDouble-started>90){Fail("timeout");return;}
            var game=Dungeo2DGame.Instance;if(!game || !game.Hero || game.Hero.Data==null)return;
            if(game.State==Dungeo2DGame.GameState.Error || game.State==Dungeo2DGame.GameState.Lost){Fail("game state "+game.State);return;}
            if(phase==0 && game.Story){game.ReturnToVillage();return;}
            if(phase==0 && game.Village) {
                if(game.Hero.Data.Stats.Health!=100 || NativeActor.dh_active_handles()!=1){Fail("village native state");return;}
                Debug.Log("DUNGEO_STANDALONE_VILLAGE_PASSED");game.TestInput=true;game.Begin();phase=10;return;
            }
            if(phase==10) {
                if(game.Village) {
                    foreach(var point in FindObjectsByType<VillagePoint2D>(FindObjectsSortMode.None))
                        if(point.activity==VillagePoint2D.Activity.Dungeon && point.Near(game.Hero))point.Use(game.Hero);
                    return;
                }
                phase=0;Debug.Log("DUNGEO_STANDALONE_TRAVEL_PASSED");
            }
            if(phase==0) {
                if(game.Hero.Data.Stats.Health!=100 || NativeActor.dh_active_handles()!=4){Fail("initial native state");return;}
                Debug.Log("DUNGEO_STANDALONE_NATIVE_PASSED");game.TestInput=true;game.Begin();phase=1;
            }else if(phase==1 && game.State==Dungeo2DGame.GameState.Won) {
                if(game.Relics!=3 || game.LivingEnemies!=0 || game.Hero.Data.Stats.Level!=1 || game.Hero.Data.Stats.Experience!=0){Fail("victory state");return;}
                foreach(var enemy in game.Enemies){
                    var details=enemy.GetComponent<BanditDetailRenderer2D>();
                    if(details && details.SeenPoseCount<3){Fail("detailed animation did not advance: "+enemy.name);return;}
                }
                var heroDetails=game.Hero.GetComponent<HeroDetailRenderer2D>();
                if(heroDetails && heroDetails.SeenPoseCount<6){Fail("detailed hero animation did not advance");return;}
                Debug.Log("DUNGEO_STANDALONE_HERO_ANIMATION_PASSED");
                Debug.Log("DUNGEO_STANDALONE_DETAILED_ANIMATION_PASSED");
                Debug.Log("DUNGEO_STANDALONE_PLAYTHROUGH_PASSED");phase=2;game.Restart();
            }else if(phase==2 && game.State==Dungeo2DGame.GameState.Title) {
                if(game.Hero.Data.Stats.Health!=100 || game.Hero.Data.Stats.Potions!=3 || game.Relics!=0 || NativeActor.dh_active_handles()!=4){Fail("restart state");return;}
                Debug.Log("DUNGEO_STANDALONE_RESTART_PASSED");Application.Quit(0);enabled=false;
            }
        }
        void Fail(string reason){Debug.LogError("DUNGEO_STANDALONE_FAILED "+reason);Application.Quit(8);enabled=false;}
    }
}
