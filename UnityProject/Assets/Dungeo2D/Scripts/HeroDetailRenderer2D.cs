using UnityEngine;

namespace DungeoHero.TwoD {
    public sealed class HeroDetailRenderer2D : CharacterDetailRenderer2D {
        [SerializeField] float artworkVerticalOffset;

        Sprite pose;
        protected override Sprite PoseOverride=>pose;
        public void ShowPose(Sprite frame){pose=frame;ApplyCurrentFrame();}

        protected override float ArtworkVerticalOffset=>artworkVerticalOffset;
        protected override float ArtworkScale=>HumanProportions2D.ScaleFor(skin,transform.lossyScale.y);
        protected override string ArtworkName=>"Detailed hero artwork";
    }
}
