using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class GateDepth350 : MonoBehaviour {
        public SpriteRenderer Entrance {get;private set;}
        public SpriteRenderer Front {get;private set;}
        public SpriteRenderer Rear {get;private set;}
        public SpriteRenderer Grille {get;private set;}
        Sprite grilleSprite,entranceSprite,exitSprite;Material material;
        public static void Install(RunicGate2D gate){if(gate&&!gate.GetComponent<GateDepth350>())gate.gameObject.AddComponent<GateDepth350>().Create(gate);}
        public static void InstallArch(string objectName) {
            var arch=GameObject.Find(objectName);
            if(!arch||arch.GetComponent<GateDepth350>()||!arch.TryGetComponent<SpriteRenderer>(out var renderer)||!renderer.sprite)return;
            arch.AddComponent<GateDepth350>().CreateFrame(renderer);
        }
        public static void LayerFrame(SpriteRenderer renderer) {
            if (!renderer.GetComponent<GateDepth350>())
                renderer.gameObject.AddComponent<GateDepth350>().SplitFrame(renderer);
        }
        void Create(RunicGate2D gate){
            var arch=GameObject.Find("Ancient gate arch");
            var texture=Resources.Load<Texture2D>("Gate350/ForgedGrille");
            var shader=Resources.Load<Shader>("Gate350/Grille350");
            if(!arch||!arch.TryGetComponent<SpriteRenderer>(out var renderer)||!renderer.sprite||!texture||!shader)return;
            gate.LiftHeight=3.5f;
            CreateFrame(renderer);
            foreach(var old in gate.bars.GetComponentsInChildren<SpriteRenderer>())old.enabled=false;
            texture.filterMode=FilterMode.Point;texture.wrapMode=TextureWrapMode.Clamp;
            grilleSprite=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,0),texture.width/1.66f);grilleSprite.name="Forged portcullis350";
            var panel=new GameObject("Detailed rising portcullis");panel.transform.SetParent(gate.bars,false);panel.transform.localPosition=Vector3.zero;
            Grille=panel.AddComponent<SpriteRenderer>();Grille.sprite=grilleSprite;Grille.sortingOrder=11;Grille.sortingLayerID=Front.sortingLayerID;
            material=new Material(shader);material.SetFloat("_ClipTop",Front.transform.position.y+3.29f);material.SetFloat("_ClipBottom",Front.transform.position.y-.04f);Grille.sharedMaterial=material;
        }
        void CreateFrame(SpriteRenderer renderer) {
            var frame=renderer.sprite;
            var rear=new GameObject("Inner stone arch reveal");
            rear.transform.SetParent(renderer.transform,false);
            rear.transform.localPosition=new Vector3(.13f,.025f,0);
            Rear=rear.AddComponent<SpriteRenderer>();
            Rear.sprite=frame;
            Rear.sharedMaterial=renderer.sharedMaterial;
            Rear.color=renderer.color*new Color(.44f,.49f,.42f,.9f);
            Rear.sortingLayerID=renderer.sortingLayerID;
            Rear.sortingOrder=6;
            SplitFrame(renderer);
        }
        // The entry pillar is behind the actor; the exit pillar masks the actor.
        // Both pieces retain the original atlas pixels, scale and world alignment.
        void SplitFrame(SpriteRenderer renderer){
            Entrance=renderer;
            var source=renderer.sprite;
            var rect=source.rect;float cut=Mathf.Floor(rect.width/2);var pivot=source.pivot;
            entranceSprite=Sprite.Create(source.texture,new Rect(rect.x,rect.y,cut,rect.height),new Vector2(pivot.x/cut,pivot.y/rect.height),source.pixelsPerUnit,0,SpriteMeshType.FullRect);
            exitSprite=Sprite.Create(source.texture,new Rect(rect.x+cut,rect.y,rect.width-cut,rect.height),new Vector2((pivot.x-cut)/(rect.width-cut),pivot.y/rect.height),source.pixelsPerUnit,0,SpriteMeshType.FullRect);
            entranceSprite.name="Arch entry half";exitSprite.name="Arch exit half";
            Entrance.sprite=entranceSprite;Entrance.sortingOrder=7;
            var exit=new GameObject("Foreground exit pillar");exit.transform.SetParent(Entrance.transform,false);
            Front=exit.AddComponent<SpriteRenderer>();Front.sprite=exitSprite;Front.sharedMaterial=Entrance.sharedMaterial;Front.color=Entrance.color;Front.sortingLayerID=Entrance.sortingLayerID;Front.sortingOrder=14;
        }
        void OnDestroy(){if(grilleSprite)Destroy(grilleSprite);if(entranceSprite)Destroy(entranceSprite);if(exitSprite)Destroy(exitSprite);if(material)Destroy(material);}
    }
}
