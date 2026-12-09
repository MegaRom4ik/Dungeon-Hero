using System;
using System.Collections.Generic;
using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class StoryPrologue2D : MonoBehaviour {
        public IReadOnlyList<string> JournalNotes=>clues;
        public enum ChapterStage {FindStefan,FollowTrail,FightMarauder,SearchLoot,LeaveVillage,Complete}
        public ChapterStage Stage {get;private set;}
        public Texture2D peacefulArt,ruinedArt;
        public SpriteRenderer stefanArtwork;
        public bool IntroPlaying {get;private set;}=true;
        public bool DialogueOpen=>lines!=null;
        public bool JournalOpen {get;private set;}
        public bool Blocking=>IntroPlaying || DialogueOpen || JournalOpen || Stage==ChapterStage.Complete;
        public bool StefanSpoken {get;private set;}
        public bool MarauderDefeated {get;private set;}
        public bool EnemyAwake=>Stage==ChapterStage.FightMarauder;
        public bool Automated {get;set;}
        public int ClueCount=>clues.Count;
        public int DialoguePage=>page;
        public string CurrentSpeaker=>lines==null?"":lines[page].speaker;
        public string CurrentText=>lines==null?"":lines[page].text;
        public float ElapsedSeconds {get;private set;}
        public int CompletedInspections {get;private set;}
        Dungeo2DGame game;StoryPoint2D[] points;StoryPoint2D nearest;
        readonly List<string> clues=new List<string>();
        Line[] lines;Action afterDialogue;int page,introCard;float introTime,skipHeld;
        GUIStyle title,heading,body,small,button;bool initialized;
        struct Line {public string speaker,text;public Line(string speaker,string text){this.speaker=speaker;this.text=text;}}
        static Line Hero(string text)=>new Line("ГЕРОЙ",text);
        static Line Stefan(string text)=>new Line("СТЕФАН",text);
        static readonly Color Gold=new Color(.94f,.72f,.43f),Ink=new Color(.025f,.035f,.048f,.96f),Muted=new Color(.7f,.75f,.8f);
        readonly string[] cards={"ПОСЛЕДНИЙ МИРНЫЙ ВЕЧЕР","ПОКА Я БЫЛ В ПУТИ","НОЧЬ НАД ТИХИМ БРОДОМ","ВОЗВРАЩЕНИЕ"};
        readonly string[] narration={
            "В Тихом Броде меня ждали после каждой дороги. Свет в окнах, стук кузнечного молота и голоса у колодца — всё, что я называл домом.",
            "Я сопровождал караван. До деревни оставался один день пути. Заработанного хватило бы, чтобы пережить зиму рядом со своими.",
            "Но той ночью над крышами поднялось пламя. Из дыма пришло нечто, перед чем деревенская сталь оказалась бессильна. К рассвету улицы опустели.",
            "На дороге я заметил дым. Ни колокола, ни голосов. Только ветер нёс навстречу пепел. Я бросил поклажу и побежал к воротам."};
        void Start(){
            PrologueProps280.Apply(gameObject);
            game=GetComponent<Dungeo2DGame>();points=FindObjectsByType<StoryPoint2D>(FindObjectsSortMode.None);
            Stage=ChapterStage.FindStefan;initialized=true;game.Begin();Freeze();
        }
        void Freeze(){if(!game || !game.Hero)return;if(IntroPlaying)game.Hero.SetSimulation(false);else game.Hero.SetInteractionBlocked(true);foreach(var enemy in game.Enemies)enemy.SetSimulation(false);}
        void Resume(){
            if(!game || game.State!=Dungeo2DGame.GameState.Playing || Blocking)return;
            game.Hero.SetInteractionBlocked(false);foreach(var enemy in game.Enemies)enemy.SetSimulation(EnemyAwake);
        }
        public void SkipIntro(){
            if(!initialized || !IntroPlaying)return;IntroPlaying=false;skipHeld=0;
            Speak(null,Hero("Нет... Только не это. Я помню здесь каждый дом. Почему никто не выходит навстречу?"),Hero("У колодца кто-то есть. Дядя Стефан? Нужно подойти к нему."));
            Debug.Log("DUNGEO_STORY_INTRO_FINISHED");
        }
        void Speak(Action finished,params Line[] dialogue){lines=dialogue;page=0;afterDialogue=finished;Freeze();}
        public void AdvanceDialogue(){
            if(lines==null)return;
            if(++page<lines.Length)return;
            lines=null;page=0;var completed=afterDialogue;afterDialogue=null;completed?.Invoke();Resume();
        }
        public void ToggleJournal(){
            if(IntroPlaying || DialogueOpen || Stage==ChapterStage.Complete || !game || game.State!=Dungeo2DGame.GameState.Playing)return;
            JournalOpen=!JournalOpen;if(JournalOpen)Freeze();else Resume();
        }
        public string Objective {
            get {
                switch(Stage){
                    case ChapterStage.FindStefan:return MarauderDefeated?"Мародёр побеждён. Вернитесь к Стефану у колодца и поговорите с ним. [E]":"Найдите Стефана у колодца. Идите влево и нажмите E рядом с ним.";
                    case ChapterStage.FollowTrail:return "Идите по следам крови влево, к разбитой телеге.";
                    case ChapterStage.FightMarauder:return "Победите мародёра. J — удар; отступайте во время замаха; H — зелье.";
                    case ChapterStage.SearchLoot:return "Осмотрите мешок у телеги. В нём вещи жителей. [E]";
                    case ChapterStage.LeaveVillage:return "След уходит в лес. Осмотрите оставшиеся улики или идите к западному выходу. [E]";
                    default:return "След найден. Впереди — лесная дорога.";
                }
            }
        }
        void Update(){if(HeroJournal290.BlockInput)return;
            if(!initialized || !game || game.State!=Dungeo2DGame.GameState.Playing)return;
            if(Stage!=ChapterStage.Complete)ElapsedSeconds+=Time.deltaTime;
            if(IntroPlaying){
                introTime+=Time.deltaTime;
                if(!Automated){
                    skipHeld=Input.GetKey(KeyCode.Backspace)?skipHeld+Time.unscaledDeltaTime:0;
                    if(skipHeld>=1){SkipIntro();return;}
                    if(Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))introTime=10;
                }
                if(introTime>=10){introTime=0;if(++introCard>=cards.Length)SkipIntro();}
                return;
            }
            if(DialogueOpen){if(!Automated && (Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space)))AdvanceDialogue();return;}
            if(!Automated && Input.GetKeyDown(KeyCode.Tab)){ToggleJournal();return;}
            if(Stage==ChapterStage.Complete)return;
            if(JournalOpen)return;
            if(!MarauderDefeated && (Stage==ChapterStage.FindStefan || Stage==ChapterStage.FollowTrail) && game.Hero.transform.position.x<11.5f){
                Speak(()=>{Stage=ChapterStage.FightMarauder;Debug.Log("DUNGEO_STORY_ENCOUNTER_STARTED");},
                    new Line("ГОБЛИН-МАРОДЁР","Эй! Моя добыча! Пошёл вон, человек! Мой нож проучит тебя!"),
                    Hero("Это вещи моих соседей. Положи мешок. Сейчас же."),
                    new Line("БОЙ","J или левая кнопка мыши — удар мечом. Когда враг поднимает нож и появляется знак !, отойдите назад. После промаха он открыт для удара. H — зелье; Space — прыжок."));
                return;
            }
            if(Stage==ChapterStage.FightMarauder && game.LivingEnemies==0){
                MarauderDefeated=true;Stage=StefanSpoken?ChapterStage.SearchLoot:ChapterStage.FindStefan;
                Speak(null,Hero("Он пришёл за чужими вещами. Один гоблин не мог сжечь всю деревню."),
                    Hero(StefanSpoken?"Нужно проверить мешок у телеги. Может быть, кто-то из наших оставил след.":"У колодца остался человек. Нужно вернуться к нему — вдруг он знает, что здесь случилось."));
                Debug.Log("DUNGEO_STORY_MARAUDER_DEFEATED");return;
            }
            nearest=null;float best=float.MaxValue;
            foreach(var point in points)if(point.Near(game.Hero)){
                float distance=Mathf.Abs(point.transform.position.x-game.Hero.transform.position.x);
                if(distance<best){best=distance;nearest=point;}
            }
            if(nearest && !Automated && Input.GetKeyDown(KeyCode.E))Inspect(nearest.kind);
        }
        public bool Inspect(StoryPoint2D.PointKind kind){
            if(!initialized || Blocking || !game.Running)return false;
            StoryPoint2D point=Array.Find(points,p=>p.kind==kind);
            if(!point || !point.Near(game.Hero))return false;
            if(kind==StoryPoint2D.PointKind.Stefan){
                if(StefanSpoken){Speak(null,Hero("Я найду их, дядя Стефан. Обещаю."));return true;}
                point.Read=true;
                Speak(()=>{StefanSpoken=true;Stage=MarauderDefeated?ChapterStage.SearchLoot:Stage==ChapterStage.FightMarauder?ChapterStage.FightMarauder:ChapterStage.FollowTrail;if(stefanArtwork)stefanArtwork.color=new Color(.6f,.62f,.66f);Debug.Log("DUNGEO_STORY_STEFAN_PASSED");},
                    Hero("Дядя Стефан! Вы живы! Кто это сделал? Где все? Где моя семья?"),
                    Stefan("Это ты... Припозднился с караваном, сынок. Всё кончено... Нет больше нашего дома..."),
                    Hero("Бандиты? Люди соседнего лорда? Скажите мне. Я найду их!"),
                    Stefan("Не люди... Чудовище. Оно явилось ночью. Огонь, дым... Наша сталь его даже не поцарапала."),
                    Stefan("А потом в дыму слышались чужие голоса. Людей связали и увели. Живыми... Я видел следы за телегой. Они уходят в лес."),
                    Hero("Держитесь. Я принесу воды. Вы ещё сможете..."),
                    Stefan("Вода уже не поможет. Спаси их, мальчик мой... Не дай ярости ослепить тебя..."),
                    new Line("ТИШИНА","Стефан отпускает вашу руку. Ветер шевелит пепел на краю колодца."),
                    Hero(MarauderDefeated?"Обещаю. Я найду тех, кто ещё жив. У телеги остался мешок мародёра — нужно его осмотреть.":"Обещаю. Я найду тех, кто ещё жив. След крови ведёт к западной дороге."));return true;
            }
            if(kind==StoryPoint2D.PointKind.Loot){
                if(Stage!=ChapterStage.SearchLoot && Stage!=ChapterStage.LeaveVillage){Speak(null,Hero(Stage==ChapterStage.FindStefan?"Сначала к колодцу. Там человек — возможно, ему ещё можно помочь.":"Мародёр не даст осмотреть мешок. Нужно разобраться с ним."));return true;}
                if(!point.Read)DungeonScore2D.Play(DungeonScore2D.Effect.Satchel);
                point.Read=true;
                Speak(()=>{Stage=ChapterStage.LeaveVillage;Debug.Log("DUNGEO_STORY_LOOT_PASSED");},
                    Hero("Платок тёти Марты. Она завязывала его на корзине, когда приносила хлеб. Теперь от него пахнет дымом."),
                    Hero("Под тканью — медная кружка кузнеца и сломанная застёжка. Гоблин собирал то, что осталось на улице. Он пришёл уже после пожара."),
                    Hero("За телегой кровь смешалась с глубокими колеями. Пленных увозили на повозке. Следы ещё свежие."),
                    Hero("Если люди живы, я смогу их вернуть. Нужно идти в лес."));return true;
            }
            if(kind==StoryPoint2D.PointKind.Exit){
                if(Stage!=ChapterStage.LeaveVillage){Speak(null,Hero(Stage==ChapterStage.FindStefan?"Я не уйду, пока не проверю колодец. Там кто-то остался.":"Сначала нужно осмотреть мешок мародёра. Здесь может быть след наших людей."));return true;}
                Stage=ChapterStage.Complete;HeroJournal290.Complete(0);Freeze();Debug.Log("DUNGEO_STORY_CHAPTER_ONE_COMPLETE clues="+ClueCount);return true;
            }
            string name,text;
            switch(kind){
                case StoryPoint2D.PointKind.Arch:name="Знаки на воротах";text="Камень под копотью исчерчен свежими линиями. Это не трещины от жара: кто-то вырезал их ножом. У ворот ни одного следа осады. Кто впустил беду в наш дом?";break;
                case StoryPoint2D.PointKind.Forge:name="Погасшая кузница";text="Молот лежит у порога. Ещё недавно я слышал его с другого конца улицы. Кузнец никогда не бросал инструмент под дождём. Значит, уходить пришлось быстро — или его увели силой.";break;
                case StoryPoint2D.PointKind.Toy:name="Деревянная лошадка";text="Одна ножка обуглилась, а на боку всё ещё видна синяя краска. Я вырезал такую для соседского мальчишки прошлой весной. Рядом маленькие следы — они обрываются у колеи. Он мог выжить.";break;
                case StoryPoint2D.PointKind.Bucket:name="Верёвка у колодца";text="Пустое ведро опрокинуто, верёвка перерезана. Они пытались тушить дома, но кто-то лишил их воды. Пожар был не случайностью. И действовало здесь не одно чудовище.";break;
                default:name="Порог родного дома";text="Под обломком двери — знакомая зарубка, которую я сделал ещё ребёнком. Внутри тихо. Ни следов борьбы, ни тех, кого я боялся увидеть. Я не стану считать их погибшими, пока не узнаю правду.";break;
            }
            if(!point.Read){
                var sound=kind switch {
                    StoryPoint2D.PointKind.Forge=>DungeonScore2D.Effect.Metal,
                    StoryPoint2D.PointKind.Bucket=>DungeonScore2D.Effect.Bucket,
                    StoryPoint2D.PointKind.Toy=>DungeonScore2D.Effect.Toy,
                    StoryPoint2D.PointKind.Arch=>DungeonScore2D.Effect.Tablet,
                    _=>DungeonScore2D.Effect.Stone
                };
                DungeonScore2D.Play(sound,.35f);
                point.Read=true;++CompletedInspections;clues.Add(name+"\n"+text);}
            Speak(null,new Line(name.ToUpperInvariant(),text));return true;
        }
        public void EnterForest(){if(Stage!=ChapterStage.Complete)return;game.TravelTo("ForestRoad2D");}
        void LateUpdate(){
            if(!initialized || !Camera.main)return;
            var follow=Camera.main.GetComponent<SideCamera2D>();
            if(follow)follow.height=Mathf.Lerp(follow.height,DialogueOpen?1.1f:2.3f,1-Mathf.Exp(-Time.unscaledDeltaTime*8));
        }
        void Styles(){
            if(title!=null)return;var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            title=new GUIStyle{font=font,fontSize=36,fontStyle=FontStyle.Bold,normal={textColor=Color.white},wordWrap=true};
            heading=new GUIStyle(title){fontSize=21,normal={textColor=Gold}};
            body=new GUIStyle(title){fontSize=22,fontStyle=FontStyle.Normal};
            small=new GUIStyle(body){fontSize=15,normal={textColor=Muted}};
            button=new GUIStyle(GUI.skin.button){font=font,fontSize=18,wordWrap=true};
        }
        static void Panel(Rect r,Color c){GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
        public void DrawGUI(){
            if(!initialized)return;Styles();float scale=Mathf.Min(Screen.width/1280f,Screen.height/800f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-800*scale)/2,0),Quaternion.identity,Vector3.one*scale);
            if(game.State==Dungeo2DGame.GameState.Error){Panel(new Rect(0,0,1280,800),Ink);GUI.Label(new Rect(80,300,1100,100),"Не удалось запустить C++ модуль. Подробности — в журнале Unity.",body);return;}
            if(IntroPlaying){DrawIntro();return;}
            Panel(new Rect(0,0,1280,102),Ink);
            GUI.Label(new Rect(28,16,700,32),"РОДНЫЕ ПЕПЕЛИЩА",heading);
            GUI.Label(new Rect(28,53,850,44),Objective,small);
            if(game.State==Dungeo2DGame.GameState.Paused){DrawMenu("ПАУЗА","История ждёт вашего возвращения.",false);return;}
            if(game.State==Dungeo2DGame.GameState.Lost){DrawMenu("ГЕРОЙ ПАЛ","Отступайте во время замаха мародёра. Используйте зелье клавишей H.",true);return;}
            if(Stage==ChapterStage.Complete)return;
            if(JournalOpen){
                Panel(new Rect(65,127,1150,596),Ink);GUI.Label(new Rect(95,151,900,35),"ДНЕВНИК  /  ТИХИЙ БРОД",heading);
                GUI.Label(new Rect(95,198,1040,52),Objective,small);
                if(clues.Count==0)GUI.Label(new Rect(95,275,1040,90),"Осматривайте предметы клавишей E. Найденные детали останутся здесь.",body);
                float y=266;foreach(var clue in clues){GUI.Label(new Rect(95,y,1040,78),clue,small);y+=82;}
                if(GUI.Button(new Rect(930,153,245,35),"Закрыть [Tab]",button))ToggleJournal();return;
            }
            if(DialogueOpen){
                Panel(new Rect(24,558,1232,186),Ink);Panel(new Rect(24,558,4,186),Gold);
                GUI.Label(new Rect(53,576,1130,30),CurrentSpeaker,heading);
                GUI.Label(new Rect(53,615,1130,87),CurrentText,body);
                GUI.Label(new Rect(53,714,700,25),(page+1)+" / "+lines.Length+"   ·   E / Enter / Space — дальше",small);
                if(GUI.Button(new Rect(1032,707,190,32),"Дальше →",button))AdvanceDialogue();return;
            }
            if(nearest)InteractionPrompt2D.Draw(nearest.caption,nearest.Read);
            
        }
        void DrawMenu(string headingText,string text,bool lost){
            Panel(new Rect(0,102,1280,648),new Color(.015f,.024f,.035f,.9f));GUI.Label(new Rect(170,270,900,60),headingText,title);GUI.Label(new Rect(170,350,920,100),text,body);
            if(GUI.Button(new Rect(170,475,350,52),lost?"Начать заново":"Продолжить [Esc]",button)){if(lost)game.Restart();else game.TogglePause();}
        }
        void DrawIntro(){
            // Unlike the gameplay HUD, the introduction covers the whole viewport.
            // Keep text at the familiar scale and extend the canvas to its actual aspect.
            Matrix4x4 previous=GUI.matrix;
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/800f);
            float width=Screen.width/scale,height=Screen.height/scale;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            try {
                int card=Mathf.Min(introCard,cards.Length-1);
                Panel(new Rect(0,0,width,height),Color.black);
                Rect picture=new Rect(0,100,width,height-310);
                var image=card<2?peacefulArt:ruinedArt;
                if(image){
                    // Crop rather than stretch: buildings retain their proportions.
                    float pan=Mathf.SmoothStep(0,1,introTime/10);
                    Rect uv=new Rect(.04f+pan*.09f,.1f,.82f,.78f);
                    float sourceAspect=image.width*uv.width/(image.height*uv.height);
                    float targetAspect=picture.width/picture.height;
                    if(sourceAspect>targetAspect){
                        float cropped=uv.width*targetAspect/sourceAspect;
                        uv.x+=(uv.width-cropped)*.5f;uv.width=cropped;
                    }else{
                        float cropped=uv.height*sourceAspect/targetAspect;
                        uv.y+=(uv.height-cropped)*.5f;uv.height=cropped;
                    }
                    GUI.color=card==1?new Color(.45f,.5f,.65f):Color.white;
                    GUI.DrawTextureWithTexCoords(picture,image,uv);GUI.color=Color.white;
                }
                float bottom=height-210;
                Panel(new Rect(0,bottom,width,210),Ink);
                GUI.Label(new Rect(60,38,width-120,43),cards[card],heading);
                GUI.Label(new Rect(60,bottom+35,width-120,100),narration[card],body);
                GUI.Label(new Rect(60,height-42,width-120,38),(card+1)+" / 4   ·   SPACE — следующий кадр   ·   удерживайте BACKSPACE 1 секунду, чтобы пропустить вступление",small);
                float fade=Mathf.Max(1-introTime/0.8f,(introTime-9.2f)/.8f);
                if(fade>0)Panel(picture,new Color(0,0,0,Mathf.Clamp01(fade)));
                if(skipHeld>0)Panel(new Rect(60,height-8,(width-120)*Mathf.Clamp01(skipHeld),4),Gold);
            }finally{GUI.matrix=previous;}
        }
    }
}
