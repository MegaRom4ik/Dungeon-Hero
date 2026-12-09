using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class SideCamera2D : MonoBehaviour {
        public Transform target;
        public float minX=5.8f,maxX=33,lookAhead=2.6f,height=2.05f;
        void LateUpdate() {
            if(!target)return;
            // A true 2D view: no tilt, perspective or Z movement.
            float x=Mathf.Clamp(target.position.x+lookAhead,minX,maxX);
            float y=height;
            transform.position=new Vector3(Mathf.Round(x*64)/64,Mathf.Round(y*64)/64,-10);
            transform.rotation=Quaternion.identity;
        }
    }
}
