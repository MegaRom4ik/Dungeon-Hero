using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class VisualPolish032 {
    const string Folder="Assets/Dungeo2D/Art/BanditsDetailed/";
    public static void Apply(){Seam();Bandits();AssetDatabase.SaveAssets();}
    public static void Seam(){
        EditorSceneManager.OpenScene(VillageSetup2D.ScenePath);
        var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Dungeo2D/Art/Village/EastStreet.mat");
        var shader=Shader.Find("Dungeo Hero/Village Join");if(!material || !shader)throw new Exception("Village seam shader missing");
        material.shader=shader;EditorUtility.SetDirty(material);
        const string texturePath="Assets/Dungeo2D/Art/Village/ForestConnector032.png";
        var importer=AssetImporter.GetAtPath(texturePath) as TextureImporter;
        importer.textureType=TextureImporterType.Default;importer.textureShape=TextureImporterShape.Texture2D;
        importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;importer.filterMode=FilterMode.Point;
        importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=4096;importer.SaveAndReimport();
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        const string spritePath="Assets/Dungeo2D/Art/Village/ForestConnector032.asset";
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if(!sprite){sprite=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),Vector2.zero,texture.width/13.12f,0,SpriteMeshType.FullRect);sprite.name="ForestConnector032";AssetDatabase.CreateAsset(sprite,spritePath);}
        const string matPath="Assets/Dungeo2D/Art/Village/ForestConnector032.mat";
        var connectorMaterial=AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if(!connectorMaterial){connectorMaterial=new Material(Shader.Find("Dungeo Hero/Forest Connector"));AssetDatabase.CreateAsset(connectorMaterial,matPath);}
        connectorMaterial.mainTexture=texture;EditorUtility.SetDirty(connectorMaterial);
        var old=GameObject.Find("Forest connector — continuous trees");if(old)UnityEngine.Object.DestroyImmediate(old);
        var connector=new GameObject("Forest connector — continuous trees").AddComponent<SpriteRenderer>();
        connector.sprite=sprite;connector.sharedMaterial=connectorMaterial;connector.sortingOrder=-18;
        connector.transform.position=new Vector3(24.44f,-1.8f,3);
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),VillageSetup2D.ScenePath);
        Debug.Log("DUNGEO_VILLAGE_JOIN_OPAQUE_FOLIAGE_PASSED");
    }
    [Serializable] class Registration {public FrameBox[] frames;}
    [Serializable] class FrameBox {public int x,y,width,height;public float sourceX,sourceY,sourceWidth,sourceHeight;}
    static BanditSkin2D MakeSkin(string name){
        string path=Folder+name+"Detailed.png";
        var importer=AssetImporter.GetAtPath(path) as TextureImporter;if(!importer)throw new Exception("Missing detailed atlas "+name);
        importer.textureType=TextureImporterType.Default;importer.textureShape=TextureImporterShape.Texture2D;
        importer.alphaIsTransparency=true;importer.isReadable=true;importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;
        importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=4096;
        var platform=importer.GetDefaultPlatformTextureSettings();platform.maxTextureSize=4096;platform.textureCompression=TextureImporterCompression.Uncompressed;
        importer.SetPlatformTextureSettings(platform);importer.SaveAndReimport();
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);float sx=texture.width/512f,sy=texture.height/256f;
        if(Mathf.Abs(sx-sy)>0.03f || sx<2)throw new Exception("Detailed atlas must retain the source's 2:1 registration");
        var source=AssetDatabase.LoadAllAssetsAtPath("Assets/Bandits - Pixel Art/Sprites/"+name+".png").OfType<Sprite>().OrderBy(s=>int.Parse(s.name.Substring(s.name.LastIndexOf('_')+1))).ToArray();
        if(source.Length!=36)throw new Exception("Expected 36 source poses");
        string skinPath=Folder+name+"Skin.asset";var skin=AssetDatabase.LoadAssetAtPath<BanditSkin2D>(skinPath);
        if(!skin){skin=ScriptableObject.CreateInstance<BanditSkin2D>();AssetDatabase.CreateAsset(skin,skinPath);}
        skin.sourceFrames=source;skin.detailedFrames=new Sprite[source.Length];skin.offsets=new Vector2[source.Length];skin.scales=new Vector2[source.Length];
        var registration=JsonUtility.FromJson<Registration>(File.ReadAllText(Folder+name+"Registration.json"));
        if(registration.frames.Length!=36)throw new Exception("Missing registration poses");
        Directory.CreateDirectory(Folder+name+"Frames");
        for(int i=0;i<source.Length;i++){
            var old=source[i];var r=old.rect;
            var box=registration.frames[i];var rect=new Rect(box.x,box.y,box.width,box.height);
            if(i==32){skin.detailedFrames[i]=old;skin.offsets[i]=Vector2.zero;skin.scales[i]=Vector2.one;continue;}
            string spritePath=Folder+name+"Frames/"+old.name+".asset";
            var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            if(!sprite){sprite=Sprite.Create(texture,rect,new Vector2(0.5f,0.5f),128,0,SpriteMeshType.FullRect);sprite.name=old.name+"_Detailed";AssetDatabase.CreateAsset(sprite,spritePath);}
            skin.detailedFrames[i]=sprite;
            skin.offsets[i]=new Vector2((box.sourceX+box.sourceWidth/2-old.pivot.x)/old.pixelsPerUnit,(box.sourceY+box.sourceHeight/2-old.pivot.y)/old.pixelsPerUnit);
            skin.scales[i]=new Vector2(box.sourceWidth/old.pixelsPerUnit/sprite.bounds.size.x,box.sourceHeight/old.pixelsPerUnit/sprite.bounds.size.y);
            int opaque=0;
            for(int y=(int)rect.y;y<(int)rect.yMax;y+=2)for(int x=(int)rect.x;x<(int)rect.xMax;x+=2)if(texture.GetPixel(x,y).a>0.5f)++opaque;
            if(opaque<8)throw new Exception("Empty detailed pose "+old.name);
        }
        EditorUtility.SetDirty(skin);Debug.Log("DUNGEO_DETAILED_ATLAS_PASSED "+name+" frames=36 scale="+sx);
        return skin;
    }
    public static void Bandits(){
        var light=MakeSkin("LightBandit");var heavy=MakeSkin("HeavyBandit");
        EditorSceneManager.OpenScene(Dungeo2DSetup.ScenePath);
        foreach(var enemy in UnityEngine.Object.FindObjectsByType<EnemyGuard2D>(FindObjectsSortMode.None)){
            var detail=enemy.GetComponent<BanditDetailRenderer2D>();if(!detail)detail=enemy.gameObject.AddComponent<BanditDetailRenderer2D>();
            detail.skin=enemy.kind==1?light:heavy;detail.Initialize();detail.ApplyCurrentFrame();
            EditorUtility.SetDirty(detail);
        }
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),Dungeo2DSetup.ScenePath);
        Debug.Log("DUNGEO_DETAILED_BANDITS_INSTALLED");
    }
    public static void Render(){
        EditorSceneManager.OpenScene(VillageSetup2D.ScenePath);
        var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();hero.transform.position=new Vector3(30.7f,-0.052f,0);
        Camera.main.transform.position=new Vector3(31,2.3f,-10);Capture(Camera.main,"Village-join032-preview.png");
        EditorSceneManager.OpenScene(Dungeo2DSetup.ScenePath);
        foreach(var skin in UnityEngine.Object.FindObjectsByType<BanditDetailRenderer2D>(FindObjectsSortMode.None)){skin.Initialize();skin.ApplyCurrentFrame();}
        Capture(Camera.main,"Bandits032-preview.png");
        var guards=UnityEngine.Object.FindObjectsByType<EnemyGuard2D>(FindObjectsSortMode.None).OrderBy(e=>e.kind).ToArray();
        guards[0].transform.position=new Vector3(2.5f,-0.052f,0);guards[1].transform.position=new Vector3(6.5f,-0.052f,0);
        UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>().transform.position=new Vector3(-4,-0.052f,0);
        Camera.main.transform.position=new Vector3(4.5f,1.2f,-10);Camera.main.orthographicSize=2.1f;
        Capture(Camera.main,"Bandit-details032-preview.png");
    }
    public static void CheckAndRender(){Apply();ValidatePoses();ValidateAnimations();Render();}
    public static void ValidatePoses(){
        EditorSceneManager.OpenScene(Dungeo2DSetup.ScenePath);
        foreach(var detail in UnityEngine.Object.FindObjectsByType<BanditDetailRenderer2D>(FindObjectsSortMode.None)){
            detail.Initialize();var source=detail.GetComponent<SpriteRenderer>();var child=detail.transform.Find("Detailed bandit artwork");
            for(int i=0;i<36;i++)foreach(bool flip in new[]{false,true}){
                source.sprite=detail.skin.sourceFrames[i];source.flipX=flip;detail.ApplyCurrentFrame();
                if(detail.VisibleSprite!=detail.skin.detailedFrames[i] || !source.forceRenderingOff)throw new Exception("Detailed pose mapping "+i);
                var actual=child.GetComponent<SpriteRenderer>().bounds.size;
                var expected=Vector2.Scale(detail.skin.detailedFrames[i].bounds.size,detail.skin.scales[i])*detail.VisualScale;
                if(Mathf.Abs(actual.x-expected.x)>0.001f || Mathf.Abs(actual.y-expected.y)>0.001f)throw new Exception("Pose registration drift "+i);
            }
        }
        Debug.Log("DUNGEO_DETAILED_POSES_AND_FACING_PASSED frames=36 facings=2");
    }
    public static void ValidateAnimations(){
        EditorSceneManager.OpenScene(Dungeo2DSetup.ScenePath);
        foreach(var detail in UnityEngine.Object.FindObjectsByType<BanditDetailRenderer2D>(FindObjectsSortMode.None)){
            detail.Initialize();var animator=detail.GetComponent<Animator>();animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            var source=detail.GetComponent<SpriteRenderer>();animator.Rebind();animator.SetBool("Grounded",true);animator.SetInteger("AnimState",2);animator.SetFloat("AirSpeed",0);animator.Update(0);
            foreach(string state in new[]{"Run","Attack","Hurt","Death"}){
                var seen=new System.Collections.Generic.HashSet<Sprite>();animator.Play(state,0,0);
                for(int i=0;i<14;i++){
                    animator.Update(0.055f);detail.ApplyCurrentFrame();
                    int frame=Array.IndexOf(detail.skin.sourceFrames,source.sprite);
                    if(frame<0 || detail.VisibleSprite!=detail.skin.detailedFrames[frame])throw new Exception("Unmapped animation frame in "+state);
                    seen.Add(detail.VisibleSprite);
                }
                if(state=="Run" && seen.Count<4)throw new Exception("Detailed run animation did not advance: "+detail.name+" distinct="+seen.Count+" state="+animator.GetCurrentAnimatorStateInfo(0).shortNameHash);
            }
            animator.Rebind();animator.Update(0);detail.ApplyCurrentFrame();
        }
        Debug.Log("DUNGEO_DETAILED_RUN_ATTACK_HURT_DEATH_PASSED");
    }
    public static void ApplyAndRender(){Apply();Render();}
    static void Capture(Camera camera,string filename){
        var rt=new RenderTexture(1280,800,24);camera.targetTexture=rt;camera.Render();var before=RenderTexture.active;RenderTexture.active=rt;
        var texture=new Texture2D(1280,800,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,1280,800),0,0);texture.Apply();
        File.WriteAllBytes(Path.GetFullPath("../"+filename),texture.EncodeToPNG());camera.targetTexture=null;RenderTexture.active=before;
        UnityEngine.Object.DestroyImmediate(texture);UnityEngine.Object.DestroyImmediate(rt);
    }
}
