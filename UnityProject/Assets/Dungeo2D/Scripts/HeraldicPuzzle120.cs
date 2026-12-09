namespace DungeoHero.TwoD {
    // Independent state machine: no scene references, no rewards on repeated turns.
    public sealed class HeraldicPuzzle120 {
        readonly int[] symbols={0,0,0};
        static readonly int[] solution={1,2,0};
        public bool Solved {get;private set;}
        public int Symbol(int slot)=>slot>=0&&slot<3?symbols[slot]:-1;
        public bool Rotate(int slot){if(slot<0||slot>=3||Solved)return false;symbols[slot]=(symbols[slot]+1)%3;Solved=symbols[0]==solution[0]&&symbols[1]==solution[1]&&symbols[2]==solution[2];return true;}
        public static string Name(int symbol)=>symbol==0?"Ворон":symbol==1?"Волк":"Олень";
    }
}
