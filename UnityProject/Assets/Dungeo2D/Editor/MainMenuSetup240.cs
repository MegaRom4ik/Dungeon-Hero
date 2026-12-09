using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class MainMenuSetup240 {
    public const string ScenePath="Assets/Scenes/MainMenu240.unity";
    [MenuItem("Dungeo Hero/Меню/Открыть главное меню")]
    public static void Open(){if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;EditorSceneManager.OpenScene(ScenePath);EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);SessionState.SetBool("DungeoStartMainMenu240",true);}
    public static void Create(){var before=Directory.GetFiles("Assets/Scenes","*.unity").Where(p=>p!=ScenePath).ToDictionary(p=>p,File.ReadAllBytes);var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var camera=new GameObject("Menu camera").AddComponent<Camera>();camera.tag="MainCamera";camera.orthographic=true;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.02f,.03f,.05f);camera.gameObject.AddComponent<AudioListener>();var view=new GameObject("Menu panorama").AddComponent<MenuBackdrop240>();view.panorama=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Dungeo2D/Art/Field170/FieldPanorama170.png");view.doomPanorama=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Dungeo2D/Art/Prologue/AshVillage040.png");if(!view.panorama||!view.doomPanorama)throw new Exception("Menu panorama missing");EditorSceneManager.SaveScene(scene,ScenePath);VillageSetup2D.SetBuildScenes();AssetDatabase.SaveAssets();foreach(var pair in before)if(!pair.Value.SequenceEqual(File.ReadAllBytes(pair.Key)))throw new Exception("Other scene changed "+pair.Key);Debug.Log("MENU240_CREATED previous_scenes_preserved=true menu_first=true");}
    public static void Release(){Dungeo2DBuild.Mac();Dungeo2DBuild.Windows();}
}
