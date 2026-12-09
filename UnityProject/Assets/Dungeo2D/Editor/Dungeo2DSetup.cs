using System;
using System.IO;
using System.Linq;
using DungeoHero;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Dungeo2DSetup {
    public const string ScenePath="Assets/Scenes/DungeoHero2D.unity";
    [InitializeOnLoadMethod]
    static void ConfigurePlayButton() {
        EditorApplication.delayCall+=SetPlayScene;
        EditorApplication.playModeStateChanged-=OnPlayModeChanged;
        EditorApplication.playModeStateChanged+=OnPlayModeChanged;
    }
    static void OnPlayModeChanged(PlayModeStateChange state) {
        if(state==PlayModeStateChange.ExitingEditMode || state==PlayModeStateChange.EnteredEditMode)SetPlayScene();
    }
    public static void SetPlayScene() {
        string start=ResolvePlayScene(Application.isBatchMode,SceneManager.GetActiveScene().path);

        var scene=AssetDatabase.LoadAssetAtPath<SceneAsset>(start);
        if(scene)EditorSceneManager.playModeStartScene=scene;
    }
    // Interactive Play starts at the menu. Batch checks retain their explicit scene overrides.
    public static string ResolvePlayScene(bool batch,string activePath) {
        string start=ScenePath;
        if(!SessionState.GetBool("DungeoDungeonChecksOnly",false))start=!SessionState.GetBool("DungeoVillageChecksOnly",false) && File.Exists(PrologueSetup040.ScenePath)?PrologueSetup040.ScenePath:File.Exists(VillageSetup2D.ScenePath)?VillageSetup2D.ScenePath:ScenePath;
        if(!SessionState.GetBool("DungeoDungeonChecksOnly",false) && !SessionState.GetBool("DungeoVillageChecksOnly",false) && SessionState.GetBool("DungeoStartForest",false) && File.Exists(ForestSetup050.ScenePath))start=ForestSetup050.ScenePath;
        if(!SessionState.GetBool("DungeoDungeonChecksOnly",false) && !SessionState.GetBool("DungeoVillageChecksOnly",false) && SessionState.GetBool("DungeoStartLightForest",false) && File.Exists(LightForestSetup060.ScenePath))start=LightForestSetup060.ScenePath;
        if(!SessionState.GetBool("DungeoDungeonChecksOnly",false) && !SessionState.GetBool("DungeoVillageChecksOnly",false) && SessionState.GetBool("DungeoStartSwamp",false) && File.Exists(SwampMarshSetup070.ScenePath))start=SwampMarshSetup070.ScenePath;
        if(!SessionState.GetBool("DungeoDungeonChecksOnly",false)&&!SessionState.GetBool("DungeoVillageChecksOnly",false)&&SessionState.GetBool("DungeoStartDark",false)&&File.Exists(DarkForestSetup100.ScenePath))start=DarkForestSetup100.ScenePath;
        if(!SessionState.GetBool("DungeoDungeonChecksOnly",false)&&!SessionState.GetBool("DungeoVillageChecksOnly",false)&&SessionState.GetBool("DungeoStartCastle",false)&&File.Exists(CastleSetup120.ScenePath))start=CastleSetup120.ScenePath;
        if(!SessionState.GetBool("DungeoDungeonChecksOnly",false)&&!SessionState.GetBool("DungeoVillageChecksOnly",false)&&SessionState.GetBool("DungeoStartThrone",false)&&File.Exists(ThroneSetup130.ScenePath))start=ThroneSetup130.ScenePath;
        if(!SessionState.GetBool("DungeoDungeonChecksOnly",false)&&!SessionState.GetBool("DungeoVillageChecksOnly",false)&&SessionState.GetBool("DungeoStartDungeon",false)&&File.Exists(DungeonSetup160.ScenePath))start=DungeonSetup160.ScenePath;
        if(!SessionState.GetBool("DungeoDungeonChecksOnly",false)&&!SessionState.GetBool("DungeoVillageChecksOnly",false)&&SessionState.GetBool("DungeoStartField",false)&&File.Exists(FieldSetup170.ScenePath))start=FieldSetup170.ScenePath;
        if(!batch&&File.Exists(MainMenuSetup240.ScenePath)) {
            start=MainMenuSetup240.ScenePath;
            string[] keys={"DungeoStartForest","DungeoStartLightForest","DungeoStartSwamp","DungeoStartDark","DungeoStartCastle","DungeoStartThrone","DungeoStartDungeon","DungeoStartField"};
            string[] paths={ForestSetup050.ScenePath,LightForestSetup060.ScenePath,SwampMarshSetup070.ScenePath,DarkForestSetup100.ScenePath,CastleSetup120.ScenePath,ThroneSetup130.ScenePath,DungeonSetup160.ScenePath,FieldSetup170.ScenePath};
            for(int i=0;i<keys.Length;i++)if(activePath==paths[i]&&SessionState.GetBool(keys[i],false))start=paths[i];
        }
        if(activePath==MainMenuSetup240.ScenePath&&File.Exists(MainMenuSetup240.ScenePath))start=MainMenuSetup240.ScenePath;
        return start;
    }
    const string Bandits="Assets/Bandits - Pixel Art/";
    const string Pack="Assets/Hero Knight - Pixel Art/";
    static Sprite white,top,middle,left,right;
    static int solid,actors;
    [MenuItem("Dungeo Hero/2D/Открыть основной уровень")]
    public static void OpenLevel() {
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        EditorSceneManager.OpenScene(ScenePath);
        if(SceneView.lastActiveSceneView)SceneView.lastActiveSceneView.in2DMode=true;
    }
    [MenuItem("Dungeo Hero/2D/Пересоздать уровень (заменяет 2D-сцену)")]
    public static void CreateWithPrompt() {
        if(!EditorUtility.DisplayDialog("Пересоздать 2D-уровень?","Изменения DungeoHero2D.unity будут заменены. Исходная 3D-сцена останется.","Пересоздать","Отмена"))return;
        if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())Create();
    }
    public static void Create() {
        if(!AssetDatabase.LoadAssetAtPath<GameObject>(Pack+"Demo/HeroKnight.prefab"))throw new Exception("Hero Knight asset is missing");
        Directory.CreateDirectory("Assets/Dungeo2D/Art");Directory.CreateDirectory("Assets/Scenes");
        solid=Layer("DungeoSolid2D");actors=Layer("DungeoActors2D");
        white=PixelSprite("Flat",false);
        var terrain=AssetDatabase.LoadAssetAtPath<Texture2D>(Pack+"Sprites/EnvironmentTiles.png");
        top=Slice(terrain,"GroundTop",new Rect(32,32,32,32));middle=Slice(terrain,"GroundBody",new Rect(32,32,32,28));
        var tiles=AssetDatabase.LoadAllAssetsAtPath(Pack+"Sprites/EnvironmentTiles.png").OfType<Sprite>().OrderBy(x=>x.name).ToArray();
        left=tiles[0];right=tiles[1];
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        EditorSettings.defaultBehaviorMode=EditorBehaviorMode.Mode2D;
        RenderSettings.fog=false;RenderSettings.skybox=null;
        var level=new GameObject("2D LEVEL — sprites and BoxCollider2D");
        RectSprite("Background",new Vector3(18,2,5),new Vector2(60,15),new Color(0.045f,0.062f,0.09f),-30,level.transform);
        for(int row=-1;row<8;row++)for(int col=-6;col<44;col+=2) {
            float x=col+(row%2==0?0:1);
            RectSprite("Stone wall",new Vector3(x,row*0.85f,4),new Vector2(1.96f,0.81f),new Color(0.065f+row*0.003f,0.086f+row*0.002f,0.117f+row*0.002f),-25,level.transform);
        }
        for(int x=-3;x<43;x+=5) {
            RectSprite("Background pillar",new Vector3(x,2.1f,3),new Vector2(0.42f,7),new Color(0.105f,0.13f,0.16f),-20,level.transform);
            RectSprite("Torch stem",new Vector3(x,2.2f,2),new Vector2(0.10f,0.45f),new Color(0.45f,0.29f,0.14f),-15,level.transform);
            RectSprite("Flame glow",new Vector3(x,2.58f,2),new Vector2(0.22f,0.31f),new Color(1,0.65f,0.24f),-14,level.transform);
            RectSprite("Flame core",new Vector3(x,2.57f,2),new Vector2(0.08f,0.22f),new Color(1,0.89f,0.52f),-13,level.transform);
        }
        Floor(level.transform,-5,14);Floor(level.transform,15.5f,27.5f);Floor(level.transform,28.5f,41);
        Platform(level.transform,7,2,0.9f);Platform(level.transform,17,2,1.0f);Platform(level.transform,29,2,0.9f);
        foreach(float x in new[]{9.6f,23.6f,30.6f})Spikes(level.transform,x);
        Pickup(level.transform,new Vector2(7,1.65f),false);Pickup(level.transform,new Vector2(17,1.75f),false);Pickup(level.transform,new Vector2(29,1.65f),false);
        Pickup(level.transform,new Vector2(11.8f,0.65f),true);Pickup(level.transform,new Vector2(25.3f,0.65f),true);
        var gate=new GameObject("Exit gate");gate.transform.SetParent(level.transform);
        RectSprite("Gate shadow",new Vector3(36.3f,1.15f,1),new Vector2(1.7f,2.3f),new Color(0.025f,0.035f,0.045f),-5,gate.transform);
        RectSprite("Gate glow",new Vector3(36.3f,1.15f,0.8f),new Vector2(1.25f,2.1f),new Color(0.17f,0.42f,0.36f),-4,gate.transform);
        for(int i=0;i<2;i++)RectSprite("Gate pillar",new Vector3(35.35f+i*1.9f,1.2f,0.5f),new Vector2(0.3f,2.4f),new Color(0.32f,0.29f,0.23f),-3,gate.transform);
        RectSprite("Gate lintel",new Vector3(36.3f,2.45f,0.5f),new Vector2(2.25f,0.25f),new Color(0.45f,0.36f,0.22f),-3,gate.transform);
        var hero=Actor("Hero — Hero Knight",new Vector2(1,-0.052f),0);
        Actor("Light bandit — scout",new Vector2(4.5f,-0.052f),1);
        Actor("Heavy bandit — guard",new Vector2(20,-0.052f),2);
        Actor("Heavy bandit — captain",new Vector2(33.5f,-0.052f),3);
        var camera=new GameObject("2D Camera").AddComponent<Camera>();camera.tag="MainCamera";
        camera.orthographic=true;camera.orthographicSize=4.166667f;camera.nearClipPlane=0.1f;camera.farClipPlane=30;
        camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(0.025f,0.035f,0.055f);
        camera.transform.position=new Vector3(5.8f,2.05f,-10);camera.transform.rotation=Quaternion.identity;
        camera.gameObject.AddComponent<AudioListener>();camera.gameObject.AddComponent<SideCamera2D>().target=hero.transform;
        new GameObject("Dungeo Hero — 2D game and C++ bridge").AddComponent<Dungeo2DGame>();
        QualitySettings.antiAliasing=0;
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),ScenePath);
        if(File.Exists(VillageSetup2D.ScenePath))VillageSetup2D.SetBuildScenes();
        else EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
        AssetDatabase.SaveAssets();AssetDatabase.Refresh();
        SetPlayScene();
        ValidateScene();
        Debug.Log("DUNGEO_2D_SCENE_CREATED "+ScenePath);
    }
    // Preserve level geometry and other scene edits while replacing only enemy instances.
    public static void UpgradeBandits() {
        EditorSceneManager.OpenScene(ScenePath);
        solid=Layer("DungeoSolid2D");actors=Layer("DungeoActors2D");
        var enemies=UnityEngine.Object.FindObjectsByType<EnemyGuard2D>(FindObjectsSortMode.None);
        foreach(var enemy in enemies) {
            var pos=(Vector2)enemy.transform.position;int kind=enemy.kind;
            var parent=enemy.transform.parent;
            UnityEngine.Object.DestroyImmediate(enemy.gameObject);
            string name=kind==1?"Light bandit — scout":kind==2?"Heavy bandit — guard":"Heavy bandit — captain";
            Actor(name,pos,kind).transform.SetParent(parent,true);
        }
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),ScenePath);
        ValidateScene();
    }
    [MenuItem("Dungeo Hero/2D/Проверить сцену и C++")]
    public static void ValidateScene() {
        var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();
        if(!hero || !hero.GetComponent<Rigidbody2D>() || !hero.GetComponent<Animator>().runtimeAnimatorController)throw new Exception("Hero/2D body/Animator is missing");
        if(hero.GetComponent<global::HeroKnight>().enabled)throw new Exception("Vendor demo input must be disabled on the gameplay instance");
        if(UnityEngine.Object.FindObjectsByType<CharacterController>(FindObjectsSortMode.None).Length!=0 || UnityEngine.Object.FindObjectsByType<Rigidbody>(FindObjectsSortMode.None).Length!=0)throw new Exception("3D movement must not remain in the 2D scene");
        if(UnityEngine.Object.FindObjectsByType<EnemyGuard2D>(FindObjectsSortMode.None).Length!=3)throw new Exception("Expected three guards");
        foreach(var enemy in UnityEngine.Object.FindObjectsByType<EnemyGuard2D>(FindObjectsSortMode.None)) {
            if(!enemy.GetComponent<KnightAnimator2D>().bandit || !enemy.GetComponent<global::Bandit>() || enemy.GetComponent<global::Bandit>().enabled)
                throw new Exception("Enemy must use the bandit animation profile with vendor input disabled");
            string controller=AssetDatabase.GetAssetPath(enemy.GetComponent<Animator>().runtimeAnimatorController);
            if(!controller.StartsWith(Bandits))throw new Exception("Enemy must use the bandit controller");
        }
        Debug.Log("DUNGEO_2D_BANDITS_SCENE_PASSED");
        var main=Camera.main;if(!main.orthographic || Quaternion.Angle(main.transform.rotation,Quaternion.identity)>0.01f)throw new Exception("Camera is not a direct 2D view");
        DungeoSetup.ValidateNative();Debug.Log("DUNGEO_2D_SCENE_TEST_PASSED");
    }
    public static void CreateAndRender() {Create();RenderPreview();}
    public static void RenderPreview() {
        EditorSceneManager.OpenScene(ScenePath);
        var camera=Camera.main;
        var rt=new RenderTexture(1280,800,24);camera.targetTexture=rt;camera.Render();
        var old=RenderTexture.active;RenderTexture.active=rt;
        var image=new Texture2D(1280,800,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,800),0,0);image.Apply();
        File.WriteAllBytes(Path.GetFullPath("../DungeoHero2D-preview.png"),image.EncodeToPNG());
        RenderTexture.active=old;camera.targetTexture=null;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);
        Debug.Log("DUNGEO_2D_PREVIEW_RENDERED");
    }
    static int Layer(string name) {
        int existing=LayerMask.NameToLayer(name);if(existing>=0)return existing;
        var settings=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layers=settings.FindProperty("layers");
        for(int i=8;i<32;i++)if(string.IsNullOrEmpty(layers.GetArrayElementAtIndex(i).stringValue)) {
            layers.GetArrayElementAtIndex(i).stringValue=name;settings.ApplyModifiedProperties();return i;
        }
        throw new Exception("No free Unity layer for "+name);
    }
    static Sprite PixelSprite(string name,bool isTriangle) {
        string path="Assets/Dungeo2D/Art/"+name+".asset";
        var saved=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(saved)return saved;
        int size=isTriangle?16:1;var tex=new Texture2D(size,size,TextureFormat.RGBA32,false);tex.name=name+"Texture";tex.filterMode=FilterMode.Point;
        for(int y=0;y<size;y++)for(int x=0;x<size;x++)tex.SetPixel(x,y,!isTriangle || Mathf.Abs(x-7.5f)<=(15-y)*0.5f?Color.white:Color.clear);
        tex.Apply();var sprite=Sprite.Create(tex,new Rect(0,0,size,size),new Vector2(0.5f,0.5f),size);sprite.name=name;
        AssetDatabase.CreateAsset(sprite,path);AssetDatabase.AddObjectToAsset(tex,path);return sprite;
    }
    static Sprite Slice(Texture2D tex,string name,Rect rect) {
        string path="Assets/Dungeo2D/Art/"+name+".asset";
        var s=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(s)return s;
        s=Sprite.Create(tex,rect,Vector2.zero,32);s.name=name;AssetDatabase.CreateAsset(s,path);return s;
    }
    static GameObject SpriteObject(string name,Vector3 pos,Sprite sprite,Color tint,int order,Transform parent) {
        var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=pos;
        var renderer=go.AddComponent<SpriteRenderer>();renderer.sprite=sprite;renderer.color=tint;renderer.sortingOrder=order;return go;
    }
    static GameObject RectSprite(string name,Vector3 pos,Vector2 size,Color tint,int order,Transform parent) {
        var go=SpriteObject(name,pos,white,tint,order,parent);go.transform.localScale=new Vector3(size.x,size.y,1);return go;
    }
    static void Solid(string name,Vector2 pos,Vector2 size,Transform parent) {
        var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=pos;go.layer=solid;go.AddComponent<BoxCollider2D>().size=size;
    }
    static void Floor(Transform parent,float start,float end) {
        Solid("2D floor collider",new Vector2((start+end)/2,-0.5f),new Vector2(end-start,1),parent);
        for(float x=start;x<end-0.001f;x+=1) {
            float width=Mathf.Min(1,end-x);
            var go=SpriteObject("Ground tile",new Vector3(x,-1,0),top,Color.white,1,parent);go.transform.localScale=new Vector3(width,1,1);
            for(int row=2;row<=4;row++){var body=SpriteObject("Rock tile",new Vector3(x,-row,0),middle,Color.white,1,parent);body.transform.localScale=new Vector3(width,32f/middle.rect.height,1);}
        }
    }
    static void Platform(Transform parent,float x,float width,float height) {
        Solid("2D raised platform",new Vector2(x,height/2),new Vector2(width,height),parent);
        for(float dx=-width/2;dx<width/2;dx++) {
            var tile=SpriteObject("Raised stone",new Vector3(x+dx,0,0),top,Color.white,2,parent);tile.transform.localScale=new Vector3(1,height,1);
        }
    }
    static void Spikes(Transform parent,float x) {
        var root=new GameObject("2D spikes");root.transform.SetParent(parent,false);root.transform.localPosition=new Vector3(x,0,0);root.AddComponent<SpikeTrap2D>();
        ForgedSpikeArtwork.Add(root.transform,root.transform.position,1.1f,4);
    }
    static void Pickup(Transform parent,Vector2 pos,bool potion) {
        var go=new GameObject(potion?"Health potion":"Amber relic");go.transform.SetParent(parent,false);go.transform.localPosition=pos;go.AddComponent<RelicPickup2D>().potion=potion;
        if(potion) {
            RectSprite("Potion",Vector3.zero,new Vector2(0.20f,0.32f),new Color(0.22f,0.72f,0.55f),5,go.transform);
            RectSprite("Cork",new Vector3(0,0.2f,0),new Vector2(0.14f,0.07f),new Color(0.65f,0.42f,0.2f),6,go.transform);
        }else {
            var crystal=RectSprite("Amber crystal",Vector3.zero,new Vector2(0.26f,0.34f),new Color(0.95f,0.66f,0.22f),5,go.transform);crystal.transform.localRotation=Quaternion.Euler(0,0,30);
            RectSprite("Highlight",new Vector3(0,0.03f,-0.1f),new Vector2(0.05f,0.18f),new Color(1,0.91f,0.58f),6,go.transform);
        }
    }
    static GameObject Actor(string name,Vector2 pos,int kind) {
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(kind==0?Pack+"Demo/HeroKnight.prefab":Bandits+"Demo/"+(kind==1?"LightBandit":"HeavyBandit")+".prefab");
        if(!prefab)throw new Exception("Missing character prefab, kind="+kind);
        var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab);go.name=name;go.transform.position=pos;go.layer=actors;
        // Override the instance only: vendor assets and their demo scene stay untouched.
        PrefabUtility.UnpackPrefabInstance(go,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
        if(kind==0)go.GetComponent<global::HeroKnight>().enabled=false;
        else go.GetComponent<global::Bandit>().enabled=false;
        foreach(Transform child in go.transform.Cast<Transform>().ToArray())UnityEngine.Object.DestroyImmediate(child.gameObject);
        var body=go.GetComponent<Rigidbody2D>();body.gravityScale=2.5f;body.linearDamping=0;body.freezeRotation=true;body.interpolation=RigidbodyInterpolation2D.Interpolate;body.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
        var collider=go.GetComponent<BoxCollider2D>();collider.sharedMaterial=AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(Pack+"Environment/Walls_noFriction.physicsMaterial2D");
        go.GetComponent<SpriteRenderer>().sortingOrder=10;var art=go.AddComponent<KnightAnimator2D>();art.bandit=kind!=0;
        if(kind!=0)go.GetComponent<SpriteRenderer>().flipX=false;
        ActorBody2D script;
        if(kind==0)script=go.AddComponent<HeroPlayer2D>();else {var enemy=go.AddComponent<EnemyGuard2D>();enemy.kind=kind;script=enemy;}
        script.groundMask=1<<solid;return go;
    }
}
