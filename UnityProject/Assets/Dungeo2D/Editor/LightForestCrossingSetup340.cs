using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class LightForestCrossingSetup340 {
    public static void Apply(){EditorSceneManager.OpenScene(LightForestSetup060.ScenePath);UpgradeActiveScene();EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());}
    static void Box(string name,float x,float y,float width,float height){var box=Object.FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None).Single(c=>c.name==name);box.transform.position=new Vector3(x,y,box.transform.position.z);box.size=new Vector2(width,height);}
    public static void UpgradeActiveScene(){
        Box("East bank",(LightForestCrossing340.East+144)/2,-.5f,144-LightForestCrossing340.East,1);
        Box("First stepping stone",LightForestCrossing340.First,(LightForestCrossing340.StoneTop-1)/2,LightForestCrossing340.StoneWidth,LightForestCrossing340.StoneTop+1);
        Box("Second stepping stone",LightForestCrossing340.Second,(LightForestCrossing340.StoneTop-1)/2,LightForestCrossing340.StoneWidth,LightForestCrossing340.StoneTop+1);
        foreach(var renderer in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None)){
            if(renderer.name=="First river stone"||renderer.name=="Second river stone"){
                renderer.transform.position=new Vector3(renderer.name=="First river stone"?LightForestCrossing340.First:LightForestCrossing340.Second,-.36f,0);renderer.transform.localScale=new Vector3(LightForestCrossing340.StoneWidth/3,.3f,1);
            }else if(renderer.name=="Clear flowing stream"){
                var p=renderer.transform.position;p.x=(LightForestCrossing340.West+LightForestCrossing340.East)/2;renderer.transform.position=p;var scale=renderer.transform.localScale;scale.x=LightForestCrossing340.East-LightForestCrossing340.West;renderer.transform.localScale=scale;var water=renderer.GetComponent<WaterSurface2D>();if(water)water.Refresh();
            }else if(renderer.name=="Light forest ground"&&Mathf.Abs(renderer.transform.position.x-48)<.01f){var p=renderer.transform.position;p.x=LightForestCrossing340.East;renderer.transform.position=p;var scale=renderer.transform.localScale;scale.x=(60-LightForestCrossing340.East)/12;renderer.transform.localScale=scale;}
        }
        var tree=GameObject.Find("Dappled willow 38");if(tree){tree.transform.position=LightForestCrossing340.BankWillowPosition;tree.GetComponent<ParallaxForestLayer2D>().followRatio=0;}
        var flowers=GameObject.Find("Foreground bluebells 51");if(flowers){flowers.transform.position=new Vector3(LightForestCrossing340.East+.9f,-.45f,-1);flowers.GetComponent<ParallaxForestLayer2D>().followRatio=0;}
        Physics2D.SyncTransforms();foreach(var composite in Object.FindObjectsByType<CompositeCollider2D>(FindObjectsSortMode.None))composite.GenerateGeometry();
    }
}
