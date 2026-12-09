using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class LightForestSetup060 {
    const float KyleSeatedSizeMultiplier=1.3f;
    public const string ScenePath="Assets/Scenes/LightForest2D.unity";
    const string Folder="Assets/Dungeo2D/Art/LightForest/";
    [Serializable] class Registration {public Box[] frames;}
    [Serializable] class Box {public int x,y,width,height;}
    static Sprite flat;static int solid;
    [MenuItem("Dungeo Hero/История/Начать с третьей локации")]
    public static void Open(){if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;SessionState.SetBool("DungeoStartField",false);SessionState.SetBool("DungeoStartDungeon",false);SessionState.SetBool("DungeoStartThrone",false);SessionState.SetBool("DungeoStartCastle",false);SessionState.SetBool("DungeoStartDark",false);SessionState.SetBool("DungeoStartForest",false);SessionState.SetBool("DungeoStartSwamp",false);SessionState.SetBool("DungeoStartLightForest",true);EditorSceneManager.OpenScene(ScenePath);Dungeo2DSetup.SetPlayScene();}
    static Texture2D Texture(string name,bool alpha){var importer=AssetImporter.GetAtPath(Folder+name+".png") as TextureImporter;if(!importer)throw new Exception("Missing light forest art: "+name);importer.textureType=TextureImporterType.Default;importer.textureShape=TextureImporterShape.Texture2D;importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;importer.alphaIsTransparency=alpha;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=4096;var platform=importer.GetDefaultPlatformTextureSettings();platform.maxTextureSize=4096;platform.textureCompression=TextureImporterCompression.Uncompressed;importer.SetPlatformTextureSettings(platform);importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+name+".png");}
    static Sprite SpriteAsset(Texture2D texture,string name,Rect rect,float ppu,Vector2 pivot){string path=Folder+name+".asset";var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(!sprite){sprite=Sprite.Create(texture,rect,pivot,ppu,0,SpriteMeshType.FullRect);sprite.name=name;AssetDatabase.CreateAsset(sprite,path);}return sprite;}
    public static void CreateAndRender(){Create();Render();}
    public static void Create(){
        byte[] villageBefore=File.ReadAllBytes(VillageSetup2D.ScenePath),forestBefore=File.ReadAllBytes(ForestSetup050.ScenePath),ashBefore=File.ReadAllBytes(PrologueSetup040.ScenePath);
        var far=Texture("LightFar060",false);var middle=Texture("LightMiddle060",true);var props=Texture("LightProps060",true);var kyle=Texture("Kyle060",true);
        var boxes=JsonUtility.FromJson<Registration>(File.ReadAllText(Folder+"PropsRegistration.json")).frames;var sprites=new Sprite[8];float[] widths={4.8f,6.4f,2.6f,3f,3.4f,.9f,.4f,1.25f};
        for(int i=0;i<8;i++){var b=boxes[i];sprites[i]=SpriteAsset(props,"Prop"+i,new Rect(b.x,b.y,b.width,b.height),b.width/widths[i],new Vector2(.5f,0));}
        var kyleBoxes=JsonUtility.FromJson<Registration>(File.ReadAllText(Folder+"KyleRegistration.json")).frames;var kyleSprites=new Sprite[2];for(int i=0;i<2;i++){var b=kyleBoxes[i];kyleSprites[i]=SpriteAsset(kyle,"Kyle"+i,new Rect(b.x,b.y,b.width,b.height),128,new Vector2(.5f,0));}
        string profilePath=Folder+"KyleSkin.asset";var profile=AssetDatabase.LoadAssetAtPath<CharacterSkin2D>(profilePath);if(!profile){profile=ScriptableObject.CreateInstance<CharacterSkin2D>();AssetDatabase.CreateAsset(profile,profilePath);}profile.sourceFrames=kyleSprites;profile.detailedFrames=kyleSprites;profile.scales=new[]{Vector2.one,Vector2.one};profile.offsets=new[]{Vector2.zero,Vector2.zero};EditorUtility.SetDirty(profile);
        var scene=EditorSceneManager.OpenScene(VillageSetup2D.ScenePath);EditorSceneManager.SaveScene(scene,ScenePath);var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();var camera=Camera.main;
        foreach(var root in scene.GetRootGameObjects())if(root!=hero.gameObject && root!=camera.gameObject)UnityEngine.Object.DestroyImmediate(root);
        flat=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Flat.asset");solid=LayerMask.NameToLayer("DungeoSolid2D");
        hero.name="Hero — Light Forest entrance";hero.transform.position=new Vector3(2.5f,-.052f,0);hero.GetComponent<BoxCollider2D>().sharedMaterial=NoFriction;
        camera.orthographicSize=4.1f;camera.backgroundColor=new Color(.72f,.82f,.78f);camera.transform.position=new Vector3(6.56f,2.3f,-10);var follow=camera.GetComponent<SideCamera2D>();follow.minX=6.56f;follow.maxX=137.44f;follow.lookAhead=2.1f;follow.height=2.3f;
        Layer(Art("Luminous valley",SpriteAsset(far,"FarLayer",new Rect(0,0,far.width,far.height),far.width/54f,Vector2.zero),new Vector3(-12,-5.6f,4),-40),camera,.88f);
        var mid=SpriteAsset(middle,"MiddleLayer",new Rect(0,0,middle.width,middle.height),middle.width/28f,Vector2.zero);
        for(int i=0;i<5;i++){bool mirror=i%2==1;var sr=Art("Airy birch grove "+i,mid,new Vector3(-6+i*28f+(mirror?28f:0),LightForestGroundFix118.GroveBase,3),-25);sr.flipX=mirror;sr.color=new Color(.94f,.98f,.95f);Layer(sr,camera,.55f);}
        foreach(float x in new[]{-8f,9f,29f,57f,80f,101f,124f,145f,164f}){var tree=Art("Near pale birch "+x,sprites[0],new Vector3(x,-.14f,2),-12);tree.transform.localScale=Vector3.one*(x==80?1.22f:1f);Layer(tree,camera,.14f,.25f);}
        foreach(float x in new[]{-1f,38f,68f,111f,155f}){var tree=Art("Dappled willow "+x,sprites[1],x==38?LightForestCrossing340.BankWillowPosition:new Vector3(x,-.08f,2),-14);tree.transform.localScale=Vector3.one*.9f;Layer(tree,camera,x==38?0:.23f,.28f);}
        foreach(float x in new[]{5f,23f,51f,73f,98f,122f,148f,170f}){var flowers=Art("Foreground bluebells "+x,sprites[6],new Vector3(x==51?LightForestCrossing340.East+.9f:x,-.45f,-1),22);flowers.transform.localScale=Vector3.one*2.4f;Layer(flowers,camera,x==51?0:-.08f,.45f);}
        var groundSprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Forest/GroundStrip.asset");Ground(groundSprite,-24,43);Ground(groundSprite,LightForestCrossing340.East,168);
        var road=new GameObject("Light forest road physics");road.layer=solid;road.AddComponent<Rigidbody2D>().bodyType=RigidbodyType2D.Static;var composite=road.AddComponent<CompositeCollider2D>();composite.geometryType=CompositeCollider2D.GeometryType.Polygons;composite.sharedMaterial=NoFriction;
        foreach(var shape in new[]{Solid("West bank",21.5f,-.5f,43,1),Solid("East bank",(LightForestCrossing340.East+144)/2,-.5f,144-LightForestCrossing340.East,1),Solid("First stepping stone",LightForestCrossing340.First,(LightForestCrossing340.StoneTop-1)/2,LightForestCrossing340.StoneWidth,LightForestCrossing340.StoneTop+1),Solid("Second stepping stone",LightForestCrossing340.Second,(LightForestCrossing340.StoneTop-1)/2,LightForestCrossing340.StoneWidth,LightForestCrossing340.StoneTop+1)}){shape.transform.SetParent(road.transform,true);shape.compositeOperation=Collider2D.CompositeOperation.Merge;}
        Solid("Light forest west boundary",-.5f,3,1,10);Solid("Light forest east boundary",144.5f,3,1,10);
        var stream=Rectangle("Clear flowing stream",(LightForestCrossing340.West+LightForestCrossing340.East)/2,-1.85f,LightForestCrossing340.East-LightForestCrossing340.West,3.5f,Color.white,1);stream.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Dungeo2D/Art/Forest/ForestWater.mat");
        var stone1=Art("First river stone",sprites[3],new Vector3(LightForestCrossing340.First,-.36f,0),3);stone1.transform.localScale=new Vector3(LightForestCrossing340.StoneWidth/3,.3f,1);var stone2=Art("Second river stone",sprites[3],new Vector3(LightForestCrossing340.Second,-.36f,0),3);stone2.transform.localScale=new Vector3(LightForestCrossing340.StoneWidth/3,.3f,1);
        foreach(float x in new[]{12f,35f,67f,103f,120f}){Art("Fallen birch — jump",sprites[2],new Vector3(x,-.02f,0),4).transform.localScale=Vector3.one*.6f;Solid("Birch log collider",x,.19f,1.3f,.38f);}
        var ledge1=Art("Lower herb ledge",sprites[3],new Vector3(105.5f,0,0),3);ledge1.transform.localScale=new Vector3(.7f,.4f,1);Solid("Lower herb ledge collider",105.5f,LightForestCrossing340.LowLedgeTop/2,2.1f,LightForestCrossing340.LowLedgeTop);
        var ledge2=Art("High herb ledge",sprites[3],new Vector3(108,0,0),3);ledge2.transform.localScale=new Vector3(.8f,.8f,1);Solid("High herb ledge collider",108,LightForestCrossing340.HighLedgeTop/2,2.4f,LightForestCrossing340.HighLedgeTop);
        Point(LightForestPoint2D.Kind.Tracks,8,.45f,"Осмотреть следы раненого");
        foreach(var pos in new[]{new Vector2(17,.08f),new Vector2(53,.08f)}){var herb=Art("Medicinal blue flowers",sprites[6],new Vector3(pos.x,pos.y-.2f,0),8);Point(LightForestPoint2D.Kind.Herb,pos.x,pos.y+.15f,"Собрать лекарственные травы").signal=herb;}
        foreach(var pair in new[]{(LightForestPoint2D.Kind.ShrineA,58f),(LightForestPoint2D.Kind.ShrineB,87f)}){Art("Ancient shrine",sprites[5],new Vector3(pair.Item2,0,0),4);var glow=Rectangle("Rune activation signal",pair.Item2,1.15f,.12f,.18f,new Color(.2f,.35f,.36f),7);glow.transform.localRotation=Quaternion.Euler(0,0,45);Point(pair.Item1,pair.Item2,.6f,"Активировать рунический механизм").signal=glow;}
        Art("Spring shrine",sprites[5],new Vector3(96.5f,0,0),3).color=new Color(.75f,.92f,.95f);Point(LightForestPoint2D.Kind.Spring,96.5f,.6f,"Источник — перевязка и припасы");
        Rectangle("Discarded order",100,.08f,.25f,.15f,new Color(.86f,.8f,.56f),6);Point(LightForestPoint2D.Kind.Note,100,.35f,"Прочитать распоряжение Бронна");
        Art("Traveller's hidden cache",sprites[7],new Vector3(111,-.03f,0),6);Point(LightForestPoint2D.Kind.Cache,111,.5f,"Осмотреть тайник под плащом");
        Art("Ancient gate arch",sprites[4],new Vector3(91,0,0),4);var gate=new GameObject("Two-sigil gate").AddComponent<RunicGate2D>();gate.barrier=Solid("Closed rune gate collider",91,1.5f,.7f,3);
        var bars=new GameObject("Rising bars").transform;bars.SetParent(gate.transform,false);bars.position=new Vector3(91,0,0);gate.bars=bars;
        for(int i=0;i<6;i++){var bar=Rectangle("Iron gate bar",-.7f+i*.28f,1.3f,.055f,2.6f,new Color(.22f,.3f,.27f),5);bar.transform.SetParent(bars,false);}foreach(float y in new[]{.35f,2.4f}){var cross=Rectangle("Iron crossbar",0,y,1.6f,.075f,new Color(.3f,.4f,.33f),6);cross.transform.SetParent(bars,false);}
        Art("Kyle's willow — world anchored",sprites[1],new Vector3(133,.0f,2),-8);
        var kyleArt=Art("Kyle — seated human",kyleSprites[1],new Vector3(134.3f,0,0),9);float kyleScale=HumanProportions2D.ScaleFor(profile,1);kyleArt.transform.localScale=Vector3.one*kyleScale*KyleSeatedSizeMultiplier;
        if(Mathf.Abs(kyleSprites[0].bounds.size.y*kyleScale-HumanProportions2D.StandingHeight)>.005f)throw new Exception("Kyle human scale mismatch");
        Point(LightForestPoint2D.Kind.Kyle,134.3f,.6f,"Поговорить с Кайлом");Point(LightForestPoint2D.Kind.Exit,142.2f,.6f,"Идти к болотам");
        var flow=new GameObject("Chapter three game flow");flow.AddComponent<Dungeo2DGame>();var chapter=flow.AddComponent<LightForestChapter2D>();chapter.gate=gate;chapter.kyleArtwork=kyleArt;
        var dungeon=EditorSceneManager.OpenScene(Dungeo2DSetup.ScenePath,OpenSceneMode.Additive);var originals=dungeon.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<EnemyGuard2D>()).ToArray();float[] homes={26,31,76,81,119,125};int[] kinds={1,1,1,2,1,2};
        for(int i=0;i<6;i++){var original=originals.First(e=>e.kind==kinds[i]);var enemy=UnityEngine.Object.Instantiate(original.gameObject);SceneManager.MoveGameObjectToScene(enemy,scene);enemy.name="Light forest guard "+i;enemy.transform.position=new Vector3(homes[i],-.052f,0);}
        EditorSceneManager.CloseScene(dungeon,true);SceneManager.SetActiveScene(scene);WaterUpgrade080.UpgradeActiveScene();KyleFateSetup112.UpgradeActiveScene();EditorSceneManager.SaveScene(scene,ScenePath);AssetDatabase.SaveAssets();VillageSetup2D.SetBuildScenes();
        if(!villageBefore.SequenceEqual(File.ReadAllBytes(VillageSetup2D.ScenePath)) || !forestBefore.SequenceEqual(File.ReadAllBytes(ForestSetup050.ScenePath)) || !ashBefore.SequenceEqual(File.ReadAllBytes(PrologueSetup040.ScenePath)))throw new Exception("Existing location changed");
        Debug.Log("DUNGEO_LIGHT_SCENE_READY length=144 enemies=6 herbs=3 shrines=2 kyle_standing_height=1.5 original_scenes_unchanged=true");
    }
    static PhysicsMaterial2D NoFriction=>AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/Hero Knight - Pixel Art/Environment/Walls_noFriction.physicsMaterial2D");
    static void Ground(Sprite sprite,float start,float end){for(float x=start;x<end;x+=12){var sr=Art("Light forest ground",sprite,new Vector3(x,-3.05f,0),0);sr.transform.localScale=new Vector3(Mathf.Min(12,end-x)/12,1,1);sr.color=new Color(.96f,1,.88f);}}
    static void Layer(SpriteRenderer sr,Camera camera,float ratio,float sway=0){var layer=sr.gameObject.AddComponent<ParallaxForestLayer2D>();layer.cameraTarget=camera.transform;layer.followRatio=ratio;layer.sway=sway;}
    static SpriteRenderer Art(string name,Sprite sprite,Vector3 p,int order){var go=new GameObject(name);go.transform.position=p;var sr=go.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sortingOrder=order;return sr;}
    static BoxCollider2D Solid(string name,float x,float y,float width,float height){var go=new GameObject(name);go.layer=solid;go.transform.position=new Vector3(x,y,0);var shape=go.AddComponent<BoxCollider2D>();shape.size=new Vector2(width,height);shape.sharedMaterial=NoFriction;return shape;}
    static SpriteRenderer Rectangle(string name,float x,float y,float width,float height,Color color,int order){var sr=Art(name,flat,new Vector3(x,y,0),order);sr.transform.localScale=new Vector3(width,height,1);sr.color=color;return sr;}
    static LightForestPoint2D Point(LightForestPoint2D.Kind kind,float x,float y,string caption){var go=new GameObject(caption);go.transform.position=new Vector3(x,y,0);var point=go.AddComponent<LightForestPoint2D>();point.kind=kind;point.caption=caption;return point;}
    public static void Render(){
        EditorSceneManager.OpenScene(ScenePath);foreach(var art in UnityEngine.Object.FindObjectsByType<CharacterDetailRenderer2D>(FindObjectsSortMode.None)){art.Initialize();art.ApplyCurrentFrame();}
        var camera=Camera.main;var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();Capture(camera,"Light060-entry.png");hero.transform.position=new Vector3(85,-.052f,0);camera.transform.position=new Vector3(88,2.3f,-10);ApplyLayers();Capture(camera,"Light060-ruins.png");hero.transform.position=new Vector3(132.5f,-.052f,0);camera.transform.position=new Vector3(133,1.2f,-10);ApplyLayers();Capture(camera,"Light060-kyle.png");
    }
    static void ApplyLayers(){foreach(var layer in UnityEngine.Object.FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None))layer.Apply();}
    static void Capture(Camera camera,string name){const int width=1440,height=900;var rt=new RenderTexture(width,height,24);camera.targetTexture=rt;camera.Render();var old=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(width,height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes(Path.GetFullPath("../"+name),image.EncodeToPNG());camera.targetTexture=null;RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);}
}
