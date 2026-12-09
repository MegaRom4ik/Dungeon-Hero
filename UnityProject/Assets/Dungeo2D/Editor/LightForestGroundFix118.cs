using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class LightForestGroundFix118 {
    public const float GroveBase=-.75f;
    public static void UpgradeActiveScene(){
        var groves=UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Where(r=>r.name.StartsWith("Airy birch grove ")).ToArray();if(groves.Length!=5)throw new Exception("Expected five birch grove layers");
        foreach(var grove in groves){var p=grove.transform.position;p.y=GroveBase;grove.transform.position=p;EditorUtility.SetDirty(grove.transform);if(Mathf.Abs(grove.GetComponent<ParallaxForestLayer2D>().followRatio-.55f)>.001f)throw new Exception("Birch parallax changed");}
        Debug.Log("DUNGEO_LIGHT118_GROUND_CONTACT groves=5 base="+GroveBase+" parallax=.55 physics_unchanged=true");
    }
    public static void ApplyAndRender(){
        EditorSceneManager.OpenScene(LightForestSetup060.ScenePath);CaptureScene("before",6.56f);
        // Reopen to discard temporary camera/parallax preview transforms.
        EditorSceneManager.OpenScene(LightForestSetup060.ScenePath);int colliders=UnityEngine.Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None).Length;UpgradeActiveScene();if(colliders!=UnityEngine.Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None).Length)throw new Exception("Collisions changed");EditorSceneManager.SaveScene(SceneManager.GetActiveScene());AssetDatabase.SaveAssets();
        foreach(float x in new[]{6.56f,28f,46f,86f,134f}){EditorSceneManager.OpenScene(LightForestSetup060.ScenePath);CaptureScene("after",x);}
    }
    static void CaptureScene(string suffix,float x){
        foreach(var d in UnityEngine.Object.FindObjectsByType<CharacterDetailRenderer2D>(FindObjectsSortMode.None)){d.Initialize();d.ApplyCurrentFrame();}
        foreach(var enemy in UnityEngine.Object.FindObjectsByType<EnemyGuard2D>(FindObjectsSortMode.None))enemy.gameObject.SetActive(false);
        var camera=Camera.main;camera.GetComponent<SideCamera2D>().enabled=false;camera.transform.position=new Vector3(x,2.3f,-10);var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();hero.transform.position=new Vector3(x-3,-.052f,0);
        foreach(var layer in UnityEngine.Object.FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None))layer.Apply();
        var rt=new RenderTexture(1600,900,24);camera.targetTexture=rt;camera.Render();var previous=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(1600,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1600,900),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Light118-"+suffix+"-"+x.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)+".png"),image.EncodeToPNG());camera.targetTexture=null;RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);
    }
}
