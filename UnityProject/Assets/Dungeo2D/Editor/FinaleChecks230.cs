using System;
using System.Collections;
using System.Collections.Generic;
using DungeoHero;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
[InitializeOnLoad]
public static class FinaleChecks230 {
    const string Key="Finale230Checks";static IEnumerator steps;static Dungeo2DGame game;static FinaleChapter230 finale;
    static FinaleChecks230(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    public static void Run(){if(!Application.isBatchMode)throw new Exception("Batch only");VillageSetup2D.SetBuildScenes();FieldSetup170.Open();FieldChapter170.RetryAtChoice=false;SessionState.SetInt(Key,1);SessionState.SetFloat(Key+"Deadline",(float)EditorApplication.timeSinceStartup+160);EditorApplication.isPlaying=true;}
    static void Require(bool ok,string text){if(!ok)throw new Exception("FINALE230: "+text);}
    static void Tick(){if(SessionState.GetInt(Key,0)!=1)return;try{if(EditorApplication.timeSinceStartup>SessionState.GetFloat(Key+"Deadline",0))throw new Exception("Finale timeout");if(!EditorApplication.isPlaying)return;if(steps==null){if(!Dungeo2DGame.Instance)return;steps=Check();}if(!steps.MoveNext()){SessionState.SetInt(Key,3);EditorApplication.isPlaying=false;}}catch(Exception e){Debug.LogException(e);SessionState.SetInt(Key,4);if(EditorApplication.isPlaying)EditorApplication.isPlaying=false;else EditorApplication.Exit(9);}}
    static void Place(float x,float y=-.052f){game.Hero.Body.linearVelocity=Vector2.zero;game.Hero.Body.position=new Vector2(x,y);game.Hero.transform.position=new Vector3(x,y,0);Physics2D.SyncTransforms();}
    static void Setup(){game=Dungeo2DGame.Instance;game.PreviewInput=true;game.Field.Automated=true;finale=game.Field.Finale;finale.Automated=true;}
    static void Choice(){Require(finale.State==FinaleChapter230.Stage.LastWords,"Missing last words");for(int i=0;i<3;i++)Require(finale.Advance(),"Dialogue did not advance");Require(finale.State==FinaleChapter230.Stage.Choice&&!game.Running,"Choice not blocking");}
    static IEnumerator Check(){yield return null;Setup();Require(finale&&!finale.Active&&!finale.Choose(true),"Choice usable before victory");Place(38);float until=Time.time+.3f;while(Time.time<until)yield return null;for(int i=0;i<3;i++)game.Field.Advance();var lord=game.Field.boss.GetComponent<EnemyGuard2D>();lord.Data.Damage(10000);lord.Hit(1);until=Time.time+.2f;while(Time.time<until)yield return null;Place(lord.transform.position.x);Require(game.Field.TakeKey()&&CampaignChoices2D.HasCellKey,"Real key pickup not connected");Choice();Require(finale.Choose(true)&&!finale.Choose(false),"Choice not exclusive");Require(CampaignChoices2D.HasCellKey&&CampaignChoices2D.FieldCompleted,"Rescue lost key");game.TogglePause();float saved=finale.Progress;Vector3 camera=Camera.main.transform.position;double end=EditorApplication.timeSinceStartup+.25;while(EditorApplication.timeSinceStartup<end)yield return null;Require(finale.Progress==saved&&Camera.main.transform.position==camera,"Pause moved cutscene");game.TogglePause();
        Time.timeScale=3;until=Time.time+31;while(finale.State!=FinaleChapter230.Stage.Hope&&Time.time<until)yield return null;Require(finale.State==FinaleChapter230.Stage.Hope&&CampaignChoices2D.PeopleRescued&&!CampaignChoices2D.DragonEnding,"Hope did not complete automatically");Require(finale.Page==2&&game.Hero.Alive&&!game.Running,"Hope wrong end state");foreach(var r in finale.world.GetComponentsInChildren<SpriteRenderer>())if(r.name.StartsWith("Survivor "))Require(Mathf.Abs(r.bounds.size.y-HumanProportions2D.StandingHeight)<.03f,"NPC height differs from hero");ThroneSetup130.Capture(Camera.main,"Finale230-runtime-hope.png");Time.timeScale=1;
        var menu=GameMenu240.Ensure();
        double hopeStarted=Time.unscaledTimeAsDouble;
        finale.ReplayChoice();
        while(!menu.AtMainMenu&&Time.unscaledTimeAsDouble-hopeStarted<11.6)yield return null;
        double hopeReadTime=Time.unscaledTimeAsDouble-hopeStarted;
        Require(menu.AtMainMenu&&!menu.DoomMenuActive&&hopeReadTime>=9.8&&hopeReadTime<11.6,
            "Hope must return to the regular menu after 10 real seconds");
        Require(!Dungeo2DGame.Instance&&NativeActor.dh_active_handles()==0,"Hope menu left combat actors behind");
        until=Time.unscaledTime+.75f;while(Time.unscaledTime<until)yield return null;
        var hopeScore=UnityEngine.Object.FindFirstObjectByType<DungeonScore2D>();
        Require(hopeScore&&Array.Exists(hopeScore.GetComponents<AudioSource>(),
            source=>source.clip&&source.clip.name=="MenuLyric"&&source.isPlaying&&source.volume>0),"Regular menu music did not return after Hope");
        FieldChapter170.RetryAtChoice=true;
        UnityEngine.SceneManagement.SceneManager.LoadScene("CastleField2D");
        while(!Dungeo2DGame.Instance)yield return null;
        yield return null;Setup();Choice();Require(finale.Choose(false)&&!CampaignChoices2D.HasCellKey&&!CampaignChoices2D.PeopleRescued,"Dragon route did not abandon key");Time.timeScale=3;until=Time.time+15;while(!finale.InBattle&&Time.time<until)yield return null;Require(finale.InBattle&&game.Running&&game.Hero.Body.simulated,"Descent did not start combat");Time.timeScale=1;Place(FinaleWorld230.Origin+2.5f);game.Hero.Tick(.01f,false,true,false);until=Time.time+.4f;while(Time.time<until)yield return null;Require(finale.SwordHits>0&&finale.DragonHealth<999999&&finale.DragonHealth>0,"Actual sword hit did not reach dragon");
        game.TogglePause();saved=finale.BattleTime;float sky=finale.world.SkyStrength;int hp=game.Hero.Data.Stats.Health;end=EditorApplication.timeSinceStartup+.25;while(EditorApplication.timeSinceStartup<end)yield return null;Require(finale.BattleTime==saved&&finale.world.SkyStrength==sky&&game.Hero.Data.Stats.Health==hp,"Pause moved battle");game.TogglePause();Place(FinaleWorld230.Origin-4);until=Time.time+5;while(game.Hero.Data.Stats.Health==hp&&Time.time<until)yield return null;Require(game.Hero.Data.Stats.Health<hp,"Dragon breath caused no actual damage");game.Hero.Data.Rest();
        Time.timeScale=3;until=Time.time+38;while(finale.BattleTime<28&&Time.time<until&&finale.InBattle){game.Hero.Data.Rest();yield return null;}Require(finale.InBattle&&finale.world.SkyStrength>.99f&&finale.Attacks>=4,"Battle background or move sequence missing");ThroneSetup130.Capture(Camera.main,"Finale230-runtime-storm.png");until=Time.time+35;while(finale.InBattle&&Time.time<until){game.Hero.Data.Rest();yield return null;}Require(finale.State==FinaleChapter230.Stage.Defeat&&!game.Hero.Alive&&game.State!=Dungeo2DGame.GameState.Lost,"Cataclysm not inevitable or generic death shown");until=Time.time+8;while(finale.State!=FinaleChapter230.Stage.Doom&&Time.time<until)yield return null;Require(finale.State==FinaleChapter230.Stage.Doom&&CampaignChoices2D.DragonEnding&&!CampaignChoices2D.PeopleRescued&&!CampaignChoices2D.HasCellKey,"Doom outcome incorrect");Require(!finale.Choose(true),"Ending could be overwritten");
        double doomStarted=Time.unscaledTimeAsDouble;
        finale.ReplayChoice();
        while(!menu.AtMainMenu&&Time.unscaledTimeAsDouble-doomStarted<11.6)yield return null;
        double readTime=Time.unscaledTimeAsDouble-doomStarted;
        Require(menu.AtMainMenu&&menu.DoomMenuActive&&readTime>=9.8&&readTime<11.6,"Doom must return to its alternate menu after 10 real seconds");
        Require(!Dungeo2DGame.Instance&&NativeActor.dh_active_handles()==0,"Returning to the menu left combat actors behind");
        var backdrop=UnityEngine.Object.FindFirstObjectByType<MenuBackdrop240>();
        Require(backdrop&&backdrop.doomPanorama&&backdrop.doomPanorama!=backdrop.panorama,"Doom menu background is missing");
        until=Time.unscaledTime+.75f;while(Time.unscaledTime<until)yield return null;
        var score=UnityEngine.Object.FindFirstObjectByType<DungeonScore2D>();
        Require(score&&Array.Exists(score.GetComponents<AudioSource>(),
            source=>source.clip&&source.clip.name=="MenuAfterDoom"&&source.isPlaying&&source.volume>0),"Doom menu music is missing");
        menu.OpenSettings();
        Require(menu.CurrentPage==GameMenu240.Page.Settings&&menu.DoomMenuActive,"Alternate menu disabled settings");
        menu.Back();menu.OpenNewGame();
        Require(menu.StartNewGame(saveProgress: false),"Alternate menu disabled a new game");
        while(!Dungeo2DGame.Instance||!Dungeo2DGame.Instance.Story)yield return null;
        Require(!menu.DoomMenuActive&&!CampaignChoices2D.DragonEnding,"The alternate menu carried into a new game");
        Debug.Log("FINALE230_PASSED actual_key=true exclusive_choice=true hope_3_scenes=true human_scale=true pause_cutscene=true pause_battle=true sword_hits=true actual_dragon_damage=true background_crossfade=true unavoidable_defeat=true doom=true timed_hope_menu=true timed_doom_menu=true music_and_background=true new_game=true");
    }
    static void Changed(PlayModeStateChange s){if(s!=PlayModeStateChange.EnteredEditMode)return;int result=SessionState.GetInt(Key,0);if(result!=3&&result!=4)return;bool clean=NativeActor.dh_active_handles()==0;Debug.Log("FINALE230_NATIVE_CLEANUP "+clean);SessionState.SetInt(Key,0);EditorApplication.Exit(result==3&&clean?0:9);}
}
