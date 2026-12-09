using System;
using System.Linq;
using DungeoHero;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class VillageChecks2D {
    const string Key="VillageCheckPhase";
    static double started,phaseAt;
    static Vector3 paused;
    static VillageChecks2D(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    public static void Run(){
        SessionState.SetBool("DungeoVillageChecksOnly",true);
        VillageSetup2D.Create();
        if(System.IO.File.Exists("Assets/Dungeo2D/Art/Village/EastStreet-panorama.png"))WorldUpgrade031.Apply();
        if(System.IO.File.Exists("Assets/Dungeo2D/Art/BanditsDetailed/LightBanditDetailed.png")){VisualPolish032.Apply();VisualPolish032.ValidatePoses();}
        if(System.IO.File.Exists("Assets/Dungeo2D/Art/HeroDetailed/HeroActionsA.png")){HeroPolish033.Apply();HeroPolish033.Validate();}
        SessionState.SetInt(Key,1);EditorApplication.isPlaying=true;
    }
    static void Next(int phase){SessionState.SetInt(Key,phase);phaseAt=EditorApplication.timeSinceStartup;}
    static void Changed(PlayModeStateChange state){
        if(state==PlayModeStateChange.EnteredPlayMode)started=EditorApplication.timeSinceStartup;
        if(state==PlayModeStateChange.EnteredEditMode && SessionState.GetInt(Key,0)==10){
            SessionState.SetInt(Key,0);SessionState.SetBool("DungeoVillageChecksOnly",false);bool clean=NativeActor.dh_active_handles()==0;
            Debug.Log(clean?"DUNGEO_VILLAGE_HANDLES_RELEASED":"DUNGEO_VILLAGE_HANDLE_LEAK");EditorApplication.Exit(clean?0:9);
        }
    }
    static void Require(bool condition,string message){if(!condition)throw new Exception(message);}
    static void Place(HeroPlayer2D hero,float x){hero.Body.position=new Vector2(x,-0.052f);hero.transform.position=new Vector3(x,-0.052f,0);hero.Body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Tick(){
        int phase=SessionState.GetInt(Key,0);if(phase==0 || !EditorApplication.isPlaying)return;
        try {
            Require(EditorApplication.timeSinceStartup-started<100,"timeout");
            var game=Dungeo2DGame.Instance;if(!game || !game.Hero || game.Hero.Data==null)return;
            Require(game.State!=Dungeo2DGame.GameState.Error && game.State!=Dungeo2DGame.GameState.Lost,"game failed");
            var hero=game.Hero;
            if(phase==1){
                Require(game.Village && game.Enemies.Length==0 && NativeActor.dh_active_handles()==1,"village initial state");
                game.PreviewInput=true;game.Begin();
                hero.Data.Damage(50);
                var well=UnityEngine.Object.FindObjectsByType<VillagePoint2D>(FindObjectsSortMode.None).First(p=>p.activity==VillagePoint2D.Activity.Well);
                well.Use(hero);Require(hero.Data.Stats.Health==50,"remote well interaction must be ignored");
                Place(hero,well.transform.position.x);well.Use(hero);Require(hero.Data.Stats.Health==100,"well healing");
                var gate=UnityEngine.Object.FindObjectsByType<VillagePoint2D>(FindObjectsSortMode.None).First(p=>p.activity==VillagePoint2D.Activity.Dungeon);
                gate.Use(hero);Require(game.Village,"remote gate interaction must be ignored");
                Place(hero,6.4f);game.TogglePause();paused=hero.transform.position;Next(2);
                Debug.Log("DUNGEO_VILLAGE_WELL_AND_RANGE_PASSED");
            }else if(phase==2 && EditorApplication.timeSinceStartup-phaseAt>0.25){
                Require(game.State==Dungeo2DGame.GameState.Paused && Vector3.Distance(paused,hero.transform.position)<0.01f,"village pause");
                game.TogglePause();game.PreviewInput=false;game.TestInput=true;Next(3);
            }else if(phase==3 && EditorApplication.timeSinceStartup-phaseAt>0.5){
                Require(hero.transform.position.x>7.4f && hero.Grounded,"village walking");
                game.TestInput=false;game.PreviewInput=true;hero.Tick(0,true,false,false);Next(4);
                Debug.Log("DUNGEO_VILLAGE_MOVEMENT_PAUSE_PASSED");
            }else if(phase==4 && EditorApplication.timeSinceStartup-phaseAt>0.2){
                Require(hero.transform.position.y>0.4f,"village jump");Next(5);
            }else if(phase==5 && EditorApplication.timeSinceStartup-phaseAt>0.9){
                var dummy=UnityEngine.Object.FindFirstObjectByType<TrainingDummy2D>();
                Require(hero.Grounded,"village landing");Place(hero,dummy.transform.position.x-1.25f);hero.Tick(1,false,true,false);Next(6);
            }else if(phase==6 && EditorApplication.timeSinceStartup-phaseAt>0.4){
                var dummy=UnityEngine.Object.FindFirstObjectByType<TrainingDummy2D>();
                Require(dummy.Hits==1 && hero.Data.Stats.Health==100 && hero.Data.Stats.Experience==0,"training hit");
                Debug.Log("DUNGEO_VILLAGE_JUMP_TRAINING_PASSED");game.Restart();Next(7);
            }else if(phase==7 && game.State==Dungeo2DGame.GameState.Title){
                Require(game.Village && NativeActor.dh_active_handles()==1,"village restart");
                game.PreviewInput=true;game.Begin();
                var gate=UnityEngine.Object.FindObjectsByType<VillagePoint2D>(FindObjectsSortMode.None).First(p=>p.activity==VillagePoint2D.Activity.Dungeon);
                Place(hero,gate.transform.position.x);gate.Use(hero);Next(8);Debug.Log("DUNGEO_VILLAGE_RESTART_PASSED");
            }else if(phase==8 && !game.Village && game.State==Dungeo2DGame.GameState.Playing){
                Require(NativeActor.dh_active_handles()==4 && hero.Data.Stats.Health==100,"dungeon transition");
                game.TestInput=true;Next(9);Debug.Log("DUNGEO_VILLAGE_DUNGEON_TRANSITION_PASSED");
            }else if(phase==9 && game.State==Dungeo2DGame.GameState.Won){
                Require(game.Relics==3 && game.LivingEnemies==0 && hero.Data.Stats.Level==1 && hero.Data.Stats.Experience==0,"dungeon regression");
                Debug.Log("DUNGEO_VILLAGE_DUNGEON_PLAYTHROUGH_PASSED");game.ReturnToVillage();Next(11);
            }else if(phase==11 && game.Village && game.State==Dungeo2DGame.GameState.Title){
                Require(NativeActor.dh_active_handles()==1,"return village handles");Debug.Log("DUNGEO_VILLAGE_RETURN_PASSED");Next(10);EditorApplication.isPlaying=false;
            }
        }catch(Exception e){Debug.LogError("DUNGEO_VILLAGE_CHECK_FAILED "+e);SessionState.SetInt(Key,0);SessionState.SetBool("DungeoVillageChecksOnly",false);EditorApplication.Exit(9);}
    }
}
