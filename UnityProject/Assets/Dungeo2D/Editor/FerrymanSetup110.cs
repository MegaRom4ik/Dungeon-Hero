using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class FerrymanSetup110 {
    const string Folder="Assets/Dungeo2D/Art/Ferryman110/";
    public const float SeatedHeight=1.15f;
    static Rect Opaque(Texture2D texture,int x0,int x1){int left=x1,right=x0,bottom=texture.height,top=0;for(int y=0;y<texture.height;y++)for(int x=x0;x<x1;x++)if(texture.GetPixel(x,y).a>.4f){left=Mathf.Min(left,x);right=Mathf.Max(right,x);bottom=Mathf.Min(bottom,y);top=Mathf.Max(top,y);}if(right<=left||top<=bottom)throw new Exception("Ferryman sprite is empty");return new Rect(left,bottom,right-left+1,top-bottom+1);}
    static Sprite SpriteAsset(Texture2D texture,string name,Rect rect){string path=Folder+name+".asset";var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(sprite)return sprite;sprite=Sprite.Create(texture,rect,new Vector2(.5f,0),128,0,SpriteMeshType.FullRect);sprite.name=name;AssetDatabase.CreateAsset(sprite,path);return sprite;}
    public static void UpgradeActiveScene(){
        var importer=AssetImporter.GetAtPath(Folder+"Ferryman110.png") as TextureImporter;if(!importer)throw new Exception("New ferryman artwork missing");importer.textureType=TextureImporterType.Default;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.isReadable=true;importer.maxTextureSize=4096;importer.SaveAndReimport();
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"Ferryman110.png");
        var standing=SpriteAsset(texture,"FerrymanStanding110",Opaque(texture,0,texture.width/2));var seated=SpriteAsset(texture,"FerrymanSeated110",Opaque(texture,texture.width/2,texture.width));
        var skin=AssetDatabase.LoadAssetAtPath<CharacterSkin2D>(Folder+"FerrymanSkin110.asset");if(!skin){skin=ScriptableObject.CreateInstance<CharacterSkin2D>();AssetDatabase.CreateAsset(skin,Folder+"FerrymanSkin110.asset");}
        skin.sourceFrames=new[]{standing,seated};skin.detailedFrames=skin.sourceFrames;skin.scales=new[]{Vector2.one,Vector2.one};skin.offsets=new[]{Vector2.zero,Vector2.zero};EditorUtility.SetDirty(skin);
        float baseScale=HumanProportions2D.ScaleFor(skin,1);float visualCorrection=SeatedHeight/(seated.bounds.size.y*baseScale);float scale=baseScale*visualCorrection;
        var survivor=UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).FirstOrDefault(r=>r.name=="Stranded ferryman");if(!survivor)throw new Exception("Ferryman instance missing");
        survivor.sprite=seated;survivor.color=Color.white;survivor.transform.localScale=Vector3.one*scale;survivor.transform.position=new Vector3(137,-.02f,0);EditorUtility.SetDirty(survivor);
        if(Mathf.Abs(seated.bounds.size.y*scale-SeatedHeight)>.001f)throw new Exception("Ferryman visual height mismatch");
        Debug.Log("DUNGEO_FERRYMAN_CHANGED seated_height="+(seated.bounds.size.y*scale)+" new_character=true");
    }
    public static void ApplyAndRender(){EditorSceneManager.OpenScene(SwampMarshSetup070.ScenePath);UpgradeActiveScene();EditorSceneManager.SaveScene(SceneManager.GetActiveScene());AssetDatabase.SaveAssets();Render();}
    public static void Render(){EditorSceneManager.OpenScene(SwampMarshSetup070.ScenePath);foreach(var e in UnityEngine.Object.FindObjectsByType<EnemyGuard2D>(FindObjectsSortMode.None))e.gameObject.SetActive(false);foreach(var detail in UnityEngine.Object.FindObjectsByType<CharacterDetailRenderer2D>(FindObjectsSortMode.None)){detail.Initialize();detail.ApplyCurrentFrame();}
        var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();hero.transform.position=new Vector3(134.9f,-.052f,0);var camera=Camera.main;camera.GetComponent<SideCamera2D>().enabled=false;camera.transform.position=new Vector3(136.8f,1.7f,-10);camera.orthographicSize=3.2f;foreach(var layer in UnityEngine.Object.FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None))layer.Apply();
        var rt=new RenderTexture(1440,900,24);camera.targetTexture=rt;camera.Render();var previous=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(1440,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1440,900),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Ferryman110-preview.png"),image.EncodeToPNG());camera.targetTexture=null;RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);
    }
}
