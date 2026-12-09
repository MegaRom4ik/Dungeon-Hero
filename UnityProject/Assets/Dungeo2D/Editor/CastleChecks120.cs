using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DungeoHero;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
[InitializeOnLoad]
public static class CastleChecks120 {
    const string Key="Castle120Checks";static readonly Stack<IEnumerator> steps=new Stack<IEnumerator>();static Dungeo2DGame game;static CastleChapter2D chapter;
    static CastleChecks120(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    public static void Run(){if(!Application.isBatchMode)throw new Exception("Separate batch project only");Unit();SessionState.SetInt(Key,1);SessionState.SetFloat(Key+"Deadline",(float)EditorApplication.timeSinceStartup+150);SessionState.SetBool("DungeoStartDark",false);SessionState.SetBool("DungeoStartSwamp",false);SessionState.SetBool("DungeoStartLightForest",false);SessionState.SetBool("DungeoStartForest",false);SessionState.SetBool("DungeoStartField",false);SessionState.SetBool("DungeoStartDungeon",false);SessionState.SetBool("DungeoStartThrone",false);SessionState.SetBool("DungeoStartCastle",true);EditorSceneManager.OpenScene(CastleSetup120.ScenePath);Dungeo2DSetup.SetPlayScene();EditorApplication.isPlaying=true;}
    static void Require(bool value,string reason){if(!value)throw new Exception(reason);}
    static void Unit(){var p=new HeraldicPuzzle120();Require(!p.Solved&&p.Symbol(-1)==-1&&!p.Rotate(-1)&&!p.Rotate(3),"Puzzle invalid input");p.Rotate(2);p.Rotate(0);p.Rotate(1);p.Rotate(1);Require(!p.Solved,"Wrong emblem order accepted");p.Rotate(2);p.Rotate(2);Require(p.Solved&&p.Symbol(0)==1&&p.Symbol(1)==2&&p.Symbol(2)==0,"Correct emblem order rejected");Require(!p.Rotate(0)&&p.Symbol(0)==1,"Solved puzzle changed");Require(!new HeraldicPuzzle120().Solved,"Fresh puzzle not reset");Debug.Log("DUNGEO_CASTLE120_PUZZLE_UNITS_PASSED");}
    static void Tick(){if(SessionState.GetInt(Key,0)!=1)return;try{if(EditorApplication.timeSinceStartup>SessionState.GetFloat(Key+"Deadline",0))throw new Exception("Castle check timeout");if(!EditorApplication.isPlaying||!Dungeo2DGame.Instance)return;if(steps.Count==0)steps.Push(Check());for(int i=0;i<20&&steps.Count>0;i++){var top=steps.Peek();if(!top.MoveNext()){steps.Pop();if(steps.Count==0){SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;return;}continue;}if(top.Current is IEnumerator nested){steps.Push(nested);continue;}return;}}catch(Exception e){Debug.LogException(e);SessionState.SetInt(Key,4);if(EditorApplication.isPlaying)EditorApplication.isPlaying=false;else EditorApplication.Exit(9);}}
    static IEnumerator Wait(float s){float until=Time.time+s;while(Time.time<until)yield return null;}
    static void Place(float x,float y=-.052f){game.Hero.Body.position=new Vector2(x,y);game.Hero.transform.position=new Vector3(x,y,0);game.Hero.Body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Close(){int n=0;while(chapter.DialogueOpen&&n++<30)chapter.AdvanceDialogue();Require(!chapter.DialogueOpen,"Dialogue did not close");}
    static CastlePoint2D Point(CastlePoint2D.Kind kind)=>chapter.Points.First(p=>p.kind==kind);
    static void Use(CastlePoint2D p){Place(p.transform.position.x,p.transform.position.y-.65f);Require(chapter.Interact(p),"Interaction rejected: "+p.caption);Close();}
    static IEnumerator Wave(int number){float[] starts={27,116,224,296};Place(starts[number-1]);yield return Wait(.09f);Require(chapter.EngagedWaves==number&&chapter.DialogueOpen,"Wave activation failed "+number);Close();var guards=game.Enemies.Skip(number-1).Take(1).ToArray();foreach(var e in guards){Require(chapter.CanFight(e),"Guard not awake");while(e.Alive)game.Hero.Data.Strike(e.Data);e.Hit(1);}yield return Wait(.09f);Close();Require(chapter.ClearedWaves==number,"Wave not cleared");}
    static IEnumerator Check(){
        yield return null;game=Dungeo2DGame.Instance;chapter=game.Castle;Require(chapter&&game.State!=Dungeo2DGame.GameState.Error,"Castle initialization failed");game.enabled=false;game.PreviewInput=true;chapter.Automated=true;Close();Require(game.Enemies.Length==4&&NativeActor.dh_active_handles()==5,"Guard/native count");foreach(var e in game.Enemies){var art=e.GetComponent<SwampCreatureArtwork2D>();Require(art&&Mathf.Abs(art.poses[0].bounds.size.y*art.artworkScale*e.transform.lossyScale.y-HumanProportions2D.StandingHeight*1.10f)<.001f,"Warriors must be ten percent taller than hero");Require(!e.GetComponent<BanditDetailRenderer2D>(),"Old bandit artwork still attached");}Require(Mathf.Abs(Camera.main.orthographicSize-4.1f)<.01f,"Street camera scale changed");Require(!chapter.PointAvailable(Point(CastlePoint2D.Kind.SecretDoor))&&!chapter.PointAvailable(Point(CastlePoint2D.Kind.SecretLetter)),"Secret offered too early");
        var secret=Point(CastlePoint2D.Kind.SecretLetter);Place(secret.transform.position.x);Require(!chapter.Interact(secret),"Loot accepted remotely or before puzzle");Place(10);
        yield return Wave(1);
        var gate=chapter.pressureGate;
        Place(89);game.Hero.Tick(0,false,false,false);
        yield return Wait(1);
        Require(gate.Open&&Mathf.Abs(gate.Remaining-3f)<.05f,"Pressure gate did not open with a three-second timer");
        Place(86);
        yield return Wait(2.8f);
        Require(gate.Open&&gate.Remaining>0,"Pressure gate closed before three seconds");
        yield return Wait(.4f);
        Require(!gate.Open&&gate.barrier.enabled&&gate.Remaining==0,"Pressure gate failed to close after three seconds");
        Place(89);
        yield return Wait(1);
        int hp=game.Hero.Data.Stats.Health;float until=Time.time+2.5f;
        while(Time.time<until&&game.Hero.transform.position.x<101){game.Hero.Tick(1,false,false,false);yield return null;}
        game.Hero.Tick(0,false,false,false);
        Require(game.Hero.transform.position.x>99&&game.Hero.Data.Stats.Health==hp,"Physical timed gate crossing failed");
        Place(98);yield return Wait(3.1f);
        Require(gate.Open&&gate.Remaining==0,"Gate closed onto hero or extended the visible timer");
        Place(110);yield return Wait(1.4f);
        Require(!gate.Open,"Timed gate did not close after leaving");
        yield return Wave(2);Place(146);Use(Point(CastlePoint2D.Kind.Winch));Place(130);Require(!chapter.drawbridge.TrySword(game.Hero),"Distant sword cut rope");Place(146);
        for(int i=0;i<3;i++){yield return Wait(.55f);game.Hero.Tick(.01f,false,true,false);yield return Wait(.2f);game.Hero.Tick(0,false,false,false);Require(chapter.drawbridge.Hits==i+1,"Sword fastening hit failed "+i);}
        Require(chapter.drawbridge.Moving&&!chapter.drawbridge.crossing.enabled,"Bridge crossing enabled before lowering");game.TogglePause();var angle=chapter.drawbridge.span.rotation;double stop=EditorApplication.timeSinceStartup+.25;while(EditorApplication.timeSinceStartup<stop)yield return null;Require(chapter.drawbridge.span.rotation==angle,"Bridge moved during pause");game.TogglePause();yield return Wait(1.5f);Require(chapter.drawbridge.Lowered&&chapter.drawbridge.crossing.enabled,"Drawbridge failed to lower");
        Place(149);until=Time.time+3.5f;hp=game.Hero.Data.Stats.Health;while(Time.time<until&&game.Hero.transform.position.x<162){game.Hero.Tick(1,false,false,false);Require(game.Hero.transform.position.y>-.5f,"Fell through lowered bridge");yield return null;}game.Hero.Tick(0,false,false,false);Require(game.Hero.transform.position.x>160&&game.Hero.Data.Stats.Health==hp,"Physical drawbridge crossing failed");
        Place(174);int handles=NativeActor.dh_active_handles();Require(chapter.Interact(Point(CastlePoint2D.Kind.SecretDoor))&&chapter.InSecretRoom,"Study entry failed");Close();var interior=GameObject.Find("Separate secret study interior").GetComponent<SpriteRenderer>();Require(Mathf.Abs(interior.transform.lossyScale.x-interior.transform.lossyScale.y)<.0001f,"Study image is stretched");Require(Mathf.Abs(Camera.main.orthographicSize-4.1f)<.01f,"Study camera scale changed");yield return Wait(.2f);Require(game.Hero.Body.position.y>-.1f,"Study entry intersects wall or floor");Use(Point(CastlePoint2D.Kind.ReturnDoor));Require(!chapter.InSecretRoom&&!chapter.Puzzle.Solved,"Unsolved room trapped player");Require(chapter.Interact(Point(CastlePoint2D.Kind.SecretDoor)),"Reentry before solving failed");Close();Require(!chapter.PointAvailable(secret)&&!secret.signal.enabled,"Secret letter visible before solve");foreach(var e in game.Enemies)Require(!e.Body.simulated,"Courtyard guard active inside study");var clue=Point(CastlePoint2D.Kind.PuzzleClue);
        Require(clue.signal&&clue.signal.enabled&&Mathf.Abs(clue.signal.transform.position.x-chapter.dials[1].transform.position.x)<.01f,"Visible study clue missing under the seals");
        Place(clue.transform.position.x-.8f);yield return Wait(.1f);
        var prompt=typeof(CastleChapter2D).GetField("nearby",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
        Require(ReferenceEquals(prompt.GetValue(chapter),clue),"A dial intercepted the plaque prompt");
        Use(clue);var dials=chapter.Points.Where(p=>p.kind==CastlePoint2D.Kind.Dial).OrderBy(p=>p.slot).ToArray();
        Use(dials[0]);Use(dials[1]);Require(!chapter.Puzzle.Solved,"Partial puzzle opened niche");Use(dials[1]);Require(chapter.Puzzle.Solved&&chapter.PointAvailable(secret)&&secret.signal.enabled,"Puzzle did not reveal secret");int pots=game.Hero.Data.Stats.Potions;Use(secret);Require(chapter.SecretFound&&CampaignChoices2D.CastleSecretFound&&game.Hero.Data.Stats.Potions==Mathf.Min(8,pots+1),"Secret reward missing");Require(!chapter.Interact(secret),"Secret reward repeated");
        Use(Point(CastlePoint2D.Kind.ReturnDoor));Require(!chapter.InSecretRoom&&Mathf.Abs(game.Hero.transform.position.x-174)<.1f&&chapter.Puzzle.Solved&&chapter.drawbridge.Lowered&&NativeActor.dh_active_handles()==handles,"Return lost courtyard state");Require(chapter.Interact(Point(CastlePoint2D.Kind.SecretDoor)),"Study revisit failed");Close();Require(chapter.SecretFound&&chapter.Puzzle.Solved&&!chapter.PointAvailable(secret),"Revisit reset secret");Use(Point(CastlePoint2D.Kind.ReturnDoor));
        yield return Wave(3);yield return Wave(4);
        foreach(var p in chapter.Points.Where(p=>p.kind==CastlePoint2D.Kind.Cache||p.kind==CastlePoint2D.Kind.Camp)){Use(p);Require(p.Read&&!chapter.Interact(p),"Supplies repeated");}
        Place(320);yield return Wait(.1f);Require(chapter.ThroneRouteReady&&chapter.DialogueOpen,"Throne entry narrative absent");Close();Use(Point(CastlePoint2D.Kind.Exit));Require(!chapter.Complete,"Exit allowed before order");Use(Point(CastlePoint2D.Kind.EscapeOrder));Use(Point(CastlePoint2D.Kind.Exit));Require(chapter.Complete&&CampaignChoices2D.CastleCompleted&&!CampaignChoices2D.LordFledCastle&&!CampaignChoices2D.ThroneCompleted,"Castle ended with premature lord escape");
        var previous=game;game.Restart();while(!Dungeo2DGame.Instance||Dungeo2DGame.Instance==previous||!Dungeo2DGame.Instance.Castle||Dungeo2DGame.Instance.Castle.Points==null)yield return null;game=Dungeo2DGame.Instance;chapter=game.Castle;Require(!chapter.Puzzle.Solved&&!chapter.SecretFound&&!chapter.InSecretRoom&&!chapter.ThroneRouteReady&&!chapter.Complete&&chapter.drawbridge.Hits==0&&!CampaignChoices2D.CastleSecretFound,"Restart did not reset chapter");
        game.enabled=false;game.PreviewInput=true;chapter.Automated=true;Close();for(int wave=1;wave<=CastleChapter2D.EncounterCount;wave++)yield return Wave(wave);Place(320);yield return Wait(.1f);Close();Use(Point(CastlePoint2D.Kind.EscapeOrder));Use(Point(CastlePoint2D.Kind.Exit));Require(chapter.Complete&&!chapter.SecretFound&&!CampaignChoices2D.CastleSecretFound,"Optional secret became mandatory");
        Debug.Log("DUNGEO_CASTLE120_OPTIONAL_ROUTE_PASSED secret_skipped=true");
        Debug.Log("DUNGEO_CASTLE120_INTEGRATION_PASSED waves=4 gate_physical_crossing=true gate_safety=true sword_hits=3 bridge_pause_and_crossing=true secret_entry_return_revisit=true puzzle_reward_once=true throne_entry=true ending=true restart=true");
    }
    static void Changed(PlayModeStateChange s){if(s!=PlayModeStateChange.EnteredEditMode)return;int result=SessionState.GetInt(Key,0);if(result!=3&&result!=4)return;bool clean=NativeActor.dh_active_handles()==0;Debug.Log("DUNGEO_CASTLE120_NATIVE_CLEANUP "+clean);SessionState.SetInt(Key,0);EditorApplication.Exit(result==3&&clean?0:9);}
}
