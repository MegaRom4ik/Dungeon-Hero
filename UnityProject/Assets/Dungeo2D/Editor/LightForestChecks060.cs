using System;
using DungeoHero;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
[InitializeOnLoad]
public static class LightForestChecks060 {
    const string Key="LightForest060Check";
    static LightForestChecks060(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Changed;}
    public static void Run(){SessionState.SetBool("DungeoStartField",false);SessionState.SetBool("DungeoStartDungeon",false);SessionState.SetBool("DungeoStartThrone",false);SessionState.SetBool("DungeoStartCastle",false);SessionState.SetBool("DungeoStartDark",false);if(!Application.isBatchMode)throw new Exception("Batch mode only");SessionState.SetBool("DungeoStartForest",false);SessionState.SetBool("DungeoStartLightForest",true);SessionState.SetInt(Key,1);EditorSceneManager.OpenScene(LightForestSetup060.ScenePath);Dungeo2DSetup.SetPlayScene();EditorApplication.isPlaying=true;}
    static void Tick(){if(SessionState.GetInt(Key,0)!=1 || !EditorApplication.isPlaying || !Dungeo2DGame.Instance)return;SessionState.SetInt(Key,2);var go=new GameObject("Light forest integration driver");UnityEngine.Object.DontDestroyOnLoad(go);go.AddComponent<LightForestPlaythrough060>().Configure(null,ok=>{SessionState.SetInt(Key,ok?3:4);EditorApplication.isPlaying=false;});}
    static void Changed(PlayModeStateChange state){if(state!=PlayModeStateChange.EnteredEditMode)return;int value=SessionState.GetInt(Key,0);if(value!=3 && value!=4)return;SessionState.SetInt(Key,0);SessionState.SetBool("DungeoStartLightForest",false);bool clean=NativeActor.dh_active_handles()==0;Debug.Log(clean?"DUNGEO_LIGHT_NATIVE_CLEANUP_PASSED":"DUNGEO_LIGHT_NATIVE_LEAK");EditorApplication.Exit(value==3 && clean?0:9);}
}
