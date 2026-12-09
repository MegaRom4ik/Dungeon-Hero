using System.IO;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class WaterUpgrade080 {
    static readonly string[] Scenes={ForestSetup050.ScenePath,LightForestSetup060.ScenePath,SwampMarshSetup070.ScenePath};
    public static void UpgradeActiveScene(){
        var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Dungeo2D/Art/Forest/ForestWater.mat");
        foreach(var root in SceneManager.GetActiveScene().GetRootGameObjects())foreach(var sr in root.GetComponentsInChildren<SpriteRenderer>(true)){
            string n=sr.name;
            if(n=="Water current"||n.StartsWith("Water glint")||n=="Weathered bridge timber"){sr.enabled=false;continue;}
            bool stream=n=="Flowing forest stream"||n=="Clear flowing stream";
            bool marsh=n.StartsWith("Still blackwater pool")||n=="Blackwater hazard";
            if(!stream&&!marsh)continue;
            sr.sharedMaterial=material;sr.color=Color.white;
            var water=sr.GetComponent<WaterSurface2D>();if(!water)water=sr.gameObject.AddComponent<WaterSurface2D>();water.marsh=marsh;water.currentSpeed=marsh?.24f:1;water.Refresh();EditorUtility.SetDirty(water);
        }
    }
    public static void Apply(){
        foreach(string path in Scenes){EditorSceneManager.OpenScene(path);UpgradeActiveScene();EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),path);}
        AssetDatabase.SaveAssets();Debug.Log("DUNGEO_WATER_UPGRADED scenes=3");
    }
    public static void ApplyAndRender(){Apply();Render();}
    public static void Render(){
        for(int i=0;i<Scenes.Length;i++){
            EditorSceneManager.OpenScene(Scenes[i]);var camera=Camera.main;camera.GetComponent<SideCamera2D>().enabled=false;
            float x=i==0?46.5f:i==1?45.5f:188;
            camera.orthographicSize=i==2?3.4f:2.8f;camera.transform.position=new Vector3(x,.6f,-10);
            var hero=Object.FindFirstObjectByType<HeroPlayer2D>();hero.transform.position=new Vector3(i==2?190.5f:x-3,-.052f,0);
            foreach(var d in Object.FindObjectsByType<CharacterDetailRenderer2D>(FindObjectsSortMode.None)){d.Initialize();d.ApplyCurrentFrame();}
            foreach(var layer in Object.FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None))layer.Apply();
            if(i==0){var bridge=Object.FindFirstObjectByType<ForestBridge2D>();if(bridge&&bridge.deck){bridge.deck.rotation=Quaternion.identity;bridge.deck.position=new Vector3(44,-.12f,0);}}
            Capture(camera,i,.5f);Capture(camera,i,3.2f);
        }
    }
    static void Capture(Camera camera,int index,float time){
        foreach(var water in Object.FindObjectsByType<WaterSurface2D>(FindObjectsSortMode.None)){
            water.Refresh();var sr=water.GetComponent<SpriteRenderer>();var block=new MaterialPropertyBlock();sr.GetPropertyBlock(block);block.SetFloat("_PreviewTime",time);sr.SetPropertyBlock(block);
        }
        var rt=new RenderTexture(1440,900,24);camera.targetTexture=rt;camera.Render();var previous=RenderTexture.active;RenderTexture.active=rt;
        var image=new Texture2D(1440,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1440,900),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Water080-"+index+"-"+time.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture)+".png"),image.EncodeToPNG());
        camera.targetTexture=null;RenderTexture.active=previous;Object.DestroyImmediate(image);Object.DestroyImmediate(rt);
    }
}
