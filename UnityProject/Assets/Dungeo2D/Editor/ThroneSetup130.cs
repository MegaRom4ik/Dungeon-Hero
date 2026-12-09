using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class ThroneSetup130 {
    public const string ScenePath="Assets/Scenes/ThroneHall2D.unity";
    const string Folder="Assets/Dungeo2D/Art/Throne130/";
    static Transform root;

    internal static void SetInterior(ThroneScene2D cut, SpriteRenderer interior, SpriteRenderer door)
    {
        var backdrop = Texture("RoyalHallPassage.png");
        var panel = Texture("RoyalPassagePanel.png");
        float pixelsPerUnit = backdrop.width / 31f;
        const float pixelHeight = .0112f;
        const float thresholdY = -.03f;
        const float passageCenter = 20.2f;
        // The recess and its right jamb are measured in pixels from the bottom of the panorama.
        var opening = new Rect(1497, 148, 87, 284);
        var origin = new Vector3(passageCenter - opening.center.x / pixelsPerUnit,
            thresholdY - opening.yMin * pixelHeight, 0);
        var panoramaScale = new Vector3(1, pixelHeight * pixelsPerUnit, 1);

        interior.sprite = Sprite(backdrop, "RoyalHallPassage", new Rect(0, 0, backdrop.width, backdrop.height),
            pixelsPerUnit, Vector2.zero);
        interior.transform.localPosition = origin;
        interior.transform.localScale = panoramaScale;

        var doorwaySize = new Vector2(opening.width / pixelsPerUnit, opening.height * pixelHeight);
        door.sprite = Sprite(panel, "RoyalPassagePanel", new Rect(0, 0, panel.width, panel.height), panel.width, new Vector2(.5f, 0));
        door.transform.localPosition = new Vector3(passageCenter, thresholdY - .02f, 0);
        door.transform.localScale = new Vector3(doorwaySize.x + .04f,
            (doorwaySize.y + .04f) / door.sprite.bounds.size.y, 1);
        door.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        cut.panelLift = doorwaySize.y + .04f;

        var mask = new GameObject("Secret doorway aperture").AddComponent<SpriteMask>();
        mask.transform.SetParent(interior.transform.parent, false);
        mask.transform.localPosition = new Vector3(passageCenter, thresholdY + doorwaySize.y * .5f, 0);
        mask.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Flat.asset");
        mask.transform.localScale = new Vector3(doorwaySize.x / mask.sprite.bounds.size.x,
            doorwaySize.y / mask.sprite.bounds.size.y, 1);
        mask.isCustomRangeActive = true;
        mask.frontSortingOrder = door.sortingOrder + 1;
        mask.backSortingOrder = door.sortingOrder - 1;

        // The same wall pixels pass in front of Redcliff as he goes behind the far jamb.
        var jamb = new Rect(opening.xMax, opening.yMin, 185, opening.height);
        var jambSprite = Sprite(backdrop, "RoyalPassageFarJamb", jamb, pixelsPerUnit, Vector2.zero);
        var foreground = new GameObject("Secret passage far jamb").AddComponent<SpriteRenderer>();
        foreground.transform.SetParent(interior.transform.parent, false);
        foreground.transform.localPosition = new Vector3(origin.x + jamb.xMin / pixelsPerUnit, thresholdY, 0);
        foreground.transform.localScale = panoramaScale;
        foreground.sortingOrder = 11;
        foreground.sprite = jambSprite;
    }

    [MenuItem("Dungeo Hero/История/Начать седьмую локацию — кат-сцена")]
    public static void Open(){if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;SessionState.SetBool("DungeoStartForest",false);SessionState.SetBool("DungeoStartLightForest",false);SessionState.SetBool("DungeoStartSwamp",false);SessionState.SetBool("DungeoStartDark",false);SessionState.SetBool("DungeoStartCastle",false);SessionState.SetBool("DungeoStartField",false);SessionState.SetBool("DungeoStartDungeon",false);SessionState.SetBool("DungeoStartThrone",true);EditorSceneManager.OpenScene(ScenePath);Dungeo2DSetup.SetPlayScene();}
    static Texture2D Texture(string file){var p=AssetImporter.GetAtPath(Folder+file) as TextureImporter;if(!p)throw new Exception("Throne art missing: "+file);p.textureType=TextureImporterType.Default;p.alphaIsTransparency=true;p.mipmapEnabled=false;p.npotScale=TextureImporterNPOTScale.None;p.isReadable=true;p.maxTextureSize=4096;p.textureCompression=TextureImporterCompression.Uncompressed;p.filterMode=FilterMode.Point;p.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+file);}
    static Rect Bounds(Texture2D t,Rect area){int l=(int)area.xMax,r=(int)area.x,b=(int)area.yMax,top=(int)area.y;for(int y=(int)area.y;y<(int)area.yMax;y++)for(int x=(int)area.x;x<(int)area.xMax;x++)if(t.GetPixel(x,y).a>.5f){l=Mathf.Min(l,x);r=Mathf.Max(r,x);b=Mathf.Min(b,y);top=Mathf.Max(top,y);}if(r<=l||top<=b)throw new Exception("Empty throne sprite");return new Rect(l,b,r-l+1,top-b+1);}
    static Sprite Sprite(Texture2D t,string name,Rect rect,float ppu,Vector2 pivot){var path=Folder+name+".asset";var s=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(s)return s;s=UnityEngine.Sprite.Create(t,rect,pivot,ppu,0,SpriteMeshType.FullRect);s.name=name;AssetDatabase.CreateAsset(s,path);return s;}
    static SpriteRenderer Art(string name,Sprite sprite,float x,float y,int order){var g=new GameObject(name);g.transform.SetParent(root,false);g.transform.position=new Vector3(x,y,0);var sr=g.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sortingOrder=order;return sr;}
    static void Solid(string name,float x,float y,float w,float h){var g=new GameObject(name);g.transform.SetParent(root,false);g.layer=LayerMask.NameToLayer("DungeoSolid2D");g.transform.position=new Vector3(x,y,0);g.AddComponent<BoxCollider2D>().size=new Vector2(w,h);}
    public static void PatchCastleEntry(){EditorSceneManager.OpenScene(CastleSetup120.ScenePath);foreach(var p in UnityEngine.Object.FindObjectsByType<CastlePoint2D>(FindObjectsSortMode.None)){
        if(p.kind==CastlePoint2D.Kind.EscapeOrder){p.caption="Прочитать караульный приказ";p.text="«Заключённых оставить под северной лестницей. Ключ от клеток передать лично мне. При тревоге ждать приказа у нижних ворот». Ключи у Редклиффа; он ещё во внутренних покоях.";EditorUtility.SetDirty(p);}
        if(p.kind==CastlePoint2D.Kind.Exit){p.caption="Войти во внутренние покои";EditorUtility.SetDirty(p);}
    }EditorSceneManager.SaveScene(SceneManager.GetActiveScene());}
    public static void Create(){
        string[] previous={PrologueSetup040.ScenePath,ForestSetup050.ScenePath,LightForestSetup060.ScenePath,SwampMarshSetup070.ScenePath,DarkForestSetup100.ScenePath,VillageSetup2D.ScenePath};var before=previous.Select(File.ReadAllBytes).ToArray();
        var atlas=Texture("Redcliff130.png");var props=Texture("RoyalProps130.png");
        var frames=new Sprite[8];for(int i=0;i<8;i++){int col=i%4,row=1-i/4;var rect=Bounds(atlas,new Rect(col*atlas.width/4,row*atlas.height/2,atlas.width/4,atlas.height/2));frames[i]=Sprite(atlas,"RedcliffPose"+i,rect,128,new Vector2(.5f,0));}
        var skin=AssetDatabase.LoadAssetAtPath<CharacterSkin2D>(Folder+"RedcliffSkin130.asset");if(!skin){skin=ScriptableObject.CreateInstance<CharacterSkin2D>();AssetDatabase.CreateAsset(skin,Folder+"RedcliffSkin130.asset");}skin.sourceFrames=frames;skin.detailedFrames=frames;skin.scales=Enumerable.Repeat(Vector2.one,8).ToArray();skin.offsets=new Vector2[8];EditorUtility.SetDirty(skin);
        var chairRect=Bounds(props,new Rect(0,0,props.width/3,props.height));var chair=Sprite(props,"RoyalChair130",chairRect,chairRect.height/2.0f,new Vector2(.5f,0));var bellRect=Bounds(props,new Rect(props.width/3,0,props.width/3,props.height));var bell=Sprite(props,"RoyalBell130",bellRect,bellRect.height/1.15f,new Vector2(.5f,0));
        var scene=EditorSceneManager.OpenScene(VillageSetup2D.ScenePath);EditorSceneManager.SaveScene(scene,ScenePath);var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();var camera=Camera.main;foreach(var g in scene.GetRootGameObjects())if(g!=hero.gameObject&&g!=camera.gameObject)UnityEngine.Object.DestroyImmediate(g);
        root=new GameObject("THRONE — staged audience").transform;hero.name="Hero — royal audience";hero.transform.position=new Vector3(2.5f,-.052f,0);hero.GetComponent<SpriteRenderer>().color=Color.white;camera.orthographicSize=3.3f;camera.backgroundColor=new Color(.09f,.08f,.14f);camera.transform.position=new Vector3(6.56f,1.8f,-10);var follow=camera.GetComponent<SideCamera2D>();follow.minX=6.56f;follow.maxX=19.44f;follow.height=1.8f;follow.lookAhead=1.8f;
        var interior=Art("Royal hall interior",null,0,0,-30);
        var ground=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Castle120/CastleStoneGround140.asset");var courtyardFloor=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Dungeo2D/Art/Castle120/StoneFloor120.png");var tops=new System.Collections.Generic.List<int>();for(int x=8;x<courtyardFloor.width-8;x+=16)for(int y=courtyardFloor.height-1;y>=0;y--)if(courtyardFloor.GetPixel(x,y).a>.9f){tops.Add(y);break;}tops.Sort();float groundY=-(tops[tops.Count/2]-24)/ground.pixelsPerUnit-.025f;for(float x=-12;x<16;x+=6){var a=Art("Audience stone floor",ground,x,groundY,0);a.transform.localScale=new Vector3(Mathf.Min(6,16-x)/6,1,1);}for(float x=20;x<38;x+=6)Art("Audience stone floor",ground,x,groundY,0);Solid("Audience floor collision",13,-.5f,52,1);Solid("Audience west boundary",-.5f,3,1,8);Solid("Audience east boundary",26.5f,3,1,8);
        Art("Human sized royal chair",chair,16.25f,-.03f,3);Art("Royal bell pull",bell,10.5f,1.3f,-2);
        var ruler=Art("Redcliffe — audience only",frames[0],15,-.03f,10).gameObject.AddComponent<RedcliffSceneActor2D>();ruler.skin=skin;ruler.Initialize();if(Mathf.Abs(frames[0].bounds.size.y*ruler.transform.localScale.y-RedcliffSceneActor2D.Height)>.001f)throw new Exception("Ruler human scale mismatch");
        var door=Art("Sliding secret wall panel",null,20.2f,-.03f,7);
        var flow=new GameObject("Royal audience flow");flow.AddComponent<Dungeo2DGame>();var cut=flow.AddComponent<ThroneScene2D>();cut.ruler=ruler;cut.secretPanel=door.transform;
        SetInterior(cut,interior,door);
        ThroneFallSetup150.Build(root,cut,groundY);
        EditorSceneManager.SaveScene(scene,ScenePath);VillageSetup2D.SetBuildScenes();AssetDatabase.SaveAssets();
        for(int i=0;i<previous.Length;i++)if(!before[i].SequenceEqual(File.ReadAllBytes(previous[i])))throw new Exception("Previous chapter changed: "+previous[i]);
        Debug.Log("DUNGEO_THRONE130_CREATED combat_actors=0 ruler_height=1.77 chair_height=2 staged_escape=true");
    }
    public static void CreateAndRender(){Create();Render();}
    public static void Render(){EditorSceneManager.OpenScene(ScenePath);var cut=UnityEngine.Object.FindFirstObjectByType<ThroneScene2D>();cut.ruler.Initialize();foreach(var d in UnityEngine.Object.FindObjectsByType<CharacterDetailRenderer2D>(FindObjectsSortMode.None)){d.Initialize();d.ApplyCurrentFrame();}var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();hero.transform.position=new Vector3(8,-.052f,0);var camera=Camera.main;camera.GetComponent<SideCamera2D>().enabled=false;camera.transform.position=new Vector3(11.7f,1.8f,-10);Capture(camera,"Throne150-meeting.png");cut.secretPanel.localPosition+=Vector3.up*cut.panelLift;cut.ruler.Pose(true,1);cut.ruler.transform.position=new Vector3(20,-.03f,0);hero.transform.position=new Vector3(14,-.052f,0);camera.transform.position=new Vector3(15,1.8f,-10);Capture(camera,"Throne150-passage.png");cut.ruler.SetVisible(false);cut.secretPanel.localPosition-=Vector3.up*cut.panelLift;cut.collapse.Warn(1);cut.collapse.Fall(.55f);hero.transform.position=new Vector3(18,-3.077f,0);camera.transform.position=new Vector3(17.55f,-1.225f,-10);Capture(camera,"Throne150-collapse.png");cut.collapse.Finish();hero.transform.position=new Vector3(18,-10.052f,0);camera.transform.position=new Vector3(18,-8.2f,-10);Capture(camera,"Throne150-dungeon.png");}
    public static void Capture(Camera camera,string file){var rt=new RenderTexture(1440,900,24);camera.targetTexture=rt;camera.Render();var old=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(1440,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1440,900),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Directory.GetParent(Application.dataPath).FullName,file),image.EncodeToPNG());camera.targetTexture=null;RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);}
}
