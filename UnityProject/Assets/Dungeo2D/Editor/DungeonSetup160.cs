using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class DungeonSetup160 {
    public const string ScenePath="Assets/Scenes/DungeonDepths2D.unity";const string Folder="Assets/Dungeo2D/Art/Dungeon160/";
    const string DetailFolder=Folder+"Mechanisms/";
    static Transform root;static Sprite flat,stone,foundation,bell,saw,valve,clock;static float floorY;static int solid;
    [MenuItem("Dungeo Hero/История/Начать восьмую локацию — подземелье")]
    public static void Open(){if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;foreach(string key in new[]{"DungeoStartForest","DungeoStartLightForest","DungeoStartSwamp","DungeoStartDark","DungeoStartCastle","DungeoStartThrone"})SessionState.SetBool(key,false);SessionState.SetBool("DungeoStartField",false);SessionState.SetBool("DungeoStartDungeon",true);EditorSceneManager.OpenScene(ScenePath);Dungeo2DSetup.SetPlayScene();}
    static SpriteRenderer Art(string name,Sprite sprite,float x,float y,int order=3){var g=new GameObject(name);g.transform.SetParent(root,false);g.transform.position=new Vector3(x,y,0);var sr=g.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sortingOrder=order;return sr;}
    static SpriteRenderer Rect(string name,float x,float y,float w,float h,Color c,int order=3){var sr=Art(name,flat,x,y,order);sr.transform.localScale=new Vector3(w,h,1);sr.color=c;return sr;}
    static BoxCollider2D Solid(string name,float x,float y,float w,float h){var g=new GameObject(name);g.transform.SetParent(root,false);g.layer=solid;g.transform.position=new Vector3(x,y,0);var b=g.AddComponent<BoxCollider2D>();b.size=new Vector2(w,h);return b;}
    static void Floor(float a,float b){for(float x=a;x<b;x+=6){float w=Mathf.Min(6,b-x);var s=Art("Dungeon masonry floor",stone,x,floorY,0);s.transform.localScale=new Vector3(w/6,1,1);for(float y=-3.6f;y< -1.3f;y+=1.1f){var f=Art("Dungeon deep foundation",foundation,x,y,-1);f.transform.localScale=new Vector3(w/6,1,1);}}Solid("Walkway collision",(a+b)/2,-.5f,b-a,1);}
    static void Label(string text,float x,float y,float size=.1f){var g=new GameObject("Carved inscription — "+text);g.transform.SetParent(root,false);g.transform.position=new Vector3(x,y,0);var t=g.AddComponent<TextMesh>();t.text=text;t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=64;t.characterSize=size;t.anchor=TextAnchor.MiddleCenter;t.color=new Color(.92f,.76f,.48f);var sr=t.GetComponent<MeshRenderer>();sr.sharedMaterial=t.font.material;sr.sortingOrder=9;}
    static DungeonMechanism160 Point(DungeonMechanism160.Kind kind,float x,string caption,string text="",int slot=0,float y=.65f){var g=new GameObject(caption);g.transform.SetParent(root,false);g.transform.position=new Vector3(x,y,0);var p=g.AddComponent<DungeonMechanism160>();p.kind=kind;p.slot=slot;p.caption=caption;p.text=text;return p;}
    static void Clue(float x,string text){Point(DungeonMechanism160.Kind.Clue,x,"Прочитать надпись",text);Rect("Inscription slab",x,1.25f,.65f,.8f,Color.white);}
    static DungeonGate160 Gate(int puzzle,float x){var obj=new GameObject("Mechanism gate "+puzzle);obj.transform.SetParent(root,false);obj.transform.position=new Vector3(x,0,0);var gate=obj.AddComponent<DungeonGate160>();gate.puzzle=puzzle;gate.barrier=Solid("Gate blocker",x,1.7f,.5f,3.4f);gate.bars=new GameObject("Sliding bars").transform;gate.bars.SetParent(obj.transform,false);for(int i=0;i<7;i++){var bar=Rect("Forged iron bar",x-.7f+i*.23f,1.55f,.055f,3.1f,new Color(.36f,.38f,.38f),5);bar.transform.SetParent(gate.bars,true);}foreach(float h in new[]{.3f,2.6f}){var brace=Rect("Gate horizontal brace",x, h,1.6f,.12f,new Color(.4f,.36f,.28f),6);brace.transform.SetParent(gate.bars,true);}return gate;}
    static DungeonPlatform160 Platform(float x,float y,float width,DungeonPlatform160.Motion? mode=null,float distance=2,float period=4){var g=new GameObject(mode.HasValue?mode.Value+" platform":"Stone parkour ledge");g.transform.SetParent(root,false);g.transform.position=new Vector3(x,y,0);g.layer=solid;var box=g.AddComponent<BoxCollider2D>();box.size=new Vector2(width,.26f);box.offset=new Vector2(0,-.13f);var sr=Art("Platform detailed stone",stone,x-width/2,y+floorY*.4f,2);sr.transform.localScale=new Vector3(width/6,.4f,1);sr.transform.SetParent(g.transform,true);if(mode==DungeonPlatform160.Motion.Crumble)sr.color=new Color(.85f,.74f,.59f);if(!mode.HasValue)return null;if(mode!=DungeonPlatform160.Motion.Crumble)foreach(float side in new[]{-1f,1f}){var chain=Rect("Platform suspension chain",x+side*width*.37f,y+3,.035f,6,new Color(.38f,.36f,.28f),-4);chain.transform.SetParent(g.transform,true);}var body=g.AddComponent<Rigidbody2D>();body.bodyType=RigidbodyType2D.Kinematic;body.interpolation=RigidbodyInterpolation2D.Interpolate;var p=g.AddComponent<DungeonPlatform160>();p.motion=mode.Value;p.body=body;p.surface=box;p.distance=distance;p.period=period;return p;}
    static void Hazard(float x,float phase){var g=new GameObject("Swinging dungeon blade");g.transform.SetParent(root,false);g.transform.position=new Vector3(x,3.4f,0);var h=g.AddComponent<DungeonHazard160>();h.phase=phase;h.arm=new GameObject("Pendulum arm").transform;h.arm.SetParent(g.transform,false);var chain=Rect("Blade chain",x,2.2f,.045f,2.4f,new Color(.4f,.37f,.3f),5);chain.transform.SetParent(h.arm,true);var blade=new GameObject("Metal blade");blade.transform.SetParent(h.arm,false);blade.transform.localPosition=Vector3.down*2.4f;h.blade=blade.transform;var sr=Art("Detailed steel saw",saw,x,1,6);sr.transform.SetParent(blade.transform,true);}
    static Sprite Prop(Texture2D t,int index,string name,float height){string path=Folder+name+".asset";var old=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(old)return old;int left=(index+1)*t.width/3,right=index*t.width/3,bottom=t.height,top=0;for(int y=0;y<t.height;y++)for(int x=index*t.width/3;x<(index+1)*t.width/3;x++)if(t.GetPixel(x,y).a>.45f){left=Mathf.Min(left,x);right=Mathf.Max(right,x);bottom=Mathf.Min(bottom,y);top=Mathf.Max(top,y);}var rect=new Rect(left,bottom,right-left+1,top-bottom+1);var sprite=Sprite.Create(t,rect,index==0?new Vector2(.5f,.5f):new Vector2(.5f,0),rect.height/height,0,SpriteMeshType.FullRect);AssetDatabase.CreateAsset(sprite,path);return sprite;}

    internal static void ApplyPropArt(Transform chapterRoot){
        var tablet=LoadProp("StoneTablet");
        var handle=LoadProp("ValveHandle");
        var lens=LoadProp("SignalLens");
        var housing=LoadProp("CelestialDial");
        var pointer=LoadProp("SealPointer");
        var chain=LoadProp("IronChain");
        var socket=LoadProp("WeightSocket");
        var plate=LoadProp("PressurePlate");
        var lantern=LoadProp("CheckpointLantern");
        foreach(var prop in chapterRoot.GetComponentsInChildren<SpriteRenderer>(true)){
            switch(prop.name){
                case "Inscription slab": SetProp(prop,tablet,.86f,1.04f);break;
                case "Bronze valve handle":
                    SetProp(prop,handle,.73f,.21f);
                    prop.transform.position=new Vector3(prop.transform.position.x,.96f,prop.transform.position.z);
                    break;
                case "Valve indicator": SetProp(prop,lens,.21f,.21f,DungeonMechanism160.ValveLampOff);break;
                case "Dial carved housing": SetProp(prop,housing,1.08f,1.08f);break;
                case "Rotating seal pointer": SetProp(prop,pointer,.17f,.76f);break;
                case "Seal centre": SetProp(prop,lens,.17f,.17f,new Color(.6f,.83f,.95f));break;
                case "Platform suspension chain": SetChain(prop,chain,.10f,6f);break;
                case "Blade chain": SetChain(prop,chain,.13f,2.4f);break;
                case "Weight pressure socket": SetProp(prop,socket,1.25f,.21f);break;
                case "Second pressure plate": SetProp(prop,plate,1.25f,.18f);break;
                case "Checkpoint lantern": SetProp(prop,lantern,.43f,.80f);break;
            }
        }
        foreach(var mechanism in chapterRoot.GetComponentsInChildren<DungeonMechanism160>(true)){
            if(mechanism.kind==DungeonMechanism160.Kind.Dial)mechanism.SetDialPose(0);
        }
        foreach(var label in chapterRoot.GetComponentsInChildren<TextMesh>(true)){
            if(label.text=="≡"||label.text=="◆"||label.text=="0 · 1 · 2")UnityEngine.Object.DestroyImmediate(label.gameObject);
        }
    }

    internal static void AnchorProps(Transform chapterRoot){
        if(chapterRoot.Find("Dungeon prop supports"))return;
        var supports=new GameObject("Dungeon prop supports").transform;
        supports.SetParent(chapterRoot,false);
        var frame=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Resources/Gate350/StoneGateFrame.png");
        var pier=SupportSprite(frame.texture,"Mechanism support pier",new Rect(1,0,71,frame.rect.height),71,
            new Vector2(.5f,0));
        var corbel=SupportSprite(frame.texture,"Platform stone corbel",new Rect(3,445,68,118),68,
            new Vector2(.5f,0));
        var beam=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Castle120/DrawbridgeDeck120.asset");
        var fastener=LoadProp("SignalLens");
        var darkStone=new Color(.62f,.70f,.76f);
        var iron=new Color(.53f,.59f,.63f);
        foreach(var prop in chapterRoot.GetComponentsInChildren<SpriteRenderer>(true)){
            float x=prop.transform.position.x;
            switch(prop.name){
                case "Inscription slab":
                    Mount(supports,"Tablet stone pier",pier,x,-.04f,1.02f,1.9f,darkStone);
                    break;
                case "Dial carved housing":
                    Mount(supports,"Celestial seal plinth",pier,x,-.04f,.78f,1.09f,darkStone);
                    break;
                case "Checkpoint lantern":
                    Mount(supports,"Lantern wall pier",pier,x+.14f,-.04f,.38f,2.18f,darkStone,-3);
                    break;
                case "Ancient bell":
                    Mount(supports,"Bell mounting post",pier,x,-.04f,.57f,2.05f,darkStone);
                    break;
                case "Platform detailed stone":
                    var platform=prop.GetComponentInParent<DungeonPlatform160>();
                    if(!platform||platform.motion==DungeonPlatform160.Motion.Crumble){
                        var deck=prop.transform.parent.GetComponent<BoxCollider2D>();
                        foreach(float side in new[]{-1f,1f}){
                            float anchorX=deck.transform.position.x+side*deck.size.x*.31f;
                            Mount(supports,"Ledge stone corbel",corbel,anchorX,deck.transform.position.y-.83f,
                                .43f,.62f,darkStone,1);
                        }
                    }
                    break;
                case "Valve indicator":
                    prop.transform.position=new Vector3(x,1.31f,prop.transform.position.z);
                    break;
            }
        }
        foreach(var plateNumber in chapterRoot.GetComponentsInChildren<TextMesh>(true)){
            if(plateNumber.text=="I"||plateNumber.text=="II"||plateNumber.text=="III")
                plateNumber.characterSize=.072f;
            if(plateNumber.text!=DungeonChapter160.GateOpenSeconds.ToString())continue;
            var pos=plateNumber.transform.position;
            Mount(supports,"Timer number bezel",fastener,pos.x,pos.y,.29f,.29f,iron,8);
            plateNumber.characterSize=.058f;
        }
        foreach(var platform in chapterRoot.GetComponentsInChildren<DungeonPlatform160>(true)){
            if(platform.motion==DungeonPlatform160.Motion.Crumble)continue;
            const float ceiling=4.85f;
            var chains=platform.GetComponentsInChildren<SpriteRenderer>().Where(r=>r.name=="Platform suspension chain").ToArray();
            float center=platform.transform.position.x;
            float travel=platform.motion==DungeonPlatform160.Motion.Horizontal?platform.distance:0;
            float width=platform.surface.size.x+travel+.55f;
            Mount(supports,"Fixed overhead suspension beam",beam,center+travel*.5f,ceiling-.01f,width,.31f,iron,-2);
            foreach(float side in new[]{-1f,1f}){
                float x=center+travel*.5f+side*(width*.5f-.18f);
                Mount(supports,"Beam stone hanger",pier,x,ceiling+.16f,.40f,2.15f,darkStone,-3);
            }
            foreach(var chain in chains)
                Mount(platform.transform,"Platform chain eyelet",fastener,chain.transform.position.x,
                    platform.transform.position.y-.06f,.18f,.18f,iron,3);
            platform.SetSuspension(chains,ceiling);
        }
        foreach(var hazard in chapterRoot.GetComponentsInChildren<DungeonHazard160>(true)){
            var pivot=hazard.arm.position;
            Mount(supports,"Pendulum stone hanger",pier,pivot.x,pivot.y-.18f,.56f,3.65f,darkStone,-3);
            Mount(supports,"Pendulum axle",fastener,pivot.x,pivot.y,.37f,.37f,iron,7);
        }
    }

    static SpriteRenderer Mount(Transform parent,string name,Sprite sprite,float x,float y,float width,float height,
        Color tint,int order=1){
        var mount=new GameObject(name).AddComponent<SpriteRenderer>();
        mount.transform.SetParent(parent,false);
        mount.transform.position=new Vector3(x,y,0);
        mount.sortingOrder=order;
        SetProp(mount,sprite,width,height,tint);
        return mount;
    }

    static Sprite SupportSprite(Texture2D texture,string name,Rect rect,float ppu,Vector2 pivot){
        string path=DetailFolder+name+".asset";
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if(sprite)return sprite;
        sprite=UnityEngine.Sprite.Create(texture,rect,pivot,ppu,0,SpriteMeshType.FullRect);
        sprite.name=name;
        AssetDatabase.CreateAsset(sprite,path);
        return sprite;
    }

    static Sprite LoadProp(string name){
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(DetailFolder+name+".png");
        if(!sprite)throw new Exception("Missing dungeon artwork: "+name);
        return sprite;
    }

    static void SetProp(SpriteRenderer prop,Sprite sprite,float width,float height,Color? tint=null){
        prop.sprite=sprite;
        prop.color=tint??Color.white;
        prop.transform.localScale=new Vector3(width/sprite.bounds.size.x,height/sprite.bounds.size.y,1);
    }

    static void SetChain(SpriteRenderer prop,Sprite sprite,float width,float length){
        float scale=width/sprite.bounds.size.x;
        prop.sprite=sprite;
        prop.color=new Color(.76f,.81f,.85f);
        prop.transform.localScale=new Vector3(scale,scale,1);
        prop.drawMode=SpriteDrawMode.Tiled;
        prop.size=new Vector2(sprite.bounds.size.x,length/scale);
    }

    public static void ApplyPrisonCells(){
        var scene=EditorSceneManager.OpenScene(ScenePath);
        root=scene.GetRootGameObjects().Single(obj=>obj.name=="DUNGEON VIII — puzzles and traversal").transform;
        AddPrisonCells();
        EditorSceneManager.SaveScene(scene);
    }

    static void AddPrisonCells(){
        var previous=root.Find("Prison cells");
        if(previous)UnityEngine.Object.DestroyImmediate(previous.gameObject);
        var chapterRoot=root;
        root=new GameObject("Prison cells").transform;
        root.SetParent(chapterRoot,false);

        var frame=Resources.Load<Sprite>("Gate350/StoneGateFrame");
        var grille=Resources.Load<Sprite>("Gate350/ForgedGrille");
        var dark=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Flat.asset");
        Cell(348.4f,0,"КУЗНЕЦ","Ты из Тихого Брода? Ключ от камер Редклифф носит при себе. Я видел, как он вышел через служебную дверь.",
            "Держитесь. Я догоню его и вернусь с ключом.");
        Cell(351.35f,3,"ЖИТЕЛЬНИЦА ТИХОГО БРОДА","Мы уж думали, никто нас не найдёт. За дверью есть старый сток. Он выведет тебя прямо на поле.",
            "Знаю, куда идти. Передай остальным, что я вернусь.");
        root=chapterRoot;

        void Cell(float x,int survivor,string speaker,string line,string reply){
            const float floor=.025f, frameWidth=2.65f, frameHeight=2.9f;
            var recess=Art("Cell recess",dark,x,floor+1.2f,-9);
            recess.transform.localScale=new Vector3(2.13f,2.4f,1);
            recess.color=new Color(.015f,.018f,.027f,.88f);

            var sprite=AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Dungeo2D/Art/Finale230/Survivor230-{survivor}.asset");
            var person=Art(speaker,sprite,survivor==0?x:x+.16f,floor+.075f,-8);
            person.transform.localScale=Vector3.one*(HumanProportions2D.StandingHeight/sprite.bounds.size.y);
            person.color=new Color(.78f,.74f,.71f);
            person.flipX=survivor==0;

            PlaceCellSprite("Locked iron bars",grille,x,floor,1.84f,2.43f,-7,new Color(.76f,.79f,.84f));
            PlaceCellSprite("Masonry and guide rails",frame,x,floor,frameWidth,frameHeight,-6,new Color(.79f,.84f,.89f));

            var point=Point(DungeonMechanism160.Kind.Prisoner,x,survivor==0?"Поговорить с кузнецом":"Поговорить с жительницей",line);
            point.speaker=speaker;
            point.reply=reply;
        }
    }

    static void PlaceCellSprite(string name,Sprite sprite,float x,float threshold,float width,float height,int order,Color tint){
        var art=Art(name,sprite,x,threshold,order);
        var bounds=sprite.bounds;
        art.transform.localScale=new Vector3(width/bounds.size.x,height/bounds.size.y,1);
        art.transform.position-=new Vector3(bounds.center.x*art.transform.localScale.x,bounds.min.y*art.transform.localScale.y,0);
        art.color=tint;
    }

    public static void Create(){
        var preserved=Directory.GetFiles("Assets/Scenes","*.unity").Where(p=>p!=ScenePath).ToDictionary(p=>p,File.ReadAllBytes);
        flat=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Flat.asset");stone=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Castle120/CastleStoneGround140.asset");foundation=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Castle120/CastleFoundation140b.asset");bell=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Throne130/RoyalBell130.asset");solid=LayerMask.NameToLayer("DungeoSolid2D");var texture=stone.texture;var tops=new System.Collections.Generic.List<int>();for(int x=8;x<texture.width-8;x+=16)for(int y=texture.height-1;y>=0;y--)if(texture.GetPixel(x,y).a>.9f){tops.Add(y);break;}tops.Sort();floorY=-(tops[tops.Count/2]-24)/stone.pixelsPerUnit-.025f;
        var importer=(TextureImporter)AssetImporter.GetAtPath(Folder+"DungeonPanorama160.png");importer.textureType=TextureImporterType.Default;importer.isReadable=true;importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=4096;importer.filterMode=FilterMode.Point;importer.SaveAndReimport();var bg=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"DungeonPanorama160.png");var panorama=AssetDatabase.LoadAssetAtPath<Sprite>(Folder+"DungeonPanorama160.asset");if(!panorama){panorama=Sprite.Create(bg,new Rect(0,0,bg.width,bg.height),new Vector2(.5f,0),bg.width/30f,0,SpriteMeshType.FullRect);AssetDatabase.CreateAsset(panorama,Folder+"DungeonPanorama160.asset");}
        var propsImporter=(TextureImporter)AssetImporter.GetAtPath(Folder+"DungeonProps160.png");propsImporter.textureType=TextureImporterType.Default;propsImporter.isReadable=true;propsImporter.alphaIsTransparency=true;propsImporter.mipmapEnabled=false;propsImporter.npotScale=TextureImporterNPOTScale.None;propsImporter.textureCompression=TextureImporterCompression.Uncompressed;propsImporter.maxTextureSize=4096;propsImporter.filterMode=FilterMode.Point;propsImporter.SaveAndReimport();var props=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"DungeonProps160.png");saw=Prop(props,0,"DungeonSaw160",.8f);valve=Prop(props,1,"DungeonValve160",1.35f);clock=Prop(props,2,"DungeonClock160",1.25f);
        var scene=EditorSceneManager.OpenScene(VillageSetup2D.ScenePath);EditorSceneManager.SaveScene(scene,ScenePath);var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();var cam=Camera.main;foreach(var obj in scene.GetRootGameObjects())if(obj!=hero.gameObject&&obj!=cam.gameObject)UnityEngine.Object.DestroyImmediate(obj);hero.transform.position=new Vector3(3,-.052f,0);cam.orthographicSize=4.1f;cam.backgroundColor=new Color(.02f,.03f,.04f);cam.transform.position=new Vector3(6.56f,2.3f,-10);var follow=cam.GetComponent<SideCamera2D>();follow.target=hero.transform;follow.minX=6.56f;follow.maxX=353.44f;follow.lookAhead=2.1f;follow.height=2.3f;root=new GameObject("DUNGEON VIII — puzzles and traversal").transform;
        for(int i=0;i<9;i++){var sr=Art("Dungeon parallax panorama",panorama,-9+i*30,-3,-40);sr.flipX=i%2!=0;var layer=sr.gameObject.AddComponent<ParallaxForestLayer2D>();layer.cameraTarget=cam.transform;layer.followRatio=.65f;}
        foreach(var span in new[]{new Vector2(-12,28),new Vector2(40,70),new Vector2(98,130),new Vector2(160,184),new Vector2(208,238),new Vector2(274,318),new Vector2(344,372)})Floor(span.x,span.y);
        Solid("Dungeon west boundary",-.5f,3,1,15);Solid("Dungeon east boundary",360.5f,3,1,15);
        Platform(12,.55f,2.2f);Platform(16,1.1f,2.2f);Platform(20,.55f,2.2f);
        foreach(var p in new[]{new Vector2(30,.3f),new Vector2(33.5f,.8f),new Vector2(37,.3f)})Platform(p.x,p.y,2.2f);
        Platform(72.5f,.3f,2.4f);Platform(76.2f,.55f,2.4f,DungeonPlatform160.Motion.Horizontal,5,5);foreach(var p in new[]{new Vector2(84,.5f),new Vector2(87.5f,1),new Vector2(91,.6f),new Vector2(94.5f,.2f)})Platform(p.x,p.y,2.4f);
        for(int i=0;i<8;i++)Platform(132+i*3.5f,i%3*.35f,2.5f,DungeonPlatform160.Motion.Crumble);
        Platform(171,.55f,1.7f);Platform(174,.7f,1.7f);
        Platform(186.5f,.2f,2.4f);Platform(190,.4f,2.4f,DungeonPlatform160.Motion.Vertical,1,3);Platform(193.5f,.3f,2.4f);Platform(197,.5f,2.4f,DungeonPlatform160.Motion.Horizontal,3,4);Platform(203.5f,.2f,2.6f);
        for(int i=0;i<10;i++){float x=240+i*3.5f;Platform(x,i%3*.35f,2.5f,i==3||i==7?DungeonPlatform160.Motion.Crumble:(DungeonPlatform160.Motion?)null);}Hazard(249,.3f);Hazard(267,2);
        for(int i=0;i<7;i++)Platform(320+i*3.5f,(i%3)*.35f,2.5f,i==2||i==5?DungeonPlatform160.Motion.Crumble:(DungeonPlatform160.Motion?)null);Hazard(331,1);
        var flow=new GameObject("Dungeon chapter flow");flow.AddComponent<Dungeo2DGame>();var chapter=flow.AddComponent<DungeonChapter160>();chapter.gates=new[]{Gate(0,60),Gate(1,124),Gate(2,177),Gate(3,230),Gate(4,309)};
        Clue(7,"Прыгайте по каменным уступам. У фонарей сохраняется место возврата. Падение не отнимает здоровье, а механизмы остаются решёнными.");Clue(43,"На камне три цифры: III → I → II. Колокола нужно ударить в этом порядке. Ошибка сбрасывает мелодию.");
        for(int i=0;i<3;i++){float x=46+i*4;var p=Point(DungeonMechanism160.Kind.Bell,x,"Ударить колокол "+(i+1),slot:i);p.handle=Art("Ancient bell",bell,x,.7f,4).transform;p.handle.localScale=Vector3.one*.6f;Label(new[]{"I","II","III"}[i],x,1.85f,.12f);}
        Clue(105,"Чтобы снизить воду, откройте крайние каналы, а средний оставьте закрытым. Положение рычага и свет показывают состояние.");
        for(int i=0;i<3;i++){float x=110+i*4;var p=Point(DungeonMechanism160.Kind.Valve,x,"Повернуть вентиль "+(i+1),slot:i);Art("Detailed valve pedestal",valve,x,0,4);p.handle=Rect("Bronze valve handle",x,1.1f,.7f,.12f,new Color(.65f,.49f,.28f),5).transform;p.lamp=Rect("Valve indicator",x,1.45f,.15f,.15f,new Color(.22f,.29f,.34f),6);}
        Clue(164,$"Песочные часы держат решётку лишь {DungeonChapter160.GateOpenSeconds} секунд. Нажмите рычаг, перепрыгните ступени и пройдите до конца отсчёта.");Point(DungeonMechanism160.Kind.Timer,167,"Запустить временную решётку");Art("Hourglass mechanism",clock,167,0,4);Label(DungeonChapter160.GateOpenSeconds.ToString(),167,1.3f,.13f);
        Clue(212,"Небесные печати слева направо: ЛУНА — СОЛНЦЕ — ЗВЕЗДА. Все круги начинают со ЗВЕЗДЫ. Один поворот: ЛУНА, второй: СОЛНЦЕ.");
        for(int i=0;i<3;i++){float x=216+i*4;var p=Point(DungeonMechanism160.Kind.Dial,x,"Повернуть небесную печать "+(i+1),slot:i);Rect("Dial carved housing",x,1,.85f,.85f,new Color(.3f,.34f,.36f));p.handle=Rect("Rotating seal pointer",x,1,.09f,.6f,new Color(.88f,.75f,.45f),5).transform;p.lamp=Rect("Seal centre",x,1,.18f,.18f,new Color(.3f,.6f,.8f),6);}
        Clue(284,"Две плиты удержат тяжёлую решётку. Отнесите груз к чаше справа, затем встаньте на вторую плиту у фонаря. С грузом нельзя прыгать.");Point(DungeonMechanism160.Kind.Weight,286,"Взять каменный груз");chapter.carriedStone=Art("Portable stone weight",AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/LightForest/Prop3.asset"),286,0,4).transform;chapter.carriedStone.localScale=Vector3.one*.2f;Point(DungeonMechanism160.Kind.Socket,294,"Положить груз на первую плиту");Rect("Weight pressure socket",294,.02f,1.2f,.15f,new Color(.55f,.46f,.3f));Rect("Second pressure plate",300,.02f,1.2f,.15f,new Color(.55f,.46f,.3f));
        Platform(275,.6f,2);Platform(278,1.2f,2);Platform(281,1.8f,2);Point(DungeonMechanism160.Kind.Secret,281,"Осмотреть тайник под сводом",y:2.45f);Art("Secret supply bag",AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Prologue/Character9.asset"),281,1.85f,5).transform.localScale=Vector3.one*.3f;
        Point(DungeonMechanism160.Kind.Exit,354,"Открыть служебный выход");var door=Art("Old service door",AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Castle120/CastleProp2.asset"),355,-.03f,1);door.transform.localScale=Vector3.one*.65f;
        foreach(float x in new[]{3f,42,103,162,211,283,313,346}){Art("Checkpoint lantern",bell,x,1.6f,-2).transform.localScale=Vector3.one*.4f;}
        AddPrisonCells();
        ApplyPropArt(root);
        AnchorProps(root);
        EditorSceneManager.SaveScene(scene,ScenePath);VillageSetup2D.SetBuildScenes();AssetDatabase.SaveAssets();foreach(var pair in preserved)if(!pair.Value.SequenceEqual(File.ReadAllBytes(pair.Key)))throw new Exception("Previous scene changed: "+pair.Key);Debug.Log("DUNGEO_DUNGEON160_CREATED length=360 puzzles=5 checkpoints=8 previous_scenes_preserved=true");
    }
    public static void CreateAndRender(){Create();Render();}
    public static void Render(){foreach(float x in new[]{6.56f,50,79,140,175,220,253,290,331,351}){EditorSceneManager.OpenScene(ScenePath);var cam=Camera.main;cam.GetComponent<SideCamera2D>().enabled=false;cam.transform.position=new Vector3(x,2.3f,-10);var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();hero.transform.position=new Vector3(x-3,x==79?.498f:x==140?.3f:-.052f,0);foreach(var d in UnityEngine.Object.FindObjectsByType<CharacterDetailRenderer2D>(FindObjectsSortMode.None)){d.Initialize();d.ApplyCurrentFrame();}foreach(var layer in UnityEngine.Object.FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None))layer.Apply();ThroneSetup130.Capture(cam,"Dungeon160-"+x.ToString("0",System.Globalization.CultureInfo.InvariantCulture)+".png");}}
}
