using System;
using UnityEditor;
public static class MenuStartupRegression {
    public static void Run(){
        SessionState.SetBool("DungeoStartMainMenu240",false);
        Require(Dungeo2DSetup.ResolvePlayScene(false,PrologueSetup040.ScenePath)==MainMenuSetup240.ScenePath,"Default Play skips menu");
        SessionState.SetBool("DungeoDungeonChecksOnly",true);
        SessionState.SetBool("DungeoStartField",true);
        Require(Dungeo2DSetup.ResolvePlayScene(false,PrologueSetup040.ScenePath)==MainMenuSetup240.ScenePath,"Stale test flag skips menu");
        Require(Dungeo2DSetup.ResolvePlayScene(true,Dungeo2DSetup.ScenePath)==Dungeo2DSetup.ScenePath,"Batch override broken");
        Require(Dungeo2DSetup.ResolvePlayScene(false,MainMenuSetup240.ScenePath)==MainMenuSetup240.ScenePath,"Open menu overridden by stale flag");
        SessionState.SetBool("DungeoDungeonChecksOnly",false);SessionState.SetBool("DungeoStartField",false);
        SessionState.SetBool("DungeoStartForest",true);
        Require(Dungeo2DSetup.ResolvePlayScene(false,ForestSetup050.ScenePath)==ForestSetup050.ScenePath,"Explicit chapter debug broken");
        SessionState.SetBool("DungeoStartForest",false);
        UnityEngine.Debug.Log("MENU_STARTUP_REGRESSION_PASSED default_menu=true stale_flags_ignored=true debug_preserved=true");
        MenuChecks240.Run();
    }
    static void Require(bool value,string why){if(!value)throw new Exception(why);}
}
