using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class HumanScalePreview {
    public static void Render(){
        EditorSceneManager.OpenScene(ForestSetup050.ScenePath);
        var hero=UnityEngine.Object.FindFirstObjectByType<HeroDetailRenderer2D>();
        var enemies=UnityEngine.Object.FindObjectsByType<BanditDetailRenderer2D>(FindObjectsSortMode.None);
        var light=enemies.First(e=>e.GetComponent<EnemyGuard2D>().kind==1);var heavy=enemies.First(e=>e.GetComponent<EnemyGuard2D>().kind==2);
        foreach(var enemy in enemies)if(enemy!=light && enemy!=heavy)UnityEngine.Object.DestroyImmediate(enemy.gameObject);
        CharacterDetailRenderer2D[] people={hero,light,heavy};float[] positions={7.5f,10.5f,13.5f};
        for(int i=0;i<people.Length;i++){
            var art=people[i];art.transform.position=new Vector3(positions[i],-.052f,0);art.Initialize();art.GetComponent<SpriteRenderer>().sprite=art.skin.sourceFrames[0];art.ApplyCurrentFrame();
            var renderer=art.GetComponentsInChildren<SpriteRenderer>().First(sr=>sr.gameObject!=art.gameObject && sr.enabled && sr.sprite);
            float height=renderer.bounds.size.y;if(Mathf.Abs(height-HumanProportions2D.StandingHeight)>.005f)throw new Exception("Human height mismatch: "+art.name+" "+height);
            Debug.Log("DUNGEO_HUMAN_HEIGHT_PASSED "+art.GetType().Name+" height="+height+" factor="+art.VisualScale);
        }
        var camera=Camera.main;camera.orthographicSize=2.8f;camera.transform.position=new Vector3(10.5f,1.45f,-10);
        foreach(var layer in UnityEngine.Object.FindObjectsByType<ParallaxForestLayer2D>(FindObjectsSortMode.None))layer.Apply();
        var rt=new RenderTexture(1440,900,24);camera.targetTexture=rt;camera.Render();var old=RenderTexture.active;RenderTexture.active=rt;
        var image=new Texture2D(1440,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1440,900),0,0);image.Apply();File.WriteAllBytes(Path.GetFullPath("../Human-height-preview.png"),image.EncodeToPNG());camera.targetTexture=null;RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);
    }
}
