using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class DungeonHazard160 : MonoBehaviour {
        public Transform arm,blade;public float phase;float clock;
        void Update(){var game=Dungeo2DGame.Instance;if(!game||!game.Running||!game.Dungeon)return;clock+=Time.deltaTime;arm.localRotation=Quaternion.Euler(0,0,Mathf.Sin(clock*1.8f+phase)*53);blade.Rotate(0,0,Time.deltaTime*160);var box=game.Hero.GetComponent<BoxCollider2D>();if(Vector2.Distance(box.ClosestPoint(blade.position),blade.position)<.24f)game.Dungeon.Rescue();}
    }
}
