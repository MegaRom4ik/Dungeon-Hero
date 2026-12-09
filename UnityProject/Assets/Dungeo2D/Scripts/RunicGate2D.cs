using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class RunicGate2D : MonoBehaviour {
        public Transform bars;public BoxCollider2D barrier;
        public bool Moving {get;private set;}
        public bool Open {get;private set;}
        public float LiftHeight {get;set;}=3.1f;
        float progress;Vector3 closed;
        void Awake(){closed=bars.localPosition;}
        public bool Begin(){if(Open || Moving)return false;Moving=true;progress=0;DungeonScore2D.Play(DungeonScore2D.Effect.Gate);return true;}
        void Update(){if(!Moving)return;progress=Mathf.Min(1,progress+Time.deltaTime/1.1f);bars.localPosition=closed+Vector3.up*Mathf.SmoothStep(0,LiftHeight,progress);if(progress>=1){Open=true;Moving=false;barrier.enabled=false;bars.gameObject.SetActive(false);Debug.Log("DUNGEO_LIGHT_GATE_OPEN");}}
    }
}
