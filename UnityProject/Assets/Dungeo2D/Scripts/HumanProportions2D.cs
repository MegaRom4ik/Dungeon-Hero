using UnityEngine;
namespace DungeoHero.TwoD {
    // The hero's upright idle pose is 40 source pixels / 32 PPU * 1.2 = 1.5 world units.
    // Calibrate once from an upright pose, then keep that factor for every animation frame.
    public static class HumanProportions2D {
        public const float StandingHeight=1.5f;
        public static float ScaleFor(CharacterSkin2D skin,float worldScaleY,int standingFrame=0){
            if(!skin || skin.detailedFrames==null || skin.scales==null || standingFrame<0 || standingFrame>=skin.detailedFrames.Length || standingFrame>=skin.scales.Length || !skin.detailedFrames[standingFrame])return 1;
            float height=skin.detailedFrames[standingFrame].bounds.size.y*Mathf.Abs(skin.scales[standingFrame].y*worldScaleY);
            return height>.0001f?StandingHeight/height:1;
        }
    }
}
