using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace DungeoHero.TwoD {
    [DefaultExecutionOrder(-500)]
    public sealed class HeroJournal290 : MonoBehaviour {
        public sealed class Entry {
            public readonly int Chapter;public string Reflection;public bool Finished;
            public readonly List<string> Notes=new List<string>();
            public Entry(int chapter){Chapter=chapter;Reflection=Beginnings[chapter];}
        }
        static readonly SortedDictionary<int,Entry> entries=new SortedDictionary<int,Entry>();
        public static IReadOnlyDictionary<int,Entry> Entries=>entries;
        public static HeroJournal290 Instance {get;private set;}
        public static bool IsOpen=>Instance&&Instance.open;
        public static bool BlockInput=>IsOpen||(Instance&&Instance.closedFrame==Time.frameCount);
        public static readonly string[] Titles={"Тихий Брод","Лесная дорога","Светлый лес","Чернотопье","Тёмный лес","За стенами замка","Тронный зал","Подземелье","Поле у замка","Последний выбор"};
        static readonly string[] Roman={"I","II","III","IV","V","VI","VII","VIII","IX","X"};
        static readonly string[] Beginnings={
            "Я вернулся домой. Всё знакомое стало чужим. Нужно пройти по этой улице и понять, что здесь произошло.",
            "Следы ведут в лес. Пока они различимы на земле, у меня есть дорога вперёд.",
            "Сквозь ветви пробивается свет. После пепелища даже этот тихий лес кажется слишком живым.",
            "Под ногами чёрная вода. Здесь легко потерять тропу, но я не могу повернуть назад.",
            "Деревья смыкаются за спиной. Дальше — старая застава и путь к замку.",
            "Я у стен замка. За ними держат людей из моей деревни. Нужно искать проход и слушать тишину.",
            "Двери тронного зала открыты. Слишком долго я представлял себе эту встречу.",
            "Камень, сырость и закрытые решётки. Где-то за ними я слышу человеческие голоса.",
            "За стенами снова небо. Остался тот, у кого ключ от клеток.",
            "Ключ в моей руке. Впервые за весь путь я могу решить, куда идти самому."
        };
        bool open;Dungeo2DGame pausedGame;int selected,closedFrame=-1;Vector2 contentsScroll,pageScroll;
        Texture2D paper;
        Font serif;
        bool ownsSerif;
        GUIStyle heading,body,small,row,close,coverTitle,coverFooter,ribbon,pageNumber;
        static readonly Color Ink=new Color(.2f,.17f,.13f),Gold=new Color(.73f,.55f,.3f),Muted=new Color(.47f,.39f,.29f);
        public static void Attach(GameObject owner){if(!Instance)owner.AddComponent<HeroJournal290>();}
        void OnEnable(){
            if(Instance&&Instance!=this){Destroy(this);return;}
            Instance=this;
            SceneManager.sceneLoaded+=Loaded;
        }
        void OnDisable(){
            SceneManager.sceneLoaded-=Loaded;
            if(Instance==this)Instance=null;
            ReleaseArtwork();
        }
        void Loaded(Scene scene,LoadSceneMode mode){if(open){open=false;pausedGame=null;Time.timeScale=1;}closedFrame=-1;}
        public static void ResetJourney(){if(IsOpen)Instance.Close();entries.Clear();}
        [System.Serializable]
        internal sealed class SavedEntry {
            public int chapter;
            public string reflection;
            public bool finished;
            public List<string> notes;
        }

        internal static SavedEntry[] SaveEntries() {
            var saved = new List<SavedEntry>();
            foreach (var entry in entries.Values) {
                saved.Add(new SavedEntry {
                    chapter = entry.Chapter,
                    reflection = entry.Reflection,
                    finished = entry.Finished,
                    notes = new List<string>(entry.Notes)
                });
            }
            return saved.ToArray();
        }

        internal static void RestoreEntries(SavedEntry[] saved) {
            ResetJourney();
            if (saved == null) return;
            foreach (var data in saved) {
                if (data == null || data.chapter < 0 || data.chapter >= Titles.Length) continue;
                var entry = Get(data.chapter);
                if (!string.IsNullOrEmpty(data.reflection)) entry.Reflection = data.reflection;
                entry.Finished = data.finished;
                if (data.notes != null) {
                    foreach (var note in data.notes) {
                        if (!string.IsNullOrEmpty(note) && !entry.Notes.Contains(note)) entry.Notes.Add(note);
                    }
                }
            }
        }

        static Entry Get(int id){if(!entries.TryGetValue(id,out var entry)){entry=new Entry(id);entries.Add(id,entry);}return entry;}
        public static void Complete(int chapter){
            if(chapter<0||chapter>=Titles.Length)return;
            if(Dungeo2DGame.Instance)Capture(Dungeo2DGame.Instance);
            var entry=Get(chapter);entry.Finished=true;entry.Reflection=Reflection(chapter);
        }
        static string Reflection(int id){switch(id){
            case 0:return "Дом остался позади, но я всё ещё чувствую запах пепла на одежде. Стефан жив. Он видел, как жителей увели по западной дороге.\n\nЯ боялся найти только могилы. Теперь у меня есть след. Пока люди живы, я не имею права остановиться.";
            case 1:return "У разбитой телеги я нашёл то, чего боялся и на что надеялся: след пленных не оборвался. Их вели дальше, в лес.\n\nНа дороге осталось слишком много чужих вещей. Я стараюсь запоминать их — чтобы вернуть не только людей, но и хоть что-то из прежней жизни.";
            case 2:return "Светлый лес остался за спиной. "+(CampaignChoices2D.Kyle==CampaignChoices2D.KyleFate.Spared?"Я пощадил Кайла. Он рассказал о Бронне и его слабости. Не знаю, заслужил ли он доверие. Но сегодня я позволил человеку уйти живым.":"Кайл мёртв. Я получил дорогу дальше, но его последние слова идут следом за мной.")+"\n\nВпереди болота. Мне нужно беречь силы для тех, кто всё ещё ждёт помощи.";
            case 3:return "Колокола отозвались над чёрной водой, и дамба открыла путь. Я выбрался из топи. "+(CampaignChoices2D.FerrymanHelped?"Перевозчик получил моё зелье. Надеюсь, ему хватит сил выбраться вслед за мной.":"У переправы я оставил слишком много тишины.")+"\n\nЗа сухими деревьями ждёт старая застава. Замок стал ближе.";
            case 4:return "Бронн больше не сторожит дорогу. У меня его ключ и письмо с приказом Редклиффа. Теперь у жестокости есть имя и подпись.\n\nПленные в замке. Всё это время я искал следы на земле, а ответ ждал за каменными стенами.";
            case 5:return "Двор замка пройден. В караульном приказе я нашёл путь дальше. "+(CampaignChoices2D.CastleSecretFound?"Тайная запись подтвердила: жители внизу, за решётками.":"За закрытыми дверями ещё много неизвестного.")+"\n\nПередо мной внутренние покои. Мне нужно помнить, ради кого я сюда пришёл.";
            case 6:return "Редклифф ушёл через скрытый проход. Пол подо мной рухнул, и вместо ответа я получил темноту.\n\nНо из-за решёток слышны голоса. Мои люди здесь. Ловушка привела меня к тем, кого я искал.";
            case 7:return "Служебный выход открыт. Колокола, вода и старые механизмы уступили дорогу. Жители живы, но клетки всё ещё заперты.\n\nКлюч у Редклиффа. Старый сток вывел меня за стены — теперь между нами только поле.";
            case 8:return "Редклифф повержен. Я держу ключ, за которым прошёл через леса и подземелья.\n\nЯ думал, в этот миг станет легче. Вместо тишины слышу далёкий рёв. Нужно сделать ещё один выбор — и не забыть голоса за решётками.";
            default:return CampaignChoices2D.FinalChoice==CampaignChoices2D.FinalDecision.Dragon?"Я оставляю ключ позади и иду на рёв. Пишу это, пока руки ещё слушаются. Мне кажется, я должен закончить начатое.\n\nНе знаю, кто прочтёт эти строки.":"Мы вышли из клеток вместе. Через тёмный лес я вёл людей домой и впервые за много дней оглядывался, чтобы убедиться: никто не отстал.\n\nСегодня подняли первый столб нового дома. Дыма ещё много. Но теперь за ним видно утро.";
        }}
        public static int ChapterOf(Dungeo2DGame game){if(game.Story)return 0;if(game.Forest)return 1;if(game.LightForest)return 2;if(game.Swamp)return 3;if(game.DarkForest)return 4;if(game.Castle)return 5;if(game.Throne)return 6;if(game.Dungeon)return 7;if(game.Field)return game.Field.Finale&&game.Field.Finale.Active?9:8;return -1;}
        public static void Capture(Dungeo2DGame game){
            int id=ChapterOf(game);if(id<0)return;var entry=Get(id);
            IReadOnlyList<string> notes=game.Story?game.Story.JournalNotes:game.Forest?game.Forest.JournalNotes:game.LightForest?game.LightForest.JournalNotes:game.Swamp?game.Swamp.JournalNotes:game.DarkForest?game.DarkForest.JournalNotes:game.Castle?game.Castle.JournalNotes:game.Dungeon?game.Dungeon.JournalNotes:null;
            if(notes!=null)foreach(string note in notes)if(!entry.Notes.Contains(note))entry.Notes.Add(note);
        }
        void LateUpdate(){var game=Dungeo2DGame.Instance;if(game&&!game.Village)Capture(game);}
        public bool Toggle(){if(open){Close();return true;}var game=Dungeo2DGame.Instance;
            if(!game||game.Village||game.TravelInProgress||game.State!=Dungeo2DGame.GameState.Playing||!game.Hero.Alive)return false;
            bool complete=game.Story&&game.Story.Stage==StoryPrologue2D.ChapterStage.Complete||game.Forest&&game.Forest.Stage==ForestRoad2D.RoadStage.Complete||game.LightForest&&game.LightForest.Complete||game.Swamp&&game.Swamp.Complete||game.DarkForest&&game.DarkForest.Complete||game.Castle&&game.Castle.Complete||game.Throne&&game.Throne.Complete||game.Dungeon&&game.Dungeon.Complete;
            if(!game.Running&&!complete)return false;
            Capture(game);selected=ChapterOf(game);if(selected<0)return false;pageScroll=Vector2.zero;open=true;pausedGame=game;game.TogglePause();return true;
        }
        public void Close(){if(!open)return;open=false;closedFrame=Time.frameCount;var game=pausedGame;pausedGame=null;if(game&&game.State==Dungeo2DGame.GameState.Paused)game.TogglePause();}
        void Update(){if(open){if(Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.Escape))Close();return;}if(Input.GetKeyDown(KeyCode.Tab))Toggle();}
        void Styles(){
            if(paper&&serif&&body!=null)return;
            ReleaseArtwork();
            serif=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Times New Roman","Liberation Serif"},24);
            ownsSerif=serif!=null;
            if(!serif)serif=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            body=new GUIStyle{font=serif,fontSize=23,wordWrap=true,normal={textColor=Ink}};
            heading=new GUIStyle(body){fontSize=37,fontStyle=FontStyle.Bold};
            small=new GUIStyle(body){fontSize=15,normal={textColor=Muted}};
            row=new GUIStyle(GUI.skin.button){font=serif,fontSize=18,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(14,8,8,8),wordWrap=true,normal={background=Texture2D.whiteTexture,textColor=new Color(.86f,.8f,.68f)},hover={background=Texture2D.whiteTexture,textColor=Color.white},active={background=Texture2D.whiteTexture,textColor=Color.white},focused={background=Texture2D.whiteTexture,textColor=Color.white}};
            close=new GUIStyle(GUI.skin.button){font=serif,fontSize=21,normal={textColor=Gold},hover={textColor=Color.white}};
            coverTitle=new GUIStyle(heading){fontSize=25,normal={textColor=new Color(.87f,.76f,.55f)}};
            coverFooter=new GUIStyle(small){normal={textColor=new Color(.53f,.57f,.54f)}};
            ribbon=new GUIStyle(small){alignment=TextAnchor.MiddleCenter,normal={textColor=new Color(.93f,.8f,.58f)}};
            pageNumber=new GUIStyle(small){alignment=TextAnchor.MiddleCenter};
            paper=new Texture2D(128,128,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Bilinear};
            for(int y=0;y<128;y++)for(int x=0;x<128;x++){float grain=((x*73+y*137+x*y*7)%31)/3100f;paper.SetPixel(x,y,new Color(.89f+grain,.839f+grain,.724f+grain));}paper.Apply();
        }
        void ReleaseArtwork(){
            if(paper)Destroy(paper);
            if(serif&&ownsSerif)Destroy(serif);
            paper=null;
            serif=null;
            body=null;
        }
        static void Fill(Rect r,Color color){var old=GUI.color;GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
        void OnGUI(){
            if(!open)return;
            Styles();
            int depth=GUI.depth;
            var matrix=GUI.matrix;
            var color=GUI.color;
            var contentColor=GUI.contentColor;
            var backgroundColor=GUI.backgroundColor;
            GUI.depth=-1000;
            GUI.matrix=Matrix4x4.identity;
            GUI.color=GUI.contentColor=GUI.backgroundColor=Color.white;
            try{
                DrawJournal();
            }finally{
                GUI.color=color;
                GUI.contentColor=contentColor;
                GUI.backgroundColor=backgroundColor;
                GUI.matrix=matrix;
                GUI.depth=depth;
            }
        }
        void DrawJournal(){
            Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.015f,.019f,.026f,.86f));
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/800f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-800*scale)/2,0),Quaternion.identity,Vector3.one*scale);
            Fill(new Rect(63,65,1168,682),new Color(0,0,0,.45f));Fill(new Rect(48,48,1184,688),new Color(.14f,.15f,.14f));Fill(new Rect(54,54,1172,676),new Color(.3f,.28f,.22f));Fill(new Rect(57,57,1166,670),new Color(.1f,.13f,.14f));
            GUI.Label(new Rect(84,83,224,48),"ДНЕВНИК",coverTitle);Fill(new Rect(85,142,211,1),Gold);
            contentsScroll=GUI.BeginScrollView(new Rect(74,166,240,487),contentsScroll,new Rect(0,0,216,Mathf.Max(480,entries.Count*57)),false,false);
            int n=0;foreach(var pair in entries){bool active=selected==pair.Key;GUI.backgroundColor=active?new Color(.35f,.36f,.31f):new Color(.12f,.15f,.16f);if(GUI.Button(new Rect(0,n*57,214,51),Roman[pair.Key]+"   "+Titles[pair.Key],row)){selected=pair.Key;pageScroll=Vector2.zero;}if(active)Fill(new Rect(0,n*57+7,3,37),Gold);n++;}GUI.backgroundColor=Color.white;GUI.EndScrollView();
            GUI.Label(new Rect(85,675,220,25),"Из дорожных записей",coverFooter);
            GUI.DrawTexture(new Rect(326,66,880,650),paper);Fill(new Rect(326,66,9,650),new Color(.22f,.18f,.12f,.35f));Fill(new Rect(335,66,6,650),new Color(.3f,.24f,.15f,.12f));Fill(new Rect(354,88,1,603),new Color(.55f,.43f,.27f,.25f));
            Fill(new Rect(1119,66,32,66),new Color(.45f,.17f,.13f));GUI.Label(new Rect(1121,80,28,32),Roman[selected],ribbon);
            if(GUI.Button(new Rect(1164,76,31,32),"×",close))Close();
            GUI.Label(new Rect(387,102,690,28),"ЛИЧНЫЕ ЗАПИСИ  /  "+Roman[selected],small);GUI.Label(new Rect(384,142,720,58),Titles[selected],heading);Fill(new Rect(387,215,750,1),new Color(.47f,.34f,.2f,.4f));
            if(entries.TryGetValue(selected,out var entry)){
                string reflection=entry.Reflection;float h=TextHeight(reflection);float notesHeight=0;
                foreach(string note in entry.Notes)notesHeight+=TextHeight(note)+28;
                float contentHeight=h+(entry.Notes.Count>0?94+notesHeight:0)+20;
                pageScroll=GUI.BeginScrollView(new Rect(382,239,768,398),pageScroll,new Rect(0,0,728,Mathf.Max(388,contentHeight)),false,false);
                GUI.Label(new Rect(4,0,709,h),reflection,body);float y=h+38;
                if(entry.Notes.Count>0){GUI.Label(new Rect(4,y,709,30),"СЛЕДЫ И НАХОДКИ",small);y+=47;foreach(string note in entry.Notes){float nh=TextHeight(note);GUI.Label(new Rect(4,y,709,nh),note,body);y+=nh+28;}}GUI.EndScrollView();
            }
            Fill(new Rect(387,662,750,1),new Color(.47f,.34f,.2f,.3f));GUI.Label(new Rect(387,674,750,24),"—  "+(selected+1).ToString("00")+"  —",pageNumber);
        }
        float TextHeight(string value)=>Mathf.Ceil(body.CalcHeight(new GUIContent(value),709))+3;
        void OnDestroy()=>Close();
    }
}
