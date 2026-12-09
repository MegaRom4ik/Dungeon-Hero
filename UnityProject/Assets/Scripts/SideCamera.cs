using UnityEngine;
namespace DungeoHero {
    public sealed class SideCamera : MonoBehaviour {
        public Transform target;
        void LateUpdate() {
            if(!target) return;
            float x=Mathf.Clamp(target.position.x+3,5,34);
            var center=new Vector3(x,1.65f,0);
            transform.position=center+new Vector3(-1.5f,3.8f,-17);
            transform.LookAt(center);
        }
    }
}
