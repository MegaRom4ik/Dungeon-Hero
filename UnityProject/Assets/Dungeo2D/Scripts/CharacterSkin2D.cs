using UnityEngine;
namespace DungeoHero.TwoD {
    public class CharacterSkin2D : ScriptableObject {
        public Sprite[] sourceFrames;
        public Sprite[] detailedFrames;
        public Vector2[] offsets;
        public Vector2[] scales;
    }
}
