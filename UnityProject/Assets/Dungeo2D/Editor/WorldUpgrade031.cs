using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class WorldUpgrade031 {
    const string VillageArt="Assets/Dungeo2D/Art/Village/EastStreet-panorama.png";
    const string DungeonArt="Assets/Dungeo2D/Art/Vault/Vault-panorama.png";
    const string Decor="World decoration 0.3.1";
    public static void Apply(){UpgradeVillage();UpgradeDungeon();VillageSetup2D.SetBuildScenes();Dungeo2DSetup.SetPlayScene();AssetDatabase.SaveAssets();}
    public static void ApplyAndRender(){Apply();Render();}
    static Texture2D Import(string path){
        var importer=AssetImporter.GetAtPath(path) as TextureImporter;
        if(!importer)throw new Exception("Missing artwork: "+path);
        importer.textureType=TextureImporterType.Default;importer.textureShape=TextureImporterShape.Texture2D;
        importer.npotScale=TextureImporterNPOTScale.None;importer.mipmapEnabled=false;importer.filterMode=FilterMode.Point;
        importer.maxTextureSize=4096;importer.textureCompression=TextureImporterCompression.Uncompressed;
        var settings=importer.GetDefaultPlatformTextureSettings();settings.maxTextureSize=4096;settings.textureCompression=TextureImporterCompression.Uncompressed;
        importer.SetPlatformTextureSettings(settings);importer.SaveAndReimport();
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(!texture)throw new Exception("Texture import failed: "+path);return texture;
    }
    static Sprite SpriteAsset(Texture2D texture,string path,float width){
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(sprite)return sprite;
        sprite=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),Vector2.zero,texture.width/width,0,SpriteMeshType.FullRect);
        sprite.name=Path.GetFileNameWithoutExtension(path);AssetDatabase.CreateAsset(sprite,path);return sprite;
    }
    static GameObject Root(){var old=GameObject.Find(Decor);if(old)UnityEngine.Object.DestroyImmediate(old);return new GameObject(Decor);}
    static void UpgradeVillage(){
        EditorSceneManager.OpenScene(VillageSetup2D.ScenePath);var root=Root();
        var texture=Import(VillageArt);float width=32,height=texture.height/(texture.width/width);
        // A separate mesh fades only the added image into the old image's last two units.
        // The old image asset, its renderer, hero spawn, well and dummy remain untouched.
        var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Dungeo2D/Art/Village/EastStreet.mat");
        if(!material){material=new Material(Shader.Find("Sprites/Default"));AssetDatabase.CreateAsset(material,"Assets/Dungeo2D/Art/Village/EastStreet.mat");}
        material.mainTexture=texture;
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Dungeo2D/Art/Village/EastStreet.asset");
        if(!mesh){mesh=new Mesh();mesh.name="East street blend";AssetDatabase.CreateAsset(mesh,"Assets/Dungeo2D/Art/Village/EastStreet.asset");}
        mesh.Clear();mesh.vertices=new[]{new Vector3(0,0,0),new Vector3(0,height,0),new Vector3(2,0,0),new Vector3(2,height,0),new Vector3(width,0,0),new Vector3(width,height,0)};
        mesh.uv=new[]{new Vector2(0,0),new Vector2(0,1),new Vector2(2/width,0),new Vector2(2/width,1),new Vector2(1,0),new Vector2(1,1)};
        mesh.colors=new[]{new Color(1,1,1,0),new Color(1,1,1,0),Color.white,Color.white,Color.white,Color.white};
        mesh.triangles=new[]{0,1,2,2,1,3,2,3,4,4,3,5};mesh.RecalculateBounds();
        var street=new GameObject("East street — four more houses");street.transform.SetParent(root.transform);street.transform.position=new Vector3(30,-height*0.29f,3);
        street.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=street.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;renderer.sortingOrder=-19;
        var floor=new GameObject("East street path");floor.transform.SetParent(root.transform);floor.layer=LayerMask.NameToLayer("DungeoSolid2D");
        floor.transform.position=new Vector3(47,-0.5f,0);floor.AddComponent<BoxCollider2D>().size=new Vector2(30,1);
        var bound=GameObject.Find("Village east bound");bound.transform.position=new Vector3(62.5f,3,0);
        Camera.main.GetComponent<SideCamera2D>().maxX=55.44f;
        var gate=UnityEngine.Object.FindObjectsByType<VillagePoint2D>(FindObjectsSortMode.None).Single(p=>p.activity==VillagePoint2D.Activity.Dungeon);
        gate.transform.position=new Vector3(60.3f,0,0);
        EditorUtility.SetDirty(mesh);EditorUtility.SetDirty(material);EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),VillageSetup2D.ScenePath);
        Debug.Log("DUNGEO_VILLAGE_EXTENDED width=62 original_area=32 added_houses=4");
    }
    static string GameplaySignature(){
        var colliders=UnityEngine.Object.FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None).Select(c=>c.name+" "+c.transform.position.ToString("F3")+" "+c.size.ToString("F3")+" "+c.offset.ToString("F3")+" "+c.gameObject.layer);
        var enemies=UnityEngine.Object.FindObjectsByType<EnemyGuard2D>(FindObjectsSortMode.None).Select(e=>e.name+" "+e.kind+" "+e.transform.position.ToString("F3"));
        var relics=UnityEngine.Object.FindObjectsByType<RelicPickup2D>(FindObjectsSortMode.None).Select(r=>r.name+" "+r.potion+" "+r.transform.position.ToString("F3"));
        var traps=UnityEngine.Object.FindObjectsByType<SpikeTrap2D>(FindObjectsSortMode.None).Select(t=>t.name+" "+t.transform.position.ToString("F3"));
        return string.Join("|",colliders.Concat(enemies).Concat(relics).Concat(traps).OrderBy(x=>x));
    }
    static void UpgradeDungeon(){
        EditorSceneManager.OpenScene(Dungeo2DSetup.ScenePath);string before=GameplaySignature();var root=Root();
        var texture=Import(DungeonArt);var sprite=SpriteAsset(texture,"Assets/Dungeo2D/Art/Vault/VaultPanorama.asset",48);
        var backdrop=new GameObject("Ancient amber vault — arches and crypts").AddComponent<SpriteRenderer>();backdrop.sprite=sprite;backdrop.sortingOrder=-20;
        backdrop.transform.SetParent(root.transform);backdrop.transform.position=new Vector3(-5,-4.7f,5);
        var stone=AssetDatabase.LoadAssetAtPath<Material>("Assets/Dungeo2D/Art/Vault/WorldStone.mat");
        if(!stone){stone=new Material(Shader.Find("Dungeo Hero/World Stone"));AssetDatabase.CreateAsset(stone,"Assets/Dungeo2D/Art/Vault/WorldStone.mat");}
        foreach(var art in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None)){
            if(new[]{"Background","Stone wall","Background pillar","Torch stem","Flame glow","Flame core","Gate shadow","Gate glow","Gate pillar","Gate lintel"}.Contains(art.name) && !art.transform.IsChildOf(root.transform))art.enabled=false;
            if(new[]{"Ground tile","Rock tile","Raised stone"}.Contains(art.name))art.sharedMaterial=stone;
        }
        var glow=Glow();
        foreach(var position in new[]{new Vector2(-2.8f,3.8f),new Vector2(2.1f,3.7f),new Vector2(17.4f,3.2f),new Vector2(21.5f,3.3f),new Vector2(36.8f,3.7f),new Vector2(40.9f,3.1f)}){
            var torch=new GameObject("Flickering amber light");torch.transform.SetParent(root.transform);torch.transform.position=position;
            var halo=Art("Warm light pool",torch.transform,glow,Vector2.zero,Vector2.one*3.4f,new Color(1,0.49f,0.13f,0.19f),-7);
            var effect=torch.AddComponent<WorldTorch2D>();effect.halo=halo;effect.phase=position.x*1.7f;
        }
        if(before!=GameplaySignature())throw new Exception("Dungeon gameplay geometry changed during visual upgrade");
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),Dungeo2DSetup.ScenePath);
        Debug.Log("DUNGEO_VAULT_GAMEPLAY_GEOMETRY_PRESERVED");
    }
    static SpriteRenderer Art(string name,Transform parent,Sprite sprite,Vector2 pos,Vector2 size,Color color,int order){
        var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=pos;
        var r=go.AddComponent<SpriteRenderer>();r.sprite=sprite;r.color=color;r.sortingOrder=order;
        go.transform.localScale=new Vector3(size.x/sprite.bounds.size.x,size.y/sprite.bounds.size.y,1);return r;
    }
    static Sprite Glow(){
        string path="Assets/Dungeo2D/Art/Vault/TorchGlow.asset";var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(sprite)return sprite;
        var texture=new Texture2D(64,64,TextureFormat.RGBA32,false);texture.name="TorchGlowTexture";texture.filterMode=FilterMode.Bilinear;
        for(int y=0;y<64;y++)for(int x=0;x<64;x++){float d=Vector2.Distance(new Vector2(x,y),new Vector2(31.5f,31.5f))/31.5f;texture.SetPixel(x,y,new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-d),2)));}
        texture.Apply();sprite=Sprite.Create(texture,new Rect(0,0,64,64),new Vector2(0.5f,0.5f),64);sprite.name="TorchGlow";
        AssetDatabase.CreateAsset(sprite,path);AssetDatabase.AddObjectToAsset(texture,path);return sprite;
    }
    public static void Render(){
        EditorSceneManager.OpenScene(VillageSetup2D.ScenePath);var camera=Camera.main;camera.transform.position=new Vector3(43,2.3f,-10);Capture(camera,"Village-east-street-preview.png");
        camera.orthographicSize=5.166667f;camera.aspect=6;camera.transform.position=new Vector3(31,2.05f,-10);Capture(camera,"Village-expanded-preview.png",1860,310);
        EditorSceneManager.OpenScene(Dungeo2DSetup.ScenePath);Capture(Camera.main,"Vault-new-preview.png");
    }
    static void Capture(Camera camera,string name,int width=1280,int height=800){
        var rt=new RenderTexture(width,height,24);camera.targetTexture=rt;camera.Render();var old=RenderTexture.active;RenderTexture.active=rt;
        var image=new Texture2D(width,height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();
        File.WriteAllBytes(Path.GetFullPath("../"+name),image.EncodeToPNG());camera.targetTexture=null;RenderTexture.active=old;
        UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);
    }
}
