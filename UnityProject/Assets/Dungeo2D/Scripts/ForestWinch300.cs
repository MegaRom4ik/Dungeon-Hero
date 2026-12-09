using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class ForestWinch300 : MonoBehaviour {
        ForestBridge2D bridge;Transform wheel,frame;LineRenderer rope;
        Sprite frameSprite,wheelSprite;Material ropeMaterial;
        public float WheelAngle {get;private set;}
        public static void Install(ForestBridge2D bridge){if(bridge.GetComponent<ForestWinch300>())return;bridge.gameObject.AddComponent<ForestWinch300>().Create(bridge);}
        void Create(ForestBridge2D source){
            bridge=source;
            var frameTexture=Resources.Load<Texture2D>("ForestWinch300/WinchFrame");
            var wheelTexture=Resources.Load<Texture2D>("ForestWinch300/WinchWheel");
            if(!frameTexture||!wheelTexture)return;
            foreach(var renderer in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))if(renderer.name=="Winch post"||renderer.name=="Winch handle")renderer.enabled=false;
            frame=Art("Oak winch frame",frameTexture,1.05f,new Vector2(.5f,0),new Vector3(42.3f,0,0),5,out frameSprite);
            wheel=Art("Rotating iron handwheel",wheelTexture,.59f,new Vector2(.5f,.5f),new Vector3(42.535f,.315f,0),6,out wheelSprite);
            var cable=new GameObject("Working bridge rope");cable.transform.SetParent(transform,false);rope=cable.AddComponent<LineRenderer>();
            ropeMaterial=new Material(Shader.Find("Sprites/Default"));rope.sharedMaterial=ropeMaterial;
            rope.useWorldSpace=true;rope.positionCount=24;rope.startWidth=rope.endWidth=.017f;
            rope.startColor=rope.endColor=new Color(.46f,.34f,.19f);rope.sortingOrder=4;rope.numCapVertices=2;
            Pose();
        }
        Transform Art(string label,Texture2D texture,float width,Vector2 pivot,Vector3 position,int order,out Sprite sprite){
            texture.filterMode=FilterMode.Point;texture.wrapMode=TextureWrapMode.Clamp;
            sprite=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),pivot,texture.width/width);sprite.name=label;
            var go=new GameObject(label);go.transform.SetParent(transform,false);go.transform.position=position;
            var renderer=go.AddComponent<SpriteRenderer>();renderer.sprite=sprite;renderer.sortingOrder=order;return go.transform;
        }
        void LateUpdate(){if(bridge&&wheel)Pose();}
        void Pose(){
            float p=Mathf.SmoothStep(0,1,bridge.Progress);WheelAngle=-1080*p;
            wheel.localRotation=Quaternion.Euler(0,0,WheelAngle);
            frame.localRotation=Quaternion.Euler(0,0,bridge.Lowering?Mathf.Sin(p*90)*.35f:0);
            Vector3 a=new Vector3(42.13f,.40f,0),b=bridge.deck.TransformPoint(new Vector3(1.2f,.08f,0));b.z=0;
            for(int i=0;i<rope.positionCount;i++){
                float t=i/(float)(rope.positionCount-1);Vector3 point=Vector3.Lerp(a,b,t);
                point.y-=Mathf.Sin(t*Mathf.PI)*(.05f+p*.18f);
                if(bridge.Lowering)point.y+=Mathf.Sin(p*110+t*24)*.009f*Mathf.Sin(t*Mathf.PI);
                rope.SetPosition(i,point);
            }
        }
        void OnDestroy(){if(frameSprite)Destroy(frameSprite);if(wheelSprite)Destroy(wheelSprite);if(ropeMaterial)Destroy(ropeMaterial);}
    }
}
