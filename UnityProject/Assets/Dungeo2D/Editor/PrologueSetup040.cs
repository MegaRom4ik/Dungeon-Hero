using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class PrologueSetup040 {
    public const string ScenePath="Assets/Scenes/AshVillage2D.unity";
    const string Folder="Assets/Dungeo2D/Art/Prologue/";
    [Serializable] class Registration {public Box[] frames;}
    [Serializable] class Box {public int x,y,width,height;}
    [MenuItem("Dungeo Hero/История/Открыть Родные пепелища")]
    public static void Open(){if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()){SessionState.SetBool("DungeoStartField",false);SessionState.SetBool("DungeoStartDungeon",false);SessionState.SetBool("DungeoStartThrone",false);SessionState.SetBool("DungeoStartCastle",false);SessionState.SetBool("DungeoStartDark",false);SessionState.SetBool("DungeoStartLightForest",false);SessionState.SetBool("DungeoStartForest",false);SessionState.SetBool("DungeoStartSwamp",false);EditorSceneManager.OpenScene(ScenePath);Dungeo2DSetup.SetPlayScene();}}
    static Texture2D Texture(string path,bool alpha=false){
        var importer=AssetImporter.GetAtPath(path) as TextureImporter;if(!importer)throw new Exception("Missing art "+path);
        importer.textureType=TextureImporterType.Default;importer.textureShape=TextureImporterShape.Texture2D;importer.mipmapEnabled=false;
        importer.npotScale=TextureImporterNPOTScale.None;importer.alphaIsTransparency=alpha;importer.maxTextureSize=4096;
        importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;
        var platform=importer.GetDefaultPlatformTextureSettings();platform.maxTextureSize=4096;platform.textureCompression=TextureImporterCompression.Uncompressed;
        importer.SetPlatformTextureSettings(platform);importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
    static Sprite SpriteAsset(Texture2D texture,string name,Rect rect,float ppu,Vector2 pivot){
        string path=Folder+name+".asset";var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if(!sprite){sprite=Sprite.Create(texture,rect,pivot,ppu,0,SpriteMeshType.FullRect);sprite.name=name;AssetDatabase.CreateAsset(sprite,path);}return sprite;
    }
    public static void CreateAndRender(){Create();Render();}
    public static void Create(){
        byte[] villageBefore=File.ReadAllBytes(VillageSetup2D.ScenePath),dungeonBefore=File.ReadAllBytes(Dungeo2DSetup.ScenePath);
        var texture=Texture(Folder+"AshVillage040.png");var atlas=Texture(Folder+"PrologueCharacters040.png",true);
        var boxes=JsonUtility.FromJson<Registration>(File.ReadAllText(Folder+"PrologueRegistration.json")).frames;
        if(boxes.Length!=11)throw new Exception("Expected eight goblin poses, Stefan, loot and sign");
        var sprites=new Sprite[11];float ppu=boxes[0].height/1.48f;
        for(int i=0;i<11;i++){
            var b=boxes[i];sprites[i]=SpriteAsset(atlas,"Character"+i,new Rect(b.x,b.y,b.width,b.height),ppu,new Vector2(.5f,0));
        }
        // Save a separate scene before changing any scene objects. Source village is byte checked below.
        var scene=EditorSceneManager.OpenScene(VillageSetup2D.ScenePath);
        if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new Exception("Could not save separate ash village");
        var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();var camera=Camera.main;
        foreach(var root in scene.GetRootGameObjects())if(root!=hero.gameObject && root!=camera.gameObject)UnityEngine.Object.DestroyImmediate(root);
        hero.name="Hero — return from caravan";hero.transform.position=new Vector3(30.2f,-.052f,0);
        camera.orthographicSize=4.1f;camera.backgroundColor=new Color(.15f,.19f,.24f);camera.transform.position=new Vector3(25.44f,2.3f,-10);
        var follow=camera.GetComponent<SideCamera2D>();follow.minX=6.56f;follow.maxX=25.44f;follow.lookAhead=-1.6f;follow.height=2.3f;
        var bg=Art("Ash village — separate original artwork",SpriteAsset(texture,"AshVillage32",new Rect(0,0,texture.width,texture.height),texture.width/32f,Vector2.zero),new Vector3(0,-texture.height*.297f/(texture.width/32f),3),-20);
        int solid=LayerMask.NameToLayer("DungeoSolid2D");
        Solid("Ash village road",new Vector2(16,-.5f),new Vector2(32,1),solid);
        Solid("West story boundary",new Vector2(-.5f,3),new Vector2(1,10),solid);
        Solid("East story boundary",new Vector2(32.5f,3),new Vector2(1,10),solid);
        // Small, readable pieces of debris introduce jumping without dangerous pits.
        foreach(float x in new[]{24.8f,12.5f}){
            Solid("Collapsed beam — jump practice",new Vector2(x,.15f),new Vector2(.8f,.3f),solid);
            var beam=Art("Charred beam",sprites[10],new Vector3(x+.45f,.035f,0),4);
            beam.transform.localScale=Vector3.one*.55f;beam.transform.localRotation=Quaternion.Euler(0,0,78);beam.color=new Color(.45f,.4f,.36f);
        }
        var flow=new GameObject("Chapter one game flow");var game=flow.AddComponent<Dungeo2DGame>();game.Village=false;
        var story=flow.AddComponent<StoryPrologue2D>();story.peacefulArt=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Dungeo2D/Art/Village/TikhiyBrod-panorama.png");story.ruinedArt=texture;
        story.stefanArtwork=Art("Stefan at the well",sprites[8],new Vector3(16.7f,0,0),10);story.stefanArtwork.transform.localScale=Vector3.one*.8f;
        Art("Marauder's sack — red cloth",sprites[9],new Vector3(7.1f,0,0),9).transform.localScale=Vector3.one*.7f;
        Art("Broken western sign",sprites[10],new Vector3(2.6f,0,0),8).transform.localScale=Vector3.one*.7f;
        Point(StoryPoint2D.PointKind.Arch,29.4f,"Вырезанные знаки на воротах");
        Point(StoryPoint2D.PointKind.Forge,23.1f,"Погасшая кузница");
        Point(StoryPoint2D.PointKind.Toy,20.5f,"Деревянная лошадка в пепле");
        Point(StoryPoint2D.PointKind.Bucket,18.6f,"Перерезанная верёвка у колодца");
        Point(StoryPoint2D.PointKind.Stefan,16.7f,"Поговорить со Стефаном");
        Point(StoryPoint2D.PointKind.Home,5.2f,"Порог родного дома");
        Point(StoryPoint2D.PointKind.Loot,7.1f,"Осмотреть мешок мародёра");
        Point(StoryPoint2D.PointKind.Exit,1.6f,"Идти по следу в лес");
        var flat=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Flat.asset");
        // Small scene-native props make the optional inspection points visible on the road.
        Prop("Toy horse body",flat,20.5f,.13f,.28f,.11f,new Color(.36f,.3f,.24f));
        Prop("Toy horse neck",flat,20.39f,.22f,.065f,.17f,new Color(.36f,.3f,.24f));
        Prop("Toy horse head",flat,20.35f,.3f,.16f,.07f,new Color(.25f,.36f,.43f));
        foreach(float x in new[]{20.41f,20.58f})Prop("Toy horse leg",flat,x,.06f,.035f,.12f,new Color(.36f,.3f,.24f));
        Prop("Dropped hammer handle",flat,23.1f,.045f,.4f,.055f,new Color(.34f,.25f,.19f));
        Prop("Dropped hammer head",flat,22.94f,.07f,.095f,.19f,new Color(.32f,.35f,.38f));
        Prop("Cut well rope",flat,18.6f,.025f,.55f,.035f,new Color(.53f,.42f,.29f));
        for(int i=0;i<3;i++){
            var rune=Prop("Scratched gate mark",flat,29.15f+i*.11f,1.08f+i*.08f,.035f,.32f,new Color(.44f,.22f,.18f));
            rune.transform.localRotation=Quaternion.Euler(0,0,30-i*30);
        }
        for(int i=0;i<23;i++){
            float x=3+i*.56f;var track=Art("Blood trail",flat,new Vector3(x,.025f,0),3);
            track.color=new Color(.31f,.095f,.085f,.75f);track.transform.localScale=new Vector3(i%3==0?.14f:.07f,.024f,1);
        }
        // Bring over the already configured light-bandit physics and controller, then replace only artwork.
        var dungeon=EditorSceneManager.OpenScene(Dungeo2DSetup.ScenePath,OpenSceneMode.Additive);
        var original=dungeon.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<EnemyGuard2D>()).First(e=>e.kind==1);
        var enemy=UnityEngine.Object.Instantiate(original.gameObject);SceneManager.MoveGameObjectToScene(enemy,scene);
        EditorSceneManager.CloseScene(dungeon,true);SceneManager.SetActiveScene(scene);
        enemy.name="Goblin marauder — native combat";enemy.transform.position=new Vector3(7.8f,-.052f,0);
        var oldDetail=enemy.GetComponent<BanditDetailRenderer2D>();if(oldDetail)UnityEngine.Object.DestroyImmediate(oldDetail);
        foreach(Transform child in enemy.transform.Cast<Transform>().ToArray())UnityEngine.Object.DestroyImmediate(child.gameObject);
        var goblin=enemy.AddComponent<GoblinArtwork2D>();goblin.poses=sprites.Take(8).ToArray();goblin.Initialize();
        var atmosphere=new GameObject("Wind and falling ash").AddComponent<PrologueAtmosphere2D>();atmosphere.ash=flat;
        EditorSceneManager.SaveScene(scene,ScenePath);AssetDatabase.SaveAssets();VillageSetup2D.SetBuildScenes();Dungeo2DSetup.SetPlayScene();
        if(!villageBefore.SequenceEqual(File.ReadAllBytes(VillageSetup2D.ScenePath)) || !dungeonBefore.SequenceEqual(File.ReadAllBytes(Dungeo2DSetup.ScenePath)))throw new Exception("Existing scene was modified");
        Debug.Log("DUNGEO_STORY_SCENE_READY original_scenes_unchanged=true");
    }
    static void Solid(string name,Vector2 position,Vector2 size,int layer){var go=new GameObject(name);go.layer=layer;go.transform.position=position;go.AddComponent<BoxCollider2D>().size=size;}
    static void Point(StoryPoint2D.PointKind kind,float x,string caption){var go=new GameObject(caption);go.transform.position=new Vector3(x,0,0);var point=go.AddComponent<StoryPoint2D>();point.kind=kind;point.caption=caption;}
    static SpriteRenderer Prop(string name,Sprite sprite,float x,float y,float w,float h,Color color){var sr=Art(name,sprite,new Vector3(x,y,0),5);sr.transform.localScale=new Vector3(w,h,1);sr.color=color;return sr;}
    static SpriteRenderer Art(string name,Sprite sprite,Vector3 position,int order){var go=new GameObject(name);go.transform.position=position;var renderer=go.AddComponent<SpriteRenderer>();renderer.sprite=sprite;renderer.sortingOrder=order;return renderer;}
    public static void Render(){
        EditorSceneManager.OpenScene(ScenePath);
        foreach(var detail in UnityEngine.Object.FindObjectsByType<CharacterDetailRenderer2D>(FindObjectsSortMode.None)){detail.Initialize();detail.ApplyCurrentFrame();}
        var goblin=UnityEngine.Object.FindFirstObjectByType<GoblinArtwork2D>();goblin.Initialize();
        var camera=Camera.main;Capture(camera,"Prologue040-arrival.png");
        var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();hero.transform.position=new Vector3(18,-.052f,0);camera.transform.position=new Vector3(16.5f,2.3f,-10);Capture(camera,"Prologue040-well.png");
        hero.transform.position=new Vector3(9.4f,-.052f,0);camera.transform.position=new Vector3(7.5f,1.5f,-10);camera.orthographicSize=3.1f;Capture(camera,"Prologue040-marauder.png");
    }
    static void Capture(Camera camera,string filename){
        var rt=new RenderTexture(1280,800,24);camera.targetTexture=rt;camera.Render();var old=RenderTexture.active;RenderTexture.active=rt;
        var image=new Texture2D(1280,800,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,800),0,0);image.Apply();
        File.WriteAllBytes(Path.GetFullPath("../"+filename),image.EncodeToPNG());camera.targetTexture=null;RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);
    }
}
