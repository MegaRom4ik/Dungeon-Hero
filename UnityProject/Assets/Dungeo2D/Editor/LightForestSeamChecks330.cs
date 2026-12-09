using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class LightForestSeamChecks330 {
    public static void Run(){
        foreach(string name in new[]{"LightMiddle060","LightFar060"}){
            string path="Assets/Dungeo2D/Art/LightForest/"+name+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);
            var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.GetSourceTextureWidthAndHeight(out int width,out int height);
            Require(texture.width==width&&texture.height==height,"Texture downscaled "+name);Require(width==2172&&height==724,"Unexpected source size");
        }
        EditorSceneManager.OpenScene(LightForestSetup060.ScenePath);
        var groves=UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Where(r=>r.name.StartsWith("Airy birch grove ")).ToArray();
        foreach(var grove in groves){int index=int.Parse(grove.name.Substring("Airy birch grove ".Length));bool mirror=index%2==1;float width=grove.sprite.bounds.size.x;var position=grove.transform.position;position.x=-6+index*width+(mirror?width:0);grove.transform.position=position;grove.flipX=mirror;grove.color=new Color(.94f,.98f,.95f);}
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        int colliders=UnityEngine.Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None).Length;
        var layers=UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Where(r=>r.name.StartsWith("Airy birch grove ")||r.name=="Luminous valley").ToArray();Require(layers.Length==6,"Missing background layers");
        foreach(var layer in layers){var sprite=layer.sprite;Require(sprite.rect.xMax<=sprite.texture.width&&sprite.rect.yMax<=sprite.texture.height,"Sprite exceeds texture "+layer.name);foreach(var uv in sprite.uv)Require(uv.x>=0&&uv.x<=1.00001f&&uv.y>=0&&uv.y<=1.00001f,"Out of range UV "+layer.name);}
        var camera=Camera.main;camera.GetComponent<SideCamera2D>().enabled=false;
        foreach(var detail in UnityEngine.Object.FindObjectsByType<CharacterDetailRenderer2D>(FindObjectsSortMode.None)){detail.Initialize();detail.ApplyCurrentFrame();}
        foreach(float x in new[]{6.56f,40.87f,70f,102.65f,137.44f}){
            camera.transform.position=new Vector3(x,2.3f,-10);
            foreach(var layer in UnityEngine.Object.FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None))layer.Apply();
            var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();hero.transform.position=new Vector3(x-2.5f,0,0);
            Render(camera,System.IO.Path.Combine(System.IO.Path.GetTempPath(),"dungeon-hero-light-forest-")+x.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)+".png");
        }
        Require(colliders==UnityEngine.Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None).Length,"Physics changed");
        Debug.Log("LIGHT_FOREST330_PASSED original_texture_resolution=true six_layers_uv_in_range=true five_camera_positions=true physics_unchanged=true");
        EditorApplication.Exit(0);
    }
    static void Require(bool yes,string text){if(!yes)throw new Exception("LIGHT_FOREST330: "+text);}
    static void Render(Camera camera,string path){var rt=new RenderTexture(1600,900,24);var previous=RenderTexture.active;camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;var image=new Texture2D(1600,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1600,900),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());camera.targetTexture=null;RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);}
}
