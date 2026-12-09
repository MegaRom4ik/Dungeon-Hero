using System;
using System.IO;
using DungeoHero;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class DungeoSetup {
    const string ScenePath="Assets/Scenes/AmberVault.unity";
    static Material stone, trim, dark, gold, cyan, red, metal, skin, blade, emissive, wood;
    [MenuItem("Dungeo Hero/Архив 3D/Создать или пересоздать уровень")]
    public static void CreateLevel() {
        Directory.CreateDirectory("Assets/Materials");Directory.CreateDirectory("Assets/Scenes");
        ConfigurePlugins();
        stone=Mat("Basalt",new Color(0.22f,0.27f,0.32f));trim=Mat("StoneEdges",new Color(0.39f,0.44f,0.47f));
        dark=Mat("DeepStone",new Color(0.08f,0.12f,0.18f));gold=Mat("Amber",new Color(0.85f,0.56f,0.20f));
        cyan=Mat("Turquoise",new Color(0.10f,0.54f,0.55f));red=Mat("Crimson",new Color(0.52f,0.13f,0.17f));
        metal=Mat("Armor",new Color(0.6f,0.70f,0.72f));skin=Mat("Visor",new Color(0.035f,0.07f,0.1f));
        blade=Mat("Blade",new Color(0.8f,0.84f,0.79f));wood=Mat("Wood",new Color(0.30f,0.20f,0.15f));
        emissive=Mat("Glow",new Color(0.5f,0.95f,0.91f));emissive.EnableKeyword("_EMISSION");emissive.SetColor("_EmissionColor",new Color(0.2f,0.7f,0.65f));
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        RenderSettings.ambientMode=AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=new Color(0.28f,0.35f,0.47f);
        RenderSettings.ambientEquatorColor=new Color(0.2f,0.25f,0.31f);
        RenderSettings.ambientGroundColor=new Color(0.12f,0.15f,0.21f);
        RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;
        RenderSettings.fogColor=new Color(0.035f,0.065f,0.1f);RenderSettings.fogStartDistance=24;RenderSettings.fogEndDistance=60;
        QualitySettings.shadowDistance=45;QualitySettings.antiAliasing=4;
        var level=new GameObject("LEVEL — edit platforms and decorations here");
        Ground(level.transform,-5,14);Ground(level.transform,15.5f,27.5f);Ground(level.transform,28.5f,41);
        Platform(level.transform,7,2,1);Platform(level.transform,17,2,1.25f);Platform(level.transform,29,2,1);
        for(int x=-4;x<=42;x+=3) {
            Box("Rear wall",new Vector3(x,2.7f,2.9f),new Vector3(2.95f,7,0.6f),dark,level.transform,false);
            Box("Buttress",new Vector3(x,2.4f,2.40f),new Vector3(0.55f,6,0.7f),stone,level.transform,false);
            Box("Capital",new Vector3(x,4.8f,2.2f),new Vector3(0.95f,0.3f,1),trim,level.transform,false);
            Box("Torch bracket",new Vector3(x,2.55f,1.9f),new Vector3(0.15f,0.5f,0.22f),gold,level.transform,false);
            var flame=Primitive(PrimitiveType.Sphere,"Amber lamp",new Vector3(x,2.93f,1.84f),new Vector3(0.20f,0.32f,0.20f),emissive,level.transform,false);
            if(x%2==0) {
                var light=new GameObject("Warm torchlight").AddComponent<Light>();light.transform.position=new Vector3(x,2.7f,0.6f);light.type=LightType.Point;light.range=5;light.intensity=1.7f;light.color=new Color(1,0.62f,0.25f);light.shadows=LightShadows.None;
            }
        }
        // A distant silhouette adds depth without expensive rendering features.
        for(int x=-6;x<45;x+=5) {
            Box("Distant pillar",new Vector3(x,2.5f,5),new Vector3(1,9,1),dark,level.transform,false);
            Box("High crossbeam",new Vector3(x,6.2f,4),new Vector3(5,0.6f,1),stone,level.transform,false);
        }
        foreach(float x in new[]{10f,24f,31f}) Spikes(level.transform,x);
        Relic(level.transform,new Vector3(7,1.9f,0),false);Relic(level.transform,new Vector3(17,2.15f,0),false);Relic(level.transform,new Vector3(29,1.9f,0),false);
        Relic(level.transform,new Vector3(11.3f,0.8f,0),true);Relic(level.transform,new Vector3(25.1f,0.8f,0),true);
        var gate=new GameObject("EXIT — collect all relics and defeat guards");gate.transform.SetParent(level.transform);
        Box("Left gate pillar",new Vector3(35.5f,1.8f,0.4f),new Vector3(0.65f,3.6f,1.5f),trim,gate.transform,false);
        Box("Right gate pillar",new Vector3(37.8f,1.8f,0.4f),new Vector3(0.65f,3.6f,1.5f),trim,gate.transform,false);
        Box("Lintel",new Vector3(36.65f,3.6f,0.4f),new Vector3(3.2f,0.6f,1.5f),trim,gate.transform,false);
        Box("Gate glow",new Vector3(36.65f,1.55f,1.2f),new Vector3(1.8f,3.1f,0.12f),emissive,gate.transform,false);
        for(int i=0;i<4;i++) Box("Crate",new Vector3(3+i*8,0.35f,1.25f),new Vector3(0.7f,0.7f,0.7f),wood,level.transform,false);
        var hero=Actor("Hero",new Vector3(1,0.05f,0),true,0);
        Actor("Goblin guard",new Vector3(4.5f,0.05f,0),false,1);
        Actor("Skeleton guard",new Vector3(20,0.05f,0),false,2);
        Actor("Orc guard",new Vector3(33.5f,0.05f,0),false,3);
        var sun=new GameObject("Key light").AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=1.2f;sun.color=new Color(1,0.87f,0.69f);sun.shadows=LightShadows.Soft;sun.transform.rotation=Quaternion.Euler(47,-35,0);
        var fill=new GameObject("Cool rim").AddComponent<Light>();fill.type=LightType.Directional;fill.intensity=0.7f;fill.color=new Color(0.28f,0.65f,0.85f);fill.transform.rotation=Quaternion.Euler(35,135,0);
        var cam=new GameObject("Side camera").AddComponent<Camera>();cam.tag="MainCamera";
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(0.025f,0.045f,0.075f);
        cam.orthographic=true;cam.orthographicSize=5.2f;cam.nearClipPlane=0.1f;cam.farClipPlane=85;
        cam.transform.position=new Vector3(3.5f,5.45f,-17);cam.transform.LookAt(new Vector3(5,1.65f,0));
        cam.gameObject.AddComponent<AudioListener>();cam.gameObject.AddComponent<SideCamera>().target=hero.transform;
        new GameObject("Dungeo Hero — game flow and native bridge").AddComponent<DungeoGame>();
        PlayerSettings.companyName="Dungeon Hero Team";PlayerSettings.productName="Dungeo Hero";
        PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=800;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
        PlayerSettings.runInBackground=true;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
        PlayerSettings.SetArchitecture(NamedBuildTarget.Standalone,1); // Apple Silicon build on this Mac.
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),ScenePath);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
        AssetDatabase.SaveAssets();AssetDatabase.Refresh();
        ValidateNative();
        Debug.Log("DUNGEO_SCENE_READY "+ScenePath);
    }
    [MenuItem("Dungeo Hero/Настроить C++-плагины")]
    public static void ConfigurePlugins() {
        var plugin=AssetImporter.GetAtPath("Assets/Plugins/macOS/libdungeo_native_v5.dylib") as PluginImporter;
        if(plugin) {
            plugin.SetCompatibleWithAnyPlatform(false);plugin.SetCompatibleWithEditor(true);
            plugin.SetEditorData("OS","OSX");plugin.SetEditorData("CPU","AnyCPU");
            plugin.SetCompatibleWithPlatform(BuildTarget.StandaloneOSX,true);
            plugin.SetPlatformData(BuildTarget.StandaloneOSX,"CPU","AnyCPU");plugin.SaveAndReimport();
        }
        var win=AssetImporter.GetAtPath("Assets/Plugins/Windows/x86_64/dungeo_native_v5.dll") as PluginImporter;
        if(win) {
            win.SetCompatibleWithAnyPlatform(false);win.SetCompatibleWithEditor(true);
            win.SetEditorData("OS","Windows");win.SetEditorData("CPU","x86_64");
            win.SetCompatibleWithPlatform(BuildTarget.StandaloneWindows64,true);
            win.SetPlatformData(BuildTarget.StandaloneWindows64,"CPU","x86_64");win.SaveAndReimport();
        }
    }
    [MenuItem("Dungeo Hero/Проверить Unity ↔ C++")]
    public static void ValidateNative() {
        int before=NativeActor.dh_active_handles();
        using(var hero=new NativeActor(0)) using(var goblin=new NativeActor(1)) {
            if(hero.Stats.Health!=100 || hero.Stats.Potions!=3) throw new Exception("Native initial stats failed");
            hero.Damage(50);if(hero.Drink()!=40 || hero.Stats.Health!=90) throw new Exception("Native potion failed");
            if(hero.Stats.Potions!=2) throw new Exception("Potion inventory mismatch");
            for(int i=0;i<7;i++)hero.Strike(goblin);
            if(goblin.Stats.Health!=0 || hero.Stats.Experience!=0)throw new Exception("Native combat changed hero experience");
        }
        if(NativeActor.dh_active_handles()!=before)throw new Exception("Native handles leaked");
        Debug.Log("DUNGEO_INTEROP_TEST_PASSED");
    }
    public static void CreateAndBuildMac() {CreateLevel();BuildMac();}
    [MenuItem("Dungeo Hero/Архив 3D/Собрать приложение macOS")]
    public static void BuildMac() {
        ConfigurePlugins();ValidateNative();
        string output=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Dungeo Hero macOS/Dungeo Hero.app"));
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        var result=BuildPipeline.BuildPlayer(new[]{ScenePath},output,BuildTarget.StandaloneOSX,BuildOptions.None);
        if(result.summary.result!=BuildResult.Succeeded)throw new Exception("macOS build failed: "+result.summary.result);
        Debug.Log("DUNGEO_BUILD_READY "+output);
    }
    [MenuItem("Dungeo Hero/Архив 3D/Собрать приложение Windows")]
    public static void BuildWindows() {
        if(!File.Exists("Assets/Plugins/Windows/x86_64/dungeo_native_v5.dll"))throw new Exception("First build the native plugin on Windows: python Tools/build_native.py");
        ConfigurePlugins();
        string output=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Dungeo Hero Windows/Dungeo Hero.exe"));
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        var result=BuildPipeline.BuildPlayer(new[]{ScenePath},output,BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(result.summary.result!=BuildResult.Succeeded)throw new Exception("Windows build failed");
    }
    static Material Mat(string name,Color color) {
        string path="Assets/Materials/"+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(Shader.Find("Standard"));AssetDatabase.CreateAsset(m,path);}
        m.color=color;m.SetFloat("_Glossiness",0.15f);m.SetFloat("_Metallic",name=="Armor"||name=="Blade"?0.35f:0);return m;
    }
    static GameObject Primitive(PrimitiveType type,string name,Vector3 pos,Vector3 size,Material mat,Transform parent,bool collision) {
        var go=GameObject.CreatePrimitive(type);go.name=name;go.transform.SetParent(parent,false);go.transform.localPosition=pos;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=mat;
        if(!collision)UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());return go;
    }
    static GameObject Box(string name,Vector3 pos,Vector3 size,Material mat,Transform parent,bool collision) {return Primitive(PrimitiveType.Cube,name,pos,size,mat,parent,collision);}
    static void Ground(Transform parent,float left,float right) {
        Box("Walkable floor",new Vector3((left+right)/2,-0.5f,0),new Vector3(right-left,1,3),stone,parent,true);
        for(float x=left+0.5f;x<right;x+=1)Box("Floor tile",new Vector3(x,0.005f,0),new Vector3(0.97f,0.01f,2.96f),trim,parent,false);
        Box("Gold floor inlay",new Vector3((left+right)/2,0.02f,-1.15f),new Vector3(right-left,0.02f,0.04f),gold,parent,false);
    }
    static void Platform(Transform parent,float x,float width,float height) {
        var collision=Box("Jump platform collider",new Vector3(x,height/2,0),new Vector3(width,height,1.8f),stone,parent,true);
        collision.GetComponent<Renderer>().enabled=false;
        Box("Platform body",new Vector3(x,(height-0.12f)/2,0),new Vector3(width,height-0.12f,1.8f),stone,parent,false);
        Box("Platform edge",new Vector3(x,height-0.06f,0),new Vector3(width+0.1f,0.12f,1.95f),trim,parent,false);
        Box("Platform amber inlay",new Vector3(x,height*0.5f,-0.91f),new Vector3(width*0.65f,0.1f,0.03f),gold,parent,false);
    }
    static void Spikes(Transform parent,float x) {
        var root=new GameObject("Spikes");root.transform.SetParent(parent,false);root.transform.localPosition=new Vector3(x,0,0);root.AddComponent<SpikeHazard>();
        Box("Spike bed",new Vector3(0,0.025f,0),new Vector3(1.1f,0.05f,1.4f),red,root.transform,false);
        for(int i=0;i<4;i++) {
            var spike=Box("Spike",new Vector3(-0.4f+i*0.27f,0.22f,0),new Vector3(0.11f,0.48f,0.12f),metal,root.transform,false);
            spike.transform.localRotation=Quaternion.Euler(0,0,18);
        }
    }
    static void Relic(Transform parent,Vector3 position,bool potion) {
        var root=new GameObject(potion?"Healing potion":"Amber relic");root.transform.SetParent(parent,false);root.transform.localPosition=position;root.AddComponent<Collectible>().potion=potion;
        if(potion) {
            Primitive(PrimitiveType.Cylinder,"Vial",Vector3.zero,new Vector3(0.23f,0.2f,0.23f),cyan,root.transform,false);
            Box("Cork",new Vector3(0,0.23f,0),new Vector3(0.13f,0.1f,0.13f),gold,root.transform,false);
        } else {
            var crystal=Box("Relic crystal",Vector3.zero,new Vector3(0.35f,0.45f,0.35f),gold,root.transform,false);crystal.transform.localRotation=Quaternion.Euler(0,0,35);
            Primitive(PrimitiveType.Cylinder,"Relic base",new Vector3(0,-0.35f,0),new Vector3(0.6f,0.06f,0.6f),trim,root.transform,false);
        }
    }
    static GameObject Actor(string name,Vector3 pos,bool player,int kind) {
        var root=new GameObject(name);root.layer=2;root.transform.position=pos;
        var cc=root.AddComponent<CharacterController>();cc.height=1.8f;cc.center=new Vector3(0,0.9f,0);cc.radius=0.32f;cc.stepOffset=0.2f;cc.skinWidth=0.03f;
        var mesh=new GameObject("Visual — replace with a rigged model later");mesh.transform.SetParent(root.transform,false);
        var v=mesh.AddComponent<KnightVisual>();var cloth=player?cyan:red;
        Box("Torso",new Vector3(0,1.05f,0),new Vector3(0.6f,0.65f,0.45f),metal,mesh.transform,false);
        Box("Belt",new Vector3(0,0.73f,0),new Vector3(0.66f,0.1f,0.5f),gold,mesh.transform,false);
        Box("Helmet",new Vector3(0,1.62f,0),new Vector3(0.58f,0.5f,0.52f),metal,mesh.transform,false);
        Box("Visor front",new Vector3(0,1.64f,-0.27f),new Vector3(0.43f,0.09f,0.03f),player?emissive:skin,mesh.transform,false);
        Box("Plume",new Vector3(0,1.96f,0),new Vector3(0.13f,0.25f,0.4f),cloth,mesh.transform,false);
        Box("Cape",new Vector3(0,1.05f,0.31f),new Vector3(0.7f,1.15f,0.10f),cloth,mesh.transform,false);
        v.leftLeg=new GameObject("Left leg pivot").transform;v.leftLeg.SetParent(mesh.transform,false);v.leftLeg.localPosition=new Vector3(-0.18f,0.65f,0);
        Box("Left boot",new Vector3(0,-0.32f,0),new Vector3(0.23f,0.62f,0.4f),dark,v.leftLeg,false);
        v.rightLeg=new GameObject("Right leg pivot").transform;v.rightLeg.SetParent(mesh.transform,false);v.rightLeg.localPosition=new Vector3(0.18f,0.65f,0);
        Box("Right boot",new Vector3(0,-0.32f,0),new Vector3(0.23f,0.62f,0.4f),dark,v.rightLeg,false);
        Box("Shield",new Vector3(-0.44f,1.02f,-0.05f),new Vector3(0.15f,0.58f,0.5f),cloth,mesh.transform,false);
        v.swordPivot=new GameObject("Sword pivot").transform;v.swordPivot.SetParent(mesh.transform,false);v.swordPivot.localPosition=new Vector3(0.45f,0.98f,-0.15f);
        Box("Hilt",Vector3.zero,new Vector3(0.12f,0.3f,0.12f),dark,v.swordPivot,false);
        Box("Guard",new Vector3(0,0.17f,0),new Vector3(0.4f,0.07f,0.13f),gold,v.swordPivot,false);
        Box("Sword",new Vector3(0,0.63f,0),new Vector3(0.13f,0.83f,0.07f),blade,v.swordPivot,false);
        if(player) root.AddComponent<HeroController>().visual=v;else {var e=root.AddComponent<EnemyController>();e.kind=kind;e.visual=v;}
        return root;
    }
}
