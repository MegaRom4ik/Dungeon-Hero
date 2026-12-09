using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using DungeoHero.TwoD;

public static class HeroPolish033 {
    const string Pack="Assets/Hero Knight - Pixel Art/Sprites/";
    public static void PrepareReferences(){
        var main=AssetDatabase.LoadAllAssetsAtPath(Pack+"HeroKnight.png").OfType<Sprite>().OrderBy(s=>int.Parse(s.name.Substring(s.name.LastIndexOf('_')+1))).ToArray();
        var death=AssetDatabase.LoadAllAssetsAtPath(Pack+"HeroKnight_DeathNoBlood.png").OfType<Sprite>().OrderBy(s=>int.Parse(s.name.Substring(s.name.LastIndexOf('_')+1))).ToArray();
        RenderSheet(main.Take(24).ToArray(),6,100,55,"Hero-action-a-source.png");
        RenderSheet(main.Skip(24).Take(24).ToArray(),6,100,55,"Hero-action-b-source.png");
        RenderSheet(death,5,100,100,"Hero-death-source.png");
        Debug.Log("DUNGEO_HERO_REFERENCES_READY poses=58");
    }
    static void RenderSheet(Sprite[] frames,int columns,int cellWidth,int cellHeight,string name){
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        int rows=(frames.Length+columns-1)/columns,width=columns*cellWidth,height=rows*cellHeight;
        for(int i=0;i<frames.Length;i++){
            var sprite=frames[i];var go=new GameObject(sprite.name);go.AddComponent<SpriteRenderer>().sprite=sprite;
            go.transform.position=new Vector3((i%columns*cellWidth+sprite.pivot.x)/32f,((rows-1-i/columns)*cellHeight+(cellHeight-sprite.rect.height)/2+sprite.pivot.y)/32f,0);
        }
        var camera=new GameObject("Sprite sheet camera").AddComponent<Camera>();camera.orthographic=true;camera.orthographicSize=height/64f;
        camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.clear;camera.transform.position=new Vector3(width/64f,height/64f,-10);
        var rt=new RenderTexture(width,height,24,RenderTextureFormat.ARGB32);camera.targetTexture=rt;camera.Render();var old=RenderTexture.active;RenderTexture.active=rt;
        var image=new Texture2D(width,height,TextureFormat.RGBA32,false);image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();
        File.WriteAllBytes(Path.GetFullPath("../"+name),image.EncodeToPNG());RenderTexture.active=old;camera.targetTexture=null;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);
    }
    const string Folder="Assets/Dungeo2D/Art/HeroDetailed/";
    [Serializable] class Registration {public FrameBox[] frames;}
    [Serializable] class FrameBox {public string sheet,source;public int index,x,y,width,height;public float sourceX,sourceY,sourceWidth,sourceHeight;}
    static CharacterSkin2D BuildSkin(){
        var definition=JsonUtility.FromJson<Registration>(File.ReadAllText(Folder+"HeroRegistration.json"));
        if(definition.frames.Length!=58)throw new Exception("Expected 58 active hero poses");
        var textures=new System.Collections.Generic.Dictionary<string,Texture2D>();
        foreach(string sheet in new[]{"HeroActionsA","HeroActionsB","HeroDeath"}){
            var importer=AssetImporter.GetAtPath(Folder+sheet+".png") as TextureImporter;
            importer.textureType=TextureImporterType.Default;importer.textureShape=TextureImporterShape.Texture2D;
            importer.alphaIsTransparency=true;importer.isReadable=true;importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;
            importer.filterMode=FilterMode.Point;importer.maxTextureSize=4096;importer.textureCompression=TextureImporterCompression.Uncompressed;
            var settings=importer.GetDefaultPlatformTextureSettings();settings.maxTextureSize=4096;settings.textureCompression=TextureImporterCompression.Uncompressed;
            importer.SetPlatformTextureSettings(settings);importer.SaveAndReimport();textures[sheet]=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+sheet+".png");
        }
        var sources=new System.Collections.Generic.Dictionary<string,Sprite[]>();
        foreach(string source in new[]{"HeroKnight","HeroKnight_DeathNoBlood"})
            sources[source]=AssetDatabase.LoadAllAssetsAtPath(Pack+source+".png").OfType<Sprite>().OrderBy(s=>int.Parse(s.name.Substring(s.name.LastIndexOf('_')+1))).ToArray();
        var skin=AssetDatabase.LoadAssetAtPath<CharacterSkin2D>(Folder+"HeroSkin.asset");
        if(!skin){skin=ScriptableObject.CreateInstance<CharacterSkin2D>();AssetDatabase.CreateAsset(skin,Folder+"HeroSkin.asset");}
        int count=definition.frames.Length;skin.sourceFrames=new Sprite[count];skin.detailedFrames=new Sprite[count];skin.offsets=new Vector2[count];skin.scales=new Vector2[count];
        Directory.CreateDirectory(Folder+"Frames");
        for(int i=0;i<count;i++){
            var box=definition.frames[i];var source=sources[box.source][box.index];skin.sourceFrames[i]=source;
            if((box.source=="HeroKnight" && box.index==45) || (box.source=="HeroKnight_DeathNoBlood" && box.index==0)){
                skin.detailedFrames[i]=source;skin.scales[i]=Vector2.one;continue;
            }
            var texture=textures[box.sheet];var rect=new Rect(box.x,box.y,box.width,box.height);
            if(rect.width<=0 || rect.height<=0 || rect.xMin<0 || rect.yMin<0 || rect.xMax>texture.width || rect.yMax>texture.height)throw new Exception("Invalid hero pose "+i);
            string path=Folder+"Frames/"+source.name+".asset";var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if(!sprite){sprite=Sprite.Create(texture,rect,new Vector2(0.5f,0.5f),128,0,SpriteMeshType.FullRect);sprite.name=source.name+"_Detailed";AssetDatabase.CreateAsset(sprite,path);}
            skin.detailedFrames[i]=sprite;
            skin.offsets[i]=new Vector2((box.sourceX+box.sourceWidth/2-source.pivot.x)/source.pixelsPerUnit,(box.sourceY+box.sourceHeight/2-source.pivot.y)/source.pixelsPerUnit);
            skin.scales[i]=new Vector2(box.sourceWidth/source.pixelsPerUnit/sprite.bounds.size.x,box.sourceHeight/source.pixelsPerUnit/sprite.bounds.size.y);
        }
        EditorUtility.SetDirty(skin);return skin;
    }
    public static void Apply(){
        var skin=BuildSkin();
        foreach(string path in new[]{VillageSetup2D.ScenePath,Dungeo2DSetup.ScenePath}){
            EditorSceneManager.OpenScene(path);var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();
            var collider=hero.GetComponent<BoxCollider2D>();var size=collider.size;var offset=collider.offset;var position=hero.transform.position;
            var detail=hero.GetComponent<HeroDetailRenderer2D>();if(!detail)detail=hero.gameObject.AddComponent<HeroDetailRenderer2D>();detail.skin=skin;detail.Initialize();detail.ApplyCurrentFrame();
            if(collider.size!=size || collider.offset!=offset || hero.transform.position!=position)throw new Exception("Hero physics changed");
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),path);
        }
        AssetDatabase.SaveAssets();Debug.Log("DUNGEO_HERO_DETAILED_INSTALLED poses=58 scenes=2");
    }
    static void InitializeArt(){foreach(var art in UnityEngine.Object.FindObjectsByType<CharacterDetailRenderer2D>(FindObjectsSortMode.None)){art.Initialize();art.ApplyCurrentFrame();}}
    public static void CheckAndRender(){Apply();Validate();Render();}
    public static void Validate(){
        EditorSceneManager.OpenScene(Dungeo2DSetup.ScenePath);InitializeArt();
        var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();var detail=hero.GetComponent<HeroDetailRenderer2D>();var source=hero.GetComponent<SpriteRenderer>();
        for(int i=0;i<58;i++)foreach(bool flip in new[]{false,true}){
            source.sprite=detail.skin.sourceFrames[i];source.flipX=flip;detail.ApplyCurrentFrame();
            if(detail.VisibleSprite!=detail.skin.detailedFrames[i] || !source.forceRenderingOff)throw new Exception("Hero pose registration "+i);
        }
        var animator=hero.GetComponent<Animator>();animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;animator.Rebind();animator.SetBool("Grounded",true);animator.SetInteger("AnimState",1);animator.SetBool("noBlood",true);animator.Update(0);
        foreach(string state in new[]{"Idle","Run","Jump","Fall","Attack1","Attack2","Attack3","Hurt","DeathNoBlood"}){
            var seen=new System.Collections.Generic.HashSet<Sprite>();animator.Play(state,0,0);
            for(int i=0;i<18;i++){
                animator.Update(0.045f);detail.ApplyCurrentFrame();int pose=Array.IndexOf(detail.skin.sourceFrames,source.sprite);
                if(pose<0 || detail.VisibleSprite!=detail.skin.detailedFrames[pose])throw new Exception("Hero unmapped animation "+state);
                seen.Add(detail.VisibleSprite);
            }
            if(state=="Run" && seen.Count<4)throw new Exception("Hero run animation frozen");
        }
        Debug.Log("DUNGEO_HERO_POSES_AND_ANIMATIONS_PASSED poses=58 facings=2");
    }
    public static void Render(){
        EditorSceneManager.OpenScene(VillageSetup2D.ScenePath);InitializeArt();Capture(Camera.main,"Hero033-village-preview.png");
        var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();Camera.main.transform.position=new Vector3(hero.transform.position.x,1.2f,-10);Camera.main.orthographicSize=2.1f;
        Capture(Camera.main,"Hero033-closeup-preview.png");
        EditorSceneManager.OpenScene(Dungeo2DSetup.ScenePath);InitializeArt();Capture(Camera.main,"Hero033-dungeon-preview.png");
    }
    static void Capture(Camera camera,string filename){
        var rt=new RenderTexture(1280,800,24);camera.targetTexture=rt;camera.Render();var old=RenderTexture.active;RenderTexture.active=rt;
        var image=new Texture2D(1280,800,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,800),0,0);image.Apply();
        File.WriteAllBytes(Path.GetFullPath("../"+filename),image.EncodeToPNG());camera.targetTexture=null;RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);
    }

}
