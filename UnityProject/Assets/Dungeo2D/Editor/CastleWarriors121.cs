using System;
using System.Linq;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class CastleWarriors121 {
    const string Folder="Assets/Dungeo2D/Art/Castle121/";
    static Rect Opaque(Texture2D t,Rect cell){int l=(int)cell.xMax,r=(int)cell.x,b=(int)cell.yMax,top=(int)cell.y;for(int y=(int)cell.y;y<(int)cell.yMax;y++)for(int x=(int)cell.x;x<(int)cell.xMax;x++)if(t.GetPixel(x,y).a>.5f){l=Mathf.Min(l,x);r=Mathf.Max(r,x);b=Mathf.Min(b,y);top=Mathf.Max(top,y);}if(r<=l||top<=b)throw new Exception("Empty warrior cell");return new Rect(l,b,r-l+1,top-b+1);}
    public static void CreateInstances(EnemyGuard2D[] originals,Scene scene,float[] homes){
        var imp=AssetImporter.GetAtPath(Folder+"CastleWarriors121.png") as TextureImporter;if(!imp)throw new Exception("New castle warriors missing");imp.textureType=TextureImporterType.Default;imp.alphaIsTransparency=true;imp.mipmapEnabled=false;imp.npotScale=TextureImporterNPOTScale.None;imp.filterMode=FilterMode.Point;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.isReadable=true;imp.maxTextureSize=4096;imp.SaveAndReimport();var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"CastleWarriors121.png");
        var sets=new Sprite[2][];var skins=new CharacterSkin2D[2];for(int row=0;row<2;row++){
            sets[row]=new Sprite[4];for(int pose=0;pose<4;pose++){
                string path=Folder+"Warrior"+row+"Pose"+pose+".asset";var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if(!sprite){int[] cuts={0,(int)(texture.width*.2288f),(int)(texture.width*.4241f),(int)(texture.width*.7143f),texture.width};var cell=new Rect(cuts[pose],(1-row)*texture.height/2,cuts[pose+1]-cuts[pose],texture.height/2);sprite=Sprite.Create(texture,Opaque(texture,cell),new Vector2(.5f,0),128,0,SpriteMeshType.FullRect);sprite.name="Warrior"+row+"Pose"+pose;AssetDatabase.CreateAsset(sprite,path);}sets[row][pose]=sprite;
            }
            string skinPath=Folder+"Warrior"+row+"Skin.asset";skins[row]=AssetDatabase.LoadAssetAtPath<CharacterSkin2D>(skinPath);if(!skins[row]){skins[row]=ScriptableObject.CreateInstance<CharacterSkin2D>();AssetDatabase.CreateAsset(skins[row],skinPath);}skins[row].sourceFrames=sets[row];skins[row].detailedFrames=sets[row];skins[row].scales=Enumerable.Repeat(Vector2.one,4).ToArray();skins[row].offsets=new Vector2[4];EditorUtility.SetDirty(skins[row]);
        }
        for(int i=0;i<homes.Length;i++){
            int type=i%2,kind=type==0?1:2;var obj=UnityEngine.Object.Instantiate(originals.First(e=>e.kind==kind).gameObject);SceneManager.MoveGameObjectToScene(obj,scene);
            var old=obj.GetComponent<BanditDetailRenderer2D>();if(old)UnityEngine.Object.DestroyImmediate(old);foreach(Transform child in obj.transform.Cast<Transform>().ToArray())UnityEngine.Object.DestroyImmediate(child.gameObject);
            obj.name=type==0?"Castle armoured swordsman":"Castle halberd sentinel";obj.transform.position=new Vector3(homes[i],-.052f,0);obj.GetComponent<SpriteRenderer>().color=Color.white;obj.GetComponent<SpriteRenderer>().enabled=false;
            var enemy=obj.GetComponent<EnemyGuard2D>();enemy.swampArchetype=type==0?EnemyGuard2D.SwampArchetype.None:EnemyGuard2D.SwampArchetype.RuneWarden;
            var artwork=obj.AddComponent<SwampCreatureArtwork2D>();artwork.poses=sets[type];artwork.artworkScale=HumanProportions2D.ScaleFor(skins[type],obj.transform.lossyScale.y)*1.10f;artwork.poseOffsets=new Vector2[4];artwork.Initialize();
            float height=sets[type][0].bounds.size.y*artwork.artworkScale*Mathf.Abs(obj.transform.lossyScale.y);if(Mathf.Abs(height-HumanProportions2D.StandingHeight*1.10f)>.001f)throw new Exception("Warrior standing height mismatch");Debug.Log("DUNGEO_CASTLE121_WARRIOR height="+height+" type="+type+" x="+homes[i]);
        }
    }
}
