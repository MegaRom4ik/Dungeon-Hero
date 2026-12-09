using System.Collections.Generic;
using DungeoHero.TwoD;
using UnityEditor;
using UnityEngine;
public static class ThroneFallSetup150 {
    static Transform root;static Sprite flat;static SpriteRenderer Art(string name,Sprite sprite,Vector2 pos,Vector2 scale,Color color,int order){var g=new GameObject(name);g.transform.SetParent(root,false);g.transform.position=new Vector3(pos.x,pos.y,0);g.transform.localScale=new Vector3(scale.x,scale.y,1);var sr=g.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.color=color;sr.sortingOrder=order;return sr;}
    public static void Build(Transform parent,ThroneScene2D cut,float groundY){
        root=parent;flat=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Flat.asset");var floor=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Dungeo2D/Art/Castle120/CastleStoneGround140.asset");var tex=floor.texture;
        string path="Assets/Dungeo2D/Art/Throne130/DungeonStone150.asset";var masonry=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(!masonry){masonry=Sprite.Create(tex,new Rect(0,110,tex.width,400),Vector2.zero,tex.width/6f,0,SpriteMeshType.FullRect);AssetDatabase.CreateAsset(masonry,path);}
        var collapse=root.gameObject.AddComponent<ThroneCollapse150>();cut.collapse=collapse;
        Art("Deep shaft darkness",flat,new Vector2(18,-7),new Vector2(22,16),new Color(.025f,.03f,.045f),-50);
        for(float y=-13;y< -1;y+=1.07f)for(float x=7;x<29;x+=6)Art("Dungeon coursed masonry",masonry,new Vector2(x,y),Vector2.one,new Color(.35f,.42f,.5f),-40);
        for(float x=11;x<27;x+=4){Art("Dungeon buttress shadow",flat,new Vector2(x,-7),new Vector2(.7f,13),new Color(.04f,.045f,.06f,.8f),-38);Art("Dungeon buttress rim",flat,new Vector2(x-.33f,-7),new Vector2(.08f,13),new Color(.22f,.26f,.3f),-37);}
        var cell=Art("Prison cell recess",flat,new Vector2(21,-8.65f),new Vector2(3,2.7f),new Color(.015f,.02f,.028f),-35);
        for(int i=0;i<9;i++)Art("Cell iron bar",flat,new Vector2(19.65f+i*.34f,-8.65f),new Vector2(.055f,2.7f),new Color(.25f,.29f,.31f),-32);
        for(int i=0;i<2;i++)Art("Cell cross brace",flat,new Vector2(21,-9.5f+i*1.5f),new Vector2(3,.09f),new Color(.2f,.24f,.27f),-31);
        for(float x=7;x<29;x+=6)Art("Dungeon landing floor",floor,new Vector2(x,-11.49f),Vector2.one,new Color(.55f,.58f,.62f),0);
        var beam=Art("Light through collapsed ceiling",flat,new Vector2(17,-5.5f),new Vector2(2.6f,9),new Color(.5f,.6f,.8f,.045f),-29);beam.transform.rotation=Quaternion.Euler(0,0,-8);
        var stones=new List<Transform>();for(int i=0;i<8;i++){string asset="Assets/Dungeo2D/Art/Throne130/FallingStone151-"+i+".asset";var tile=AssetDatabase.LoadAssetAtPath<Sprite>(asset);if(!tile){tile=Sprite.Create(tex,new Rect(i*tex.width/8f,24,tex.width/8f,tex.height-24),new Vector2(.5f,0),floor.pixelsPerUnit,0,SpriteMeshType.FullRect);AssetDatabase.CreateAsset(tile,asset);}stones.Add(Art("Breakaway floor slab "+i,tile,new Vector2(16.25f+i*.5f,groundY),new Vector2(2f/3f,1),Color.white,4).transform);}
        var cracks=new List<SpriteRenderer>();for(int i=0;i<13;i++){var sr=Art("Fracture hairline "+i,flat,new Vector2(16.2f+i*.28f,-.05f-(i%3)*.06f),new Vector2(.38f,.025f),new Color(.06f,.05f,.05f),5);sr.transform.rotation=Quaternion.Euler(0,0,i%2==0?25:-35);sr.enabled=false;cracks.Add(sr);}
        var dust=new List<Transform>();for(int i=0;i<28;i++)dust.Add(Art("Collapse dust "+i,flat,new Vector2(16.1f+i*.14f,.02f),Vector2.one*.04f,Color.clear,14).transform);
        collapse.stones=stones.ToArray();collapse.cracks=cracks.ToArray();collapse.dust=dust.ToArray();
    }
}
