using UnityEngine;
using UnityEngine.SceneManagement;
namespace DungeoHero.TwoD {
    public sealed class GameMenu240 : MonoBehaviour {
        public const string SceneName="MainMenu240";
        public enum Page {Home,Difficulty,Settings,Controls,ConfirmMenu}
        public static GameMenu240 Instance {get;private set;}
        public GamePreferences240 Preferences {get;private set;}
        public Page CurrentPage {get;private set;}
        public bool AtMainMenu=>SceneManager.GetActiveScene().name==SceneName;
        public bool DoomMenuActive {get;private set;}
        public string SavedChapter => CampaignSave2D.ChapterTitle;
        public static GameDifficulty240 Difficulty=>Instance?Instance.Preferences.Difficulty:GameDifficulty240.Normal;
        public static float MusicGain=>Instance?Mathf.Clamp01(Instance.Preferences.MusicVolume):1f;
        public static float EffectsGain=>Instance?Mathf.Clamp01(Instance.Preferences.EffectsVolume):1f;
        GamePreferences240 draft;MenuBackdrop240 backdrop;Texture2D shade,buttonTexture,hoverTexture,activeTexture;
        GUIStyle title,doomTitle,heading,text,small,button,selector;string notice;float noticeUntil;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void ResetStatics(){Instance=null;}
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Boot(){Ensure();}
        public static GameMenu240 Ensure(){if(Instance)return Instance;return new GameObject("Game menu and preferences").AddComponent<GameMenu240>();}
        void Awake(){if(Instance&&Instance!=this){Destroy(gameObject);return;}Instance=this;DontDestroyOnLoad(gameObject);Preferences=GamePreferences240.Load();Preferences.Apply(true);SceneManager.sceneLoaded+=SceneLoaded;MenuCapture240.Attach(gameObject);DifficultyCapture250.Attach(gameObject);HeroJournal290.Attach(gameObject);}
        void SceneLoaded(Scene scene,LoadSceneMode mode){if(scene.name!=SceneName)DoomMenuActive=false;CurrentPage=Page.Home;draft=null;backdrop=FindFirstObjectByType<MenuBackdrop240>();Preferences.Apply(false);notice=null;}
        void Update(){if(AtMainMenu&&Input.GetKeyDown(KeyCode.Escape))Back();}
        public void OpenNewGame(){if(!AtMainMenu)return;CurrentPage=Page.Difficulty;notice=null;}
        public bool SelectDifficulty(GameDifficulty240 value){if(!AtMainMenu||CurrentPage!=Page.Difficulty||(int)value<0||(int)value>2)return false;Preferences.Difficulty=value;Preferences.Save();return true;}
        public bool StartNewGame(bool saveProgress = true) {
            if (!AtMainMenu || CurrentPage != Page.Difficulty) return false;
            CampaignSave2D.StartNew(saveProgress);
            return true;
        }
        public bool ContinueCampaign() {
            return AtMainMenu && CurrentPage == Page.Home && CampaignSave2D.Continue(Preferences);
        }
        public void OpenSettings(){draft=Preferences.Copy();CurrentPage=Page.Settings;notice=null;}
        public GamePreferences240 Draft=>draft;
        public void ApplySettings(){if(CurrentPage!=Page.Settings||draft==null)return;Preferences=draft.Copy();Preferences.Save();Preferences.Apply(true);notice="Настройки сохранены";noticeUntil=Time.unscaledTime+3;}
        public void ResetDraft(){if(CurrentPage==Page.Settings)draft=new GamePreferences240{Difficulty=Preferences.Difficulty};}
        public void Back(){draft=null;CurrentPage=Page.Home;notice=null;}
        public void OpenControls(){CurrentPage=Page.Controls;}
        public void RequestMainMenu(){CurrentPage=Page.ConfirmMenu;}
        public void ReturnToMainMenu()=>LoadMainMenu(false);
        public void ReturnAfterDragonDefeat()=>LoadMainMenu(true);
        void LoadMainMenu(bool afterDragonDefeat){
            CampaignSave2D.LeaveGame();
            DoomMenuActive=afterDragonDefeat;
            Time.timeScale=1;
            CurrentPage=Page.Home;
            draft=null;
            FieldChapter170.RetryAtArena=FieldChapter170.RetryAtChoice=false;
            SceneManager.LoadScene(SceneName);
        }
        public void ResumeGame(Dungeo2DGame game){Back();if(game&&game.State==Dungeo2DGame.GameState.Paused)game.TogglePause();}
        public void HandleEscape(Dungeo2DGame game){if(game.State==Dungeo2DGame.GameState.Paused&&CurrentPage!=Page.Home){Back();return;}Back();game.TogglePause();}
        void OnGUI(){if(AtMainMenu)Draw(null);else if(Dungeo2DGame.Instance){GUI.depth=-100;DrawEndNavigation(Dungeo2DGame.Instance);}}
        public static bool DrawPaused(Dungeo2DGame game){if(game.State!=Dungeo2DGame.GameState.Paused)return false;Ensure().Draw(game);return true;}
        public static void DrawEndNavigation(Dungeo2DGame game){if(game.State!=Dungeo2DGame.GameState.Lost&&game.State!=Dungeo2DGame.GameState.Won)return;var menu=Ensure();menu.Styles();var saved=GUI.matrix;GUI.matrix=Matrix4x4.identity;if(GUI.Button(new Rect(Screen.width-195,12,180,42),"Главное меню",menu.button))menu.ReturnToMainMenu();GUI.matrix=saved;}
        static Texture2D Solid(Color color){var t=new Texture2D(1,1);t.SetPixel(0,0,color);t.Apply();return t;}
        void Styles(){if(title!=null)return;var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");title=new GUIStyle{font=font,fontSize=69,fontStyle=FontStyle.Bold,normal={textColor=new Color(.98f,.86f,.64f)}};heading=new GUIStyle(title){fontSize=32,wordWrap=true};text=new GUIStyle(heading){fontSize=21,fontStyle=FontStyle.Normal,normal={textColor=new Color(.92f,.92f,.91f)}};small=new GUIStyle(text){fontSize=16,normal={textColor=new Color(.7f,.75f,.8f)}};
            doomTitle=new GUIStyle(title){normal={textColor=new Color(.78f,.82f,.87f)}};
            buttonTexture=Solid(new Color(.09f,.12f,.17f,.96f));hoverTexture=Solid(new Color(.2f,.24f,.3f));activeTexture=Solid(new Color(.35f,.27f,.16f));
            button=new GUIStyle(GUI.skin.button){font=font,fontSize=21,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(22,22,12,12),border=new RectOffset(0,0,0,0),normal={background=buttonTexture,textColor=new Color(.93f,.91f,.86f)},hover={background=hoverTexture,textColor=Color.white},active={background=activeTexture,textColor=Color.white},focused={background=hoverTexture,textColor=Color.white}};
            selector=new GUIStyle(button){alignment=TextAnchor.MiddleCenter,fontSize=19,wordWrap=true};
            shade=new Texture2D(128,1,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};for(int x=0;x<128;x++)shade.SetPixel(x,0,new Color(.015f,.025f,.045f,Mathf.Lerp(.99f,.22f,x/127f)));shade.Apply();}
        static void Panel(Rect rect,Color color){GUI.color=color;GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=Color.white;}
        static readonly Color Gold=new Color(.94f,.72f,.4f),Ink=new Color(.025f,.035f,.055f,.96f);
        void Draw(Dungeo2DGame game){Styles();var old=GUI.matrix;GUI.matrix=Matrix4x4.identity;
            if(AtMainMenu)DrawMainMenuBackground();
            else Panel(new Rect(0,0,Screen.width,Screen.height),new Color(.015f,.025f,.04f,.91f));
            float s=Mathf.Min(Screen.width/1280f,Screen.height/800f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*s)/2,(Screen.height-800*s)/2,0),Quaternion.identity,Vector3.one*s);
            GUI.Label(new Rect(72,35,1000,32),"DUNGEON HERO  /  "+(AtMainMenu?"ПУТЬ ГЕРОЯ":"ПАУЗА"),small);
            if(CurrentPage==Page.Home)Home(game);else if(CurrentPage==Page.Difficulty)DifficultyPage();else if(CurrentPage==Page.Settings)SettingsPage();else if(CurrentPage==Page.Controls)ControlsPage();else ConfirmPage(game);
            GUI.Label(new Rect(72,752,1136,30),AtMainMenu?"МЫШЬ — ВЫБОР  ·  ESC — НАЗАД":"ESC — НАЗАД / ПРОДОЛЖИТЬ",small);GUI.matrix=old;
        }
        void DrawMainMenuBackground(){
            if(!backdrop)backdrop=FindFirstObjectByType<MenuBackdrop240>();
            var rect=new Rect(0,0,Screen.width,Screen.height);
            if(backdrop){
                var art=DoomMenuActive&&backdrop.doomPanorama?backdrop.doomPanorama:backdrop.panorama;
                if(art){
                    GUI.color=DoomMenuActive?new Color(.50f,.55f,.65f):Color.white;
                    GUI.DrawTexture(rect,art,ScaleMode.ScaleAndCrop);
                    GUI.color=Color.white;
                }
            }
            GUI.DrawTexture(rect,shade,ScaleMode.StretchToFill);
        }
        void Home(Dungeo2DGame game){GUI.Label(new Rect(70,122,900,100),AtMainMenu?"DUNGEON HERO":"ПУТЬ ЕЩЁ НЕ ОКОНЧЕН",AtMainMenu?(DoomMenuActive?doomTitle:title):heading);GUI.Label(new Rect(74,231,900,65),AtMainMenu?(DoomMenuActive?"Над Тихим Бродом остался только дым.":"Дом стал пеплом. Последнее решение — за тобой."):"Передохни. История продолжится с этого момента.",text);
            float y = 337;
            if (AtMainMenu && SavedChapter != null) {
                if (GUI.Button(new Rect(74,y,445,63),"Продолжить",button)) ContinueCampaign();
                y += 77;
            }
            if(GUI.Button(new Rect(74,y,445,63),AtMainMenu?"Новая игра":"Продолжить",button)){if(AtMainMenu)OpenNewGame();else ResumeGame(game);}
            if(GUI.Button(new Rect(74,y+77,445,63),"Настройки",button))OpenSettings();
            if(GUI.Button(new Rect(74,y+154,445,63),"Управление",button))OpenControls();
            if(GUI.Button(new Rect(74,y+231,445,63),AtMainMenu?"Выход из игры":"Главное меню",button)){if(AtMainMenu)Application.Quit();else RequestMainMenu();}
        }
        void DifficultyPage(){Panel(new Rect(54,105,1172,610),Ink);GUI.Label(new Rect(85,130,1080,60),"ВЫБЕРИ СЛОЖНОСТЬ",heading);GUI.Label(new Rect(85,208,1080,60),SavedChapter != null ? "Начало новой игры заменит текущее сохранение." : "Выбор сохранится для новой игры.",text);
            string[] labels={"ЛЁГКАЯ","ОБЫЧНАЯ","СЛОЖНАЯ"};for(int i=0;i<3;i++){bool selected=(int)Preferences.Difficulty==i;var r=new Rect(85+i*370,310,350,135);if(selected)Panel(new Rect(r.x-2,r.y-2,r.width+4,r.height+4),Gold);if(GUI.Button(r,labels[i]+(selected?"\n\nВЫБРАНО":""),selector))SelectDifficulty((GameDifficulty240)i);}
            GUI.Label(new Rect(85,480,1080,94),DifficultyRules250.Description(Preferences.Difficulty),text);
            if(GUI.Button(new Rect(85,610,300,62),"Назад",button))Back();if(GUI.Button(new Rect(785,610,390,62),"Начать путешествие",button))StartNewGame();}
        void SettingsPage(){Panel(new Rect(54,95,1172,630),Ink);GUI.Label(new Rect(85,119,1080,52),"НАСТРОЙКИ",heading);if(draft==null)draft=Preferences.Copy();
            draft.Volume=VolumeRow("Общая громкость",184,draft.Volume);
            draft.MusicVolume=VolumeRow("Музыка",232,draft.MusicVolume);
            draft.EffectsVolume=VolumeRow("Звуки игры",280,draft.EffectsVolume);
            Row("Режим экрана",341);if(GUI.Button(new Rect(510,334,665,44),draft.Fullscreen?"Полный экран":"Оконный",selector))draft.Fullscreen=!draft.Fullscreen;
            Row("Разрешение",396);var res=GamePreferences240.Resolutions[draft.Resolution];if(GUI.Button(new Rect(510,389,665,44),res.x+" × "+res.y+"   ›",selector))draft.Resolution=(draft.Resolution+1)%GamePreferences240.Resolutions.Length;
            Row("Вертикальная синхронизация",451);if(GUI.Button(new Rect(510,444,665,44),draft.VSync?"Включена":"Выключена",selector))draft.VSync=!draft.VSync;
            Row("Ограничение FPS",506);int cap=GamePreferences240.FrameLimits[draft.FrameLimit];if(GUI.Button(new Rect(510,499,665,44),cap<0?"Без ограничения":cap+" FPS",selector))draft.FrameLimit=(draft.FrameLimit+1)%GamePreferences240.FrameLimits.Length;
            GUI.Label(new Rect(85,554,1090,28),draft.VSync?"При включённой синхронизации частоту кадров определяет экран.":"Изменения применяются после нажатия «Применить».",small);
            if(Time.unscaledTime<noticeUntil)GUI.Label(new Rect(85,589,1080,32),notice,small);
            if(GUI.Button(new Rect(85,639,250,55),"Назад",button))Back();if(GUI.Button(new Rect(357,639,350,55),"По умолчанию",button))ResetDraft();if(GUI.Button(new Rect(785,639,390,55),"Применить",button))ApplySettings();}
        float VolumeRow(string label,float y,float value){
            Row(label,y);
            value=GUI.HorizontalSlider(new Rect(510,y+14,535,24),value,0,1);
            GUI.Label(new Rect(1080,y,95,35),Mathf.RoundToInt(value*100)+"%",text);
            return value;
        }
        void Row(string label,float y){GUI.Label(new Rect(85,y,410,45),label,text);}
        void ControlsPage(){Panel(new Rect(54,105,1172,610),Ink);GUI.Label(new Rect(85,132,1080,55),"УПРАВЛЕНИЕ",heading);string[] keys={"A / D, ← / →","Space","J / левая кнопка мыши","H","E / Enter","Tab","Esc"};string[] actions={"Движение","Прыжок","Удар мечом","Выпить зелье","Взаимодействие / продолжить диалог","Дневник, если доступен в главе","Пауза / вернуться из настроек"};for(int i=0;i<keys.Length;i++){GUI.Label(new Rect(85,220+i*43,400,35),keys[i],small);GUI.Label(new Rect(510,220+i*43,665,35),actions[i],small);}if(GUI.Button(new Rect(85,625,300,60),"Назад",button))Back();}
        void ConfirmPage(Dungeo2DGame game){Panel(new Rect(170,220,940,340),Ink);GUI.Label(new Rect(210,250,860,60),"ВЕРНУТЬСЯ В ГЛАВНОЕ МЕНЮ?",heading);GUI.Label(new Rect(210,330,860,85),SavedChapter != null ? "Продолжить можно будет с последней контрольной точки." : "Текущая попытка будет завершена.",text);if(GUI.Button(new Rect(210,454,370,60),"Остаться",button))Back();if(GUI.Button(new Rect(630,454,420,60),"В главное меню",button))ReturnToMainMenu();}
        void OnDestroy(){HealthBars260.Release();SceneManager.sceneLoaded-=SceneLoaded;if(Instance==this)Instance=null;foreach(var texture in new[]{shade,buttonTexture,hoverTexture,activeTexture})if(texture)Destroy(texture);}
    }
}
