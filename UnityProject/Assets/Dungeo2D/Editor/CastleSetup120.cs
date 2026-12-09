using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class CastleSetup120 {
    public const string ScenePath="Assets/Scenes/CastleCourtyard2D.unity";
    const string Folder="Assets/Dungeo2D/Art/Castle120/";
    static Transform root,physics;static Sprite flat,ground,foundation;static float groundY;static int solid;
    [MenuItem("Dungeo Hero/История/Начать с шестой локации")]
    public static void Open(){if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;SessionState.SetBool("DungeoStartForest",false);SessionState.SetBool("DungeoStartLightForest",false);SessionState.SetBool("DungeoStartSwamp",false);SessionState.SetBool("DungeoStartDark",false);SessionState.SetBool("DungeoStartField",false);SessionState.SetBool("DungeoStartDungeon",false);SessionState.SetBool("DungeoStartThrone",false);SessionState.SetBool("DungeoStartCastle",true);EditorSceneManager.OpenScene(ScenePath);Dungeo2DSetup.SetPlayScene();}
    static Texture2D Texture(string file){var imp=AssetImporter.GetAtPath(Folder+file) as TextureImporter;if(!imp)throw new Exception("Missing castle artwork: "+file);imp.textureType=TextureImporterType.Default;imp.alphaIsTransparency=true;imp.mipmapEnabled=false;imp.npotScale=TextureImporterNPOTScale.None;imp.isReadable=true;imp.maxTextureSize=4096;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.filterMode=FilterMode.Point;imp.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+file);}
    static Sprite Sprite(Texture2D t,string name,Rect r,float width,Vector2 pivot){string path=Folder+name+".asset";var old=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(old)return old;var sprite=UnityEngine.Sprite.Create(t,r,pivot,r.width/width,0,SpriteMeshType.FullRect);sprite.name=name;AssetDatabase.CreateAsset(sprite,path);return sprite;}
    static Rect Bounds(Texture2D t,Rect cell){int l=(int)cell.xMax,r=(int)cell.x,b=(int)cell.yMax,top=(int)cell.y;for(int y=(int)cell.y;y<(int)cell.yMax;y++)for(int x=(int)cell.x;x<(int)cell.xMax;x++)if(t.GetPixel(x,y).a>.45f){l=Mathf.Min(l,x);r=Mathf.Max(r,x);b=Mathf.Min(b,y);top=Mathf.Max(top,y);}if(r<=l||top<=b)throw new Exception("Empty castle prop");return new Rect(l,b,r-l+1,top-b+1);}
    static SpriteRenderer Art(string name,Sprite sprite,float x,float y,int order=3){var g=new GameObject(name);g.transform.SetParent(root,false);g.transform.position=new Vector3(x,y,0);var sr=g.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sortingOrder=order;return sr;}
    static SpriteRenderer Rect(string name,float x,float y,float w,float h,Color color,int order=3){var sr=Art(name,flat,x,y,order);sr.transform.localScale=new Vector3(w,h,1);sr.color=color;return sr;}
    static BoxCollider2D Solid(string name,float x,float y,float w,float h,bool merge=true){var g=new GameObject(name);g.layer=solid;g.transform.SetParent(merge?physics:root,false);g.transform.position=new Vector3(x,y,0);var box=g.AddComponent<BoxCollider2D>();box.size=new Vector2(w,h);if(merge)box.compositeOperation=Collider2D.CompositeOperation.Merge;return box;}
    static void Floor(float start,float end){for(float x=start;x<end;x+=6){var sr=Art("Castle masonry walkway",ground,x,groundY,0);sr.transform.localScale=new Vector3(Mathf.Min(6,end-x)/6,1,1);var baseRow=Art("Castle foundation backing",foundation,x,-2.5f,-1);baseRow.transform.localScale=sr.transform.localScale;}Solid("Stone floor collision",(start+end)/2,-.5f,end-start,1);}
    static CastlePoint2D Point(CastlePoint2D.Kind kind,float x,float y,string caption,string text="",bool room=false){var g=new GameObject(caption);g.transform.SetParent(root,false);g.transform.position=new Vector3(x,y,0);var p=g.AddComponent<CastlePoint2D>();p.kind=kind;p.caption=caption;p.text=text;p.room=room;return p;}
    static void Layer(SpriteRenderer sr,Camera cam,float ratio){var p=sr.gameObject.AddComponent<ParallaxForestLayer2D>();p.cameraTarget=cam.transform;p.followRatio=ratio;}
    public static void Create(){
        string[] previous={PrologueSetup040.ScenePath,ForestSetup050.ScenePath,LightForestSetup060.ScenePath,SwampMarshSetup070.ScenePath,DarkForestSetup100.ScenePath,VillageSetup2D.ScenePath};var before=previous.Select(File.ReadAllBytes).ToArray();
        var bg=Texture("Courtyard120.png");var room=Texture("SecretStudy120.png");var atlas=Texture("Props120.png");var floor=Texture("StoneFloor120.png");
        flat=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Flat.asset");solid=LayerMask.NameToLayer("DungeoSolid2D");ground=Sprite(floor,"CastleStoneGround140",new Rect(0,24,floor.width,floor.height-24),6,Vector2.zero);foundation=Sprite(floor,"CastleFoundation140b",new Rect(0,100,floor.width,420),6,Vector2.zero);
        var tops=new System.Collections.Generic.List<int>();for(int x=8;x<floor.width-8;x+=16){for(int y=floor.height-1;y>=0;y--)if(floor.GetPixel(x,y).a>.9f){tops.Add(y);break;}}tops.Sort();groundY=-(tops[tops.Count/2]-24)/ground.pixelsPerUnit-.025f;
        var props=new Sprite[6];float[] widths={8,2.1f,3.3f,4.1f,3.7f,2.5f};for(int i=0;i<6;i++){int col=i%3,row=1-i/3;int[] cuts={0,618,1105,1536};var cell=new Rect(cuts[col],row*atlas.height/2,cuts[col+1]-cuts[col],atlas.height/2);props[i]=Sprite(atlas,"CastleProp"+i,Bounds(atlas,cell),widths[i],new Vector2(.5f,0));}
        var scene=EditorSceneManager.OpenScene(VillageSetup2D.ScenePath);EditorSceneManager.SaveScene(scene,ScenePath);var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();var camera=Camera.main;foreach(var g in scene.GetRootGameObjects())if(g!=hero.gameObject&&g!=camera.gameObject)UnityEngine.Object.DestroyImmediate(g);
        hero.name="Hero — castle service gate";hero.transform.position=new Vector3(2.5f,-.052f,0);hero.GetComponent<SpriteRenderer>().color=Color.white;
        var heroDetail = hero.GetComponent<HeroDetailRenderer2D>();
        var heroArt = new SerializedObject(heroDetail);
        heroArt.FindProperty("artworkVerticalOffset").floatValue = -.055f;
        heroArt.ApplyModifiedPropertiesWithoutUndo();
        heroDetail.Initialize();
        heroDetail.ApplyCurrentFrame();
        camera.orthographicSize=4.1f;camera.backgroundColor=new Color(.12f,.13f,.21f);camera.transform.position=new Vector3(6.56f,2.3f,-10);var follow=camera.GetComponent<SideCamera2D>();follow.minX=6.56f;follow.maxX=329.44f;follow.lookAhead=2.1f;follow.height=2.3f;
        root=new GameObject("CASTLE — chapter six").transform;physics=new GameObject("Castle collision banks").transform;physics.gameObject.layer=solid;physics.gameObject.AddComponent<Rigidbody2D>().bodyType=RigidbodyType2D.Static;var composite=physics.gameObject.AddComponent<CompositeCollider2D>();composite.geometryType=CompositeCollider2D.GeometryType.Polygons;
        // One continuous perspective avoids a horizontal seam between two differently scaled views.
        var panorama=Art("Continuous castle courtyard",Sprite(bg,"CastleUnified140",new Rect(0,0,bg.width,bg.height),26,Vector2.zero),-4,-.90f,-40);Layer(panorama,camera,.975f);
        Floor(-24,152);Floor(160,257);Floor(StoneCrossing2D.CastleCourtyard.East,360);Floor(-84,-66);Solid("Castle west boundary",-.5f,3,1,12,false);Solid("Castle east boundary",336.5f,3,1,12,false);Solid("Study west boundary",-81f,3,1,12,false);Solid("Study east boundary",-69f,3,1,12,false);
        var chamber=Art("Separate secret study interior",Sprite(room,"SecretStudy120",new Rect(0,0,room.width,room.height),28,Vector2.zero),-78.4f,-.5f,-35);chamber.transform.localScale=Vector3.one*(6.8f/28f);
        var edge=Sprite(room,"StudyEdge140",new Rect(0,0,65,room.height),65f/room.width*6.8f,Vector2.zero);
        for(float x=-82;x< -68;x+=65f/room.width*6.8f)if(x< -78.35f||x> -71.7f)Art("Study edge masonry",edge,x,-.5f,-36);

        var crossing=StoneCrossing2D.CastleCourtyard;
        var rock=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/LightForest/Prop3.asset");
        foreach(float x in new[]{crossing.First,crossing.Second}){
            var stone=Art("Castle stepping stone",rock,x,-.36f,3);
            stone.transform.localScale=new Vector3(LightForestCrossing340.StoneWidth/3,.3f,1);
            stone.color=new Color(.58f,.61f,.72f);
            Solid("Stone ledge collision",x,(LightForestCrossing340.StoneTop-1)/2,LightForestCrossing340.StoneWidth,LightForestCrossing340.StoneTop+1);
        }
        var water=Rect("Courtyard crossing water",crossing.Midpoint,-1.9f,crossing.Width,3.5f,Color.white,1);
        water.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Dungeo2D/Art/Forest/ForestWater.mat");
        water.gameObject.AddComponent<WaterSurface2D>().currentSpeed=.35f;
        foreach(float x in new[]{18f,174f,320f})Art("Castle side door",props[2],x,-.08f,-8).transform.localScale=Vector3.one*.54f;
        var gFlow=new GameObject("Chapter six flow");var game=gFlow.AddComponent<Dungeo2DGame>();var chapter=gFlow.AddComponent<CastleChapter2D>();
        // Pressure gate: stepping on either side opens it long enough to cross, and it cannot close onto the hero.
        var gate=new GameObject("Timed pressure gate");gate.transform.SetParent(root,false);gate.transform.position=new Vector3(98,0,0);var pressure=gate.AddComponent<CastlePressureGate2D>();chapter.pressureGate=pressure;pressure.barrier=Solid("Timed gate collision",98,1.7f,.6f,3.4f,false);pressure.bars=new GameObject("Timed gate moving bars").transform;pressure.bars.SetParent(gate.transform,false);
        for(int i=0;i<7;i++){var bar=Rect("Iron portcullis bar",97.2f+i*.27f,1.65f,.08f,3.3f,new Color(.3f,.32f,.4f),5);bar.transform.SetParent(pressure.bars,true);}pressure.westPlate=Rect("West pressure plate",89,.025f,1.3f,.1f,new Color(.42f,.38f,.32f),4);pressure.eastPlate=Rect("East pressure plate",105,.025f,1.3f,.1f,new Color(.42f,.38f,.32f),4);
        Point(CastlePoint2D.Kind.Reaction,85,.65f,"Реакция на решётку","На полу две тяжёлые плиты. Нажму на ближнюю — и попробую пройти, пока решётка поднята.");
        // Physical drawbridge; only the final third sword hit releases the span.
        var winch=Art("Drawbridge winch",props[1],147,-.03f,5);winch.transform.localScale=Vector3.one*.6f;var bridge=winch.gameObject.AddComponent<CastleDrawbridge2D>();chapter.drawbridge=bridge;bridge.tether=Rect("Frayed bridge fastening",146.8f,.70f,.08f,.55f,new Color(.72f,.58f,.35f),6);bridge.span=new GameObject("Lowering drawbridge pivot").transform;bridge.span.SetParent(root,false);bridge.span.position=new Vector3(152,-.05f,0);var deck=Sprite(atlas,"DrawbridgeDeck120",new Rect(130,atlas.height-480,370,115),8,new Vector2(.5f,0));var timber=Art("Drawbridge timber",deck,156,-.13f,3);timber.transform.localScale=new Vector3(1,.2f,1);timber.transform.SetParent(bridge.span,true);bridge.span.localRotation=Quaternion.Euler(0,0,75);bridge.crossing=Solid("Lowered bridge crossing",156,-.15f,8,.3f,false);bridge.crossing.enabled=false;
        Point(CastlePoint2D.Kind.Winch,146,.65f,"Осмотреть крепление моста");
        var bag=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Prologue/Character9.asset");foreach(float x in new[]{48f,128f,283f}){var a=Art("Castle supply bag",bag,x,.05f,4);a.transform.localScale=Vector3.one*.5f;Point(CastlePoint2D.Kind.Cache,x,.65f,"Забрать зелье из припасов").signal=a;}
        Point(CastlePoint2D.Kind.Camp,227,.65f,"Перевязать раны в караульной");Art("Guardroom supplies",props[4],227,-.03f,-3).transform.localScale=Vector3.one*.40f;
        Point(CastlePoint2D.Kind.Tracks,12,.65f,"Осмотреть следы повозок","Колёса прошли здесь недавно. На камнях осталась полоска ткани с деревенским узором. Пленных вели живыми.");
        Point(CastlePoint2D.Kind.Order,63,.65f,"Прочитать караульный приказ","«Сменить караул у лестницы. Чужих во внутренний двор не пропускать. Складские двери держать закрытыми». Подпись стёрта, но печать Редклиффа на месте.");
        Point(CastlePoint2D.Kind.SecretDoor,174,.65f,"Отодвинуть знамя и войти в комнату");
        Point(CastlePoint2D.Kind.Reaction,170,.65f,"Реакция на сквозняк","Пламя фонаря колышется, хотя двор закрыт стенами. Из-под знамени тянет холодом.");
        Point(CastlePoint2D.Kind.Reaction,202,.65f,"Реакция на царапины","На двери царапины с внутренней стороны. Люди пытались выбраться. Я ещё успею им помочь.");
        Point(CastlePoint2D.Kind.Reaction,271,.65f,"Реакция на отдалённый звук","Снизу донёсся стук. Три коротких удара... Это не ветер. Кто-то ждёт под двором.");
        Point(CastlePoint2D.Kind.EscapeOrder,326,.65f,"Прочитать караульный приказ","«Заключённых оставить под северной лестницей. Ключ от клеток передать лично мне. При тревоге ждать приказа у нижних ворот». Ключ от клеток остаётся у Редклиффа. Он ещё в своих покоях.");Art("Abandoned lord desk",props[4],326,-.03f,2).transform.localScale=Vector3.one*.43f;
        Point(CastlePoint2D.Kind.Exit,334,.65f,"Войти во внутренние покои");
        // Optional interior, isolated at negative X. Same scene keeps every courtyard state intact.
        Point(CastlePoint2D.Kind.ReturnDoor,-77.7f,.65f,"Вернуться во двор",room:true);
        var clue=Point(CastlePoint2D.Kind.PuzzleClue,-77f,.9f,"Прочитать каменную плиту","«Первым путь хранит Волк. За ним ступает Олень. Последним следит Ворон». Похоже, гербы на трёх кругах можно повернуть.",true);
        Rect[] heads={new Rect(376,atlas.height-875,128,155),new Rect(105,atlas.height-875,125,190),new Rect(230,atlas.height-875,140,215)};chapter.emblemSprites=new Sprite[3];for(int i=0;i<3;i++)chapter.emblemSprites[i]=Sprite(atlas,"HeraldicHead"+i,heads[i],1.1f,new Vector2(.5f,.5f));
        var discShader=AssetDatabase.LoadAssetAtPath<Shader>(Folder+"HeraldicDisc120.shader");chapter.emblemMaterials=new Material[3];for(int i=0;i<3;i++){string path=Folder+"HeraldicDisc"+i+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(discShader);AssetDatabase.CreateAsset(m,path);}var r=chapter.emblemSprites[i].rect;m.SetVector("_SpriteRect",new Vector4(r.x/atlas.width,r.y/atlas.height,r.width/atlas.width,r.height/atlas.height));chapter.emblemMaterials[i]=m;EditorUtility.SetDirty(m);}
        float[] dialX={-76.36f,-75.37f,-74.42f};chapter.dials=new SpriteRenderer[3];for(int i=0;i<3;i++){chapter.dials[i]=Art("Rotating heraldic disc "+i,chapter.emblemSprites[0],dialX[i],1.72f,5);chapter.dials[i].transform.localScale=Vector3.one*.58f;chapter.dials[i].sharedMaterial=chapter.emblemMaterials[0];var p=Point(CastlePoint2D.Kind.Dial,dialX[i],.8f,"Повернуть герб "+(i+1),room:true);p.slot=i;}
        chapter.secretNiche=Art("Closed study niche",props[5],-72.35f,1.7f,3);chapter.secretNiche.transform.localScale=Vector3.one*.25f;chapter.secretNiche.color=new Color(.37f,.4f,.48f);var letter=chapter.secretNiche;Point(CastlePoint2D.Kind.SecretLetter,-72.35f,.8f,"Забрать тайную запись","«Если лорд запирает северную лестницу, проходите через старую караульную. Под гербом волка скрыта запасная задвижка. В клетках держат жителей деревни — не давайте увести их к нижним воротам». Снизу приписка: «Ключи всегда у Редклиффа».",true).signal=letter;
        // Room and street share the same zoom; enlarge the room uniformly around its centre.
        foreach(var sr in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))if(sr.name=="Separate secret study interior"||sr.name=="Study edge masonry"||sr.name.StartsWith("Rotating heraldic disc ")||sr.name=="Closed study niche"){
            var pos=sr.transform.position;sr.transform.position=new Vector3(-75+(pos.x+75)*1.5f,pos.y*1.5f,pos.z);sr.transform.localScale*=1.5f;
        }
        foreach(var point in UnityEngine.Object.FindObjectsByType<CastlePoint2D>(FindObjectsSortMode.None))if(point.room){var pos=point.transform.position;point.transform.position=new Vector3(-75+(pos.x+75)*1.5f,pos.y,pos.z);}
        ArrangeStudyPuzzle(chapter,clue,props[3]);
        var source=EditorSceneManager.OpenScene(Dungeo2DSetup.ScenePath,OpenSceneMode.Additive);var originals=source.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<EnemyGuard2D>()).ToArray();
        CastleWarriors121.CreateInstances(originals,scene,new[]{38f,123f,232f,306f});
        EditorSceneManager.CloseScene(source,true);SceneManager.SetActiveScene(scene);EditorSceneManager.SaveScene(scene,ScenePath);VillageSetup2D.SetBuildScenes();AssetDatabase.SaveAssets();
        for(int i=0;i<previous.Length;i++)if(!before[i].SequenceEqual(File.ReadAllBytes(previous[i])))throw new Exception("Previous scene changed: "+previous[i]);
        Debug.Log("DUNGEO_CASTLE120_CREATED length=336 guards=4 secret_room=true pressure_gate=true sword_drawbridge=true previous_scenes_preserved=true");
    }
    internal static void ArrangeStudyPuzzle(CastleChapter2D chapter,CastlePoint2D clue,Sprite plaque){
        // Align the interactive seals with the three rings painted in SecretStudy120.
        float[] centers={-76.97f,-75.57f,-74.18f};
        for(int i=0;i<centers.Length;i++){
            var dial=chapter.dials[i];
            dial.transform.position=new Vector3(centers[i],2.68f,0);
            var size=dial.sprite.bounds.size;
            dial.transform.localScale=Vector3.one*(CastleChapter2D.EmblemDiameter/Mathf.Max(size.x,size.y));
        }
        clue.caption="Прочитать каменную плиту";
        clue.name="Study clue plaque";
        clue.transform.position=new Vector3(centers[1],.93f,0);
        if(!clue.signal){
            var relief=new GameObject("Carved wolf, stag and raven");
            relief.transform.SetParent(clue.transform,false);
            clue.signal=relief.AddComponent<SpriteRenderer>();
        }
        clue.signal.transform.position=new Vector3(centers[1],.32f,0);
        clue.signal.transform.localScale=Vector3.one*(1.83f/plaque.bounds.size.x);
        clue.signal.sprite=plaque;
        clue.signal.sortingOrder=4;
    }
    public static void CreateAndRender(){Create();Render();}
    public static void Render(){foreach(float x in new[]{6.56f,38f,96f,123f,150f,175f,-75f,326f}){EditorSceneManager.OpenScene(ScenePath);var camera=Camera.main;camera.orthographicSize=4.1f;camera.GetComponent<SideCamera2D>().enabled=false;camera.transform.position=new Vector3(x,x<0?1.9f:2.3f,-10);var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();hero.transform.position=new Vector3(x<0?-78.45f:x-3,-.052f,0);foreach(var d in UnityEngine.Object.FindObjectsByType<CharacterDetailRenderer2D>(FindObjectsSortMode.None)){d.Initialize();d.ApplyCurrentFrame();}foreach(var e in UnityEngine.Object.FindObjectsByType<EnemyGuard2D>(FindObjectsSortMode.None)){bool show=(x==38||x==123)&&Mathf.Abs(e.transform.position.x-x)<.1f;e.gameObject.SetActive(show);if(show)e.GetComponent<SwampCreatureArtwork2D>().Initialize();}if(x>0)foreach(var layer in UnityEngine.Object.FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None))layer.Apply();Capture(camera,"Castle140-"+x.ToString("0",System.Globalization.CultureInfo.InvariantCulture)+".png");}}
    static void Capture(Camera camera,string name){var rt=new RenderTexture(1440,900,24);camera.targetTexture=rt;camera.Render();var old=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(1440,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1440,900),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Directory.GetParent(Application.dataPath).FullName,name),image.EncodeToPNG());camera.targetTexture=null;RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);}
}
