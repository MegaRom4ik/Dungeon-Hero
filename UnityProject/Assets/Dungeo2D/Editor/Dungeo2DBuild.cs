using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Dungeo2DBuild {
    public static void Mac() {Build(BuildTarget.StandaloneOSX,"macOS","Dungeo Hero.app");}
    public static void Windows() {Build(BuildTarget.StandaloneWindows64,"Windows","Dungeo Hero.exe");}
    static void Build(BuildTarget target,string folder,string filename) {
        if(target==BuildTarget.StandaloneWindows64 && !File.Exists("Assets/Plugins/Windows/x86_64/dungeo_native_v5.dll"))
            throw new Exception("Windows C++ plugin is missing");
        DungeoSetup.ConfigurePlugins();
        EditorSceneManager.OpenScene(Dungeo2DSetup.ScenePath);
        Dungeo2DSetup.ValidateScene();
        if(!File.Exists(VillageSetup2D.ScenePath))throw new Exception("Create the village scene first");
        VillageSetup2D.SetBuildScenes();
        PlayerSettings.companyName="Dungeon Hero Team";PlayerSettings.productName="Dungeo Hero";
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
        PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=800;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
        PlayerSettings.runInBackground=true;
        if(target==BuildTarget.StandaloneOSX) {
            PlayerSettings.SetArchitecture(NamedBuildTarget.Standalone,2); // Intel + Apple Silicon.
            var settings=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            settings.FindProperty("macOSTargetOSVersion").stringValue="13.0";settings.ApplyModifiedPropertiesWithoutUndo();
        }
        string outputRoot=Environment.GetEnvironmentVariable("DUNGEO_BUILD_OUTPUT");
        if(string.IsNullOrEmpty(outputRoot))outputRoot=Path.GetFullPath("../Dungeo Hero builds");
        string output=Path.Combine(outputRoot,folder,filename);
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        var report=BuildPipeline.BuildPlayer(Array.ConvertAll(EditorBuildSettings.scenes,scene=>scene.path),output,target,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed: "+report.summary.result);
        Debug.Log("DUNGEO_2D_BUILD_READY "+target+" "+output+" bytes="+report.summary.totalSize);
    }
}
