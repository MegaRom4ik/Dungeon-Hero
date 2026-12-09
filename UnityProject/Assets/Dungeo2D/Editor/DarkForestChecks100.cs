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
public static class DarkForestChecks100 {
    const string Key="DarkForest100Checks";
    static readonly Stack<IEnumerator> steps=new Stack<IEnumerator>();static Dungeo2DGame game;static DarkForestChapter2D chapter;static EnemyGuard2D[] guards;static DarkForestPoint2D[] points;
    static DarkForestChecks100(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    public static void Run(){if(!Application.isBatchMode)throw new Exception("Separate batch project required");SessionState.SetInt(Key,1);SessionState.SetFloat(Key+"Deadline",(float)EditorApplication.timeSinceStartup+95);SessionState.SetBool("DungeoStartField",false);SessionState.SetBool("DungeoStartDungeon",false);SessionState.SetBool("DungeoStartThrone",false);SessionState.SetBool("DungeoStartCastle",false);SessionState.SetBool("DungeoStartDark",true);SessionState.SetBool("DungeoStartSwamp",false);SessionState.SetBool("DungeoStartLightForest",false);SessionState.SetBool("DungeoStartForest",false);EditorSceneManager.OpenScene(DarkForestSetup100.ScenePath);Dungeo2DSetup.SetPlayScene();EditorApplication.isPlaying=true;}
    public static void RunNoKillHealing(){Run();SessionState.SetBool(Key+"NoHealing",true);}
    public static void RunFromSwamp(){Run();SessionState.SetBool("DungeoStartField",false);SessionState.SetBool("DungeoStartDungeon",false);SessionState.SetBool("DungeoStartThrone",false);SessionState.SetBool("DungeoStartCastle",false);SessionState.SetBool("DungeoStartDark",false);SessionState.SetBool("DungeoStartSwamp",true);SessionState.SetBool(Key+"FromSwamp",true);EditorSceneManager.OpenScene(SwampMarshSetup070.ScenePath);Dungeo2DSetup.SetPlayScene();}
    public static void RunFromPrologue(){RunFromSwamp();SessionState.SetBool("DungeoStartSwamp",false);SessionState.SetBool(Key+"FromPrologue",true);EditorSceneManager.OpenScene(PrologueSetup040.ScenePath);Dungeo2DSetup.SetPlayScene();}
    static void Require(bool ok,string text){if(!ok)throw new Exception(text);}
    static void Tick(){
        if(SessionState.GetInt(Key,0)!=1)return;
        try{
            if(EditorApplication.timeSinceStartup>SessionState.GetFloat(Key+"Deadline",0))throw new Exception("Dark forest checks timeout");
            if(!EditorApplication.isPlaying||!Dungeo2DGame.Instance)return;
            if(SessionState.GetBool(Key+"FromPrologue",false)){
                if(Dungeo2DGame.Instance.Story){Require(Dungeo2DGame.Instance.State!=Dungeo2DGame.GameState.Error&&Dungeo2DGame.Instance.Hero.Data!=null,"Prologue native startup failed");SessionState.SetBool(Key+"FromPrologue",false);Debug.Log("DUNGEO_NATIVE117_PROLOGUE_READY");UnityEngine.SceneManagement.SceneManager.LoadScene("SwampMarsh2D");return;}return;
            }
            if(SessionState.GetBool(Key+"FromSwamp",false)){
                if(Dungeo2DGame.Instance.Swamp){SessionState.SetBool(Key+"FromSwamp",false);SessionState.SetBool(Key+"AwaitDark",true);UnityEngine.SceneManagement.SceneManager.LoadScene("DarkForest2D");return;}return;
            }
            if(SessionState.GetBool(Key+"AwaitDark",false)){if(!Dungeo2DGame.Instance.DarkForest || !Dungeo2DGame.Instance.DarkForest.DialogueOpen)return;SessionState.SetBool(Key+"AwaitDark",false);Debug.Log("DUNGEO_DARK100_TRANSITION_FROM_SWAMP_READY");}
            if(steps.Count==0)steps.Push(SessionState.GetBool(Key+"NoHealing",false)?CheckNoHealing():Check());
            for(int i=0;i<20&&steps.Count>0;i++){var top=steps.Peek();if(!top.MoveNext()){steps.Pop();if(steps.Count==0){SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;return;}continue;}if(top.Current is IEnumerator nested){steps.Push(nested);continue;}return;}
        }catch(Exception e){Debug.LogException(e);SessionState.SetInt(Key,4);if(EditorApplication.isPlaying)EditorApplication.isPlaying=false;else EditorApplication.Exit(9);}
    }
    static IEnumerator Wait(float seconds){float end=Time.time+seconds;while(Time.time<end)yield return null;}
    static IEnumerator Dialogue(){int count=0;while(chapter.DialogueOpen){chapter.AdvanceDialogue();if(++count>30)throw new Exception("Dialogue did not close");yield return null;}}
    static void Place(ActorBody2D actor,float x,float y=-.052f){actor.Body.position=new Vector2(x,y);actor.transform.position=new Vector3(x,y,0);actor.Body.linearVelocity=Vector2.zero;}
    static DarkForestPoint2D Point(DarkForestPoint2D.Kind kind,float x=-1)=>points.First(p=>p.kind==kind&&(x<0||Mathf.Abs(p.transform.position.x-x)<.2f));
    static IEnumerator Use(DarkForestPoint2D point){Place(game.Hero,point.transform.position.x,point.transform.position.y-.65f);Require(chapter.Interact(point),"Interaction rejected: "+point.caption);yield return Dialogue();}
    static IEnumerator CheckNoHealing(){
        yield return null;game=Dungeo2DGame.Instance;chapter=game.DarkForest;Require(chapter&&game.State!=Dungeo2DGame.GameState.Error,"Native initialization failed");
        game.enabled=false;chapter.Automated=true;yield return Dialogue();chapter.enabled=false;
        foreach(var e in game.Enemies)e.SetSimulation(false);game.Hero.SetSimulation(false);game.Hero.Data.Damage(65);int hp=game.Hero.Data.Stats.Health;
        foreach(var enemy in game.Enemies.Where(e=>!e.Boss)){
            Place(game.Hero,10);Place(enemy,11);enemy.Data.Damage(enemy.Data.Stats.Health-1);
            yield return Wait(.55f);game.Hero.Tick(.01f,false,true,false);yield return Wait(.2f);game.Hero.Tick(0,false,false,false);
            Require(!enemy.Alive,"Fixture sword failed to kill enemy");Require(game.Hero.Data.Stats.Health==hp,"Sword kill restored player health");Place(enemy,280);
        }
        Require(game.Hero.Data.Stats.Level==1&&game.Hero.Data.Stats.Experience==0&&game.Hero.Data.Stats.MaxHealth==100&&game.Hero.Data.Stats.Damage==10,"Combat changed fixed hero stats");
        int healed=game.Hero.Data.Drink();Require(healed==40&&game.Hero.Data.Stats.Health==hp+40,"Potion healing changed");
        SessionState.SetBool(Key+"NoHealing",false);Debug.Log("DUNGEO_NO_KILL_HEALING_PASSED actual_hero_sword=true kills=10 fixed_stats=true potion_heals=true");
    }
    static IEnumerator Check(){
        yield return null;game=Dungeo2DGame.Instance;chapter=game.DarkForest;Require(chapter&&game.State!=Dungeo2DGame.GameState.Error,"Chapter/native initialization failed");game.enabled=false;game.PreviewInput=true;chapter.Automated=false;
        CampaignChoices2D.ResetKyle();Require(CampaignChoices2D.DecideKyle(true,true),"Kyle choice fixture");
        guards=game.Enemies.Where(e=>!e.Boss).OrderBy(e=>e.transform.position.x).ToArray();points=UnityEngine.Object.FindObjectsByType<DarkForestPoint2D>(FindObjectsSortMode.None);Require(guards.Length==10&&game.Enemies.Length==11,"Enemy count");
        var boss=chapter.boss;var actor=boss.GetComponent<EnemyGuard2D>();var art=boss.GetComponent<MartialBossArtwork2D>();Require(actor.Data.Stats.MaxHealth==360,"Boss must use native 360 HP profile");Require(art.moveset.attack1.Length==6&&art.moveset.attack2.Length==6&&art.moveset.detailed.Length==12,"Martial source moveset/detail registration");
        for(int i=0;i<6;i++){art.Apply("Attack1",(i+.1f)/6);Require(art.SourceFrameIndex==i,"Attack1 source frame mapping");art.Apply("Attack2",(i+.1f)/6);Require(art.SourceFrameIndex==i,"Attack2 source frame mapping");}
        yield return Dialogue();
        foreach(var kind in new[]{DarkForestPoint2D.Kind.Key,DarkForestPoint2D.Kind.Letter}){var loot=Point(kind);Place(game.Hero,loot.transform.position.x);Require(!chapter.PointAvailable(loot)&&!chapter.Interact(loot)&&!chapter.DialogueOpen,"Locked boss loot showed interaction/dialogue");}Place(game.Hero,10);
        yield return Use(Point(DarkForestPoint2D.Kind.Exit));Require(!chapter.Complete&&!CampaignChoices2D.HasCastleKey,"Early exit not blocked");Place(game.Hero,10);
        yield return Use(Point(DarkForestPoint2D.Kind.Switch,103));Require(chapter.Switches==0,"Early mechanism not blocked");Place(game.Hero,10);
        int hp=game.Hero.Data.Stats.Health;Place(game.Hero,55,-1.5f);yield return Wait(.1f);Require(game.Hero.transform.position.x<54&&game.Hero.Data.Stats.Health<hp,"Ravine rescue failed");yield return Dialogue();
        float[] starts={23,71,124,178,233};
        for(int wave=0;wave<5;wave++){
            Place(game.Hero,starts[wave]);yield return Wait(.05f);Require(chapter.EngagedWaves==wave+1,"Wave did not engage "+wave);yield return Dialogue();Require(chapter.CanFight(guards[wave*2]),"Wave simulation gating");
            if(wave<4)Require(!chapter.CanFight(guards[(wave+1)*2]),"Future wave activated too early");
            for(int i=0;i<2;i++){var enemy=guards[wave*2+i];while(enemy.Alive)game.Hero.Data.Strike(enemy.Data);enemy.Hit(1);}yield return Wait(.05f);yield return Dialogue();
            if(wave==1){yield return Use(Point(DarkForestPoint2D.Kind.Switch,103));Require(chapter.Switches==1&&!chapter.gate.Open,"First mechanism gate state");}
            if(wave==2){yield return Use(Point(DarkForestPoint2D.Kind.Switch,158));yield return Wait(1.3f);Require(chapter.gate.Open&&chapter.Switches==2,"Outpost gate failed to open");}
        }
        Require(chapter.ClearedWaves==5,"Waves not cleared");
        foreach(var p in points.Where(p=>p.kind==DarkForestPoint2D.Kind.Relic||p.kind==DarkForestPoint2D.Kind.Cache||p.kind==DarkForestPoint2D.Kind.Note||p.kind==DarkForestPoint2D.Kind.Tracks||p.kind==DarkForestPoint2D.Kind.Camp)){
            yield return Use(p);Require(p.Read,"Point read state");Require(!chapter.Interact(p),"Repeat loot granted");
        }
        Require(chapter.Relics==3,"Three convoy seals missing");
        Place(game.Hero,260);yield return Wait(.05f);Require(chapter.BossStarted&&chapter.arenaWest.enabled,"Arena entry failed");yield return Dialogue();Require(boss.Active&&chapter.CanFight(actor),"Boss not activated after dialogue");
        foreach(var kind in new[]{DarkForestPoint2D.Kind.Key,DarkForestPoint2D.Kind.Letter,DarkForestPoint2D.Kind.Exit})Require(!chapter.PointAvailable(Point(kind)),"Battle point offered unavailable interaction");
        Place(actor,275);Place(game.Hero,264);boss.Activate();float lastVelocity=0,lastPhysics=Time.fixedTime;float smoothUntil=Time.time+.8f;bool accelerated=false;
        while(Time.time<smoothUntil){boss.Tick(game.Hero);float fixedElapsed=Time.fixedTime-lastPhysics;float velocity=actor.Body.linearVelocity.x;Require(Mathf.Abs(velocity-lastVelocity)<=14f*fixedElapsed+.035f,"Approach velocity jumped instead of accelerating");if(Mathf.Abs(velocity)>.05f&&Mathf.Abs(velocity)<boss.MoveSpeed-.05f)accelerated=true;lastVelocity=velocity;lastPhysics=Time.fixedTime;yield return null;}
        Require(accelerated&&Mathf.Abs(lastVelocity)>2.2f,"Boss did not accelerate smoothly to run speed");
        int switches=0,previousPose=-1;for(int i=0;i<art.moveset.run.Length;i++){art.Apply("Run",(i+.1f)/art.moveset.run.Length);if(previousPose>=0&&previousPose!=art.DetailPose)switches++;previousPose=art.DetailPose;}Require(switches==1,"Detailed run poses still flicker every source frame");Debug.Log("DUNGEO_BRONN116_APPROACH_AND_LOOT_PASSED acceleration=true stable_run_poses=true no_locked_loot_prompt=true");
        Place(actor,270);Place(game.Hero,268.5f);boss.Tick(game.Hero);Require(boss.State==MartialBoss2D.Stage.Windup,"Boss windup missing");int expected=game.Hero.Data.Stats.Damage*60/100;Require(boss.ReceiveSword(game.Hero.Data)==expected,"Boss guard scaling");hp=game.Hero.Data.Stats.Health;Place(game.Hero,272);
        float until=Time.time+1.2f;while(Time.time<until){boss.Tick(game.Hero);yield return null;}Require(game.Hero.Data.Stats.Health==hp,"Boss hit player behind committed sweep");Require(boss.Vulnerable,"Boss did not enter punish window");expected=game.Hero.Data.Stats.Damage*160/100;Require(boss.ReceiveSword(game.Hero.Data)==expected,"Recovery punish scaling");CampaignChoices2D.ResetKyle();CampaignChoices2D.DecideKyle(false,false);Require(boss.ReceiveSword(game.Hero.Data)==expected,"Kyle choice changed fair combat damage");CampaignChoices2D.ResetKyle();CampaignChoices2D.DecideKyle(true,true);
        Place(game.Hero,actor.transform.position.x-1.5f);hp=game.Hero.Data.Stats.Health;until=Time.time+4;while(Time.time<until&&game.Hero.Data.Stats.Health==hp){boss.Tick(game.Hero);yield return null;}Require(hp-game.Hero.Data.Stats.Health==14,"Bronn frontal sword strike did not apply native damage");game.Hero.Data.Rest();
        actor.Data.Damage(actor.Data.Stats.Health-170);boss.Tick(game.Hero);Require(boss.Phase==2,"Boss phase two threshold");
        var moves=new HashSet<string>();bool jumped=false,dashed=false;until=Time.time+16;
        while(Time.time<until&&(!jumped||!dashed||!moves.Contains("Attack1")||!moves.Contains("Attack2")||!moves.Contains("Fall"))){
            if(boss.State==MartialBoss2D.Stage.Approach)Place(game.Hero,actor.transform.position.x-1.6f);
            else if(boss.State==MartialBoss2D.Stage.Windup)Place(game.Hero,actor.transform.position.x-actor.Facing*2.8f);
            boss.Tick(game.Hero);moves.Add(boss.AnimationMove);if(actor.transform.position.y>.35f)jumped=true;if(boss.Pattern==2&&Mathf.Abs(actor.Body.linearVelocity.x)>3)dashed=true;yield return null;
        }
        Require(jumped&&dashed&&moves.Contains("Attack1")&&moves.Contains("Attack2")&&moves.Contains("Fall"),"Martial phase two moves missing: "+string.Join(",",moves)+" jumped="+jumped+" dashed="+dashed);
        until=Time.time+5;while(!boss.Vulnerable&&Time.time<until){boss.Tick(game.Hero);yield return null;}Require(boss.Vulnerable,"No final recovery window");while(actor.Alive)boss.ReceiveSword(game.Hero.Data);actor.Hit(1);yield return Wait(.05f);yield return Dialogue();Require(chapter.BossDefeated&&CampaignChoices2D.BronnDefeated,"Boss victory not recorded");Require(Point(DarkForestPoint2D.Kind.Key).signal.enabled&&Point(DarkForestPoint2D.Kind.Letter).signal.enabled,"Boss loot did not appear");
        Place(game.Hero,10);Require(!chapter.Interact(Point(DarkForestPoint2D.Kind.Key)),"Remote key pickup permitted");
        yield return Use(Point(DarkForestPoint2D.Kind.Key));Require(CampaignChoices2D.HasCastleKey,"Castle key missing");yield return Use(Point(DarkForestPoint2D.Kind.Letter));Require(CampaignChoices2D.LordLetterRead,"Lord letter missing");yield return Use(Point(DarkForestPoint2D.Kind.Exit));Require(chapter.Complete,"Chapter did not complete");
        Require(CampaignChoices2D.BronnWeaknessKnown,"Kyle choice lost during chapter");
        game.Restart();yield return Wait(.2f);game=Dungeo2DGame.Instance;chapter=game.DarkForest;Require(!CampaignChoices2D.BronnDefeated&&!CampaignChoices2D.HasCastleKey&&!CampaignChoices2D.LordLetterRead&&CampaignChoices2D.BronnWeaknessKnown,"Restart failed to reset Bronn and preserve Kyle");Require(game.Enemies.Length==11&&game.Enemies.All(e=>e.Alive),"Restart did not restore enemies");
        Debug.Log("DUNGEO_DARK100_INTEGRATION_PASSED waves=5 mechanisms=2 seals=3 hazards=true boss_guard_and_punish=true boss_native_strike=true martial_combo_jump_dash=true key_letter=true restart=true");
    }
    static void Changed(PlayModeStateChange state){if(state!=PlayModeStateChange.EnteredEditMode)return;int r=SessionState.GetInt(Key,0);if(r!=3&&r!=4)return;bool clean=NativeActor.dh_active_handles()==0;Debug.Log("DUNGEO_DARK100_NATIVE_CLEANUP "+clean);SessionState.SetInt(Key,0);EditorApplication.Exit(r==3&&clean?0:9);}
}
