using System;
using System.Collections.Generic;
using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class LightForestChapter2D : MonoBehaviour {
        public IReadOnlyList<string> JournalNotes=>journal;
        public RunicGate2D gate;public SpriteRenderer kyleArtwork;public KyleFateAnimation2D kyleAnimation;
        public bool FateAnimationPlaying=>kyleAnimation && kyleAnimation.Playing;
        public bool Automated {get;set;}
        public bool Complete {get;private set;}
        public bool DialogueOpen=>pages!=null;
        public bool JournalOpen {get;private set;}
        public bool Choosing {get;private set;}
        public bool Blocking=>DialogueOpen || JournalOpen || Choosing || FateAnimationPlaying || gate.Moving || Complete;
        public int EngagedWaves {get;private set;}
        public const int RequiredHerbs=2;
        public int Herbs {get;private set;}
        public int HerbsFound {get;private set;}
        public int Sigils {get;private set;}
        public int StreamRescues {get;private set;}
        public bool SpringUsed {get;private set;}
        public bool CacheUsed {get;private set;}
        public LightForestPoint2D[] Points {get;private set;}
        public string CurrentText=>pages==null?"":pages[page];
        public int ClearedWaves {get{int n=0;for(int i=0;i<3;i++)if(!game.Enemies[i*2].Alive && !game.Enemies[i*2+1].Alive)n++;return n;}}
        Dungeo2DGame game;LightForestPoint2D nearby;string[] pages;string speaker;int page,reportedWaves;Action after;
        bool initialized,gateWasMoving;Vector2 scroll;
        readonly List<string> journal=new List<string>();
        GUIStyle title,heading,body,small,button;
        static readonly Color Gold=new Color(.96f,.8f,.47f),Ink=new Color(.035f,.065f,.06f,.97f),Muted=new Color(.76f,.81f,.77f);
        void Start(){LightForestCrossing340.AnchorTrees();GateDepth350.Install(gate);
            game=GetComponent<Dungeo2DGame>();Points=FindObjectsByType<LightForestPoint2D>(FindObjectsSortMode.None);CampaignChoices2D.ResetKyle();initialized=true;game.Begin();
            Speak("ГЕРОЙ",null,"За переправой лес меняется. Между белыми стволами больше света, но следы крови на траве ещё свежие. Кайл прошёл здесь.","Дорога идёт через ручей и старые руины. У ворот видны два потухших знака. Нужно проверить тропу и найти того, кто знает, куда увели жителей.","Синие лекарственные цветы можно собрать клавишей E. Они могут пригодиться. Tab открывает дневник.");
        }
        void Freeze(){game.Hero.SetInteractionBlocked(true);foreach(var enemy in game.Enemies)enemy.SetSimulation(false);}
        void Resume(){if(Blocking || game.State!=Dungeo2DGame.GameState.Playing)return;game.Hero.SetInteractionBlocked(false);foreach(var enemy in game.Enemies)enemy.SetSimulation(CanFight(enemy));}
        public bool CanFight(EnemyGuard2D enemy){int index=Array.IndexOf(game.Enemies,enemy);return index>=0 && index/2<EngagedWaves && !Complete;}
        void Speak(string who,Action done,params string[] text){speaker=who;pages=text;page=0;after=done;Freeze();}
        public void AdvanceDialogue(){if(pages==null)return;if(++page<pages.Length)return;pages=null;page=0;var done=after;after=null;done?.Invoke();Resume();}
        public void ToggleJournal(){if(DialogueOpen || Choosing || FateAnimationPlaying || gate.Moving || Complete || game.State!=Dungeo2DGame.GameState.Playing)return;JournalOpen=!JournalOpen;if(JournalOpen)Freeze();else Resume();}
        public string Objective {
            get {
                if(Complete)return "Путь к болотам найден. Судьба Кайла решена.";
                if(Choosing)return "Выберите судьбу Кайла. [1] — пощадить, [2] — добить.";
                if(CampaignChoices2D.Kyle!=CampaignChoices2D.KyleFate.Unresolved)return "Идите к правому выходу — дорога ведёт к болотам.";
                if(ClearedWaves>=3)return "Поговорите с раненым Кайлом у дерева. [E]";
                if(EngagedWaves>ClearedWaves)return "Победите разбойников на тропе. Не стойте между двумя противниками.";
                if(ClearedWaves>=2 && !gate.Open)return "Активируйте оба рунических механизма: на поляне и перед воротами. [E]";
                if(!gate.Open)return "Следуйте вправо. Прыгайте по камням через ручей; осматривайте руины и собирайте травы.";
                return "За воротами следы ведут к старой иве. Будьте осторожны: на дороге ещё есть разбойники.";
            }
        }
        bool GuardPairsDefeated(int count){
            for(int i=0;i<count*2;i++)if(game.Enemies[i].Alive)return false;
            return true;
        }
        void BeginWave(int wave){
            Speak(wave==1?"ДОЗОРНЫЙ":wave==2?"СТРАЖ РУИН":"РАЗБОЙНИК",()=>{EngagedWaves=wave;Debug.Log("DUNGEO_LIGHT_WAVE_STARTED "+wave);},
                wave==1?"Дальше не ходи, герой. Тот, кого ты ищешь, нам больше не товарищ. Его доля осталась у нас.":wave==2?"Руины закрыты. Старые знаки не горят уже много лет — разворачивайся, пока можешь.":"Кайл там, под деревом. Ему уже не помочь. А вот твой меч и кошель ещё кому-нибудь пригодятся.",
                "На тропе двое. Отступайте от замаха, сражайтесь с одной стороны и берегите зелья для тяжёлого бойца.");
        }
        void Update(){if(HeroJournal290.BlockInput||game&&game.Arriving)return;
            if(!initialized || game.State!=Dungeo2DGame.GameState.Playing)return;
            if(DialogueOpen){if(!Automated && (Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space)))AdvanceDialogue();return;}
            if(Choosing){if(!Automated){if(Input.GetKeyDown(KeyCode.Alpha1))ResolveKyle(true);else if(Input.GetKeyDown(KeyCode.Alpha2))ResolveKyle(false);}return;}
            if(FateAnimationPlaying)return;
            if(!Automated && Input.GetKeyDown(KeyCode.Tab)){ToggleJournal();return;}
            if(JournalOpen || Complete)return;
            if(gate.Moving){gateWasMoving=true;return;}if(gateWasMoving){gateWasMoving=false;Resume();}
            float x=game.Hero.transform.position.x;
            if(x>LightForestCrossing340.West-.2f && x<LightForestCrossing340.East+.2f && game.Hero.transform.position.y< -1.1f){
                ++StreamRescues;game.Hero.Data.Damage(10);game.Hero.Body.position=new Vector2(41,-.052f);game.Hero.transform.position=new Vector3(41,-.052f,0);game.Hero.Body.linearVelocity=Vector2.zero;game.CheckState();
                if(game.Hero.Alive)Speak("ГЕРОЙ",null,"Скользкие камни... Я выбрался на берег, потеряв 10 здоровья. Нужно прыгать с берега на первый камень, затем на второй камень и на противоположный берег.");return;
            }
            if(EngagedWaves==0 && x>20){BeginWave(1);return;}
            if(EngagedWaves==1 && x>70){BeginWave(2);return;}
            if(EngagedWaves==2 && gate.Open && x>113){BeginWave(3);return;}
            if(ClearedWaves>reportedWaves){
                reportedWaves=ClearedWaves;
                Speak("ГЕРОЙ",null,reportedWaves==1?"Они отняли у Кайла его долю и бросили раненым. Но почему он был с ними? Ответы впереди.":reportedWaves==2?"Охраны больше нет. Осталось оживить оба механизма руин. Первый — на поляне перед ними, второй — у ворот.":"Под ивой кто-то шевелится. Кайл... Значит, он ещё жив. Нужно подойти и выслушать его.");
                Debug.Log("DUNGEO_LIGHT_WAVE_CLEARED "+reportedWaves);return;
            }
            nearby=null;float distance=float.MaxValue;foreach(var point in Points)if(point.Near(game.Hero)){float d=Mathf.Abs(point.transform.position.x-x);if(d<distance){distance=d;nearby=point;}}
            if(nearby && !Automated && Input.GetKeyDown(KeyCode.E))Interact(nearby);
        }
        void Note(string text){journal.Add(text);}
        public bool Interact(LightForestPoint2D point){
            if(!initialized || !point || Blocking || !game.Running || !point.Near(game.Hero))return false;
            var kind=point.kind;
            if(kind==LightForestPoint2D.Kind.Herb){
                if(point.Read)return false;point.Read=true;DungeonScore2D.Play(DungeonScore2D.Effect.Herbs);Herbs++;HerbsFound++;if(point.signal)point.signal.color=new Color(.45f,.55f,.44f,.35f);Speak("ЛЕКАРСТВЕННЫЕ ТРАВЫ",null,"Найдены синие лечебные цветы. Собрано "+HerbsFound+" из "+RequiredHerbs+". Если встретится раненый, можно будет помочь ему.");return true;
            }
            if(kind==LightForestPoint2D.Kind.ShrineA || kind==LightForestPoint2D.Kind.ShrineB){
                int required=kind==LightForestPoint2D.Kind.ShrineA?1:2;
                if(point.Read){Speak("ГЕРОЙ",null,"Этот знак уже горит. Нужно проверить второй механизм.");return true;}
                if(!GuardPairsDefeated(required)){Speak("ГЕРОЙ",null,"Сначала нужно обезопасить этот участок тропы. За спиной ещё есть разбойники.");return true;}
                point.Read=true;DungeonScore2D.Play(DungeonScore2D.Effect.Rune);Sigils++;if(point.signal)point.signal.color=new Color(.4f,.94f,.86f);Note("Рунический механизм "+Sigils+" / 2 активирован.");
                Speak("РУИНЫ",()=>{if(Sigils==2 && !gate.Open && gate.Begin())gateWasMoving=true;},Sigils==1?"Камень тёплый. От прикосновения голубой свет проходит по старым насечкам. У ворот загорается один знак; второй пока остаётся тёмным.":"Второй знак вспыхивает. Из руин доносится скрежет: старая решётка начинает подниматься.");return true;
            }
            if(kind==LightForestPoint2D.Kind.Kyle){
                if(ClearedWaves<3){Speak("ГЕРОЙ",null,"Разбойники ещё рядом. Пока они здесь, спокойно поговорить не получится.");return true;}
                if(CampaignChoices2D.Kyle!=CampaignChoices2D.KyleFate.Unresolved){Speak("ГЕРОЙ",null,CampaignChoices2D.Kyle==CampaignChoices2D.KyleFate.Spared?"Кайл остаётся под деревом. Я уже узнал всё, что мог. Дальше — болота и дорога к Бронну.":"Решение уже принято. Теперь нужно идти дальше.");return true;}
                Speak("КАЙЛ",()=>Choosing=true,
                    "Нет... Ты?! Откуда ты здесь? Прошу, не подходи. Разбойники забрали всё и бросили меня здесь.",
                    "Я знаю, о чём ты спросишь. Мы с Бронном помогли им. Лорд обещал золото... Мы открыли ворота и начертили знаки. Он сказал, что чудовище всё равно уничтожит деревню.",
                    "Людей увели в замок живыми. Лорду нужны пленные для ритуала. Бронн забрал нашу долю и ушёл через болота к тёмному лесу.",
                    "Мы выросли рядом. Ты доверял мне. А я... Я продал тех, кто ждал нас дома.",
                    "Я не прошу оправдания. Решай сам: убей меня или оставь здесь. Мне уже нечего сказать в свою защиту.");return true;
            }
            if(kind==LightForestPoint2D.Kind.Exit){
                if(CampaignChoices2D.Kyle==CampaignChoices2D.KyleFate.Unresolved || game.LivingEnemies!=0 || !gate.Open){Speak("ГЕРОЙ",null,"Я ещё не узнал правду. Нужно пройти руины и поговорить с Кайлом у ивы.");return true;}
                Complete=true;HeroJournal290.Complete(2);Freeze();Debug.Log("DUNGEO_LIGHT_CHAPTER_THREE_COMPLETE fate="+CampaignChoices2D.Kyle+" helped="+CampaignChoices2D.KyleHelped);return true;
            }
            if(point.Read){Speak("ГЕРОЙ",null,"Я уже осмотрел это место и забрал всё полезное.");return true;}
            point.Read=true;string text;
            if(kind==LightForestPoint2D.Kind.Spring){DungeonScore2D.Play(DungeonScore2D.Effect.Water);SpringUsed=true;int heal=game.Hero.Data.Rest();bool potion=game.Hero.Data.AddPotion();text="Вода в источнике чистая. У края оставлены бинты и запечатанный пузырёк. Перевязка: +"+heal+" HP."+(potion?" Взято одно зелье.":" Для зелья нет места.");}
            else if(kind==LightForestPoint2D.Kind.Cache){DungeonScore2D.Play(DungeonScore2D.Effect.Satchel);CacheUsed=true;int before=game.Hero.Data.Stats.Potions;game.Hero.Data.AddPotion();text="Кто-то спрятал дорожные припасы под плащом. Взять можно только то, что поможет живым. Зелий найдено: "+(game.Hero.Data.Stats.Potions-before)+".";}
            else if(kind==LightForestPoint2D.Kind.Note){DungeonScore2D.Play(DungeonScore2D.Effect.Paper);text="На промокшем листе осталось: «Бронн. Доставку людей подтвердить у чёрного входа. Кайла не ждать». Тот, кого я считал знакомым, знал о пленниках. Но, похоже, его тоже предали.";}
            else text="На примятой траве кровь и два разных следа. Один человек часто останавливался и опирался на дерево. Его тащили сюда, а потом бросили. Рядом отпечатки сапог разбойников.";
            Note(point.caption+"\n"+text);Speak("ГЕРОЙ",null,text);return true;
        }
        public bool ResolveKyle(bool spare){
            if(!Choosing || CampaignChoices2D.Kyle!=CampaignChoices2D.KyleFate.Unresolved || game.State!=Dungeo2DGame.GameState.Playing)return false;
            bool help=spare && Herbs>=RequiredHerbs;if(!CampaignChoices2D.DecideKyle(spare,help))return false;Choosing=false;
            var point=Array.Find(Points,p=>p.kind==LightForestPoint2D.Kind.Kyle);if(point)point.Read=true;
            if(help)Herbs-=RequiredHerbs;
            if(spare){
                Note(help?"Кайл пощажён. Травы использованы для перевязки.":"Кайл пощажён. Он рассказал об уязвимости Бронна.");
                Speak("КАЙЛ",null,help?"Ты... решил помочь? После всего, что я сделал? Я не заслужил этого. Но спасибо за шанс ещё раз поступить по-человечески.":"Ты убираешь меч? Постой... Не уходи так. Я должен сказать ещё кое-что.","Бронн опасен. Он любит тяжёлый удар сверху. После промаха ему нужно время, чтобы выдернуть клинок и восстановить стойку. Не встречай удар — отойди и бей в эту паузу.","Через болота есть дорога к воротам замка. Найди наших людей. Если мне удастся подняться, я попробую помочь тем, кто ещё остался в лесу.");
            }else{
                game.Hero.Data.AddPotion();game.Hero.Data.AddPotion();Freeze();
                Note("Кайл убит. Сведения о слабости Бронна не получены.");FinishKyleDefeat();
            }
            Debug.Log("DUNGEO_LIGHT_KYLE_DECISION fate="+CampaignChoices2D.Kyle+" helped="+help+" weakness="+CampaignChoices2D.BronnWeaknessKnown);return true;
        }
        void FinishKyleDefeat(){
            if(kyleAnimation && kyleAnimation.Play(game.Hero,ShowKyleOutcome))return;
            if(kyleArtwork)kyleArtwork.color=new Color(.4f,.42f,.4f);ShowKyleOutcome();
        }
        void ShowKyleOutcome(){Speak("ГЕРОЙ",null,"За предательство не бывает лёгких слов. Решение принято.","Я забрал оставшиеся припасы Кайла. Впереди болота — нужно продолжать путь.");
        }
        public void AutomaticInput(out float move,out bool jump,out bool attack,out bool potion){
            float x=game.Hero.transform.position.x;move=1;jump=false;attack=false;potion=game.Hero.Data.Stats.Health<65;
            foreach(var enemy in game.Enemies)if(enemy.Alive && CanFight(enemy) && Mathf.Abs(enemy.transform.position.x-x)<3.5f){float dx=enemy.transform.position.x-x;move=Mathf.Abs(dx)<1.4f?Mathf.Sign(dx)*.015f:Mathf.Sign(dx);attack=Mathf.Abs(dx)<1.6f;return;}
            foreach(var point in Points)if(!point.Read && point.kind!=LightForestPoint2D.Kind.Exit && Mathf.Abs(point.transform.position.x-x)<1.3f){
                float dx=point.transform.position.x-x;move=Mathf.Abs(dx)<.2f?0:Mathf.Sign(dx);
                if(Mathf.Abs(point.transform.position.y-(game.Hero.transform.position.y+.65f))>1.05f && game.Hero.Grounded)jump=true;
                return;
            }
            if(!gate.Open && x>88.5f)move=0;
            foreach(float obstacle in new[]{12f,35f,LightForestCrossing340.West,LightForestCrossing340.First+LightForestCrossing340.StoneWidth/2,LightForestCrossing340.Second+LightForestCrossing340.StoneWidth/2,67f,103f,107f,120f})if(obstacle-x>0 && obstacle-x<2f && move>.1f && game.Hero.Grounded)jump=true;
        }
        void LateUpdate(){if(!initialized || !Camera.main)return;var follow=Camera.main.GetComponent<SideCamera2D>();if(follow)follow.height=Mathf.Lerp(follow.height,(DialogueOpen||Choosing||FateAnimationPlaying)?1.15f:2.3f,1-Mathf.Exp(-Time.unscaledDeltaTime*8));}
        void Styles(){if(title!=null)return;var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");title=new GUIStyle{font=font,fontSize=35,fontStyle=FontStyle.Bold,wordWrap=true,normal={textColor=Color.white}};heading=new GUIStyle(title){fontSize=21,normal={textColor=Gold}};body=new GUIStyle(title){fontSize=21,fontStyle=FontStyle.Normal};small=new GUIStyle(body){fontSize=15,normal={textColor=Muted}};button=new GUIStyle(GUI.skin.button){font=font,fontSize=18,wordWrap=true};}
        static void Panel(Rect rect,Color color){GUI.color=color;GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=Color.white;}
        public void DrawGUI(){
            if(!initialized)return;Styles();float scale=Mathf.Min(Screen.width/1280f,Screen.height/800f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-800*scale)/2,0),Quaternion.identity,Vector3.one*scale);
            Panel(new Rect(0,0,1280,102),Ink);GUI.Label(new Rect(28,16,850,32),"СВЕТЛЫЙ ЛЕС / ГЛАВА III",heading);GUI.Label(new Rect(28,53,850,44),Objective,small);
            if(game.State==Dungeo2DGame.GameState.Error){Menu("ОШИБКА C++","Не удалось запустить боевой модуль.");return;}
            
            if(game.State==Dungeo2DGame.GameState.Paused){Menu("ПАУЗА","Светлый лес ждёт вашего возвращения.");return;}if(game.State==Dungeo2DGame.GameState.Lost){Menu("ГЕРОЙ ПАЛ","Используйте источник, тайник и зелья. Через ручей прыгайте по камням.");return;}
            if(Complete)return;
            if(JournalOpen){Panel(new Rect(65,135,1150,595),Ink);GUI.Label(new Rect(95,160,870,35),"ДНЕВНИК / СВЕТЛЫЙ ЛЕС",heading);if(GUI.Button(new Rect(940,155,235,36),"Закрыть [Tab]",button))ToggleJournal();scroll=GUI.BeginScrollView(new Rect(90,215,1095,485),scroll,new Rect(0,0,1060,Mathf.Max(470,journal.Count*110)));float y=0;foreach(var entry in journal){GUI.Label(new Rect(10,y,1030,100),entry,small);y+=110;}if(journal.Count==0)GUI.Label(new Rect(10,10,1030,80),"Осматривайте следы, источник, руины и записки клавишей E.",body);GUI.EndScrollView();return;}
            if(Choosing){Panel(new Rect(24,558,1232,186),Ink);GUI.Label(new Rect(53,576,1130,30),"КАК ПОСТУПИТЬ С КАЙЛОМ?",heading);GUI.Label(new Rect(53,615,1130,50),Herbs>=RequiredHerbs?"У вас достаточно трав, чтобы перевязать его. Решение останется с вами дальше.":"Выслушать его и отпустить — или закончить месть здесь?",body);if(GUI.Button(new Rect(53,677,555,49),Herbs>=RequiredHerbs?"Пощадить и перевязать [1]":"Пощадить [1]",button))ResolveKyle(true);if(GUI.Button(new Rect(640,677,555,49),"Добить [2]",button))ResolveKyle(false);return;}
            if(DialogueOpen){Panel(new Rect(24,558,1232,186),Ink);Panel(new Rect(24,558,4,186),Gold);GUI.Label(new Rect(53,576,1130,30),speaker,heading);GUI.Label(new Rect(53,615,1130,87),CurrentText,body);GUI.Label(new Rect(53,714,760,25),(page+1)+" / "+pages.Length+" · E / Enter / Space — дальше",small);if(GUI.Button(new Rect(1032,707,190,32),"Дальше →",button))AdvanceDialogue();return;}
            if(FateAnimationPlaying)return;
            if(gate.Moving){Panel(new Rect(28,680,930,48),Ink);GUI.Label(new Rect(48,693,880,32),"Знаки горят. Решётка поднимается…",heading);}else if(nearby)InteractionPrompt2D.Draw(nearby.caption,nearby.Read);
            
        }
        void Menu(string label,string text){Panel(new Rect(0,102,1280,648),Ink);GUI.Label(new Rect(120,270,1040,60),label,title);GUI.Label(new Rect(120,350,1040,100),text,body);bool paused=game.State==Dungeo2DGame.GameState.Paused;if(GUI.Button(new Rect(120,490,370,52),paused?"Продолжить [Esc]":"Начать заново",button)){if(paused)game.TogglePause();else game.Restart();}}
    }
}
