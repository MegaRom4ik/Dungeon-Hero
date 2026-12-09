using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class VillageSetup2D {
    public const string ScenePath="Assets/Scenes/Village2D.unity";
    const string ArtPath="Assets/Dungeo2D/Art/Village/TikhiyBrod-panorama.png";
    [MenuItem("Dungeo Hero/2D/Открыть стартовую деревню")]
    public static void OpenVillage(){if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene(ScenePath);}
    public static void Create() {
        var importer=AssetImporter.GetAtPath(ArtPath) as TextureImporter;
        if(!importer)throw new Exception("Village panorama is missing");
        importer.textureType=TextureImporterType.Default;importer.textureShape=TextureImporterShape.Texture2D;importer.spriteImportMode=SpriteImportMode.None;
        importer.maxTextureSize=4096;importer.npotScale=TextureImporterNPOTScale.None;importer.mipmapEnabled=false;
        importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;
        var platform=importer.GetDefaultPlatformTextureSettings();platform.maxTextureSize=4096;platform.textureCompression=TextureImporterCompression.Uncompressed;
        importer.SetPlatformTextureSettings(platform);importer.SaveAndReimport();
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(ArtPath);
        if(!texture || texture.width<1024)throw new Exception("Village panorama import failed");
        Debug.Log("DUNGEO_VILLAGE_TEXTURE "+texture.width+"x"+texture.height);
        string spritePath="Assets/Dungeo2D/Art/Village/VillagePanorama32.asset";
        var panorama=AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if(!panorama){panorama=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),Vector2.zero,texture.width/32f,0,SpriteMeshType.FullRect);panorama.name="VillagePanorama";AssetDatabase.CreateAsset(panorama,spritePath);}
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        RenderSettings.fog=false;RenderSettings.skybox=null;
        var bg=new GameObject("Тихий Брод — original panoramic artwork").AddComponent<SpriteRenderer>();
        bg.sprite=panorama;bg.sortingOrder=-20;bg.transform.position=new Vector3(0,-(texture.height*212f/724f)/(texture.width/32f),3);
        int ground=LayerMask.NameToLayer("DungeoSolid2D"),actors=LayerMask.NameToLayer("DungeoActors2D");
        if(ground<0 || actors<0)throw new Exception("Dungeo 2D layers missing");
        Solid("Village path",new Vector2(16,-0.5f),new Vector2(32,1),ground);
        Solid("Village west bound",new Vector2(-0.5f,3),new Vector2(1,10),ground);
        Solid("Village east bound",new Vector2(32.5f,3),new Vector2(1,10),ground);
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Hero Knight - Pixel Art/Demo/HeroKnight.prefab");
        var hero=(GameObject)PrefabUtility.InstantiatePrefab(prefab);PrefabUtility.UnpackPrefabInstance(hero,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
        hero.name="Hero — village spawn";hero.transform.position=new Vector3(4.2667f,-0.052f,0);hero.layer=actors;
        hero.GetComponent<global::HeroKnight>().enabled=false;
        foreach(var child in hero.transform.Cast<Transform>().ToArray())UnityEngine.Object.DestroyImmediate(child.gameObject);
        var body=hero.GetComponent<Rigidbody2D>();body.gravityScale=2.5f;body.linearDamping=0;body.freezeRotation=true;
        body.interpolation=RigidbodyInterpolation2D.Interpolate;body.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
        hero.GetComponent<SpriteRenderer>().sortingOrder=10;hero.AddComponent<KnightAnimator2D>();hero.AddComponent<HeroPlayer2D>().groundMask=1<<ground;
        var camera=new GameObject("Village camera").AddComponent<Camera>();camera.tag="MainCamera";camera.orthographic=true;camera.orthographicSize=4.1f;
        camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(0.46f,0.62f,0.75f);camera.nearClipPlane=0.1f;camera.farClipPlane=30;
        camera.transform.position=new Vector3(6.56f,2.3f,-10);camera.gameObject.AddComponent<AudioListener>();
        var follow=camera.gameObject.AddComponent<SideCamera2D>();follow.target=hero.transform;follow.minX=6.56f;follow.maxX=25.44f;follow.lookAhead=1.6f;follow.height=2.3f;
        new GameObject("Village game flow").AddComponent<Dungeo2DGame>().Village=true;
        Point("Home",4.2667f,"Дом героя — осмотреться",VillagePoint2D.Activity.Home);
        Point("Well",17.2667f,"Колодец — отдохнуть и восстановить здоровье",VillagePoint2D.Activity.Well);
        Point("Training",26.7f,"Тренировочный двор — узнать управление",VillagePoint2D.Activity.Training);
        Point("Dungeon entrance",30.3333f,"Восточные ворота — отправиться в подземелье",VillagePoint2D.Activity.Dungeon);
        new GameObject("Straw dummy interaction").AddComponent<TrainingDummy2D>().transform.position=new Vector3(26.7f,0,0);
        EditorSettings.defaultBehaviorMode=EditorBehaviorMode.Mode2D;
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),ScenePath);
        SetBuildScenes();Dungeo2DSetup.SetPlayScene();AssetDatabase.SaveAssets();
        Debug.Log("DUNGEO_VILLAGE_CREATED");
    }
    public static void SetBuildScenes(){var scenes=new System.Collections.Generic.List<EditorBuildSettingsScene>();if(File.Exists(MainMenuSetup240.ScenePath))scenes.Add(new EditorBuildSettingsScene(MainMenuSetup240.ScenePath,true));if(File.Exists(PrologueSetup040.ScenePath))scenes.Add(new EditorBuildSettingsScene(PrologueSetup040.ScenePath,true));if(File.Exists(ForestSetup050.ScenePath))scenes.Add(new EditorBuildSettingsScene(ForestSetup050.ScenePath,true));if(File.Exists(LightForestSetup060.ScenePath))scenes.Add(new EditorBuildSettingsScene(LightForestSetup060.ScenePath,true));if(File.Exists(SwampMarshSetup070.ScenePath))scenes.Add(new EditorBuildSettingsScene(SwampMarshSetup070.ScenePath,true));if(File.Exists(DarkForestSetup100.ScenePath))scenes.Add(new EditorBuildSettingsScene(DarkForestSetup100.ScenePath,true));if(File.Exists(CastleSetup120.ScenePath))scenes.Add(new EditorBuildSettingsScene(CastleSetup120.ScenePath,true));if(File.Exists(ThroneSetup130.ScenePath))scenes.Add(new EditorBuildSettingsScene(ThroneSetup130.ScenePath,true));if(File.Exists(DungeonSetup160.ScenePath))scenes.Add(new EditorBuildSettingsScene(DungeonSetup160.ScenePath,true));if(File.Exists(FieldSetup170.ScenePath))scenes.Add(new EditorBuildSettingsScene(FieldSetup170.ScenePath,true));scenes.Add(new EditorBuildSettingsScene(ScenePath,true));scenes.Add(new EditorBuildSettingsScene(Dungeo2DSetup.ScenePath,true));EditorBuildSettings.scenes=scenes.ToArray();}
    static void Point(string name,float x,string caption,VillagePoint2D.Activity activity){
        var go=new GameObject(name);go.transform.position=new Vector3(x,0,0);var point=go.AddComponent<VillagePoint2D>();point.caption=caption;point.activity=activity;
    }
    static void Solid(string name,Vector2 pos,Vector2 size,int layer){var go=new GameObject(name);go.layer=layer;go.transform.position=pos;go.AddComponent<BoxCollider2D>().size=size;}
    public static void CreateAndRender(){Create();RenderPreview();}
    public static void RenderPreview() {
        EditorSceneManager.OpenScene(ScenePath);
        var camera=Camera.main;
        // Full-scene view shows the layout; the second image uses the actual gameplay camera.
        Render(camera,"Village-gameplay-preview.png");
        camera.orthographicSize=5.33333f;camera.aspect=3;camera.transform.position=new Vector3(16,2.2f,-10);
        Render(camera,"Village-panorama-preview.png",1800,600);
    }
    static void Render(Camera camera,string name,int width=1280,int height=800){
        var rt=new RenderTexture(width,height,24);camera.targetTexture=rt;camera.Render();var old=RenderTexture.active;RenderTexture.active=rt;
        var texture=new Texture2D(width,height,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,width,height),0,0);texture.Apply();
        File.WriteAllBytes(Path.GetFullPath("../"+name),texture.EncodeToPNG());
        camera.targetTexture=null;RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(texture);UnityEngine.Object.DestroyImmediate(rt);
    }
}
