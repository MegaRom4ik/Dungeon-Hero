using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class ForestVisualFix050 {
    public static void ApplyAndRender(){
        EditorSceneManager.OpenScene(ForestSetup050.ScenePath);
        var wagon=GameObject.Find("Overturned village wagon");var chest=GameObject.Find("Villagers' chest");
        if(!wagon || !chest)throw new Exception("Forest props missing");
        wagon.transform.localScale=Vector3.one*.55f;chest.transform.localScale=Vector3.one*.55f;
        var terrain=UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Where(sr=>sr.name=="Forest ground strip").ToArray();
        if(terrain.Length==0)throw new Exception("Ground artwork missing");
        var source=terrain[0];float min=terrain.Min(sr=>sr.bounds.min.x),max=terrain.Max(sr=>sr.bounds.max.x);
        if(min> -1)for(int i=0;i<2;i++)Padding(source,-24+i*12,"West terrain padding "+i);
        if(max<110)for(int i=0;i<2;i++)Padding(source,96+i*12,"East terrain padding "+i);
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),ForestSetup050.ScenePath);
        foreach(var detail in UnityEngine.Object.FindObjectsByType<CharacterDetailRenderer2D>(FindObjectsSortMode.None)){detail.Initialize();detail.ApplyCurrentFrame();}
        var camera=Camera.main;camera.transform.position=new Vector3(6.56f,2.3f,-10);
        Capture(camera,"Forest050-fixed-entry-wide.png");
        var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();hero.transform.position=new Vector3(68,-.052f,0);camera.transform.position=new Vector3(67.5f,2.3f,-10);
        foreach(var layer in UnityEngine.Object.FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None))layer.Apply();
        Capture(camera,"Forest050-fixed-wagon.png");
        Debug.Log("DUNGEO_FOREST_VISUAL_FIX_PASSED padding=-24..120 wagon_scale=0.55 chest_scale=0.55");
    }
    static void Padding(SpriteRenderer source,float x,string name){
        if(GameObject.Find(name))return;var go=new GameObject(name);go.transform.position=new Vector3(x,source.transform.position.y,source.transform.position.z);
        var sr=go.AddComponent<SpriteRenderer>();sr.sprite=source.sprite;sr.sharedMaterial=source.sharedMaterial;sr.sortingOrder=source.sortingOrder;
    }
    static void Capture(Camera camera,string name){
        const int width=1920,height=810;var rt=new RenderTexture(width,height,24);camera.targetTexture=rt;camera.aspect=(float)width/height;camera.Render();var old=RenderTexture.active;RenderTexture.active=rt;
        var image=new Texture2D(width,height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes(Path.GetFullPath("../"+name),image.EncodeToPNG());camera.targetTexture=null;RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);
    }
}
