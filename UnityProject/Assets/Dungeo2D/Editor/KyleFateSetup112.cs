using System;
using System.IO;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class KyleFateSetup112 {
    const string Folder="Assets/Dungeo2D/Art/KyleFate112/";
    static Rect Bounds(Texture2D t,int x0,int x1){int l=x1,r=x0,b=t.height,top=0;for(int y=0;y<t.height;y++)for(int x=x0;x<x1;x++)if(t.GetPixel(x,y).a>.5f){l=Mathf.Min(l,x);r=Mathf.Max(r,x);b=Mathf.Min(b,y);top=Mathf.Max(top,y);}if(r<=l)throw new Exception("Empty Kyle pose");return new Rect(l,b,r-l+1,top-b+1);}
    public static void UpgradeActiveScene(){
        var chapter=UnityEngine.Object.FindFirstObjectByType<LightForestChapter2D>();if(!chapter||!chapter.kyleArtwork)throw new Exception("Kyle missing");
        var importer=AssetImporter.GetAtPath(Folder+"KyleCollapse112.png") as TextureImporter;
        importer.textureType=TextureImporterType.Default;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.isReadable=true;importer.maxTextureSize=4096;importer.SaveAndReimport();
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"KyleCollapse112.png");var cuts=new[]{0,492,962,1457,2048};var boxes=new Rect[4];for(int i=0;i<4;i++)boxes[i]=Bounds(texture,cuts[i],cuts[i+1]);
        var seated=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/LightForest/Kyle1.asset");float ppu=boxes[0].height/seated.bounds.size.y;
        var frames=new Sprite[4];for(int i=0;i<4;i++){
            string path=Folder+"KyleCollapse"+i+".asset";frames[i]=AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if(!frames[i]){frames[i]=Sprite.Create(texture,boxes[i],new Vector2(.5f,0),ppu,0,SpriteMeshType.FullRect);frames[i].name="KyleCollapse"+i;AssetDatabase.CreateAsset(frames[i],path);}
        }
        var animation=chapter.kyleArtwork.GetComponent<KyleFateAnimation2D>();if(!animation)animation=chapter.kyleArtwork.gameObject.AddComponent<KyleFateAnimation2D>();animation.frames=frames;chapter.kyleAnimation=animation;
        EditorUtility.SetDirty(animation);EditorUtility.SetDirty(chapter);Debug.Log("DUNGEO_KYLE112_INSTALLED ppu="+ppu+" shared_scale="+animation.transform.localScale.x);
    }
    public static void Apply(){EditorSceneManager.OpenScene(LightForestSetup060.ScenePath);UpgradeActiveScene();EditorSceneManager.SaveScene(SceneManager.GetActiveScene());AssetDatabase.SaveAssets();Render();}
    static void Render(){var chapter=UnityEngine.Object.FindFirstObjectByType<LightForestChapter2D>();chapter.kyleAnimation.ApplyPose(3);foreach(var e in UnityEngine.Object.FindObjectsByType<EnemyGuard2D>(FindObjectsSortMode.None))e.gameObject.SetActive(false);foreach(var d in UnityEngine.Object.FindObjectsByType<CharacterDetailRenderer2D>(FindObjectsSortMode.None)){d.Initialize();d.ApplyCurrentFrame();}var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();hero.transform.position=new Vector3(132.6f,-.052f,0);var camera=Camera.main;camera.GetComponent<SideCamera2D>().enabled=false;camera.transform.position=new Vector3(133.5f,1.3f,-10);camera.orthographicSize=2.6f;foreach(var p in UnityEngine.Object.FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None))p.Apply();var rt=new RenderTexture(1280,800,24);camera.targetTexture=rt;camera.Render();var old=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(1280,800,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,800),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Kyle112-preview.png"),image.EncodeToPNG());camera.targetTexture=null;RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);}
}
