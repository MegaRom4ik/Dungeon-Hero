using UnityEngine;
namespace DungeoHero.TwoD {
    // Replace the original block props without changing story points or colliders.
    public sealed class PrologueProps280 : MonoBehaviour {
        Sprite horse,hammer;
        public static void Apply(GameObject owner){
            if(owner.GetComponent<PrologueProps280>())return;
            owner.AddComponent<PrologueProps280>().Create();
        }
        void Create(){
            var horseTexture=Resources.Load<Texture2D>("PrologueProps280/ToyHorse");
            var hammerTexture=Resources.Load<Texture2D>("PrologueProps280/SmithHammer");
            if(!horseTexture||!hammerTexture)return;
            foreach(var renderer in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
                if(renderer.name.StartsWith("Toy horse ")||renderer.name.StartsWith("Dropped hammer "))renderer.enabled=false;
            horse=Place("Carved wooden toy horse",horseTexture,new Vector2(20.48f,0),.52f);
            hammer=Place("Weathered blacksmith hammer",hammerTexture,new Vector2(23.08f,.005f),.53f);
        }
        Sprite Place(string label,Texture2D texture,Vector2 position,float width){
            texture.filterMode=FilterMode.Point;texture.wrapMode=TextureWrapMode.Clamp;
            var sprite=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,0),texture.width/width);
            sprite.name=label;
            var go=new GameObject(label);go.transform.SetParent(transform,false);go.transform.position=new Vector3(position.x,position.y,0);
            var renderer=go.AddComponent<SpriteRenderer>();renderer.sprite=sprite;renderer.sortingOrder=5;
            return sprite;
        }
        void OnDestroy(){if(horse)Destroy(horse);if(hammer)Destroy(hammer);}
    }
}
