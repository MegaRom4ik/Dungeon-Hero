using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class DarkForestChapter2D : MonoBehaviour {
        public IReadOnlyList<string> JournalNotes=>journal;
        public RunicGate2D gate;
        public MartialBoss2D boss;
        public BoxCollider2D arenaWest,arenaEast;
        public bool Automated {get;set;}
        public bool Complete {get;private set;}
        public bool BossStarted {get;private set;}
        public bool BossDefeated=>boss&&boss.GetComponent<EnemyGuard2D>().Data!=null&&!boss.GetComponent<EnemyGuard2D>().Alive;
        public bool Blocking=>pages!=null||journalOpen||Complete||gate.Moving;
        public bool DialogueOpen=>pages!=null;
        public int Switches {get;private set;}
        public int Relics {get;private set;}
        public int EngagedWaves {get;private set;}
        public int ClearedWaves {get{int n=0;if(guards==null)return 0;for(int i=0;i<5;i++)if(!guards[i*2].Alive&&!guards[i*2+1].Alive)n++;return n;}}
        public string Objective=>Complete?"Ключ и письмо получены. Путь к замку открыт.":BossDefeated?"Заберите ключ и прочитайте письмо у ворот. [E]":BossStarted?"Победите Бронна.":Switches<2?"Идите по следам Бронна. Найдите два механизма старой заставы.":"Открыт путь к замку. Осмотрите лагерь и доберитесь до ворот.";
        Dungeo2DGame game;EnemyGuard2D[] guards;DarkForestPoint2D[] points;DarkForestPoint2D nearby;
        string[] pages;string speaker;int page,reported;Action after;bool initialized,journalOpen,gateWasMoving,bossReported;float nextAuto;
        readonly List<string> journal=new List<string>();Vector2 scroll;GUIStyle title,head,body,small,button;
        static readonly Color Ink=new Color(.035f,.035f,.065f,.97f),Gold=new Color(.93f,.74f,.44f),Muted=new Color(.79f,.8f,.87f);
        void Start(){
            game=GetComponent<Dungeo2DGame>();guards=game.Enemies.Where(e=>!e.Boss).OrderBy(e=>e.transform.position.x).ToArray();points=FindObjectsByType<DarkForestPoint2D>(FindObjectsSortMode.None);
            foreach(var p in points)if((p.kind==DarkForestPoint2D.Kind.Key||p.kind==DarkForestPoint2D.Kind.Letter)&&p.signal)p.signal.enabled=false;
            CampaignChoices2D.ResetBronn();arenaWest.enabled=false;arenaEast.enabled=true;initialized=true;game.Begin();
            Speak("ГЕРОЙ",null,"Топь осталась позади. На сухих ветвях висят обрывки одежды, а в глубине леса видны стены замка. Следы Бронна ещё свежие.","Старая застава закрывает дорогу. Два механизма должны поднять решётку. В провалах туман — ищите камни для переправы и не прыгайте вслепую.",CampaignChoices2D.BronnWeaknessKnown?"Кайл предупредил: после тяжёлого промаха Бронн теряет стойку. Нужно заставить его ударить в пустоту и ответить в эту паузу.":"Я не знаю, как сражается Бронн. Придётся наблюдать за его стойкой и искать момент для ответа.");
        }
        void Freeze(){game.Hero.SetInteractionBlocked(true);foreach(var e in game.Enemies)e.SetSimulation(false);}
        void Resume(){if(Blocking||game.State!=Dungeo2DGame.GameState.Playing)return;game.Hero.SetInteractionBlocked(false);foreach(var e in game.Enemies)e.SetSimulation(CanFight(e));}
        public bool CanFight(EnemyGuard2D e){if(e.Boss)return BossStarted&&!BossDefeated&&!Complete;int i=Array.IndexOf(guards,e);return i>=0&&i/2<EngagedWaves&&!Complete;}
        void Speak(string who,Action done,params string[] text){speaker=who;pages=text;page=0;after=done;nextAuto=Time.unscaledTime+.5f;Freeze();}
        public void AdvanceDialogue(){if(pages==null)return;if(++page<pages.Length){nextAuto=Time.unscaledTime+.5f;return;}pages=null;var done=after;after=null;done?.Invoke();Resume();}
        public void ToggleJournal(){if(DialogueOpen||gate.Moving||Complete)return;journalOpen=!journalOpen;if(journalOpen)Freeze();else Resume();}
        void Wave(int number){EngagedWaves=number;Speak("ГЕРОЙ",null,number%2==1?"Терновые духи двигаются между стволами. Они бросаются вперёд, но не могут сразу повторить рывок.":"У старой стены стоят каменные стражи. Не принимайте удар плитой — отойдите и бейте после замаха.");}
        void Update(){if(HeroJournal290.BlockInput||game&&game.Arriving)return;
            if(!initialized||game.State!=Dungeo2DGame.GameState.Playing)return;
            if(DialogueOpen){if(Automated?Time.unscaledTime>=nextAuto:Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space))AdvanceDialogue();return;}
            if(!Automated&&Input.GetKeyDown(KeyCode.Tab)){ToggleJournal();return;}if(journalOpen||Complete)return;
            if(gate.Moving){gateWasMoving=true;return;}if(gateWasMoving){gateWasMoving=false;Resume();}
            float x=game.Hero.transform.position.x;
            if(RescueFromCrossing(StoneCrossing2D.DarkForestWest,x)||RescueFromCrossing(StoneCrossing2D.DarkForestEast,x))return;
            foreach(float trap in new[]{95f,222f})if(Mathf.Abs(x-trap)<.45f&&game.Hero.transform.position.y<.15f){ReturnFromHazard(trap-1.5f,"Под листьями колья. Перепрыгивайте отмеченные провалы.");return;}
            float[] starts={22,70,123,177,232};if(EngagedWaves<5&&x>starts[EngagedWaves]){Wave(EngagedWaves+1);return;}
            if(ClearedWaves>reported){reported=ClearedWaves;Speak("ГЕРОЙ",null,reported==5?"У ворот человек в широкополой шляпе. Бронн. Обратного пути уже нет.":"Тропа очищена. Можно осмотреть припасы и продолжить путь.");return;}
            if(!BossStarted&&x>259){if(ClearedWaves<5||!gate.Open){PlaceHero(257.5f);Speak("ГЕРОЙ",null,"Стражи ещё на тропе. Сначала нужно обезопасить путь и открыть заставу.");return;}BeginBoss();return;}
            if(BossStarted&&BossDefeated&&!bossReported){bossReported=true;CampaignChoices2D.DefeatBronn();foreach(var p in points)if((p.kind==DarkForestPoint2D.Kind.Key||p.kind==DarkForestPoint2D.Kind.Letter)&&p.signal)p.signal.enabled=true;arenaWest.enabled=false;arenaEast.enabled=false;Speak("ГЕРОЙ",null,"Бронн повержен. У него ключ от замка и запечатанное письмо. Нужно узнать, кто отдал приказ.");return;}
            nearby=null;float closest=float.MaxValue;foreach(var p in points)if(PointAvailable(p)&&p.Near(game.Hero)&&(!p.Read||p.kind==DarkForestPoint2D.Kind.Exit)){float distance=Mathf.Abs(p.transform.position.x-x);if(distance<closest){nearby=p;closest=distance;}}
            if(nearby&&(Automated||Input.GetKeyDown(KeyCode.E)))Interact(nearby);
        }
        void PlaceHero(float x){game.Hero.Body.position=new Vector2(x,-.052f);game.Hero.transform.position=new Vector3(x,-.052f,0);game.Hero.Body.linearVelocity=Vector2.zero;}
        bool RescueFromCrossing(StoneCrossing2D crossing,float x){
            if(!crossing.ContainsFall(x,game.Hero.transform.position.y))return false;
            ReturnFromHazard(crossing.West-1.5f,"Я выбрался из провала, потеряв 15 здоровья. Переправу нужно проходить прыжками по камням.");
            return true;
        }
        void ReturnFromHazard(float x,string text){game.Hero.Trap(x);PlaceHero(x);if(game.Hero.Alive)Speak("ГЕРОЙ",null,text);}
        void BeginBoss(){
            BossStarted=true;PlaceHero(263);arenaWest.enabled=true;arenaEast.enabled=true;
            Speak("БРОНН",()=>boss.Activate(),"Кого я вижу! Наш доблестный герой! Похоже, Кайл оказался слишком слаб, раз пропустил тебя. Что ж, вся награда достанется мне одному!","Ты продал людей, с которыми вырос. Ради кучки грязных монет? — бросает герой.","Мне нет дела до них! Лорд щедро платит — я выполняю работу. Твои близкие ждут своей участи в подземелье. Защищайся!");
        }
        public bool PointAvailable(DarkForestPoint2D p){
            if(!p)return false;
            if((p.kind==DarkForestPoint2D.Kind.Key||p.kind==DarkForestPoint2D.Kind.Letter)&&!BossDefeated)return false;
            return !(p.kind==DarkForestPoint2D.Kind.Exit&&BossStarted&&!BossDefeated);
        }
        public bool Interact(DarkForestPoint2D p){
            if(!PointAvailable(p)||Blocking||!game.Running||!p.Near(game.Hero)||p.Read)return false;
            if(p.kind==DarkForestPoint2D.Kind.Exit){if(!BossDefeated||!CampaignChoices2D.HasCastleKey||!CampaignChoices2D.LordLetterRead){Speak("ГЕРОЙ",null,"Нужно победить Бронна, забрать ключ и прочитать его письмо.");return true;}Complete=true;HeroJournal290.Complete(4);Freeze();Debug.Log("DUNGEO_DARK_FOREST_COMPLETE key=true letter=true");return true;}
            if(p.kind==DarkForestPoint2D.Kind.Switch){int need=p.transform.position.x<130?2:3;if(guards.Take(need*2).Any(guard=>guard.Alive)){Speak("ГЕРОЙ",null,"Стражи слишком близко. Сначала очистите эту часть леса.");return true;}p.Read=true;DungeonScore2D.Play(DungeonScore2D.Effect.Lever);Switches++;if(p.signal)p.signal.color=new Color(.76f,.6f,1);journal.Add("Механизм заставы включён: "+Switches+" / 2.");Speak("ЗАСТАВА",()=>{if(Switches==2)gate.Begin();},Switches==1?"Старый механизм поддался. На решётке загорается первый знак.":"Второй знак вспыхивает. Решётка поднимается.");return true;}
            p.Read=true;string text;
            if(p.kind==DarkForestPoint2D.Kind.Relic){DungeonScore2D.Play(DungeonScore2D.Effect.Rune);Relics++;if(p.signal)p.signal.color=new Color(.4f,.35f,.5f,.3f);text="Найден обломок печати старой заставы. Собрано "+Relics+" / 3. Такие знаки наносили на повозки с пленниками.";}
            else if(p.kind==DarkForestPoint2D.Kind.Cache){DungeonScore2D.Play(DungeonScore2D.Effect.Satchel);game.Hero.Data.AddPotion();text="В дорожном тайнике сохранилось зелье. Дальше припасы могут не встретиться.";}
            else if(p.kind==DarkForestPoint2D.Kind.Camp){DungeonScore2D.Play(DungeonScore2D.Effect.Cloth);int heal=game.Hero.Data.Rest();game.Hero.Data.AddPotion();game.Hero.Data.AddPotion();text="У костра ещё тёплые угли. Перевязка: +"+heal+" HP. Взяты запасные зелья."+(Relics==3?" Три печати подтверждают: пленников везли к чёрному входу.":"");}
            else if(p.kind==DarkForestPoint2D.Kind.Key){DungeonScore2D.Play(DungeonScore2D.Effect.Key);CampaignChoices2D.TakeCastleKey();if(p.signal)p.signal.enabled=false;text="Получен ключ от замка. Теперь можно открыть чёрный вход.";}
            else if(p.kind==DarkForestPoint2D.Kind.Letter){DungeonScore2D.Play(DungeonScore2D.Effect.Paper);if(p.signal)p.signal.enabled=false;CampaignChoices2D.ReadLordLetter();Speak("ПИСЬМО ЛОРДА",null,"«Бронн, задача проста. Ослабь защиту деревни и начерти знаки призыва на воротах в полночь. Мой Монстр сделает остальное».","«Жителей доставь к чёрному ходу замка целыми. Награда ждёт. Лорд Редклифф».","Редклифф... Ну держись. Я иду за тобой.");journal.Add("Письмо подтверждает: приказ похитить жителей отдал лорд Редклифф.");return true;}
            else if(p.kind==DarkForestPoint2D.Kind.Note){DungeonScore2D.Play(DungeonScore2D.Effect.Paper);text="На обороте приказа схема заставы: два механизма по разные стороны оврага. Рядом запись: «Бронна ждать у замковых ворот. Пленных вести через чёрный ход».";}
            else text="Глубокие следы сапог и кровь ведут к замку. Впереди два провала: ищите камни и уступы, не пытайтесь перепрыгнуть всё за один раз.";
            journal.Add(p.caption+"\n"+text);Speak("ГЕРОЙ",null,text);return true;
        }
        public void AutomaticInput(out float move,out bool jump,out bool attack,out bool potion){float x=game.Hero.transform.position.x;move=1;jump=false;attack=false;potion=game.Hero.Data.Stats.Health<65;
            foreach(var e in game.Enemies)if(e.Alive&&CanFight(e)&&Mathf.Abs(e.transform.position.x-x)<4){float dx=e.transform.position.x-x;if(e.Boss){move=e.Boss.Vulnerable?Mathf.Sign(dx):Mathf.Abs(dx)<2.7f?-Mathf.Sign(dx):0;attack=e.Boss.Vulnerable&&Mathf.Abs(dx)<1.6f;return;}move=Mathf.Abs(dx)<1.35f?Mathf.Sign(dx)*.015f:Mathf.Sign(dx);attack=Mathf.Abs(dx)<1.6f;return;}
            foreach(var p in points)if(PointAvailable(p)&&!p.Read&&p.kind!=DarkForestPoint2D.Kind.Exit&&Mathf.Abs(p.transform.position.x-x)<1.4f){move=p.transform.position.x>x?1:-1;if(Mathf.Abs(p.transform.position.y-game.Hero.transform.position.y-.65f)>1&&game.Hero.Grounded)jump=true;return;}
            foreach(float obstacle in new[]{14f,39f,54f,StoneCrossing2D.DarkForestWest.First+.85f,StoneCrossing2D.DarkForestWest.Second+.85f,95f,108f,110f,151f,181f,211f,StoneCrossing2D.DarkForestEast.First+.85f,StoneCrossing2D.DarkForestEast.Second+.85f,222f,239f})if(obstacle-x>0&&obstacle-x<1.7f&&game.Hero.Grounded)jump=true;
        }
        void Styles(){if(title!=null)return;var f=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");title=new GUIStyle{font=f,fontSize=34,fontStyle=FontStyle.Bold,wordWrap=true,normal={textColor=Color.white}};head=new GUIStyle(title){fontSize=21,normal={textColor=Gold}};body=new GUIStyle(title){fontSize=20,fontStyle=FontStyle.Normal};small=new GUIStyle(body){fontSize=15,normal={textColor=Muted}};button=new GUIStyle(GUI.skin.button){font=f,fontSize=18,wordWrap=true};}
        static void Panel(Rect r,Color c){GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
        public void DrawGUI(){
            if(!initialized)return;Styles();float scale=Mathf.Min(Screen.width/1280f,Screen.height/800f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-800*scale)/2,0),Quaternion.identity,Vector3.one*scale);
            Panel(new Rect(0,0,1280,102),Ink);GUI.Label(new Rect(28,14,880,32),"ТЁМНЫЙ ЛЕС / ГЛАВА V",head);GUI.Label(new Rect(28,55,880,38),Objective,small);
            if(game.State==Dungeo2DGame.GameState.Error){Overlay("ОШИБКА C++","Не удалось запустить боевой модуль.");return;}
            if(game.State==Dungeo2DGame.GameState.Paused||game.State==Dungeo2DGame.GameState.Lost){Overlay(game.State==Dungeo2DGame.GameState.Paused?"ПАУЗА":"ГЕРОЙ ПАЛ",null);if(GUI.Button(new Rect(110,490,380,52),game.State==Dungeo2DGame.GameState.Paused?"Продолжить [Esc]":"Начать заново",button)){if(game.State==Dungeo2DGame.GameState.Paused)game.TogglePause();else game.Restart();}return;}
            if(Complete)return;
            if(journalOpen){Panel(new Rect(65,135,1150,595),Ink);GUI.Label(new Rect(95,160,870,35),"ДНЕВНИК / ПУТЬ К ЗАМКУ",head);if(GUI.Button(new Rect(940,155,235,36),"Закрыть [Tab]",button))ToggleJournal();scroll=GUI.BeginScrollView(new Rect(90,215,1095,485),scroll,new Rect(0,0,1060,Mathf.Max(470,journal.Count*110)));float y=0;foreach(string note in journal){GUI.Label(new Rect(10,y,1030,100),note,small);y+=110;}if(journal.Count==0)GUI.Label(new Rect(10,10,1030,80),"Осматривайте следы и печати. Подсказки сохраняются здесь.",body);GUI.EndScrollView();return;}
            if(DialogueOpen){Panel(new Rect(24,548,1232,196),Ink);GUI.Label(new Rect(53,566,1130,30),speaker,head);GUI.Label(new Rect(53,607,1130,95),pages[page],body);GUI.Label(new Rect(53,714,760,25),(page+1)+" / "+pages.Length+" · E / Enter — дальше",small);if(GUI.Button(new Rect(1030,707,190,32),"Дальше →",button))AdvanceDialogue();return;}
            
            if(nearby&&PointAvailable(nearby))InteractionPrompt2D.Draw(nearby.caption);
            
        }
        void Overlay(string heading,string text){Panel(new Rect(0,102,1280,648),Ink);GUI.Label(new Rect(110,250,1060,60),heading,title);if(!string.IsNullOrEmpty(text))GUI.Label(new Rect(110,340,1060,130),text,body);}
    }
}
