using System.Linq;
using DungeoHero.TwoD;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class LightForestStoneSurface380 {
    public static void Apply(){EditorSceneManager.OpenScene(LightForestSetup060.ScenePath);AlignActiveScene();EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());}
    public static void AlignActiveScene(){
        foreach(var box in Object.FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None)){
            float top,bottom;
            switch(box.name){
                case "First stepping stone":case "Second stepping stone":top=LightForestCrossing340.StoneTop;bottom=-1;break;
                case "Lower herb ledge collider":top=LightForestCrossing340.LowLedgeTop;bottom=0;break;
                case "High herb ledge collider":top=LightForestCrossing340.HighLedgeTop;bottom=0;break;
                default:continue;
            }
            var p=box.transform.position;p.y=(top+bottom)/2;box.transform.position=p;var size=box.size;size.y=top-bottom;box.size=size;
        }
        Physics2D.SyncTransforms();foreach(var composite in Object.FindObjectsByType<CompositeCollider2D>(FindObjectsSortMode.None))composite.GenerateGeometry();
    }
}
