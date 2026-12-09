using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class MartialMoveset2D : ScriptableObject {
        public Sprite[] idle,run,jump,fall,attack1,attack2,hurt,death,detailed;
        public float artworkScale=1;
        public Vector2[] detailOffsets;
        public Sprite[] Frames(string move){switch(move){case "Run":return run;case "Jump":return jump;case "Fall":return fall;case "Attack1":return attack1;case "Attack2":return attack2;case "Hurt":return hurt;case "Death":return death;default:return idle;}}
    }
}
