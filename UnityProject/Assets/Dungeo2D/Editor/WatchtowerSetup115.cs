using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class WatchtowerSetup115 {
    const string Folder="Assets/Dungeo2D/Art/Watchtower115/";
    public static void UpgradeActiveScene(){
        var background=UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Single(r=>r.name=="Dark woodland and castle panorama");
        var importer=AssetImporter.GetAtPath(Folder+"WatchtowerPanorama115.png") as TextureImporter;if(!importer)throw new Exception("Watchtower artwork missing");
        importer.textureType=TextureImporterType.Default;importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=4096;importer.SaveAndReimport();
        var shader=AssetDatabase.LoadAssetAtPath<Shader>(Folder+"WatchtowerPanorama115.shader");if(!shader || UnityEditor.ShaderUtil.ShaderHasError(shader))throw new Exception("Watchtower shader failed");
        var material=AssetDatabase.LoadAssetAtPath<Material>(Folder+"WatchtowerPanorama115.mat");if(!material){material=new Material(shader);AssetDatabase.CreateAsset(material,Folder+"WatchtowerPanorama115.mat");}material.shader=shader;
        material.SetTexture("_EditedTex",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"WatchtowerPanorama115.png"));background.sharedMaterial=material;EditorUtility.SetDirty(material);EditorUtility.SetDirty(background);
        if(background.sprite!=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/DarkForest100/DarkForestPanorama.asset"))throw new Exception("Original panorama changed");
        if(Mathf.Abs(background.GetComponent<ParallaxForestLayer2D>().followRatio-.95f)>.001f)throw new Exception("Panorama parallax changed");
        Debug.Log("DUNGEO_WATCHTOWER115_INSTALLED original_panorama_preserved=true parallax=.95 edited_left_only=true");
    }
    public static void ApplyAndRender(){EditorSceneManager.OpenScene(DarkForestSetup100.ScenePath);int colliders=UnityEngine.Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None).Length;UpgradeActiveScene();if(colliders!=UnityEngine.Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None).Length)throw new Exception("Visual patch altered collisions");EditorSceneManager.SaveScene(SceneManager.GetActiveScene());AssetDatabase.SaveAssets();Render();}
    static void Render(){
        var camera=Camera.main;camera.GetComponent<SideCamera2D>().enabled=false;
        foreach(var detail in UnityEngine.Object.FindObjectsByType<CharacterDetailRenderer2D>(FindObjectsSortMode.None)){detail.Initialize();detail.ApplyCurrentFrame();}
        foreach(var e in UnityEngine.Object.FindObjectsByType<EnemyGuard2D>(FindObjectsSortMode.None))e.gameObject.SetActive(false);
        var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();hero.transform.position=new Vector3(3,-.052f,0);camera.transform.position=new Vector3(6.56f,2.3f,-10);
        foreach(var l in UnityEngine.Object.FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None))l.Apply();
        Capture(camera,"Watchtower115-entrance.png");camera.transform.position=new Vector3(31,2.3f,-10);hero.transform.position=new Vector3(29,-.052f,0);foreach(var l in UnityEngine.Object.FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None))l.Apply();Capture(camera,"Watchtower115-moving.png");
    }
    static void Capture(Camera camera,string file){var rt=new RenderTexture(1440,900,24);camera.targetTexture=rt;camera.Render();var previous=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(1440,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1440,900),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Directory.GetParent(Application.dataPath).FullName,file),image.EncodeToPNG());camera.targetTexture=null;RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);}
}
