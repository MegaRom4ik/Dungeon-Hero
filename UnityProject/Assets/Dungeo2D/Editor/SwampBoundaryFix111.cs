using System;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class SwampBoundaryFix111 {
    public static void EnsureBounds(){
        int layer=LayerMask.NameToLayer("DungeoSolid2D");if(layer<0)throw new Exception("Missing ground layer");
        foreach(var entry in new[]{("Marsh west safety boundary",-.5f),("Marsh east safety boundary",216.5f)}){
            var obj=GameObject.Find(entry.Item1);if(!obj)obj=new GameObject(entry.Item1);
            obj.layer=layer;obj.transform.position=new Vector3(entry.Item2,3,0);obj.transform.localScale=Vector3.one;
            var wall=obj.GetComponent<BoxCollider2D>();if(!wall)wall=obj.AddComponent<BoxCollider2D>();wall.size=new Vector2(1,16);wall.isTrigger=false;
        }
    }
    public static void Apply(){EditorSceneManager.OpenScene(SwampMarshSetup070.ScenePath);EnsureBounds();EditorSceneManager.SaveScene(SceneManager.GetActiveScene());AssetDatabase.SaveAssets();Debug.Log("DUNGEO_SWAMP_BOUNDARIES_INSTALLED west=0 east=216");}
}
