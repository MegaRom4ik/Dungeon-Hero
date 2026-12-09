using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class SwampRework090 {
    const string Folder="Assets/Dungeo2D/Art/Swamp090/";
    static Sprite flat;
    static Texture2D Import(string file,bool alpha){
        var importer=AssetImporter.GetAtPath(Folder+file) as TextureImporter;if(!importer)throw new Exception("Missing new swamp artwork: "+file);
        importer.textureType=TextureImporterType.Default;importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;importer.alphaIsTransparency=alpha;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=4096;importer.isReadable=true;importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+file);
    }
    static Sprite Slice(Texture2D tex,string name,Rect topRect,float ppu,float pivotX=.5f){
        string path=Folder+name+".asset";var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(sprite)return sprite;
        var rect=new Rect(topRect.x,tex.height-topRect.y-topRect.height,topRect.width,topRect.height);
        sprite=Sprite.Create(tex,rect,new Vector2(pivotX,0),ppu,0,SpriteMeshType.FullRect);sprite.name=name;AssetDatabase.CreateAsset(sprite,path);return sprite;
    }
    public static void Apply(){EditorSceneManager.OpenScene(SwampMarshSetup070.ScenePath);UpgradeActiveScene();EditorSceneManager.SaveScene(SceneManager.GetActiveScene());AssetDatabase.SaveAssets();Debug.Log("DUNGEO_SWAMP_REWORK_READY new_creatures=10 backdrop=drowned_village");}
    public static void UpgradeActiveScene(){
        var atlas=Import("Creatures090.png",true);var backdrop=Import("DrownedVillage090.png",false);var props=Import("Props090.png",true);
        flat=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Flat.asset");
        var previous=GameObject.Find("SWAMP 090 — drowned village");if(previous)UnityEngine.Object.DestroyImmediate(previous);
        var root=new GameObject("SWAMP 090 — drowned village").transform;
        var camera=Camera.main;camera.backgroundColor=new Color(.09f,.16f,.22f);
        foreach(var renderer in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None)){
            string n=renderer.name;
            if(n=="Storm sky"||n=="Distant drowned ridge"||n.StartsWith("Far drowned cypress")||n.StartsWith("Near blackwater cypress")||n.StartsWith("Dead cypress")||n=="Bell hanging timber"||n=="Bell bronze body"||n=="Ferryman's grounded boat"||n=="Reed stem"||n=="Reed head"||n=="Dam left post"||n=="Dam right post"||n=="Dam lintel")renderer.enabled=false;
            if(n=="Muddy causeway surface")renderer.color=new Color(.48f,.61f,.58f);
            if(n.StartsWith("Low drifting mist"))renderer.color=new Color(.52f,.77f,.86f,.42f);
        }
        var panorama=Slice(backdrop,"DrownedVillageLayer",new Rect(0,0,backdrop.width,backdrop.height),backdrop.width/32f,0);
        var far=Art(root,"Flooded hamlet panorama",panorama,new Vector3(-3,-1.35f,5),-40);Layer(far.transform,camera,.94f);
        float pf=props.width/1792f;
        var bell=Slice(props,"SignalBell090",new Rect(0,80*pf,528*pf,712*pf),712f*pf/1.9f);
        var boat=Slice(props,"Rowboat090",new Rect(528*pf,464*pf,648*pf,328*pf),648f*pf/2.65f);
        var tree=Slice(props,"Cypress090",new Rect(1176*pf,80*pf,616*pf,712*pf),712f*pf/4.7f);
        foreach(float x in new[]{-2f,32f,76f,113f,157f,202f,235f}){
            var t=Art(root,"Moss cypress foreground",tree,new Vector3(x,-.07f,2),-12);t.color=new Color(.78f,.9f,.95f);t.flipX=((int)x%2)==0;Layer(t.transform,camera,.14f,.18f);
        }
        foreach(var point in UnityEngine.Object.FindObjectsByType<SwampPoint2D>(FindObjectsSortMode.None))if(point.kind==SwampPoint2D.Kind.Bell){
            Art(root,"Signal bell frame",bell,new Vector3(point.transform.position.x,0,0),7);
            if(point.signal){point.signal.sprite=Glow();point.signal.transform.localScale=Vector3.one*.28f;point.signal.transform.position=new Vector3(point.transform.position.x,1.05f,-.1f);}
        }
        Art(root,"Ferryman's broken rowboat",boat,new Vector3(138,-.01f,0),5);
        Art(root,"Ancient stone sluice arch",AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/LightForest/Prop4.asset"),new Vector3(202.4f,0,0),4);
        var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();hero.GetComponent<SpriteRenderer>().color=new Color(.91f,.96f,1);
        var enemies=UnityEngine.Object.FindObjectsByType<EnemyGuard2D>(FindObjectsSortMode.None);
        var stalker=new[]{Slice(atlas,"StalkerIdle",new Rect(48,64,300,381),300),Slice(atlas,"StalkerWalk",new Rect(384,64,316,381),300,.52f),Slice(atlas,"StalkerAttack",new Rect(704,96,452,349),300,.73f),Slice(atlas,"StalkerDead",new Rect(1160,240,376,205),300)};
        var drowned=new[]{Slice(atlas,"DrownedIdle",new Rect(0,568,368,397),254,.595f),Slice(atlas,"DrownedWalk",new Rect(384,568,376,397),254,.423f),Slice(atlas,"DrownedAttack",new Rect(752,504,368,461),254,.456f),Slice(atlas,"DrownedDead",new Rect(1108,800,428,165),254)};
        foreach(var enemy in enemies){
            var detail=enemy.GetComponent<BanditDetailRenderer2D>();if(detail)UnityEngine.Object.DestroyImmediate(detail);
            foreach(Transform child in enemy.transform.Cast<Transform>().ToArray())if(child.name=="Detailed bandit artwork"||child.name=="Bog mask and reed horns"||child.name=="Silt executioner helmet"||child.name=="Silt shoulder plate")UnityEngine.Object.DestroyImmediate(child.gameObject);
            if(Mathf.Abs(enemy.transform.position.x-137)<.1f)enemy.transform.position=new Vector3(129.5f,-.052f,0);
            if(Mathf.Abs(enemy.transform.position.x-142)<.1f)enemy.transform.position=new Vector3(133,-.052f,0);
            bool light=enemy.kind==1||enemy.kind==5;enemy.kind=light?5:6;enemy.swampArchetype=light?EnemyGuard2D.SwampArchetype.ReedStalker:EnemyGuard2D.SwampArchetype.DrownedAnchor;
            enemy.name=light?"Reed stalker — lunge predator":"Drowned anchor bearer — heavy strike";
            enemy.GetComponent<SpriteRenderer>().color=Color.white;enemy.GetComponent<SpriteRenderer>().enabled=false;
            var art=enemy.GetComponent<SwampCreatureArtwork2D>();if(!art)art=enemy.gameObject.AddComponent<SwampCreatureArtwork2D>();art.poses=light?stalker:drowned;art.artworkScale=StandingScale(art.poses[0]);art.Initialize();
        }
        // A small optional climb gives the supply cache its own route above the causeway.
        Ledge(root,99.5f,.48f,1.7f);Ledge(root,102,1.02f,2.5f);
        foreach(var point in UnityEngine.Object.FindObjectsByType<SwampPoint2D>(FindObjectsSortMode.None))if(point.kind==SwampPoint2D.Kind.Cache&&Mathf.Abs(point.transform.position.x-103)<.1f)point.transform.position=new Vector3(103,1.5f,0);
        foreach(var art in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))if(art.name=="Sunken supplies"&&Mathf.Abs(art.transform.position.x-103)<.1f)art.transform.position=new Vector3(103,1.04f,0);
        for(int i=0;i<65;i++){float x=2+i*3.25f;var f=Art(root,"Marsh firefly",Glow(),new Vector3(x,.9f+Mathf.Sin(i*2.3f)*.45f,0),8);f.transform.localScale=Vector3.one*(.045f+(i%3)*.012f);f.color=new Color(.65f,.94f,.55f,.65f);f.gameObject.AddComponent<MarshFirefly2D>().phase=i*1.37f;}
        SwampBoundaryFix111.EnsureBounds();
        FerrymanSetup110.UpgradeActiveScene();
        WaterUpgrade080.UpgradeActiveScene();
    }
    static float StandingScale(Sprite sprite){
        var rect=sprite.rect;int min=(int)rect.yMax,max=(int)rect.y;
        for(int y=(int)rect.y;y<(int)rect.yMax;y++)for(int x=(int)rect.x;x<(int)rect.xMax;x++)if(sprite.texture.GetPixel(x,y).a>.4f){min=Mathf.Min(min,y);max=Mathf.Max(max,y);}
        float height=(max-min+1)/sprite.pixelsPerUnit;if(height<=0)throw new Exception("Empty monster standing frame");return 2.184f/height;
    }
    static SpriteRenderer Art(Transform parent,string name,Sprite sprite,Vector3 p,int order){var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.position=p;var sr=go.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sortingOrder=order;return sr;}
    static void Layer(Transform t,Camera camera,float ratio,float sway=0){var p=t.gameObject.AddComponent<ParallaxForestLayer2D>();p.cameraTarget=camera.transform;p.referenceX=6;p.followRatio=ratio;p.sway=sway;}
    static void Ledge(Transform parent,float x,float height,float width){
        var rock=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/LightForest/Prop3.asset");var art=Art(parent,"Raised marsh stone",rock,new Vector3(x,0,0),4);art.color=new Color(.66f,.76f,.74f);art.transform.localScale=new Vector3(width/3,height/.64f*.4f,1);
        var g=new GameObject("Raised marsh stone collision");g.transform.SetParent(parent,false);g.transform.position=new Vector3(x,height/2,0);g.layer=LayerMask.NameToLayer("DungeoSolid2D");var surface=g.AddComponent<BoxCollider2D>();surface.size=new Vector2(width,height);StonePlatformArtwork.Fit(art,surface,true);
    }
    static Sprite Glow(){string path=Folder+"FireflyGlow.asset";var s=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(s)return s;var t=new Texture2D(32,32,TextureFormat.RGBA32,false);t.filterMode=FilterMode.Bilinear;for(int y=0;y<32;y++)for(int x=0;x<32;x++){float d=Vector2.Distance(new Vector2(x,y),new Vector2(15.5f,15.5f))/15.5f;t.SetPixel(x,y,new Color(1,1,1,Mathf.Pow(Mathf.Max(0,1-d),2)));}t.Apply();s=Sprite.Create(t,new Rect(0,0,32,32),new Vector2(.5f,.5f),32);s.name="FireflyGlow";AssetDatabase.CreateAsset(s,path);AssetDatabase.AddObjectToAsset(t,path);return s;}
    public static void ApplyAndRender(){Apply();Render();}
    public static void Render(){
        EditorSceneManager.OpenScene(SwampMarshSetup070.ScenePath);var camera=Camera.main;camera.GetComponent<SideCamera2D>().enabled=false;
        foreach(var art in UnityEngine.Object.FindObjectsByType<CharacterDetailRenderer2D>(FindObjectsSortMode.None))if(art.enabled){art.Initialize();art.ApplyCurrentFrame();}
        foreach(var art in UnityEngine.Object.FindObjectsByType<SwampCreatureArtwork2D>(FindObjectsSortMode.None))art.Initialize();
        Capture(camera,15,"Swamp090-entrance.png");Capture(camera,56,"Swamp090-enemies.png");Capture(camera,136,"Swamp090-boat.png");Capture(camera,195,"Swamp090-dam.png");
    }
    static void Capture(Camera camera,float x,string name){
        var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();hero.transform.position=new Vector3(x-2,-.052f,0);camera.transform.position=new Vector3(x,2.15f,-10);
        foreach(var layer in UnityEngine.Object.FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None))layer.Apply();
        var rt=new RenderTexture(1440,900,24);camera.targetTexture=rt;camera.Render();var previous=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(1440,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1440,900),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Directory.GetParent(Application.dataPath).FullName,name),image.EncodeToPNG());RenderTexture.active=previous;camera.targetTexture=null;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);
    }
}
