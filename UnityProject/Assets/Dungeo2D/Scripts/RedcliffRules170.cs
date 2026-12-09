namespace DungeoHero.TwoD {
    public enum RedcliffMove170 {Sweep,Thrust,Leap,Combo,Dash,Shockwave,ThunderSeal,BurningFissure}
    public static class RedcliffRules170 {
        static readonly RedcliffMove170[] First={RedcliffMove170.Sweep,RedcliffMove170.Thrust,RedcliffMove170.Leap};
        static readonly RedcliffMove170[] Second={RedcliffMove170.Combo,RedcliffMove170.Dash,RedcliffMove170.Shockwave,RedcliffMove170.Combo,RedcliffMove170.Leap};
        static readonly RedcliffMove170[] HardFirst={
            RedcliffMove170.Sweep,RedcliffMove170.ThunderSeal,RedcliffMove170.Thrust,RedcliffMove170.Leap
        };
        static readonly RedcliffMove170[] HardSecond={
            RedcliffMove170.Combo,RedcliffMove170.BurningFissure,RedcliffMove170.Dash,
            RedcliffMove170.ThunderSeal,RedcliffMove170.Shockwave,RedcliffMove170.Leap
        };
        public static int Phase(int health,int maximum)=>maximum>0&&health<=maximum/2?2:1;
        public static RedcliffMove170 Pattern(int phase,int sequence,bool hard=false){var list=hard?(phase>=2?HardSecond:HardFirst):(phase>=2?Second:First);return list[(sequence%list.Length+list.Length)%list.Length];}
        public static float Windup(RedcliffMove170 move)=>move==RedcliffMove170.ThunderSeal?1.10f:move==RedcliffMove170.BurningFissure?.94f:move==RedcliffMove170.Leap||move==RedcliffMove170.Shockwave?.95f:move==RedcliffMove170.Thrust?.65f:move==RedcliffMove170.Combo?.65f:move==RedcliffMove170.Dash?.75f:.85f;
    }
}
