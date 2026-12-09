using UnityEngine;
namespace DungeoHero.TwoD {
    public static class LightForestCrossing340 {
        public const float West=43,East=51.2f,First=45.45f,Second=48.75f,StoneWidth=1.7f;
        // Walk on the stone slab; the taller flowers in the artwork are not solid.
        public const float StoneTop=-.06f,LowLedgeTop=.4f,HighLedgeTop=.8f;
        public static readonly Vector3 BankWillowPosition = new Vector3(East+2.75f,-.08f,2);
        public static void AnchorTrees(){var tree=GameObject.Find("Dappled willow 38");if(tree&&tree.TryGetComponent<ParallaxForestLayer2D>(out var layer))layer.AnchorToWorld(BankWillowPosition);var flowers=GameObject.Find("Foreground bluebells 51");if(flowers&&flowers.TryGetComponent<ParallaxForestLayer2D>(out var flowerLayer))flowerLayer.AnchorToWorld(new Vector3(East+.9f,-.45f,-1));}
    }
}
