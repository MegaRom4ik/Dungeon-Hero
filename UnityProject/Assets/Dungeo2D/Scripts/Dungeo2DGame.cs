using System;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace DungeoHero.TwoD {
    public sealed partial class Dungeo2DGame : MonoBehaviour {
        public bool Village;
        public StoryPrologue2D Story {get;private set;}
        public ForestRoad2D Forest {get;private set;}
        public LightForestChapter2D LightForest {get;private set;}
        public SwampChapter2D Swamp {get;private set;}
        public DarkForestChapter2D DarkForest {get;private set;}
        public CastleChapter2D Castle {get;private set;}
        public ThroneScene2D Throne {get;private set;}
        public DungeonChapter160 Dungeon {get;private set;}
        public FieldChapter170 Field {get;private set;}
        static bool beginAfterTravel;
        VillagePoint2D[] villagePoints;
        VillagePoint2D nearby;
        public static Dungeo2DGame Instance {get;private set;}
        public HeroPlayer2D Hero {get;private set;}
        public EnemyGuard2D[] Enemies {get;private set;}
        public EnemyProjectiles250 Projectiles {get;private set;}
        public HealthHud260 HealthHud {get;private set;}
        public bool CanEnemyFight(EnemyGuard2D enemy)=>Running&&enemy&&enemy.Alive&&(!Story||Story.EnemyAwake)&&(!Forest||Forest.CanFight(enemy))&&(!LightForest||LightForest.CanFight(enemy))&&(!Swamp||Swamp.CanFight(enemy))&&(!DarkForest||DarkForest.CanFight(enemy))&&(!Castle||Castle.CanFight(enemy))&&(!Field||Field.CanFight(enemy));
        public enum GameState {Title,Playing,Paused,Won,Lost,Error}
        public GameState State {get;private set;}=GameState.Title;
        public bool Running=>State==GameState.Playing && !TravelInProgress && (!Story || !Story.Blocking) && (!Forest || !Forest.Blocking) && (!LightForest || !LightForest.Blocking) && (!Swamp || !Swamp.Blocking) && (!DarkForest || !DarkForest.Blocking) && (!Castle || !Castle.Blocking) && (!Throne || !Throne.Blocking) && (!Dungeon || !Dungeon.Blocking) && (!Field || !Field.Blocking);
        public int Relics {get;private set;}
        public int LivingEnemies {get{int n=0;foreach(var e in Enemies)if(e.Alive)++n;return n;}}
        static (string Scene, int Count, bool CampaignArrival, int? Health)? sceneTransfer;
        int startingPotions;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetTravelState() {
            sceneTransfer = null;
            beginAfterTravel = false;
        }

        readonly EnemySquad270 squads=new EnemySquad270();
        RelicPickup2D[] pickups;SpikeTrap2D[] traps;
        string message="",error="";float messageUntil;
        GUIStyle title,label,small,button;
        public bool TestInput {get;set;}
        public bool PreviewInput {get;set;}
        void Awake() {
            Story=GetComponent<StoryPrologue2D>();Forest=GetComponent<ForestRoad2D>();LightForest=GetComponent<LightForestChapter2D>();Swamp=GetComponent<SwampChapter2D>();DarkForest=GetComponent<DarkForestChapter2D>();Castle=GetComponent<CastleChapter2D>();Throne=GetComponent<ThroneScene2D>();Dungeon=GetComponent<DungeonChapter160>();Field=GetComponent<FieldChapter170>();
            if(Swamp){
                GateDepth350.InstallArch("Ancient stone sluice arch");
                var gate=Swamp.gate;
                if(gate) ForgedGrille2D.Replace(gate.bars,new Vector2(gate.transform.position.x+.4f,0),
                    new Vector2(1.66f,2.85f),new Color(.69f,.82f,.75f),11);
            }
            if(DarkForest){
                GateDepth350.InstallArch("Old outpost gate arch");
                var gate=DarkForest.gate;
                if(gate) ForgedGrille2D.Replace(gate.bars,new Vector2(gate.transform.position.x,0),
                    new Vector2(1.66f,2.85f),new Color(.79f,.71f,.86f),11);
            }
            if(Castle && Castle.pressureGate){
                var gate=Castle.pressureGate;
                ForgedGrille2D.ReplaceFramed(gate.bars,new Vector2(gate.transform.position.x,0),
                    new Vector2(1.78f,3.3f),new Color(.90f,.90f,1),new Color(.91f,.85f,.97f));
            }
            if(Dungeon && Dungeon.gates!=null){
                foreach(var gate in Dungeon.gates){
                    if(gate) ForgedGrille2D.ReplaceFramed(gate.bars,new Vector2(gate.transform.position.x,0),
                        new Vector2(1.6f,3.1f),new Color(.78f,.83f,.88f),new Color(.67f,.74f,.82f));
                }
            }
            if(Throne)ForgedGrille2D.ReplaceThroneCell();
            if(Field)GateDepth350.InstallArch("Return to service tunnel");
            PaperProps320.Apply(gameObject);
            villagePoints=FindObjectsByType<VillagePoint2D>(FindObjectsSortMode.None);
            Instance=this;Projectiles=gameObject.AddComponent<EnemyProjectiles250>();HealthHud=gameObject.AddComponent<HealthHud260>();Time.timeScale=1;GameMenu240.Ensure().Preferences.Apply(false);
            Hero=FindFirstObjectByType<HeroPlayer2D>();
            Enemies=FindObjectsByType<EnemyGuard2D>(FindObjectsSortMode.None);
            Array.Sort(Enemies,(a,b)=>a.transform.position.x.CompareTo(b.transform.position.x));
            pickups=FindObjectsByType<RelicPickup2D>(FindObjectsSortMode.None);
            traps=FindObjectsByType<SpikeTrap2D>(FindObjectsSortMode.None);
            try {
                Physics2D.IgnoreLayerCollision(Hero.gameObject.layer,Hero.gameObject.layer,true);
                Hero.Initialize(0);
                RestoreTravelState();
                foreach(var e in Enemies){e.Initialize(e.kind);e.SetHome();}
                CampaignSave2D.SaveNewGame(this);
                Debug.Log("DUNGEO_2D_NATIVE_READY health="+Hero.Data.Stats.Health+" handles="+NativeActor.dh_active_handles());
            }catch(Exception e){State=GameState.Error;error=e.Message;Debug.LogException(e);}
        }
        void Start(){if(beginAfterTravel){beginAfterTravel=false;Begin();}}
        public void EnterDungeon() {
            if(!Village || !Running)return;
            beginAfterTravel=true;TravelTo("DungeoHero2D");
        }
        public void ReturnToVillage(){beginAfterTravel=false;TravelTo("Village2D");}
        public void Begin(){if(State==GameState.Error)return;State=GameState.Playing;Hero.SetSimulation(true);foreach(var e in Enemies)e.SetSimulation(true);}
        public void TogglePause(){if(State==GameState.Playing){GameMenu240.Ensure().Back();State=GameState.Paused;Time.timeScale=0;}else if(State==GameState.Paused){GameMenu240.Ensure().Back();State=GameState.Playing;Time.timeScale=1;}}
        public void TravelTo(string sceneName) {
            LoadWithPotions(sceneName, Hero.Data.Stats.Potions);
        }

        public void Restart() {
            LoadWithPotions(gameObject.scene.name, startingPotions);
        }

        internal static void LoadWithPotions(string sceneName, int count, bool campaignArrival=false, int? health=null) {
            sceneTransfer = (sceneName, count, campaignArrival, health);
            Time.timeScale = 1;
            try {
                SceneManager.LoadScene(sceneName);
            } catch {
                sceneTransfer = null;
                throw;
            }
        }

        void RestoreTravelState() {
            var transfer = sceneTransfer;
            sceneTransfer = null;
            var inventory = Hero.Data;
            int count = inventory.Stats.Potions;
            if (transfer.HasValue && transfer.Value.Scene == gameObject.scene.name) {
                Arriving = transfer.Value.CampaignArrival;
                int target = transfer.Value.Count;
                while (count > target && inventory.GivePotion()) count--;
                while (count < target && inventory.AddPotion()) count++;
                if (transfer.Value.Health is int health) {
                    int healthToRemove = inventory.Stats.Health - health;
                    if (healthToRemove > 0) inventory.Damage(healthToRemove);
                }
            }
            startingPotions = count;
        }
        void Update() {if(HeroJournal290.BlockInput||Field&&Field.Finale&&Field.Finale.ShowingEndingText)return;
            if(!TestInput && !PreviewInput) {
                if(Input.GetKeyDown(KeyCode.Return) && State==GameState.Title)Begin();
                if(Input.GetKeyDown(KeyCode.Escape))GameMenu240.Ensure().HandleEscape(this);
            }
            if(UpdateCampaignTravel()||!Running)return;
            float move=0;bool jump=false,attack=false,potion=false;
            if(TestInput)AutomaticInput(out move,out jump,out attack,out potion);
            else if(!PreviewInput) {
                move=(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0);
                jump=Input.GetKeyDown(KeyCode.Space);attack=Input.GetKeyDown(KeyCode.J)||Input.GetMouseButtonDown(0);potion=Input.GetKeyDown(KeyCode.H);
            }
            if(Dungeon)Dungeon.AdjustInput(ref move,ref jump,ref attack);
            Hero.Tick(move,jump,attack,potion);
            if(Village) {
                nearby=null;foreach(var point in villagePoints)if(point.Near(Hero)){nearby=point;break;}
                if(nearby && !TestInput && !PreviewInput && Input.GetKeyDown(KeyCode.E)){nearby.Use(Hero);return;}
            }
            if(!Running)return;
            squads.Refresh(this);
            foreach(var enemy in Enemies){if(CanEnemyFight(enemy))enemy.Tick(Hero);if(!Running)return;}
            foreach(var trap in traps){trap.Tick(Hero);if(!Running)return;}
            foreach(var pickup in pickups)pickup.Tick(Hero);
            CheckState();
        }
        void AutomaticInput(out float move,out bool jump,out bool attack,out bool potion) {
            move=1;jump=false;attack=false;potion=Hero.Data.Stats.Health<60;
            if(Field||Dungeon){move=0;jump=attack=potion=false;return;}
            if(Village)return;
            if(LightForest){LightForest.AutomaticInput(out move,out jump,out attack,out potion);return;}
            if(Castle){Castle.AutomaticInput(out move,out jump,out attack,out potion);return;}
            if(DarkForest){DarkForest.AutomaticInput(out move,out jump,out attack,out potion);return;}
            if(Swamp){Swamp.AutomaticInput(out move,out jump,out attack,out potion);return;}
            if(Forest){Forest.AutomaticInput(out move,out jump,out attack,out potion);return;}
            float x=Hero.transform.position.x;
            float nextRelic=float.PositiveInfinity;
            foreach(var item in pickups)if(!item.potion && !item.Collected)nextRelic=Mathf.Min(nextRelic,item.transform.position.x);
            if(!float.IsPositiveInfinity(nextRelic))move=Mathf.Abs(nextRelic-x)<0.16f?0:Mathf.Sign(nextRelic-x);
            foreach(var e in Enemies)if(e.Alive && e.transform.position.x<nextRelic && Mathf.Abs(e.transform.position.x-x)<3.5f) {
                float dx=e.transform.position.x-x,dy=Mathf.Abs(e.transform.position.y-Hero.transform.position.y);
                if(dy>0.7f){move=1;if(dx>0.4f && dx<1.9f && Hero.Grounded)jump=true;}
                else {move=Mathf.Abs(dx)<1.45f?Mathf.Sign(dx)*0.015f:Mathf.Sign(dx);attack=Mathf.Abs(dx)<1.6f;}
                break;
            }
            foreach(float edge in new[]{6f,9f,14f,16f,23f,27.5f,28f,30f})
                if(edge-x>0 && edge-x<1.05f && Hero.Grounded && move>0.1f)jump=true;
        }
        public void CheckState() {
            if(!Running)return;
            if(!Hero.Alive&&Field&&Field.Finale&&Field.Finale.InBattle){Field.Finale.HeroFell();return;}
            if(!Hero.Alive)Finish(GameState.Lost);
            else if(!Story && !Forest && !LightForest && !Swamp && !DarkForest && !Castle && !Throne && !Dungeon && !Field && !Village && Hero.transform.position.x>=35.5f && Relics==3 && LivingEnemies==0)Finish(GameState.Won);
        }
        void Finish(GameState state){State=state;Hero.SetSimulation(false);foreach(var e in Enemies)e.SetSimulation(false);Debug.Log("DUNGEO_2D_"+state.ToString().ToUpperInvariant());}
        public void Collect(){++Relics;Notify("Реликвия найдена · "+Relics+" / 3");}
        public void Notify(string value){message=value;messageUntil=Time.time+5;}
        void Styles() {
            if(title!=null)return;
            Font font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            title=new GUIStyle{font=font,fontSize=28,fontStyle=FontStyle.Bold,normal={textColor=Color.white}};
            label=new GUIStyle{font=font,fontSize=17,normal={textColor=new Color(0.85f,0.88f,0.91f)}};
            small=new GUIStyle(label){fontSize=13};button=new GUIStyle(GUI.skin.button){font=font,fontSize=19};
        }
        static readonly Color Gold=new Color(0.96f,0.72f,0.36f),Aqua=new Color(0.35f,0.85f,0.76f),Ink=new Color(0.035f,0.045f,0.065f,0.96f);
        static void Panel(Rect box,Color color){GUI.color=color;GUI.DrawTexture(box,Texture2D.whiteTexture);GUI.color=Color.white;}
        void OnGUI(){DrawInterface();}
        public void DrawInterface() {
            if(HeroJournal290.IsOpen)return;
            if(GameMenu240.DrawPaused(this))return;
            if(TravelInProgress){DrawTravelFade();return;}
            DrawChapterGUI();if(HealthHud)HealthHud.DrawGUI();
        }
        void DrawChapterGUI() {
            if(Field){Field.DrawGUI();return;}
            if(Dungeon){Dungeon.DrawGUI();return;}
            if(LightForest){LightForest.DrawGUI();return;}
            if(Swamp){Swamp.DrawGUI();return;}
            if(Throne){Throne.DrawGUI();return;}
            if(Castle){Castle.DrawGUI();return;}
            if(DarkForest){DarkForest.DrawGUI();return;}
            if(Forest){Forest.DrawGUI();return;}
            if(Story){Story.DrawGUI();return;}
            Styles();float scale=Mathf.Min(Screen.width/1280f,Screen.height/800f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-800*scale)/2,0),Quaternion.identity,Vector3.one*scale);
            Panel(new Rect(0,0,1280,88),Ink);GUI.Label(new Rect(28,13,650,40),"DUNGEO HERO",title);
            GUI.color=Gold;GUI.Label(new Rect(30,54,750,24),Village?"ТИХИЙ БРОД  /  СТАРТОВАЯ ДЕРЕВНЯ":"ХРАНИЛИЩЕ ЯНТАРЯ  /  ПОДЗЕМЕЛЬЕ",small);GUI.color=Color.white;
            if(State==GameState.Error){Overlay("ОШИБКА C++",error);return;}
            if(Hero==null || Hero.Data==null)return;
            var s=Hero.Data.Stats;
            Panel(new Rect(0,748,1280,52),Ink);GUI.color=Gold;
            GUI.Label(new Rect(28,760,1150,28),Village?"ТИХИЙ БРОД     ·     МИРНАЯ ЛОКАЦИЯ":"РЕЛИКВИИ "+Relics+" / 3     СТРАЖИ "+LivingEnemies+"     ЗЕЛЬЯ "+s.Potions,label);GUI.color=Color.white;
            if(State==GameState.Playing) {
                GUI.Label(new Rect(28,105,1200,27),Village?"Осмотритесь в деревне. Восточные ворота ведут к подземелью.":"Соберите три реликвии, победите стражей и дойдите до ворот справа.",label);
                if(Village && nearby)InteractionPrompt2D.Draw(nearby.caption,bottomMargin:68);
                if(Time.time<messageUntil){GUI.color=Gold;GUI.Label(new Rect(28,139,1200,27),message,label);GUI.color=Color.white;}
            }
            if(State==GameState.Title)Overlay(Village?"ТИХИЙ БРОД":"ХРАНИЛИЩЕ ЯНТАРЯ",Village?"Здесь начинается ваше путешествие.\nОсмотритесь, потренируйтесь и найдите восточные ворота.":"Hero Knight отправляется за тремя реликвиями.\nПрыжки, стражи и ловушки — теперь в 2D.");
            else if(State==GameState.Paused)Overlay("ПАУЗА","Продолжить экспедицию?");
            else if(State==GameState.Won)Overlay("РЕЛИКВИИ ВОЗВРАЩЕНЫ","Все стражи повержены. Экспедиция завершена!");
            else if(State==GameState.Lost)Overlay("ГЕРОЙ ПАЛ","Попробуйте ещё раз. Зелья помогают пережить бой.");
        }
        void Overlay(string heading,string body) {
            Panel(new Rect(0,88,1280,620),new Color(0.025f,0.035f,0.055f,0.87f));
            GUI.color=Gold;GUI.Label(new Rect(260,265,900,50),heading,title);GUI.color=Color.white;
            GUI.Label(new Rect(260,330,900,90),body,label);
            if(State==GameState.Error)return;
            string caption=State==GameState.Title?"Начать  [Enter]":State==GameState.Paused?"Продолжить  [Esc]":"Начать заново";
            if(!Village && State==GameState.Won && GUI.Button(new Rect(260,505,400,45),"Вернуться в деревню",button))ReturnToVillage();
            if(GUI.Button(new Rect(260,435,400,53),caption,button)) {if(State==GameState.Title)Begin();else if(State==GameState.Paused)TogglePause();else Restart();}
        }
        void OnDestroy(){if(Instance==this){Instance=null;Time.timeScale=1;}}
    }
}
