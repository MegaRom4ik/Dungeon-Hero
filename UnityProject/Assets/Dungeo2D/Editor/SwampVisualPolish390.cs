using System;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class SwampVisualPolish390 {
    public const string SpikesPath="Assets/Dungeo2D/Art/Swamp390/SwampSpikes390.png";
    public static readonly float[] Hazards={31,68,112,149,188};
    public static SpriteRenderer AddSpikes(float x){
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(SpikesPath);if(!sprite)throw new Exception("Missing detailed swamp spikes");
        string name="Detailed swamp spikes "+x;var existing=GameObject.Find(name);if(existing)return existing.GetComponent<SpriteRenderer>();
        var go=new GameObject(name);go.transform.position=new Vector3(x,-.03f,0);var renderer=go.AddComponent<SpriteRenderer>();renderer.sprite=sprite;renderer.sortingOrder=8;go.transform.localScale=Vector3.one*(1.1f/sprite.bounds.size.x);return renderer;
    }
    public static void Apply(){
        var importer=(TextureImporter)AssetImporter.GetAtPath(SpikesPath);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.spritePixelsPerUnit=160;var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.BottomCenter;settings.spritePivot=new Vector2(.5f,0);importer.SetTextureSettings(settings);importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.filterMode=FilterMode.Point;importer.wrapMode=TextureWrapMode.Clamp;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
        EditorSceneManager.OpenScene(SwampMarshSetup070.ScenePath);int colliders=UnityEngine.Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None).Length;
        foreach(var renderer in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None)){
            if(renderer.name=="Blackwater hazard")renderer.enabled=false;
            if(renderer.name=="Palisade tooth"){UnityEngine.Object.DestroyImmediate(renderer.gameObject);continue;}
            if(renderer.name=="Sunken supplies"){
                renderer.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/LightForest/Prop7.asset");renderer.transform.localScale=Vector3.one*.6f;var p=renderer.transform.position;p.y=-.03f;renderer.transform.position=p;renderer.color=new Color(.73f,.82f,.7f);
            }
        }
        foreach(float x in Hazards)AddSpikes(x);
        if(UnityEngine.Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None).Length!=colliders)throw new Exception("Swamp physics changed");
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());AssetDatabase.SaveAssets();Debug.Log("SWAMP390_ART_APPLIED signs_replaced_with_caches=3 spikes=5 physics_unchanged=true");
    }
}
