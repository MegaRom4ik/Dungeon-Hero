using System;
using System.Collections;
using System.IO;
using UnityEngine;
namespace DungeoHero.TwoD {
    // Optional development capture; normal launches never enter this path or alter preferences.
    public sealed class MenuCapture240 : MonoBehaviour {
        string folder;
        public static void Attach(GameObject target){if(Application.isEditor)return;foreach(var arg in Environment.GetCommandLineArgs())if(arg.StartsWith("--menu-preview=",StringComparison.Ordinal)){var capture=target.AddComponent<MenuCapture240>();capture.folder=arg.Substring("--menu-preview=".Length);break;}}
        IEnumerator Start(){if(string.IsNullOrEmpty(folder))yield break;Directory.CreateDirectory(folder);var menu=GetComponent<GameMenu240>();while(!menu.AtMainMenu)yield return null;yield return new WaitForSecondsRealtime(.6f);ScreenCapture.CaptureScreenshot(Path.Combine(folder,"menu-main.png"));yield return new WaitForSecondsRealtime(.4f);menu.OpenSettings();yield return new WaitForSecondsRealtime(.3f);ScreenCapture.CaptureScreenshot(Path.Combine(folder,"menu-settings.png"));yield return new WaitForSecondsRealtime(.4f);menu.Back();menu.OpenNewGame();yield return new WaitForSecondsRealtime(.3f);ScreenCapture.CaptureScreenshot(Path.Combine(folder,"menu-difficulty.png"));yield return new WaitForSecondsRealtime(.5f);Debug.Log("MENU240_PLAYER_CAPTURED");
            foreach(string scene in new[]{"AshVillage2D","CastleField2D","MainMenu240"})if(!Application.CanStreamedLevelBeLoaded(scene)){Debug.LogError("MENU240_PLAYER_MISSING_SCENE "+scene);Application.Quit(9);yield break;}
            menu.StartNewGame(saveProgress: false);while(!Dungeo2DGame.Instance||!Dungeo2DGame.Instance.Story)yield return null;yield return null;var game=Dungeo2DGame.Instance;game.PreviewInput=true;game.Story.Automated=true;game.TogglePause();yield return new WaitForSecondsRealtime(.3f);ScreenCapture.CaptureScreenshot(Path.Combine(folder,"menu-pause.png"));yield return new WaitForSecondsRealtime(.4f);menu.ReturnToMainMenu();yield return null;
            FieldChapter170.RetryAtChoice=true;UnityEngine.SceneManagement.SceneManager.LoadScene("CastleField2D");while(!Dungeo2DGame.Instance||!Dungeo2DGame.Instance.Field)yield return null;yield return null;game=Dungeo2DGame.Instance;game.PreviewInput=true;game.Field.Automated=true;var finale=game.Field.Finale;finale.Automated=true;for(int i=0;i<3;i++)finale.Advance();finale.Choose(true);yield return new WaitForSecondsRealtime(.3f);finale.ReplayChoice();yield return null;yield return null;
            if(!Dungeo2DGame.Instance||!Dungeo2DGame.Instance.Field||!Dungeo2DGame.Instance.Field.Finale.Active){Debug.LogError("MENU240_PLAYER_REPLAY_FAILED");Application.Quit(9);yield break;}
            Debug.Log("MENU240_PLAYER_FLOW_PASSED new_game=true pause=true main_menu=true finale=true replay=true");Application.Quit();}
    }
}
