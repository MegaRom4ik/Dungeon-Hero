using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DungeoHero;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
[InitializeOnLoad]
public static class MonsterChecks200 {
    const string Key="Monster200Checks";static readonly Stack<IEnumerator> steps=new Stack<IEnumerator>();static Dungeo2DGame game;
    static MonsterChecks200(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    static void Require(bool ok,string reason){if(!ok)throw new Exception(reason);}
    public static void Run(){if(!Application.isBatchMode)throw new Exception("Separate batch project required");foreach(string k in new[]{"DungeoStartField","DungeoStartDungeon","DungeoStartThrone","DungeoStartCastle","DungeoStartDark","DungeoStartLightForest","DungeoStartForest"})SessionState.SetBool(k,false);SessionState.SetBool("DungeoStartSwamp",true);SessionState.SetInt(Key,1);SessionState.SetFloat(Key+"Deadline",(float)EditorApplication.timeSinceStartup+70);EditorSceneManager.OpenScene(SwampMarshSetup070.ScenePath);Dungeo2DSetup.SetPlayScene();EditorApplication.isPlaying=true;}
    static void Tick(){if(SessionState.GetInt(Key,0)!=1)return;try{if(EditorApplication.timeSinceStartup>SessionState.GetFloat(Key+"Deadline",0))throw new Exception("Monster check timed out");if(!EditorApplication.isPlaying||!Dungeo2DGame.Instance)return;if(steps.Count==0)steps.Push(Check());for(int i=0;i<20&&steps.Count>0;i++){var e=steps.Peek();if(!e.MoveNext()){steps.Pop();if(steps.Count==0){SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;return;}continue;}if(e.Current is IEnumerator nested){steps.Push(nested);continue;}return;}}catch(Exception e){Debug.LogException(e);SessionState.SetInt(Key,4);if(EditorApplication.isPlaying)EditorApplication.isPlaying=false;else EditorApplication.Exit(9);}}
    static IEnumerator Wait(float t){float until=Time.time+t;while(Time.time<until)yield return null;}
    static void Place(ActorBody2D actor,float x){actor.Body.position=new Vector2(x,-.052f);actor.transform.position=new Vector3(x,-.052f,0);actor.Body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Validate(EnemyGuard2D e,int hp,int damage){var stats=e.Data.Stats;Require(stats.MaxHealth==hp&&stats.Health==hp&&stats.Damage==damage,"Wrong native monster stats "+e.name);var art=e.GetComponent<SwampCreatureArtwork2D>();float height=MonsterUpgrade200.OpaqueHeight(art.poses[0])*art.artworkScale*Mathf.Abs(e.transform.lossyScale.y);Require(Mathf.Abs(height-2.184f)<.002f,"Visual size is not +30% "+height);Require(e.HealthBarHeight>height&&art.poses.Length==4,"Health bar or poses invalid");}
    static IEnumerator Check(){yield return null;game=Dungeo2DGame.Instance;Require(game.Swamp&&game.State!=Dungeo2DGame.GameState.Error,"Swamp initialization failed");game.enabled=false;game.PreviewInput=true;while(game.Swamp.DialogueOpen)game.Swamp.AdvanceDialogue();game.Swamp.enabled=false;game.Begin();foreach(var e in game.Enemies)e.SetSimulation(false);Require(game.Enemies.Count(e=>e.kind==5)==5&&game.Enemies.Count(e=>e.kind==6)==5,"Swamp profile counts wrong");foreach(var e in game.Enemies)Validate(e,e.kind==5?65:91,e.kind==5?7:9);
        var originalDifficulty=GameMenu240.Difficulty;
        try{
            foreach(var difficulty in new[]{GameDifficulty240.Easy,GameDifficulty240.Normal,GameDifficulty240.Hard}){
                GameMenu240.Instance.Preferences.Difficulty=difficulty;
                foreach(int kind in new[]{5,6}){
                    var enemy=game.Enemies.First(e=>e.kind==kind);
                    int expected=difficulty==GameDifficulty240.Hard?40:difficulty==GameDifficulty240.Normal?20:DifficultyRules250.Current.Damage(kind==5?7:9);
                    yield return CheckStrike(enemy,expected);
                }
            }
        }finally{GameMenu240.Instance.Preferences.Difficulty=originalDifficulty;}
        var victim=game.Enemies.First(e=>e.kind==5);int health=game.Hero.Data.Stats.Health;victim.Data.Damage(victim.Data.Stats.Health-1);Require(game.Hero.Data.Strike(victim.Data)==1&&game.Hero.Data.Stats.Experience==0&&game.Hero.Data.Stats.Health==health,"Kill changed hero experience or health");victim.Hit(1);
        SceneManager.LoadScene("DarkForest2D");while(!Dungeo2DGame.Instance||!Dungeo2DGame.Instance.DarkForest)yield return null;yield return null;game=Dungeo2DGame.Instance;Require(game.State!=Dungeo2DGame.GameState.Error,"Dark forest initialization failed");Require(game.Enemies.Count(e=>e.kind==7)==5,"Missing empowered golems");foreach(var e in game.Enemies.Where(e=>e.kind==7))Validate(e,91,9);foreach(var e in game.Enemies.Where(e=>e.swampArchetype==EnemyGuard2D.SwampArchetype.ThornWraith))Require(e.kind==1&&e.Data.Stats.MaxHealth==50&&e.Data.Stats.Damage==5,"Unrequested wraith changed");var bronn=game.Enemies.First(e=>e.Boss);Require(bronn.kind==4&&bronn.Data.Stats.MaxHealth==360&&bronn.Data.Stats.Damage==14,"Bronn changed");
        SceneManager.LoadScene("CastleCourtyard2D");while(!Dungeo2DGame.Instance||!Dungeo2DGame.Instance.Castle)yield return null;yield return null;game=Dungeo2DGame.Instance;Require(game.Enemies.All(e=>e.kind==1||e.kind==2)&&game.Enemies.First(e=>e.kind==2).Data.Stats.MaxHealth==70,"Human halberdiers strengthened by archetype alias");Debug.Log("DUNGEO_MONSTER200_PASSED swamp=10 golems=5 size=1.30 native_stats=true actual_ai_damage=true fixed_hero_stats=true no_heal=true wraith_and_bronn_and_humans_unchanged=true");}
    static IEnumerator CheckStrike(EnemyGuard2D enemy,int expected){
        while(game.Hero.Data.Stats.Health<game.Hero.Data.Stats.MaxHealth)game.Hero.Data.Rest();
        // Keep the actors in sword range while the AI executes its actual attack.
        enemy.SetSimulation(false);
        game.Hero.SetSimulation(false);
        Place(enemy,40);
        Place(game.Hero,39);
        yield return Wait(.15f);
        int health=game.Hero.Data.Stats.Health;
        float deadline=Time.time+3;
        while(game.Hero.Data.Stats.Health==health&&Time.time<deadline){
            enemy.Tick(game.Hero);
            yield return null;
        }
        int damage=health-game.Hero.Data.Stats.Health;
        Require(damage==expected,$"{enemy.name} on {GameMenu240.Difficulty} dealt {damage}, expected {expected}");
        Place(game.Hero,20);
        yield return Wait(enemy.Recovery+.35f);
    }
    static void Changed(PlayModeStateChange s){if(s!=PlayModeStateChange.EnteredEditMode)return;int result=SessionState.GetInt(Key,0);if(result!=3&&result!=4)return;bool clean=NativeActor.dh_active_handles()==0;Debug.Log("DUNGEO_MONSTER200_NATIVE_CLEANUP "+clean);SessionState.SetInt(Key,0);EditorApplication.Exit(result==3&&clean?0:9);}
}
