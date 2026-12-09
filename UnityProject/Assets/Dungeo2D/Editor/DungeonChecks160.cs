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
public static class DungeonChecks160 {
    const string Key="Dungeon160Checks";static readonly Stack<IEnumerator> stack=new Stack<IEnumerator>();static Dungeo2DGame game;static DungeonChapter160 chapter;
    static DungeonChecks160(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    static void Require(bool ok,string reason){if(!ok)throw new Exception(reason);}
    static void Units(){var p=new DungeonBellSequence160();Require(!p.Strike(-1)&&p.Count==0&&!p.Strike(3),"Invalid bell strike changed sequence");p.Strike(0);Require(p.Count==0,"Wrong first note accepted");p.Strike(2);p.Strike(0);p.Strike(2);Require(p.Count==1,"Repeated opening note did not restart melody");p.Strike(1);Require(p.Count==0,"Wrong last note did not reset");p.Strike(2);p.Strike(0);Require(p.Strike(1)&&p.Solved,"Correct melody rejected");p.Strike(0);Require(p.Solved&&p.Count==3&&!new DungeonBellSequence160().Solved,"Melody latch/reset failed");Debug.Log("DUNGEO_DUNGEON160_BELL_UNITS_PASSED");}
    public static void Run(){if(!Application.isBatchMode)throw new Exception("Separate batch project required");Units();foreach(string k in new[]{"DungeoStartForest","DungeoStartLightForest","DungeoStartSwamp","DungeoStartDark","DungeoStartCastle","DungeoStartThrone"})SessionState.SetBool(k,false);SessionState.SetBool("DungeoStartField",false);SessionState.SetBool("DungeoStartDungeon",true);SessionState.SetInt(Key,1);SessionState.SetFloat(Key+"Deadline",(float)EditorApplication.timeSinceStartup+130);EditorSceneManager.OpenScene(DungeonSetup160.ScenePath);Dungeo2DSetup.SetPlayScene();EditorApplication.isPlaying=true;}
    public static void RunFromThrone(){Run();SessionState.SetBool("DungeoStartField",false);SessionState.SetBool("DungeoStartDungeon",false);SessionState.SetBool("DungeoStartThrone",true);SessionState.SetBool(Key+"Transition",true);EditorSceneManager.OpenScene(ThroneSetup130.ScenePath);Dungeo2DSetup.SetPlayScene();}
    static void Tick(){if(SessionState.GetInt(Key,0)!=1)return;try{if(EditorApplication.timeSinceStartup>SessionState.GetFloat(Key+"Deadline",0))throw new Exception("Dungeon test timed out");if(!EditorApplication.isPlaying||!Dungeo2DGame.Instance)return;
        if(SessionState.GetBool(Key+"Transition",false)){var cut=Dungeo2DGame.Instance.Throne;if(cut&&cut.Ready){cut.HoldSkip(1.1f);Require(CampaignChoices2D.DungeonReached,"Dungeon story entry flag absent");SessionState.SetBool(Key+"Transition",false);SceneManager.LoadScene("DungeonDepths2D");Debug.Log("DUNGEO_DUNGEON160_TRANSITION_FROM_THRONE");}return;}
        if(!Dungeo2DGame.Instance.Dungeon||Dungeo2DGame.Instance.Dungeon.Points==null)return;if(stack.Count==0)stack.Push(Check());for(int i=0;i<20&&stack.Count>0;i++){var e=stack.Peek();if(!e.MoveNext()){stack.Pop();if(stack.Count==0){SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;return;}continue;}if(e.Current is IEnumerator nested){stack.Push(nested);continue;}return;}}
        catch(Exception e){Debug.LogException(e);SessionState.SetInt(Key,4);if(EditorApplication.isPlaying)EditorApplication.isPlaying=false;else EditorApplication.Exit(9);}}
    static IEnumerator Wait(float seconds){float until=Time.time+seconds;while(Time.time<until)yield return null;}
    static void Place(float x,float y=-.052f){game.Hero.Tick(0,false,false,false);game.Hero.Body.linearVelocity=Vector2.zero;game.Hero.Body.position=new Vector2(x,y);game.Hero.transform.position=new Vector3(x,y,0);Physics2D.SyncTransforms();}
    static DungeonMechanism160 Point(DungeonMechanism160.Kind kind,int slot=0)=>chapter.Points.First(p=>p.kind==kind&&p.slot==slot);
    static void Use(DungeonMechanism160 p){Place(p.transform.position.x,p.transform.position.y-.65f);Require(chapter.Use(p),"Mechanism rejected: "+p.caption);}
    static IEnumerator Jump(float target){float end=Time.time+1.3f;while(!game.Hero.Grounded&&Time.time<end)yield return null;Require(game.Hero.Grounded,"Jump starts without support x="+game.Hero.Body.position.x);float direction=Mathf.Sign(target-game.Hero.Body.position.x);game.Hero.Tick(direction,true,false,false);float start=Time.time;while(Time.time<start+1.3f){float dx=target-game.Hero.Body.position.x;game.Hero.Tick(Mathf.Abs(dx)<.1f?0:Mathf.Sign(dx),false,false,false);if(Time.time>start+.23f&&game.Hero.Grounded&&Mathf.Abs(dx)<.25f)break;yield return null;}game.Hero.Tick(0,false,false,false);Require(game.Hero.Grounded&&Mathf.Abs(game.Hero.Body.position.x-target)<.3f,"Physical jump failed target="+target+" actual="+game.Hero.Body.position);}
    static IEnumerator CheckPendulumRescue(int expectedHealth){
        var hero=game.Hero;
        var animator=hero.GetComponent<Animator>();
        var blade=UnityEngine.Object.FindObjectsByType<DungeonHazard160>(FindObjectsSortMode.None)
            .OrderByDescending(hazard=>hazard.transform.position.x).First();
        int falls=chapter.Falls;
        int checkpoint=chapter.Checkpoint;
        float checkpointX=hero.Body.position.x;

        Place(checkpointX,3);
        yield return Wait(.08f); // Let the physics step discard contacts from the checkpoint floor.
        Place(blade.blade.position.x,blade.blade.position.y-.16f);
        hero.Body.linearVelocity=Vector2.up*4;
        hero.Art.Motion(0,4,false,hero.Facing);
        // Seed the ascending pose at the impact point to make the collision deterministic.
        animator.Play("Base Layer.Jump",0,.2f);
        animator.Update(0);
        Require(!hero.Grounded,"Pendulum test must begin above the platforms");
        Require(animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Jump"),"Failed to start the jump animation");
        float deadline=Time.time+.25f;
        while(chapter.Falls==falls&&Time.time<deadline)yield return null;
        Require(chapter.Falls==falls+1&&chapter.Checkpoint==checkpoint&&
            Mathf.Abs(hero.Body.position.x-checkpointX)<.1f&&hero.Data.Stats.Health==expectedHealth,
            "Pendulum did not return the hero to the checkpoint");
        Require(animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Idle")&&!animator.IsInTransition(0),
            "Pendulum rescue retained the airborne animation");

        yield return Wait(.12f);
        Require(hero.Grounded&&Mathf.Abs(hero.Body.linearVelocity.y)<.1f,"Hero jumped again without input after rescue");
        yield return Jump(checkpointX+1);
        Debug.Log("DUNGEO_DUNGEON160_PENDULUM_RECOVERY_PASSED");
    }
    static IEnumerator Check(){yield return null;game=Dungeo2DGame.Instance;chapter=game.Dungeon;chapter.Automated=true;game.enabled=false;game.PreviewInput=true;Require(game.State==Dungeo2DGame.GameState.Playing&&game.Enemies.Length==0&&NativeActor.dh_active_handles()==1,"Dungeon initialization/actor ownership failed");Require(Mathf.Abs(Camera.main.orthographicSize-4.1f)<.001f,"Dungeon changes hero screen scale");int hp=game.Hero.Data.Stats.Health;Require(!chapter.Use(Point(DungeonMechanism160.Kind.Exit)),"Remote exit accepted");
        Place(26.8f);yield return Wait(.2f);foreach(float x in new[]{30f,33.5f,37,40.4f})yield return Jump(x);Require(chapter.Falls==0,"Entrance route caused rescue");Debug.Log("DUNGEO_DUNGEON160_PHYSICAL_JUMPS_PASSED");
        Use(Point(DungeonMechanism160.Kind.Bell,0));Require(chapter.Bells==0&&!chapter.Solved[0],"Wrong bell opened gate");Use(Point(DungeonMechanism160.Kind.Bell,2));Use(Point(DungeonMechanism160.Kind.Bell,0));Use(Point(DungeonMechanism160.Kind.Bell,1));yield return Wait(.15f);Require(chapter.Solved[0]&&chapter.gates[0].Open&&!chapter.gates[0].barrier.enabled,"Bells did not release barrier");
        var mover=UnityEngine.Object.FindObjectsByType<DungeonPlatform160>(FindObjectsSortMode.None).First(p=>p.motion==DungeonPlatform160.Motion.Horizontal&&p.transform.position.x<90);Place(mover.body.position.x,mover.body.position.y-.052f);yield return Wait(.2f);float relative=game.Hero.Body.position.x-mover.body.position.x;yield return Wait(.8f);Require(Mathf.Abs(game.Hero.Body.position.x-mover.body.position.x-relative)<.2f&&game.Hero.Grounded,"Moving platform does not carry standing hero");float ferryUntil=Time.time+6;while(mover.body.position.x<80.6f&&Time.time<ferryUntil)yield return null;yield return Jump(84);yield return Jump(87.5f);yield return Jump(91);yield return Jump(94.5f);yield return Jump(98.5f);
        Use(Point(DungeonMechanism160.Kind.Valve,1));Require(!chapter.Solved[1],"Wrong valve state opened gate");Use(Point(DungeonMechanism160.Kind.Valve,0));Use(Point(DungeonMechanism160.Kind.Valve,2));Require(!chapter.Solved[1],"Middle open channel accepted");Use(Point(DungeonMechanism160.Kind.Valve,1));Require(chapter.Solved[1],"Correct valves rejected");
        var crumble=UnityEngine.Object.FindObjectsByType<DungeonPlatform160>(FindObjectsSortMode.None).First(p=>p.motion==DungeonPlatform160.Motion.Crumble&&p.transform.position.x>130&&p.transform.position.x<135);Place(crumble.body.position.x,crumble.body.position.y-.052f);yield return Wait(.85f);Require(crumble.Fallen&&!crumble.surface.enabled,"Brittle platform did not collapse under hero");Place(162);yield return Wait(2.3f);Require(!crumble.Fallen&&crumble.surface.enabled,"Brittle platform did not recover");
        Use(Point(DungeonMechanism160.Kind.Timer));Require(Mathf.Abs(chapter.TimerRemaining-5f)<.01f,"Gate countdown is not five seconds");yield return Wait(.2f);Require(chapter.gates[2].Open,"Timed gate not open");game.TogglePause();float remaining=chapter.TimerRemaining;var moving=mover.body.position;double until=EditorApplication.timeSinceStartup+.3;while(EditorApplication.timeSinceStartup<until)yield return null;Require(Mathf.Abs(remaining-chapter.TimerRemaining)<.001f&&moving==mover.body.position,"Pause advances timers/platforms");game.TogglePause();yield return Wait(remaining+.1f);Require(!chapter.gates[2].Open&&!chapter.Solved[2],"Expired timer left gate open");Use(Point(DungeonMechanism160.Kind.Timer));
        float approachDeadline=Time.time+1;
        while(game.Hero.Body.position.x<169&&Time.time<approachDeadline){game.Hero.Tick(1,false,false,false);yield return null;}
        game.Hero.Tick(0,false,false,false);
        Require(game.Hero.Body.position.x>=169,"Hero could not reach first timed step from the lever");
        yield return Jump(171);yield return Jump(174);yield return Jump(178.5f);yield return Wait(.15f);Require(chapter.Solved[2],"Timed parkour route did not latch");
        var lift=UnityEngine.Object.FindObjectsByType<DungeonPlatform160>(FindObjectsSortMode.None).First(p=>p.motion==DungeonPlatform160.Motion.Vertical);Place(lift.body.position.x,lift.body.position.y-.052f);yield return Wait(.15f);float liftUntil=Time.time+4;while(lift.body.linearVelocity.y<.3f&&Time.time<liftUntil)yield return null;yield return Jump(193.5f);Use(Point(DungeonMechanism160.Kind.Dial,0));Use(Point(DungeonMechanism160.Kind.Dial,1));Require(!chapter.Solved[3],"Partial seals accepted");Use(Point(DungeonMechanism160.Kind.Dial,1));Require(chapter.Solved[3],"Correct seals rejected");
        Place(283);yield return Wait(.25f);int save=chapter.Checkpoint;var weight=Point(DungeonMechanism160.Kind.Weight);
        Place(weight.transform.position.x-.85f);
        Require(chapter.Use(weight),"Nearby hero could not start pickup");
        Require(chapter.WeightAnimating&&!chapter.Carrying,"Pickup skipped the weight animation");
        float move=1;bool jump=true,attack=true;chapter.AdjustInput(ref move,ref jump,ref attack);
        Require(move==0&&!jump&&!attack,"Pickup does not lock hero movement and equipment");
        yield return Wait(1.05f);
        var detail=game.Hero.GetComponent<HeroDetailRenderer2D>();
        Require(detail.VisibleSprite.name=="Carry","Carrying pose did not appear");
        move=1;jump=attack=true;chapter.AdjustInput(ref move,ref jump,ref attack);
        Require(chapter.Carrying&&!jump&&!attack&&move<1,"Heavy weight does not restrict jumping and sword use");float carryUntil=Time.time+3.5f;while(game.Hero.Body.position.x<293.3f&&Time.time<carryUntil){float slow=1;bool leap=false,sword=false;chapter.AdjustInput(ref slow,ref leap,ref sword);game.Hero.Tick(slow,leap,false,false);yield return null;}game.Hero.Tick(0,false,false,false);Require(game.Hero.Body.position.x>293,"Weight carrying route blocked");Use(Point(DungeonMechanism160.Kind.Socket));
        Require(chapter.WeightAnimating&&!chapter.WeightPlaced,"Weight was placed before lowering");
        yield return Wait(.96f);
        Require(detail.VisibleSprite.name!="Carry"&&Mathf.Abs(chapter.carriedStone.position.y-.10f)<.01f,"Held pose or weight persisted after socket placement");
        Require(chapter.WeightPlaced&&!chapter.Carrying&&!chapter.Solved[4],"Weight socket did not engage");Place(300);yield return Wait(.3f);Require(chapter.gates[4].Open,"Second plate did not release last gate");Place(311);yield return Wait(.15f);Require(chapter.SolvedCount==5,"Final gate did not latch");
        Place(313);yield return Wait(.25f);Require(chapter.Checkpoint>=6,"Checkpoint did not advance");save=chapter.Checkpoint;int falls=chapter.Falls;Place(325,-3);yield return Wait(.2f);Require(chapter.Falls==falls+1&&chapter.Checkpoint==save&&chapter.SolvedCount==5&&game.Hero.Data.Stats.Health==hp&&game.Hero.Body.position.y>-.2f,"Fall loses progress/health or misses checkpoint");
        yield return CheckPendulumRescue(hp);
        foreach(var hazard in UnityEngine.Object.FindObjectsByType<DungeonHazard160>(FindObjectsSortMode.None))hazard.enabled=false;Place(128.5f);yield return Wait(.2f);for(int i=0;i<8;i++)yield return Jump(132+i*3.5f);yield return Jump(161.2f);Place(236.8f);yield return Wait(.2f);for(int i=0;i<10;i++)yield return Jump(240+i*3.5f);yield return Jump(275);yield return Jump(278);yield return Jump(281);Require(chapter.Use(Point(DungeonMechanism160.Kind.Secret))&&chapter.SecretFound,"Optional upper parkour secret unreachable");
        int before=chapter.Falls;Place(350,-7);game.Hero.Tick(0,false,false,false);Require(chapter.Falls==before+1&&game.Hero.Alive,"Low-frame-rate fall bypassed checkpoint rescue");Use(Point(DungeonMechanism160.Kind.Exit));Require(chapter.Complete&&CampaignChoices2D.DungeonCompleted&&!game.Running&&NativeActor.dh_active_handles()==1,"Chapter completion failed");var previous=game;game.Restart();while(!Dungeo2DGame.Instance||Dungeo2DGame.Instance==previous||!Dungeo2DGame.Instance.Dungeon||Dungeo2DGame.Instance.Dungeon.Points==null)yield return null;game=Dungeo2DGame.Instance;chapter=game.Dungeon;Require(chapter.SolvedCount==0&&!chapter.WeightPlaced&&!chapter.SecretFound&&!chapter.Complete&&chapter.Checkpoint==0&&!CampaignChoices2D.DungeonCompleted,"Restart retained stale progress");Debug.Log("DUNGEO_DUNGEON160_INTEGRATION_PASSED mechanisms=5 physical_jumps=true moving_carry=true crumble_reset=true timer_pause_expiry=true weight=true checkpoints=true no_health_loss=true secret=true ending=true restart=true");
    }
    static void Changed(PlayModeStateChange state){if(state!=PlayModeStateChange.EnteredEditMode)return;int result=SessionState.GetInt(Key,0);if(result!=3&&result!=4)return;bool clean=NativeActor.dh_active_handles()==0;Debug.Log("DUNGEO_DUNGEON160_NATIVE_CLEANUP "+clean);SessionState.SetInt(Key,0);EditorApplication.Exit(result==3&&clean?0:9);}
}
