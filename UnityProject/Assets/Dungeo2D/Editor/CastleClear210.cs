using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class CastleClear210 {
    public static void Apply(){var previous=Directory.GetFiles("Assets/Scenes","*.unity").Where(p=>p!=CastleSetup120.ScenePath).ToDictionary(p=>p,File.ReadAllBytes);EditorSceneManager.OpenScene(CastleSetup120.ScenePath);int stones=0,colliders=0,bags=0,points=0;
        foreach(var sr in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None)){float x=sr.transform.position.x;if(sr.name=="Castle stepping stone"&&(Mathf.Abs(x-208)<.1f||Mathf.Abs(x-211)<.1f)){UnityEngine.Object.DestroyImmediate(sr.gameObject);stones++;}else if(sr.name=="Castle supply bag"&&Mathf.Abs(x-211)<.1f){UnityEngine.Object.DestroyImmediate(sr.gameObject);bags++;}}
        foreach(var box in UnityEngine.Object.FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None))if(box.name=="Stone ledge collision"&&(Mathf.Abs(box.transform.position.x-208)<.1f||Mathf.Abs(box.transform.position.x-211)<.1f)){UnityEngine.Object.DestroyImmediate(box.gameObject);colliders++;}
        foreach(var p in UnityEngine.Object.FindObjectsByType<CastlePoint2D>(FindObjectsSortMode.None))if(p.kind==CastlePoint2D.Kind.Cache&&Mathf.Abs(p.transform.position.x-211)<.1f){UnityEngine.Object.DestroyImmediate(p.gameObject);points++;}
        if(stones!=2||colliders!=2||bags!=1||points!=1)throw new Exception("Unexpected castle cleanup counts");if(UnityEngine.Object.FindObjectsByType<CastlePoint2D>(FindObjectsSortMode.None).Count(p=>p.kind==CastlePoint2D.Kind.Cache)!=3)throw new Exception("Other caches changed");EditorSceneManager.SaveScene(SceneManager.GetActiveScene());foreach(var p in previous)if(!p.Value.SequenceEqual(File.ReadAllBytes(p.Key)))throw new Exception("Unrelated scene changed");var camera=Camera.main;camera.GetComponent<SideCamera2D>().enabled=false;camera.transform.position=new Vector3(209,2.3f,-10);UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>().transform.position=new Vector3(205,-.052f,0);foreach(var art in UnityEngine.Object.FindObjectsByType<CharacterDetailRenderer2D>(FindObjectsSortMode.None)){art.Initialize();art.ApplyCurrentFrame();}foreach(var layer in UnityEngine.Object.FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None))layer.Apply();ThroneSetup130.Capture(camera,"Castle210-cleared.png");Debug.Log("DUNGEO_CASTLE210_CLEARED stones=2 colliders=2 bag=1 interaction=1 other_caches=3 previous_scenes_preserved=true");
    }
}
