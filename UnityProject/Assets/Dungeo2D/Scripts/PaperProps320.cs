using UnityEngine;
namespace DungeoHero.TwoD {
    // Keep the existing renderers: chapter scripts still own visibility and collection.
    public sealed class PaperProps320 : MonoBehaviour {
        readonly Sprite[] sprites=new Sprite[3];
        public int Replaced {get;private set;}
        public static void Apply(GameObject owner){if(owner.GetComponent<PaperProps320>())return;owner.AddComponent<PaperProps320>().Replace();}
        void Replace(){
            string[] files={"TornNote","GuardOrder","SealedLetter"};
            for(int i=0;i<files.Length;i++){
                var texture=Resources.Load<Texture2D>("PaperProps320/"+files[i]);if(!texture)continue;
                texture.filterMode=FilterMode.Point;texture.wrapMode=TextureWrapMode.Clamp;
                sprites[i]=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,0),texture.width);sprites[i].name=files[i]+"320";
            }
            foreach(var renderer in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None)){
                int kind=Variant(renderer.name);if(kind<0||!sprites[kind])continue;
                var bounds=renderer.bounds;var position=renderer.transform.position;
                float width=Mathf.Clamp(bounds.size.x*1.4f,.35f,.42f);
                Vector3 parentScale=renderer.transform.parent?renderer.transform.parent.lossyScale:Vector3.one;
                renderer.sprite=sprites[kind];renderer.color=Color.white;
                renderer.transform.localScale=new Vector3(width/Mathf.Abs(parentScale.x),width/Mathf.Abs(parentScale.y),1);
                renderer.transform.position=new Vector3(bounds.center.x,.01f,position.z);
                float angle=kind==0?-5:kind==2?3:Mathf.Repeat(position.x,2)<1?-6:6;
                renderer.transform.rotation=Quaternion.Euler(0,0,angle);Replaced++;
            }
        }
        public static int Variant(string label){switch(label){case "Abandoned paper":return 0;case "Discarded order":case "Dropped outpost order":return 1;case "Redcliffe's sealed letter":return 2;default:return -1;}}
        void OnDestroy(){foreach(var sprite in sprites)if(sprite)Destroy(sprite);}
    }
}
