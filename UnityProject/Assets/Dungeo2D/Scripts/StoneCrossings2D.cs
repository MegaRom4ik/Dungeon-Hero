namespace DungeoHero.TwoD {
    public readonly struct StoneCrossing2D {
        public static readonly StoneCrossing2D DarkForestWest = new StoneCrossing2D(54);
        public static readonly StoneCrossing2D DarkForestEast = new StoneCrossing2D(211);
        public static readonly StoneCrossing2D CastleCourtyard = new StoneCrossing2D(257);

        public readonly float West;
        public float East => West + (LightForestCrossing340.East - LightForestCrossing340.West);
        public float Midpoint => (West + East) / 2;
        public float Width => East - West;
        public float First => West + (LightForestCrossing340.First - LightForestCrossing340.West);
        public float Second => West + (LightForestCrossing340.Second - LightForestCrossing340.West);

        StoneCrossing2D(float west) { West = west; }

        public bool ContainsFall(float x, float y) {
            return x > West - .2f && x < East + .2f && y < -1.1f;
        }
    }
}
