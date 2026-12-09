namespace DungeoHero.TwoD {
    // Incorrect strikes restart from the longest possible first note, never locking the mechanism.
    public sealed class DungeonBellSequence160 {
        static readonly int[] Order={2,0,1};
        public int Count {get;private set;}
        public bool Solved=>Count==Order.Length;
        public bool Strike(int slot){if(slot<0||slot>2)return false;if(Solved)return true;Count=slot==Order[Count]?Count+1:slot==Order[0]?1:0;return Solved;}
    }
}
