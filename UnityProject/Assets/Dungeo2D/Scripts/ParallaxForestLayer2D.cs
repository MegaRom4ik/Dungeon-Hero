using UnityEngine;
namespace DungeoHero.TwoD {
    // Run after the camera has followed the player. Ratio 1 follows the camera fully;
    // ratio 0 belongs to the world. Negative ratios are close foreground.
    [DefaultExecutionOrder(100)]
    public sealed class ParallaxForestLayer2D : MonoBehaviour {
        public Transform cameraTarget;
        [Range(-.2f,1)]public float followRatio=.5f;
        public float referenceX=6.56f,sway;
        Vector3 origin;bool ready;
        public void Initialize(){if(ready)return;origin=transform.position;ready=true;}
        void Awake(){Initialize();}
        // Rooted props at a river bank must stay attached to the world terrain.
        public void AnchorToWorld(Vector3 position){origin=position;ready=true;followRatio=0;transform.position=position;}
        public void Apply(){
            Initialize();if(!cameraTarget && Camera.main)cameraTarget=Camera.main.transform;if(!cameraTarget)return;
            transform.position=origin+Vector3.right*((cameraTarget.position.x-referenceX)*followRatio);
            if(sway!=0)transform.rotation=Quaternion.Euler(0,0,Mathf.Sin(Time.time*.5f+origin.x)*sway);
        }
        void LateUpdate(){Apply();}
    }
}
