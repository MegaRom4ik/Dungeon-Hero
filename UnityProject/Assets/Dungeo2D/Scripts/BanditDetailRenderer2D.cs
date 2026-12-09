namespace DungeoHero.TwoD {
    public sealed class BanditDetailRenderer2D : CharacterDetailRenderer2D {
        protected override float ArtworkScale=>HumanProportions2D.ScaleFor(skin,transform.lossyScale.y);
        protected override string ArtworkName=>"Detailed bandit artwork";
    }
}
