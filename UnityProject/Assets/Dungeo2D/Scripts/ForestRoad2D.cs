using System;
using System.Collections.Generic;
using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class ForestRoad2D : MonoBehaviour {
        public IReadOnlyList<string> JournalNotes=>journal;
        public enum RoadStage {EnterRoad,FirstBattle,FollowWheels,WagonBattle,SearchWagon,LeaveRoad,Complete}
        public RoadStage Stage {get;private set;}
        public ForestBridge2D bridge;
        public bool Automated {get;set;}
        public bool DialogueOpen=>pages!=null;
        public bool JournalOpen {get;private set;}
        public bool Blocking=>DialogueOpen || JournalOpen || bridge.Lowering || Stage==RoadStage.Complete;
        public int ClueCount=>journal.Count;
        public bool CampUsed {get;private set;}
        public bool WagonSearched {get;private set;}
        public int StreamRescues {get;private set;}
        public string CurrentText=>pages==null?"":pages[page];
        public string CurrentSpeaker=>speaker;
        Dungeo2DGame game;ForestPoint2D[] points;ForestPoint2D nearby;
        string[] pages;string speaker;int page;Action after;bool initialized,loweringWasActive;
        readonly List<string> journal=new List<string>();
        GUIStyle heading,body,small,title,button;
        static readonly Color Gold=new Color(.94f,.75f,.45f),Ink=new Color(.025f,.042f,.045f,.96f),Muted=new Color(.72f,.79f,.77f);
        public string Objective {
            get {
                switch(Stage){
                    case RoadStage.EnterRoad:return "Следуйте по колее вправо. Space — перепрыгнуть поваленное дерево.";
                    case RoadStage.FirstBattle:return "Разберитесь с дозором у дороги. Не позволяйте бандитам окружить вас.";
                    case RoadStage.FollowWheels:return bridge.Open?"Мост опущен. Продолжайте путь к разбитой повозке.":"У ручья сломан мост. Найдите лебёдку на левом берегу и нажмите E.";
                    case RoadStage.WagonBattle:return "Победите охрану разбитой повозки. Держитесь подальше от тяжёлого бойца во время замаха.";
                    case RoadStage.SearchWagon:return "Осмотрите деревенский сундук у повозки. [E]";
                    case RoadStage.LeaveRoad:return "Вещи жителей найдены. След ведёт вправо, в Светлый лес.";
                    default:return "Дорога пройдена. В Светлом лесу скрывается один из предателей.";
                }
            }
        }
        void Start(){
            var bankTree=GameObject.Find("Birch grove at 40");
            if(bankTree&&bankTree.TryGetComponent<ParallaxForestLayer2D>(out var treeLayer))treeLayer.AnchorToWorld(new Vector3(51.2f,.04f,2));
            game=GetComponent<Dungeo2DGame>();points=FindObjectsByType<ForestPoint2D>(FindObjectsSortMode.None);initialized=true;
            game.Begin();Speak("ГЕРОЙ",null,
                "За деревней дорога поворачивает вдоль ручья. Пепел остался позади, но на влажной земле всё ещё видны следы тяжёлой повозки.",
                "Я перевязал раны и проверил припасы. Впереди слышатся голоса. Если это те, кто увёз людей, они ещё не успели уйти далеко.",
                "Нужно идти вправо. Поваленные деревья придётся перепрыгивать. Предметы у дороги можно осматривать клавишей E, записи — читать через Tab.");
        }
        void Freeze(){game.Hero.SetInteractionBlocked(true);foreach(var enemy in game.Enemies)enemy.SetSimulation(false);}
        void Resume(){if(Blocking || game.State!=Dungeo2DGame.GameState.Playing)return;game.Hero.SetInteractionBlocked(false);foreach(var e in game.Enemies)e.SetSimulation(CanFight(e));}
        public bool CanFight(EnemyGuard2D enemy){int index=Array.IndexOf(game.Enemies,enemy);return index>=0 && (index<2?Stage>=RoadStage.FirstBattle:Stage>=RoadStage.WagonBattle) && Stage!=RoadStage.Complete;}
        void Speak(string who,Action finished,params string[] text){speaker=who;pages=text;page=0;after=finished;Freeze();}
        public void AdvanceDialogue(){if(pages==null)return;if(++page<pages.Length)return;pages=null;page=0;var finished=after;after=null;finished?.Invoke();Resume();}
        public void ToggleJournal(){if(DialogueOpen || bridge.Lowering || Stage==RoadStage.Complete || game.State!=Dungeo2DGame.GameState.Playing)return;JournalOpen=!JournalOpen;if(JournalOpen)Freeze();else Resume();}
        bool FirstPairDefeated=>!game.Enemies[0].Alive && !game.Enemies[1].Alive;
        void Update(){if(HeroJournal290.BlockInput||game&&game.Arriving)return;
            if(!initialized || game.State!=Dungeo2DGame.GameState.Playing)return;
            if(DialogueOpen){if(!Automated && (Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space)))AdvanceDialogue();return;}
            if(!Automated && Input.GetKeyDown(KeyCode.Tab)){ToggleJournal();return;}
            if(Stage==RoadStage.Complete)return;
            if(JournalOpen)return;
            if(bridge.Lowering){loweringWasActive=true;return;}
            if(loweringWasActive){loweringWasActive=false;Resume();}
            float x=game.Hero.transform.position.x;
            if(x>43.7f && x<49.3f && game.Hero.transform.position.y< -1){
                ++StreamRescues;game.Hero.Data.Damage(10);game.Hero.Body.position=new Vector2(41.2f,-.052f);game.Hero.transform.position=new Vector3(41.2f,-.052f,0);game.Hero.Body.linearVelocity=Vector2.zero;game.CheckState();
                if(game.Hero.Alive)Speak("ГЕРОЙ",null,"Течение слишком сильное. Я выбрался на берег, но потерял 10 здоровья. Через этот ручей нужен мост. Лебёдка рядом с указателем.");return;
            }
            if(Stage==RoadStage.EnterRoad && x>18){
                Speak("БАНДИТ У ДОРОГИ",()=>{Stage=RoadStage.FirstBattle;Debug.Log("DUNGEO_FOREST_FIRST_ENCOUNTER");},
                    "Стой! Дальше наша дорога. Своих вчера уже проводили — а ты опоздал. Клади меч и кошель на землю!",
                    "Из-за деревьев выходит второй разбойник. Один старается зайти ближе, пока другой держит проход. Не стойте между ними: отступите и сражайтесь с одной стороны.");return;
            }
            if(Stage==RoadStage.FirstBattle && FirstPairDefeated){
                Stage=RoadStage.FollowWheels;Speak("ГЕРОЙ",null,"Они говорили о вчерашней повозке. Значит, я на верном пути.","Дальше тропа спускается к ручью. У старого кострища можно поискать припасы, а у воды — способ перейти на другой берег.");Debug.Log("DUNGEO_FOREST_FIRST_PAIR_DEFEATED");return;
            }
            if((Stage==RoadStage.FirstBattle || Stage==RoadStage.FollowWheels) && bridge.Open && x>55){
                Speak("СТРАЖ ПОВОЗКИ",()=>{Stage=RoadStage.WagonBattle;Debug.Log("DUNGEO_FOREST_WAGON_ENCOUNTER");},
                    "Эй, ты! К сундукам не подходи. Хозяин велел ждать здесь, пока люди в замке закончат своё дело.",
                    "У повозки двое: лёгкий разбойник и тяжёлый боец. Тяжёлый держит удар дольше. Следите за предупреждением перед атакой и используйте зелья клавишей H.");return;
            }
            if(Stage==RoadStage.WagonBattle && game.LivingEnemies==0){
                Stage=RoadStage.SearchWagon;Speak("ГЕРОЙ",null,"На досках повозки знакомое клеймо. Её собирали у нас в деревне.","Нужно осмотреть открытый сундук. Если эти люди просто лесные разбойники, откуда у них вещи наших старожилов?");Debug.Log("DUNGEO_FOREST_WAGON_GUARDS_DEFEATED");return;
            }
            nearby=null;float closest=float.MaxValue;
            foreach(var point in points)if(point.Near(game.Hero)){float d=Mathf.Abs(point.transform.position.x-x);if(d<closest){closest=d;nearby=point;}}
            if(nearby && !Automated && Input.GetKeyDown(KeyCode.E))Interact(nearby.kind);
        }
        public bool Interact(ForestPoint2D.Kind kind){
            if(!initialized || Blocking || !game.Running)return false;
            var point=Array.Find(points,p=>p.kind==kind);if(!point || !point.Near(game.Hero))return false;
            if(kind==ForestPoint2D.Kind.Winch){
                if(bridge.Open){Speak("ГЕРОЙ",null,"Мост закреплён. Теперь можно идти по доскам.");return true;}
                if(bridge.Lower()){point.Read=true;loweringWasActive=true;Freeze();}return true;
            }
            if(kind==ForestPoint2D.Kind.Chest){
                if(game.LivingEnemies!=0 || !bridge.Open){Speak("ГЕРОЙ",null,"Пока здесь разбойники, спокойно осмотреть сундук не получится.");return true;}
                if(!point.Read)DungeonScore2D.Play(DungeonScore2D.Effect.Chest);
                point.Read=true;
                Speak("ГЕРОЙ",()=>{WagonSearched=true;Stage=RoadStage.LeaveRoad;Debug.Log("DUNGEO_FOREST_CHEST_SEARCHED");},
                    "Серебряные чашки старосты. Банки мёда с деревенской ярмарки. Медная кружка кузнеца. Всё это вывезли из наших домов.",
                    "Но сундуки почти не тронуты огнём. Их погрузили до того, как сгорели крыши. Кто-то заранее знал о нападении и успел забрать ценное.",
                    "На обрывке накладной — две подписи. Дождь смыл одну, но вторую я узнаю: Кайл. Мы вместе ходили с караванами. Неужели он тоже замешан?",
                    "За повозкой следы разделяются. Тяжёлые колёса идут к замку, а кровь — на восточную тропу в Светлый лес. Там ещё может быть живой свидетель.");return true;
            }
            if(kind==ForestPoint2D.Kind.Exit){
                if(!WagonSearched){Speak("ГЕРОЙ",null,"Сначала нужно проверить повозку. Здесь может быть ответ, куда увезли жителей.");return true;}
                Stage=RoadStage.Complete;HeroJournal290.Complete(1);Freeze();Debug.Log("DUNGEO_FOREST_CHAPTER_TWO_COMPLETE clues="+ClueCount);return true;
            }
            string label,text;
            if(kind==ForestPoint2D.Kind.Camp){
                label="Брошенный привал";text="Кострище ещё хранит тепло. На котелке деревенское клеймо, а рядом — бинты и запечатанный пузырёк. Разбойники ушли совсем недавно.";
                if(!CampUsed){CampUsed=true;int heal=game.Hero.Data.Rest();bool potion=game.Hero.Data.AddPotion();text+="\nПеревязка: +"+heal+" HP."+(potion?" Найдено одно лечебное зелье.":" Для зелья нет места.");}
                else text="Я уже забрал припасы. Здесь остались только холодеющий котелок и следы недавнего привала.";
            }else if(kind==ForestPoint2D.Kind.Tracks){label="Колеи на влажной земле";text="В колее застряли солома и кусочек синей ткани. Повозка была тяжёлой. Рядом следы нескольких пар сапог — кто-то шёл пешком, сбиваясь с шага. Пленных вели здесь.";}
            else {label="Обрывок распоряжения";text="На бумаге осталось: «...сундуки оставить у переправы. Людей доставить дальше. Долю получишь после...». Подпись размыта. Разбойникам платили за людей, а не только за украденные вещи.";}
            if(!point.Read){
                if(kind==ForestPoint2D.Kind.Camp)DungeonScore2D.Play(DungeonScore2D.Effect.Cloth);
                else if(kind==ForestPoint2D.Kind.Letter)DungeonScore2D.Play(DungeonScore2D.Effect.Paper);
                point.Read=true;journal.Add(label+"\n"+text);}
            Speak(label.ToUpperInvariant(),null,text);return true;
        }
        public void AutomaticInput(out float move,out bool jump,out bool attack,out bool potion){
            float x=game.Hero.transform.position.x;move=1;jump=false;attack=false;potion=game.Hero.Data.Stats.Health<65;
            foreach(var enemy in game.Enemies)if(enemy.Alive && CanFight(enemy) && Mathf.Abs(enemy.transform.position.x-x)<3.5f){float dx=enemy.transform.position.x-x;move=Mathf.Abs(dx)<1.4f?Mathf.Sign(dx)*.015f:Mathf.Sign(dx);attack=Mathf.Abs(dx)<1.6f;break;}
            if(!bridge.Open && x>41 && (Stage==RoadStage.FirstBattle || Stage==RoadStage.FollowWheels))move=0;
            foreach(float obstacle in new[]{11f,33f,75f,79f,88f})if(obstacle-x>0 && obstacle-x<2f && move>0.1f && game.Hero.Grounded)jump=true;
        }
        void LateUpdate(){if(!initialized || !Camera.main)return;var follow=Camera.main.GetComponent<SideCamera2D>();if(follow)follow.height=Mathf.Lerp(follow.height,DialogueOpen?1.2f:2.3f,1-Mathf.Exp(-Time.unscaledDeltaTime*8));}
        public void EnterLightForest(){if(Stage==RoadStage.Complete)game.TravelTo("LightForest2D");}
        void Styles(){if(title!=null)return;var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");title=new GUIStyle{font=font,fontSize=36,fontStyle=FontStyle.Bold,wordWrap=true,normal={textColor=Color.white}};heading=new GUIStyle(title){fontSize=21,normal={textColor=Gold}};body=new GUIStyle(title){fontSize=21,fontStyle=FontStyle.Normal};small=new GUIStyle(body){fontSize=15,normal={textColor=Muted}};button=new GUIStyle(GUI.skin.button){font=font,fontSize=18,wordWrap=true};}
        static void Panel(Rect box,Color color){GUI.color=color;GUI.DrawTexture(box,Texture2D.whiteTexture);GUI.color=Color.white;}
        public void DrawGUI(){
            if(!initialized)return;Styles();float scale=Mathf.Min(Screen.width/1280f,Screen.height/800f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-800*scale)/2,0),Quaternion.identity,Vector3.one*scale);
            Panel(new Rect(0,0,1280,102),Ink);GUI.Label(new Rect(28,16,880,32),"ЛЕСНАЯ ДОРОГА  /  ГЛАВА II",heading);GUI.Label(new Rect(28,53,850,44),Objective,small);
            if(game.State==Dungeo2DGame.GameState.Error){Menu("ОШИБКА C++","Не удалось запустить боевой модуль. Подробности — в журнале Unity.");return;}
            if(game.State==Dungeo2DGame.GameState.Paused){Menu("ПАУЗА","Лесная дорога ждёт вашего возвращения.");return;}
            if(game.State==Dungeo2DGame.GameState.Lost){Menu("ГЕРОЙ ПАЛ","Отступайте от замаха, перепрыгивайте брёвна и не забывайте про зелья.");return;}
            if(Stage==RoadStage.Complete)return;
            if(JournalOpen){Panel(new Rect(65,135,1150,595),Ink);GUI.Label(new Rect(95,160,870,36),"ДНЕВНИК / ЛЕСНАЯ ДОРОГА",heading);float y=230;if(journal.Count==0)GUI.Label(new Rect(95,y,1050,80),"Осматривайте следы, привал и записки у дороги клавишей E.",body);foreach(var entry in journal){GUI.Label(new Rect(95,y,1040,110),entry,small);y+=135;}if(GUI.Button(new Rect(945,160,230,35),"Закрыть [Tab]",button))ToggleJournal();return;}
            if(DialogueOpen){Panel(new Rect(24,558,1232,186),Ink);Panel(new Rect(24,558,4,186),Gold);GUI.Label(new Rect(53,576,1130,30),speaker,heading);GUI.Label(new Rect(53,615,1130,87),CurrentText,body);GUI.Label(new Rect(53,714,760,25),(page+1)+" / "+pages.Length+"  ·  E / Enter / Space — дальше",small);if(GUI.Button(new Rect(1032,707,190,32),"Дальше →",button))AdvanceDialogue();return;}
            if(bridge.Lowering){Panel(new Rect(28,680,880,48),Ink);GUI.Label(new Rect(48,693,830,32),"Лебёдка скрипит. Мост опускается…",heading);}
            else if(nearby)InteractionPrompt2D.Draw(nearby.caption,nearby.Read);
            
        }
        void Menu(string label,string text){Panel(new Rect(0,102,1280,648),Ink);GUI.Label(new Rect(120,270,1040,60),label,title);GUI.Label(new Rect(120,350,1040,100),text,body);bool paused=game.State==Dungeo2DGame.GameState.Paused;if(GUI.Button(new Rect(120,490,370,52),paused?"Продолжить [Esc]":"Начать заново",button)){if(paused)game.TogglePause();else game.Restart();}}
    }
}
