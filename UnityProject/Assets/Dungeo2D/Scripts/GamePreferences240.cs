using UnityEngine;
namespace DungeoHero.TwoD {
    public enum GameDifficulty240 {Easy,Normal,Hard}

    // Preferences persist the choice; DifficultyRules250 supplies the live combat profile.
    public sealed class GamePreferences240 {
        const string Prefix="DH.Menu240.";
        public static readonly Vector2Int[] Resolutions={new Vector2Int(1280,720),new Vector2Int(1280,800),new Vector2Int(1600,900),new Vector2Int(1920,1080)};
        public static readonly int[] FrameLimits={60,120,-1};
        public float Volume=.8f,MusicVolume=1f,EffectsVolume=1f;
        public bool Fullscreen,VSync=true;
        public int Resolution=1,FrameLimit;
        public GameDifficulty240 Difficulty=GameDifficulty240.Normal;
        public GamePreferences240 Copy()=>new GamePreferences240{Volume=Volume,MusicVolume=MusicVolume,EffectsVolume=EffectsVolume,Fullscreen=Fullscreen,VSync=VSync,Resolution=Resolution,FrameLimit=FrameLimit,Difficulty=Difficulty};
        public static GamePreferences240 Load(){return new GamePreferences240{
            Volume=Mathf.Clamp01(PlayerPrefs.GetFloat(Prefix+"Volume",.8f)),
            MusicVolume=Mathf.Clamp01(PlayerPrefs.GetFloat(Prefix+"MusicVolume",1f)),
            EffectsVolume=Mathf.Clamp01(PlayerPrefs.GetFloat(Prefix+"EffectsVolume",1f)),
            Fullscreen=PlayerPrefs.GetInt(Prefix+"Fullscreen",0)==1,
            VSync=PlayerPrefs.GetInt(Prefix+"VSync",1)==1,
            Resolution=Mathf.Clamp(PlayerPrefs.GetInt(Prefix+"Resolution",1),0,Resolutions.Length-1),
            FrameLimit=Mathf.Clamp(PlayerPrefs.GetInt(Prefix+"FrameLimit",0),0,FrameLimits.Length-1),
            Difficulty=(GameDifficulty240)Mathf.Clamp(PlayerPrefs.GetInt(Prefix+"Difficulty",1),0,2)};}
        public void Save(){PlayerPrefs.SetFloat(Prefix+"Volume",Mathf.Clamp01(Volume));
            PlayerPrefs.SetFloat(Prefix+"MusicVolume",Mathf.Clamp01(MusicVolume));
            PlayerPrefs.SetFloat(Prefix+"EffectsVolume",Mathf.Clamp01(EffectsVolume));
            PlayerPrefs.SetInt(Prefix+"Fullscreen",Fullscreen?1:0);PlayerPrefs.SetInt(Prefix+"VSync",VSync?1:0);PlayerPrefs.SetInt(Prefix+"Resolution",Resolution);PlayerPrefs.SetInt(Prefix+"FrameLimit",FrameLimit);PlayerPrefs.SetInt(Prefix+"Difficulty",(int)Difficulty);PlayerPrefs.Save();}
        public void Apply(bool display){AudioListener.volume=Mathf.Clamp01(Volume);QualitySettings.vSyncCount=VSync?1:0;Application.targetFrameRate=FrameLimits[Mathf.Clamp(FrameLimit,0,FrameLimits.Length-1)];
            if(display&&!Application.isEditor&&!Application.isBatchMode){var r=Resolutions[Mathf.Clamp(Resolution,0,Resolutions.Length-1)];Screen.SetResolution(r.x,r.y,Fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);}}
        public static string DifficultyName(GameDifficulty240 difficulty)=>difficulty==GameDifficulty240.Easy?"Лёгкая":difficulty==GameDifficulty240.Hard?"Сложная":"Обычная";
    }
}
