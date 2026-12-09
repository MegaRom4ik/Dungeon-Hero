using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class ForestBridge2D : MonoBehaviour {
        public Transform deck;public BoxCollider2D crossing;
        public bool Open {get;private set;}
        public bool Lowering {get;private set;}
        float progress;
        public float Progress=>progress;
        void Start(){ForestWinch300.Install(this);}
        public bool Lower(){if(Open || Lowering)return false;Lowering=true;progress=0;DungeonScore2D.Play(DungeonScore2D.Effect.Winch);return true;}
        void Update(){
            if(!Lowering)return;progress=Mathf.Min(1,progress+Time.deltaTime/1.8f);
            deck.localRotation=Quaternion.Euler(0,0,Mathf.Lerp(74,0,Mathf.SmoothStep(0,1,progress)));
            if(progress>=1){Lowering=false;Open=true;crossing.enabled=true;Debug.Log("DUNGEO_FOREST_BRIDGE_OPEN");}
        }
    }
}
