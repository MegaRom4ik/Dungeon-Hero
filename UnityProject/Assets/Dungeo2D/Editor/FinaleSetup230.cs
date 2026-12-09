using System;
using System.IO;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class FinaleSetup230 {
    public const string Folder="Assets/Dungeo2D/Art/Finale230/";
    static Texture2D Texture(string path){var importer=(TextureImporter)AssetImporter.GetAtPath(path);if(!importer)throw new Exception("Missing finale artwork: "+path);importer.textureType=TextureImporterType.Default;importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.npotScale=TextureImporterNPOTScale.None;importer.isReadable=true;importer.mipmapEnabled=false;importer.filterMode=FilterMode.Point;importer.maxTextureSize=4096;importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Texture2D>(path);}
    static Sprite SaveSprite(Texture2D tex,string name,Rect rect,Vector2 pivot,bool replaceChangedRect=false){
        string path=Folder+name+".asset";
        var saved=AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if(saved&&(!replaceChangedRect||saved.rect==rect))return saved;
        var sprite=Sprite.Create(tex,rect,pivot,128,0,SpriteMeshType.FullRect);
        sprite.name=name;
        if(!saved){AssetDatabase.CreateAsset(sprite,path);return sprite;}
        EditorUtility.CopySerialized(sprite,saved);
        EditorUtility.SetDirty(saved);
        UnityEngine.Object.DestroyImmediate(sprite);
        return saved;
    }
    static Sprite[] SurvivorSprites(){
        var atlas=Texture(Folder+"Survivors230.png");
        // The figures are not centered on equal-width columns. These cuts lie between their silhouettes.
        int[] cuts={0,270,514,762,1008,1267,1536};
        var pixels=atlas.GetPixels32();
        var survivors=new Sprite[cuts.Length-1];
        for(int i=0;i<survivors.Length;i++){
            int minX=cuts[i+1],maxX=cuts[i],minY=atlas.height,maxY=-1;
            for(int y=0;y<atlas.height;y++)
                for(int x=cuts[i];x<cuts[i+1];x++){
                    if(pixels[y*atlas.width+x].a<128)continue;
                    minX=Mathf.Min(minX,x);
                    maxX=Mathf.Max(maxX,x);
                    minY=Mathf.Min(minY,y);
                    maxY=Mathf.Max(maxY,y);
                }
            if(maxY<minY)throw new Exception("Empty survivor sprite "+i);
            var rect=new Rect(minX,minY,maxX-minX+1,maxY-minY+1);
            survivors[i]=SaveSprite(atlas,"Survivor230-"+i,rect,new Vector2(.5f,0),replaceChangedRect:true);
        }
        return survivors;
    }
    static Sprite Panorama(string path,string name){var t=Texture(path);return SaveSprite(t,name,new Rect(0,0,t.width,t.height),Vector2.one*.5f);}
    public static void Apply(){var before=Directory.GetFiles("Assets/Scenes","*.unity").Where(p=>p!=FieldSetup170.ScenePath).ToDictionary(p=>p,File.ReadAllBytes);EditorSceneManager.OpenScene(FieldSetup170.ScenePath);var field=UnityEngine.Object.FindFirstObjectByType<FieldChapter170>();var finale=field.GetComponent<FinaleChapter230>();if(!finale)finale=field.gameObject.AddComponent<FinaleChapter230>();var world=field.GetComponent<FinaleWorld230>();if(!world)world=field.gameObject.AddComponent<FinaleWorld230>();finale.world=world;
        world.crater=Panorama(Folder+"Crater230.png","Crater230");world.dragon=Panorama(Folder+"Dragon230.png","Dragon230");world.dawn=Panorama(Folder+"Dawn230.png","Dawn230");world.storm=Panorama(Folder+"Storm230.png","Storm230");
        world.dungeon=Panorama("Assets/Dungeo2D/Art/Dungeon160/DungeonPanorama160.png","Prison230");world.forest=Panorama("Assets/Dungeo2D/Art/LightForest/LightFar060.png","Forest230");world.forestNear=Panorama("Assets/Dungeo2D/Art/LightForest/LightMiddle060.png","ForestNear230");world.flat=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Flat.asset");world.cellKey=field.keySignal.sprite;world.prisonFloor=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Castle120/CastleStoneGround140.asset");world.forestFloor=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Forest/GroundStrip.asset");
        world.villagers=SurvivorSprites();
        var dragonTex=Texture(Folder+"Dragon230.png");int clear=0;for(int y=0;y<dragonTex.height;y+=16)for(int x=0;x<dragonTex.width;x+=16)if(dragonTex.GetPixel(x,y).a<.1f)clear++;Debug.Log("FINALE230_DRAGON_TRANSPARENT_SAMPLES "+clear);if(clear<80)throw new Exception("Dragon background is not transparent");
        EditorUtility.SetDirty(finale);EditorUtility.SetDirty(world);EditorSceneManager.SaveScene(SceneManager.GetActiveScene());AssetDatabase.SaveAssets();foreach(var b in before)if(!b.Value.SequenceEqual(File.ReadAllBytes(b.Key)))throw new Exception("Unrelated scene changed "+b.Key);Debug.Log("FINALE230_APPLIED previous_chapters_preserved=true");}
    public static void Release(){Render();Dungeo2DBuild.Mac();Dungeo2DBuild.Windows();}
    public static void Render(){EditorSceneManager.OpenScene(FieldSetup170.ScenePath);var field=UnityEngine.Object.FindFirstObjectByType<FieldChapter170>();var world=field.GetComponent<FinaleWorld230>();var hero=UnityEngine.Object.FindFirstObjectByType<HeroPlayer2D>();foreach(var r in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))if(!r.transform.IsChildOf(hero.transform))r.enabled=false;var camera=Camera.main;camera.GetComponent<SideCamera2D>().enabled=false;camera.orthographicSize=4.8f;camera.transform.position=new Vector3(FinaleWorld230.Origin,2.65f,-10);hero.transform.position=new Vector3(FinaleWorld230.Origin-4.8f,-.052f,0);foreach(var d in hero.GetComponents<CharacterDetailRenderer2D>()){d.Initialize();d.ApplyCurrentFrame();}world.Initialize();world.PoseDragon(3,1,0);world.Advance(.02f);ThroneSetup130.Capture(camera,"Finale230-dragon.png");world.SetSky(1);world.Breath(.4f);world.Advance(.05f);ThroneSetup130.Capture(camera,"Finale230-firestorm.png");for(int i=0;i<3;i++){world.ShowRescue(i);world.PoseRescue(4);ThroneSetup130.Capture(camera,"Finale230-hope-"+i+".png");}Debug.Log("FINALE230_RENDERED");}
}
