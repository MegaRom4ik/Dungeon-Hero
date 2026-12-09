using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class DungeonGate160 : MonoBehaviour {
        public BoxCollider2D barrier;public Transform bars;public int puzzle;float lift;
        public bool Open {get;private set;}
        public void SetOpen(bool open){if(Open!=open)DungeonScore2D.Play(open?DungeonScore2D.Effect.Gate:DungeonScore2D.Effect.GateClose,.46f);Open=open;if(barrier)barrier.enabled=!open;}
        void Update(){if(!Dungeo2DGame.Instance||!Dungeo2DGame.Instance.Running)return;lift=Mathf.MoveTowards(lift,Open?3.3f:0,Time.deltaTime*4);if(bars)bars.localPosition=Vector3.up*lift;}
    }
}
