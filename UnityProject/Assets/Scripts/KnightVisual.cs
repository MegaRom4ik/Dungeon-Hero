using UnityEngine;
namespace DungeoHero {
    public sealed class KnightVisual : MonoBehaviour {
        public Transform leftLeg, rightLeg, swordPivot;
        Renderer[] renderers;
        MaterialPropertyBlock block;
        float attackUntil, flashUntil;
        int direction=1;
        public void Face(int facing) { direction=facing; transform.localRotation=Quaternion.Euler(0,facing>0?0:180,0); }
        public void Attack() { attackUntil=Time.time+0.28f; }
        public void Flash() { flashUntil=Time.time+0.14f; }
        public void Animate(float speed) {
            if(leftLeg && rightLeg) {
                float angle=Mathf.Sin(Time.time*13)*Mathf.Min(Mathf.Abs(speed),1)*25;
                leftLeg.localRotation=Quaternion.Euler(0,0,angle);
                rightLeg.localRotation=Quaternion.Euler(0,0,-angle);
            }
            if(swordPivot) {
                float progress=1-Mathf.Clamp01((attackUntil-Time.time)/0.28f);
                swordPivot.localRotation=Quaternion.Euler(0,0,Time.time<attackUntil?Mathf.Lerp(80,-75,progress):15);
            }
            if(renderers==null) { renderers=GetComponentsInChildren<Renderer>();block=new MaterialPropertyBlock(); }
            foreach(var item in renderers) {
                block.SetColor("_Color",Time.time<flashUntil?Color.white:item.sharedMaterial.color);
                item.SetPropertyBlock(block);
            }
        }
    }
}
