using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class ForestSetup050 {
    public const string ScenePath="Assets/Scenes/ForestRoad2D.unity";
    const string Folder="Assets/Dungeo2D/Art/Forest/";
    [Serializable] class Registration {public Box[] frames;}
    [Serializable] class Box {public int x,y,width,height;}
    [MenuItem("Dungeo Hero/История/Начать со второй локации")]
    public static void Open(){if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;SessionState.SetBool("DungeoStartField",false);SessionState.SetBool("DungeoStartDungeon",false);SessionState.SetBool("DungeoStartThrone",false);SessionState.SetBool("DungeoStartCastle",false);SessionState.SetBool("DungeoStartDark",false);SessionState.SetBool("DungeoStartLightForest",false);SessionState.SetBool("DungeoStartSwamp",false);SessionState.SetBool("DungeoStartForest",true);EditorSceneManager.OpenScene(ScenePath);Dungeo2DSetup.SetPlayScene();}
    static Texture2D Texture(string name,bool alpha){var importer=AssetImporter.GetAtPath(Folder+name+".png") as TextureImporter;if(!importer)throw new Exception("Forest art missing: "+name);importer.textureType=TextureImporterType.Default;importer.textureShape=TextureImporterShape.Texture2D;importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;importer.alphaIsTransparency=alpha;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=4096;var platform=importer.GetDefaultPlatformTextureSettings();platform.maxTextureSize=4096;platform.textureCompression=TextureImporterCompression.Uncompressed;importer.SetPlatformTextureSettings(platform);importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+name+".png");}
    static Sprite SpriteAsset(Texture2D texture,string name,Rect rect,float ppu,Vector2 pivot){string path=Folder+name+".asset";var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(!sprite){sprite=Sprite.Create(texture,rect,pivot,ppu,0,SpriteMeshType.FullRect);sprite.name=name;AssetDatabase.CreateAsset(sprite,path);}return sprite;}
    public static void CreateAndRender(){Create();Render();}
    public static void Create(){
        byte[] villageBefore=File.ReadAllBytes(VillageSetup2D.ScenePath),ashBefore=File.ReadAllBytes(PrologueSetup040.ScenePath),dungeonBefore=File.ReadAllBytes(Dungeo2DSetup.ScenePath);
        var far=Texture("ForestFar050",false);var middle=Texture("ForestMiddle050",true);var ground=Texture("ForestGround050",true);var props=Texture("ForestProps050",true);
        var boxes=JsonUtility.FromJson<Registration>(File.ReadAllText(Folder+"ForestRegistration.json")).frames;var sprites=new Sprite[8];float[] widths={7.5f,4.3f,3.5f,2.5f,5.8f,2.7f,3.4f,1.4f};
        for(int i=0;i<8;i++){var b=boxes[i];sprites[i]=SpriteAsset(props,"Prop"+i,new Rect(b.x,b.y,b.width,b.height),b.width/widths[i],new Vector2(.5f,0));}
        var scene=EditorSceneManager.OpenScene(VillageSetup2D.ScenePath);EditorSceneManager.SaveScene(scene,ScenePath);
        var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();var camera=Camera.main;
        foreach(var root in scene.GetRootGameObjects())if(root!=hero.gameObject && root!=camera.gameObject)UnityEngine.Object.DestroyImmediate(root);
        hero.GetComponent<BoxCollider2D>().sharedMaterial=AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/Hero Knight - Pixel Art/Environment/Walls_noFriction.physicsMaterial2D");
        hero.name="Hero — forest left entrance";hero.transform.position=new Vector3(2.5f,-.052f,0);hero.GetComponent<SpriteRenderer>().flipX=false;
        camera.orthographicSize=4.1f;camera.backgroundColor=new Color(.42f,.54f,.55f);camera.transform.position=new Vector3(6.56f,2.3f,-10);var follow=camera.GetComponent<SideCamera2D>();follow.minX=6.56f;follow.maxX=89.44f;follow.lookAhead=2.1f;follow.height=2.3f;
        var farSprite=SpriteAsset(far,"FarLayer",new Rect(0,0,far.width,far.height),far.width/48f,Vector2.zero);
        Layer(Art("Distant mountain forest",farSprite,new Vector3(-7,-3.2f,4),-40),camera,.86f);
        var midSprite=SpriteAsset(middle,"MiddleLayer",new Rect(0,0,middle.width,middle.height),middle.width/28f,Vector2.zero);
        for(int i=0;i<4;i++){var sr=Art("Middle forest segment "+i,midSprite,new Vector3(-5+i*27.8f,-.25f,3),-25);sr.color=Color.Lerp(new Color(.72f,.83f,.78f),Color.white,i/3f);Layer(sr,camera,.5f);}
        int solid=LayerMask.NameToLayer("DungeoSolid2D");var flat=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Flat.asset");
        // Separate ground segments expose a five-unit stream that requires the winch bridge.
        Solid("Forest road west",new Vector2(22,-.5f),new Vector2(44,1),solid);Solid("Forest road east",new Vector2(72.5f,-.5f),new Vector2(47,1),solid);
        Solid("Forest west boundary",new Vector2(-.5f,3),new Vector2(1,10),solid);Solid("Forest east boundary",new Vector2(96.5f,3),new Vector2(1,10),solid);
        var groundSprite=SpriteAsset(ground,"GroundStrip",new Rect(0,0,ground.width,ground.height),ground.width/12f,Vector2.zero);
        Ground(groundSprite,0,44);Ground(groundSprite,49,96);Ground(groundSprite,-24,0);Ground(groundSprite,96,120);
        var water=Rect("Flowing forest stream",flat,46.5f,-1.8f,5,3.45f,Color.white,1);
        const string waterPath=Folder+"ForestWater.mat";var waterMaterial=AssetDatabase.LoadAssetAtPath<Material>(waterPath);if(!waterMaterial){waterMaterial=new Material(Shader.Find("Dungeo Hero/Forest Stream"));AssetDatabase.CreateAsset(waterMaterial,waterPath);}water.sharedMaterial=waterMaterial;
        for(int i=0;i<8;i++){var ripple=Rect("Water current",flat,44.3f+i*.62f,-.48f-(i%3)*.12f,.38f,.035f,new Color(.42f,.66f,.66f,.75f),2);ripple.transform.localRotation=Quaternion.Euler(0,0,-6);}
        // Different tree groupings along the route, moving more than the distant layer.
        foreach(float x in new[]{-1f,14f,32f,51f,72f,92f,109f}){
            var tree=Art("Near oak at "+x,sprites[0],new Vector3(x,-.18f,2),-12);tree.transform.localScale=Vector3.one*(x==32?1.22f:1.05f);Layer(tree,camera,.13f,.22f);
        }
        foreach(float x in new[]{6f,24f,40f,62f,83f,101f}){var tree=Art("Birch grove at "+x,sprites[1],new Vector3(x==40?51.2f:x,.04f,2),-14);tree.transform.localScale=Vector3.one*(x==62?1.35f:1.15f);Layer(tree,camera,x==40?0:.22f,.3f);}
        foreach(float x in new[]{4f,18f,36f,56f,78f,100f,114f}){var fern=Art("Foreground fern at "+x,sprites[2],new Vector3(x,-.55f,-1),22);fern.color=new Color(.58f,.7f,.6f,.9f);Layer(fern,camera,-.08f,.2f);}
        foreach(float x in new[]{11f,33f,75f,88f}){
            Art("Fallen log — jump",sprites[3],new Vector3(x,-.02f,0),4).transform.localScale=Vector3.one*.7f;
            Solid("Fallen log collider",new Vector2(x,.23f),new Vector2(1.3f,.46f),solid);
        }
        // Raised trunk remains a jump obstacle after the wagon encounter.
        Art("Raised mossy trunk",sprites[3],new Vector3(80,0,0),3).transform.localScale=new Vector3(1.1f,2.5f,1);
        Solid("Raised cache platform",new Vector2(80,.55f),new Vector2(2.4f,1.1f),solid);
        Art("Abandoned camp",sprites[6],new Vector3(36.5f,0,0),4);
        Art("Overturned village wagon",sprites[4],new Vector3(65.8f,0,0),3).transform.localScale=Vector3.one*.55f;
        Art("Villagers' chest",sprites[5],new Vector3(69.8f,0,0),7).transform.localScale=Vector3.one*.55f;
        Art("Road marker at the crossing",sprites[7],new Vector3(41.2f,0,0),4);
        Art("Light forest sign",sprites[7],new Vector3(93.2f,0,0),4);
        for(int i=0;i<13;i++)Rect("Wheel rut west",flat,4+i*3f,.02f,.65f,.025f,new Color(.23f,.19f,.12f,.6f),2);
        for(int i=0;i<14;i++)Rect("Wheel rut east",flat,51+i*3f,.02f,.65f,.025f,new Color(.23f,.19f,.12f,.6f),2);
        Point(ForestPoint2D.Kind.Tracks,8,"Следы повозки и пленных");Point(ForestPoint2D.Kind.Camp,36.5f,"Осмотреть привал и взять припасы");Point(ForestPoint2D.Kind.Winch,42,"Опустить мост лебёдкой");Point(ForestPoint2D.Kind.Chest,69.8f,"Осмотреть сундук жителей");Point(ForestPoint2D.Kind.Letter,83,"Обрывок распоряжения");Point(ForestPoint2D.Kind.Exit,94.3f,"Пойти дальше в Светлый лес");
        Rect("Abandoned paper",flat,83,.08f,.25f,.15f,new Color(.73f,.7f,.5f),6);
        var bridge=new GameObject("Interactive drawbridge").AddComponent<ForestBridge2D>();
        var deck=new GameObject("Lowering wooden deck").transform;deck.SetParent(bridge.transform,false);deck.position=new Vector3(44,-.12f,0);bridge.deck=deck;
        for(int i=0;i<16;i++){var plank=Rect("Bridge plank",flat,.15f+i*.31f,.03f,.29f,.18f,new Color(.36f+(i%3)*.025f,.26f,.16f),5);plank.transform.SetParent(deck,false);}
        foreach(float y in new[]{.08f,.25f}){var rope=Rect("Bridge rope",flat,2.5f,y,5,.035f,new Color(.52f,.4f,.24f),6);rope.transform.SetParent(deck,false);}
        var timber=Art("Weathered bridge timber",sprites[3],new Vector3(0,0,0),7);timber.transform.SetParent(deck,false);timber.transform.localPosition=new Vector3(2.5f,-.04f,0);timber.transform.localScale=new Vector3(2,.22f,1);
        deck.localRotation=Quaternion.Euler(0,0,74);
        bridge.crossing=Solid("Bridge crossing collider",new Vector2(46.5f,-.1f),new Vector2(5,.2f),solid);bridge.crossing.enabled=false;
        // Merge the banks and the enabled bridge into one surface: box seams otherwise catch feet.
        var roadPhysics=new GameObject("Continuous road and bridge physics");roadPhysics.layer=solid;var roadBody=roadPhysics.AddComponent<Rigidbody2D>();roadBody.bodyType=RigidbodyType2D.Static;
        var composite=roadPhysics.AddComponent<CompositeCollider2D>();composite.geometryType=CompositeCollider2D.GeometryType.Polygons;
        composite.sharedMaterial=AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/Hero Knight - Pixel Art/Environment/Walls_noFriction.physicsMaterial2D");
        foreach(var shape in UnityEngine.Object.FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None))if(shape.name=="Forest road west" || shape.name=="Forest road east" || shape==bridge.crossing){shape.transform.SetParent(roadPhysics.transform,true);shape.compositeOperation=Collider2D.CompositeOperation.Merge;}
        Rect("Winch post",flat,42,.5f,.16f,1,new Color(.34f,.26f,.17f),5);Rect("Winch handle",flat,42,.72f,.55f,.12f,new Color(.53f,.4f,.23f),6);
        var flow=new GameObject("Chapter two game flow");flow.AddComponent<Dungeo2DGame>();flow.AddComponent<ForestRoad2D>().bridge=bridge;
        var dungeon=EditorSceneManager.OpenScene(Dungeo2DSetup.ScenePath,OpenSceneMode.Additive);var originals=dungeon.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<EnemyGuard2D>()).ToArray();
        float[] homes={23f,28f,60f,65f};
        for(int i=0;i<4;i++){var source=originals.First(e=>e.kind==(i==3?2:1));var enemy=UnityEngine.Object.Instantiate(source.gameObject);SceneManager.MoveGameObjectToScene(enemy,scene);enemy.name=i<2?"Road lookout "+(i+1):"Wagon guard "+(i-1);enemy.transform.position=new Vector3(homes[i],-.052f,0);}
        EditorSceneManager.CloseScene(dungeon,true);SceneManager.SetActiveScene(scene);WaterUpgrade080.UpgradeActiveScene();EditorSceneManager.SaveScene(scene,ScenePath);AssetDatabase.SaveAssets();VillageSetup2D.SetBuildScenes();
        if(!villageBefore.SequenceEqual(File.ReadAllBytes(VillageSetup2D.ScenePath)) || !ashBefore.SequenceEqual(File.ReadAllBytes(PrologueSetup040.ScenePath)) || !dungeonBefore.SequenceEqual(File.ReadAllBytes(Dungeo2DSetup.ScenePath)))throw new Exception("An existing scene was changed");
        Debug.Log("DUNGEO_FOREST_SCENE_READY spawn_left=true length=96 enemies=4 parallax_layers=4 original_scenes_unchanged=true");
    }
    static void Ground(Sprite sprite,float start,float end){for(float x=start;x<end;x+=12){float width=Mathf.Min(12,end-x);var sr=Art("Forest ground strip",sprite,new Vector3(x,-3.05f,0),0);sr.transform.localScale=new Vector3(width/12,1,1);}}
    static void Layer(SpriteRenderer sr,Camera camera,float ratio,float sway=0){var layer=sr.gameObject.AddComponent<ParallaxForestLayer2D>();layer.cameraTarget=camera.transform;layer.followRatio=ratio;layer.sway=sway;}
    static BoxCollider2D Solid(string name,Vector2 p,Vector2 size,int layer){var go=new GameObject(name);go.layer=layer;go.transform.position=p;var c=go.AddComponent<BoxCollider2D>();c.size=size;c.sharedMaterial=AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/Hero Knight - Pixel Art/Environment/Walls_noFriction.physicsMaterial2D");return c;}
    static SpriteRenderer Art(string name,Sprite sprite,Vector3 p,int order){var go=new GameObject(name);go.transform.position=p;var sr=go.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sortingOrder=order;return sr;}
    static SpriteRenderer Rect(string name,Sprite sprite,float x,float y,float width,float height,Color color,int order){var sr=Art(name,sprite,new Vector3(x,y,0),order);sr.transform.localScale=new Vector3(width,height,1);sr.color=color;return sr;}
    static void Point(ForestPoint2D.Kind kind,float x,string caption){var go=new GameObject(caption);go.transform.position=new Vector3(x,0,0);var point=go.AddComponent<ForestPoint2D>();point.kind=kind;point.caption=caption;}
    public static void Render(){
        EditorSceneManager.OpenScene(ScenePath);foreach(var art in UnityEngine.Object.FindObjectsByType<CharacterDetailRenderer2D>(FindObjectsSortMode.None)){art.Initialize();art.ApplyCurrentFrame();}
        var camera=Camera.main;var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();
        Capture(camera,"Forest050-entry.png");hero.transform.position=new Vector3(41.2f,-.052f,0);camera.transform.position=new Vector3(43,2.3f,-10);ApplyLayers();Capture(camera,"Forest050-bridge.png");
        hero.transform.position=new Vector3(68,-.052f,0);camera.transform.position=new Vector3(67.5f,2.3f,-10);ApplyLayers();Capture(camera,"Forest050-wagon.png");
    }
    static void ApplyLayers(){foreach(var layer in UnityEngine.Object.FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None))layer.Apply();}
    static void Capture(Camera camera,string name){var rt=new RenderTexture(1280,800,24);camera.targetTexture=rt;camera.Render();var old=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(1280,800,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,800),0,0);image.Apply();File.WriteAllBytes(Path.GetFullPath("../"+name),image.EncodeToPNG());camera.targetTexture=null;RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);}
}
