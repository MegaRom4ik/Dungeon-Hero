using System.Collections.Generic;
using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class SwampChapter2D : MonoBehaviour {
        public IReadOnlyList<string> JournalNotes=>notes;
        public RunicGate2D gate;
        public bool Automated {get;set;}
        public bool Complete {get;private set;}
        public bool DialogueOpen=>dialogue!=null;
        SwampPoint2D ferrymanChoice;
        public bool FerrymanChoiceOpen=>ferrymanChoice;
        public bool Blocking=>FerrymanChoiceOpen || dialogue!=null || journalOpen || Complete || gate.Moving;
        public int Bells {get;private set;}
        public bool ReadyToLeave=>game&&Bells==3&&game.LivingEnemies==0&&gate.Open;
        public int ClearedWaves {get{int count=0;for(int i=0;i<Mathf.Min(5,game.Enemies.Length/2);i++)if(!game.Enemies[i*2].Alive && !game.Enemies[i*2+1].Alive)count++;return count;}}
        public string Objective=>Complete?"Переправа ведёт к замку.":Bells<3?"Продвигайтесь по топи, побеждайте дозоры и звоните в колокола.":"Каменная дамба открыта. Доберитесь до переправы.";
        Dungeo2DGame game;SwampPoint2D[] points;SwampPoint2D nearby;string[] dialogue;string speaker;int page,engaged,reported;bool initialized,journalOpen,gateMoving;float autoAdvance;
        static readonly float[] WaveStarts={14,48,82,126,168};
        readonly List<string> notes=new List<string>();Vector2 scroll;GUIStyle title,head,body,small,button;
        static readonly Color Gold=new Color(.95f,.72f,.38f),Ink=new Color(.025f,.055f,.055f,.97f),Muted=new Color(.76f,.83f,.8f);
        void Start(){game=GetComponent<Dungeo2DGame>();points=FindObjectsByType<SwampPoint2D>(FindObjectsSortMode.None);initialized=true;CampaignChoices2D.ResetFerryman();foreach(var point in points)if(point.kind==SwampPoint2D.Kind.Rescue)point.caption="Дать зелье раненому лодочнику";game.Begin();Speak("ГЕРОЙ","За лесом лежит затопленная деревня. Бронн прошёл по старой дамбе, но теперь здесь охотятся существа из топи.","Три колокола держат запор дамбы. Очистите дорогу и приведите их в действие — вдалеке видна колокольня Звонаря.","Осматривайте припасы и колокола клавишей E. До тайника на камнях можно добраться прыжками. Возле лодки остался живой перевозчик.");}
        void Freeze(){game.Hero.SetInteractionBlocked(true);foreach(var enemy in game.Enemies)enemy.SetSimulation(false);}
        void Resume(){if(Blocking||game.State!=Dungeo2DGame.GameState.Playing)return;game.Hero.SetInteractionBlocked(false);foreach(var enemy in game.Enemies)enemy.SetSimulation(CanFight(enemy));}
        void Speak(string who,params string[] text){speaker=who;dialogue=text;page=0;autoAdvance=Time.unscaledTime+.55f;Freeze();}
        public void AdvanceDialogue(){if(dialogue==null)return;if(++page>=dialogue.Length){dialogue=null;Resume();}else autoAdvance=Time.unscaledTime+.55f;}
        void FinishChapter(){if(Complete||!ReadyToLeave)return;Complete=true;HeroJournal290.Complete(3);Freeze();Debug.Log("DUNGEO_SWAMP_CHAPTER_FOUR_COMPLETE bells="+Bells);}
        public bool CanFight(EnemyGuard2D enemy){int index=System.Array.IndexOf(game.Enemies,enemy);return index>=0&&index/2<engaged&&!Complete;}
        public void InteractNearby(){if(nearby)Interact(nearby);}
        public bool Interact(SwampPoint2D point){if(!initialized||!point||Blocking||!game.Running||!point.Near(game.Hero))return false;
            if(point.kind==SwampPoint2D.Kind.Exit){if(!ReadyToLeave){Speak("ПУТЕШЕСТВЕННИК","Безопасная переправа ещё закрыта. Нужно утихомирить три колокола и одолеть стражей.");return true;}FinishChapter();return true;}
            if(point.kind==SwampPoint2D.Kind.Bell){int required=point.transform.position.x<80?1:point.transform.position.x<158?3:5;if(!GuardPairsDefeated(required)){Speak("ТОПЬ","Колокол прикрыт сторожами. Сначала очистите этот участок.");return true;}if(point.Used){Speak("ПУТЕШЕСТВЕННИК","Этот колокол уже прозвучал.");return true;}point.Used=true;DungeonScore2D.RingBell(Bells,true);Bells++;if(point.signal)point.signal.color=new Color(.5f,.95f,.78f);notes.Add("Сигнальный колокол " + Bells + " / 3 отключён.");Speak("ТОПЬ",Bells<3?"Глухой звон тонет в тумане. Где-то впереди отвечают птицы.":"Третий колокол замолкает. Каменная дамба начинает подниматься.");if(Bells==3)gateMoving=gate.Begin();return true;}
            if(point.kind==SwampPoint2D.Kind.Rescue){if(point.Used)Speak("ПЕРЕВОЗЧИК","Спасибо за зелье. Мне уже легче. Я останусь здесь и пережду опасность.");else {ferrymanChoice=point;Freeze();}return true;}
            if(point.Used){Speak("ПУТЕШЕСТВЕННИК","Здесь больше нечего взять.");return true;}point.Used=true;string text;
            if(point.kind==SwampPoint2D.Kind.Cache){DungeonScore2D.Play(DungeonScore2D.Effect.Crate);int before=game.Hero.Data.Stats.Potions;game.Hero.Data.AddPotion();text="В смоляном ящике найдено зелий: "+(game.Hero.Data.Stats.Potions-before)+".";}
            else if(point.kind==SwampPoint2D.Kind.Note){DungeonScore2D.Play(DungeonScore2D.Effect.Paper);text="Записка дозорного: «Вдовий звонарь собирает пленных у дамбы. Три сигнала — и переправа закрыта»";}
            else text="В воде видны следы телеги, ведущие к каменной дамбе.";
            notes.Add(point.caption+"\n"+text);Speak("ПУТЕШЕСТВЕННИК",text);return true;
        }
        void Update(){if(HeroJournal290.BlockInput||game&&game.Arriving)return;if(!initialized||game.State!=Dungeo2DGame.GameState.Playing)return;if(FerrymanChoiceOpen){if(!Automated){if(Input.GetKeyDown(KeyCode.Alpha1))GiveFerrymanPotion();else if(Input.GetKeyDown(KeyCode.Alpha2))LeaveFerryman();}return;}if(dialogue!=null){if((Automated&&Time.unscaledTime>=autoAdvance)||(!Automated&&(Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space)))){AdvanceDialogue();}return;}if(!Automated&&Input.GetKeyDown(KeyCode.Tab)){journalOpen=!journalOpen;if(journalOpen)Freeze();else Resume();return;}if(journalOpen||Complete)return;if(gateMoving&&gate.Moving)return;if(gateMoving){gateMoving=false;Resume();}
            float x=game.Hero.transform.position.x;if(x>=213f&&ReadyToLeave){FinishChapter();return;}foreach(float hazard in new[]{31f,68f,112f,149f,188f})if(Mathf.Abs(x-hazard)<.22f&&game.Hero.transform.position.y<.05f){game.Hero.Trap(hazard);game.Hero.Body.position=new Vector2(hazard-1.3f,-.052f);game.Hero.transform.position=new Vector3(hazard-1.3f,-.052f,0);game.Hero.Body.linearVelocity=Vector2.zero;Speak("ПУТЕШЕСТВЕННИК","Под водой скрывалась яма с кольями. Потеряно 15 здоровья. Прыгайте через тёмные участки тропы.");return;}
            if(engaged<WaveStarts.Length && x>WaveStarts[engaged]){
                StartWave(engaged+1);
                return;
            }
            if(ClearedWaves>reported){reported=ClearedWaves;Speak("ПУТЕШЕСТВЕННИК",reported==5?"Впереди показалась каменная дамба. Осталось обезопасить выход.":"Дозор пал. Туман разносит звон дальше по трясине; продолжайте осторожно.");return;}
            nearby=null;float distance=float.MaxValue;foreach(var p in points)if(p.Near(game.Hero)){float d=Mathf.Abs(p.transform.position.x-x);if(d<distance){distance=d;nearby=p;}}if(Automated&&nearby&&!nearby.Used)Interact(nearby);else if(!Automated&&nearby&&Input.GetKeyDown(KeyCode.E))Interact(nearby);
        }
        public bool GiveFerrymanPotion(){if(!ferrymanChoice||game.State!=Dungeo2DGame.GameState.Playing)return false;var point=ferrymanChoice;ferrymanChoice=null;if(!game.Hero.Data.GivePotion()){Speak("ГЕРОЙ","У меня не осталось зелий. Поищу припасы — если найду, вернусь к тебе.");return false;}point.Used=true;point.caption="Поговорить с лодочником";CampaignChoices2D.HelpFerryman();notes.Add("У старой лодки я отдал раненому перевозчику одно своё зелье. Он остался отдыхать у берега.");Speak("ПЕРЕВОЗЧИК","Спасибо… Боль отпускает. Думал, так и останусь здесь один. Ты спас меня.");return true;}
        public bool LeaveFerryman(){if(!ferrymanChoice||game.State!=Dungeo2DGame.GameState.Playing)return false;ferrymanChoice=null;Speak("ГЕРОЙ","Пока не могу отдать зелье. Я ещё могу вернуться.");return true;}
        bool GuardPairsDefeated(int count){
            for(int i=0;i<count*2;i++)if(game.Enemies[i].Alive)return false;
            return true;
        }
        void StartWave(int wave){engaged=wave;Debug.Log("DUNGEO_SWAMP_WAVE_STARTED "+wave);Speak("ГЕРОЙ",wave==1?"Камыш шевелится... Хищники бросаются вперёд. Отойдите во время подготовки и атакуйте после рывка.":wave==5?"Два утопленника охраняют дамбу. Отступите от замаха якорем и бейте во время долгого восстановления.":"В руинах слышны цепи. Утопленники бьют далеко, но медленно. Хищники охотятся рядом — не подпускайте обоих сразу.");}
        public void AutomaticInput(out float move,out bool jump,out bool attack,out bool potion){float x=game.Hero.transform.position.x;move=1;jump=false;attack=false;potion=game.Hero.Data.Stats.Health<65;foreach(var e in game.Enemies)if(e.Alive&&CanFight(e)&&Mathf.Abs(e.transform.position.x-x)<3.5f){float dx=e.transform.position.x-x;move=Mathf.Abs(dx)<1.35f?Mathf.Sign(dx)*.015f:Mathf.Sign(dx);attack=Mathf.Abs(dx)<1.55f;return;}foreach(var p in points)if(!p.Used&&Mathf.Abs(p.transform.position.x-x)<1.3f){float dx=p.transform.position.x-x;move=Mathf.Abs(dx)<.2f?0:Mathf.Sign(dx);if(Mathf.Abs(p.transform.position.y-(game.Hero.transform.position.y+.65f))>.9f&&game.Hero.Grounded)jump=true;return;}foreach(float obstacle in new[]{10f,31f,52f,68f,90f,99f,101f,112f,134f,149f,174f,188f})if(obstacle-x>0&&obstacle-x<1.7f&&game.Hero.Grounded)jump=true;}
        void LateUpdate(){if(!initialized||!Camera.main)return;var c=Camera.main.GetComponent<SideCamera2D>();if(c)c.height=Mathf.Lerp(c.height,2.15f,1-Mathf.Exp(-Time.unscaledDeltaTime*5));}
        void Styles(){if(title!=null)return;var f=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");title=new GUIStyle{font=f,fontSize=34,fontStyle=FontStyle.Bold,wordWrap=true,normal={textColor=Color.white}};head=new GUIStyle(title){fontSize=21,normal={textColor=Gold}};body=new GUIStyle(title){fontSize=20,fontStyle=FontStyle.Normal};small=new GUIStyle(body){fontSize=15,normal={textColor=Muted}};button=new GUIStyle(GUI.skin.button){font=f,fontSize=18,wordWrap=true};}
        static void Panel(Rect r,Color c){GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
        public void DrawGUI(){if(!initialized)return;Styles();float scale=Mathf.Min(Screen.width/1280f,Screen.height/800f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-800*scale)/2,0),Quaternion.identity,Vector3.one*scale);Panel(new Rect(0,0,1280,102),Ink);GUI.Label(new Rect(28,14,850,35),"ЧЕРНОТОПЬЕ / ГЛАВА IV",head);GUI.Label(new Rect(28,55,850,32),Objective,small);if(game.State==Dungeo2DGame.GameState.Error){Panel(new Rect(0,102,1280,648),Ink);GUI.Label(new Rect(110,275,1060,60),"ОШИБКА C++",title);GUI.Label(new Rect(110,350,1060,70),"Боевой модуль не запустился. Проверьте настройки сборки проекта.",body);return;}
            if(game.State==Dungeo2DGame.GameState.Paused||game.State==Dungeo2DGame.GameState.Lost){Panel(new Rect(0,102,1280,648),Ink);GUI.Label(new Rect(110,270,1060,60),game.State==Dungeo2DGame.GameState.Paused?"ПАУЗА":"ГЕРОЙ ПАЛ",title);GUI.Label(new Rect(110,350,1060,70),"В болотах колокола предупреждают врагов.",body);if(GUI.Button(new Rect(110,490,380,52),game.State==Dungeo2DGame.GameState.Paused?"Продолжить [Esc]":"Начать заново",button)){if(game.State==Dungeo2DGame.GameState.Paused)game.TogglePause();else game.Restart();}return;}
            if(Complete)return;
            if(journalOpen){Panel(new Rect(65,135,1150,595),Ink);GUI.Label(new Rect(95,160,870,35),"ДНЕВНИК / ЧЕРНОТОПЬЕ",head);if(GUI.Button(new Rect(940,155,235,36),"Закрыть [Tab]",button)){journalOpen=false;Resume();}scroll=GUI.BeginScrollView(new Rect(90,215,1095,485),scroll,new Rect(0,0,1060,Mathf.Max(470,notes.Count*100)));float y=0;foreach(var n in notes){GUI.Label(new Rect(10,y,1030,90),n,small);y+=100;}if(notes.Count==0)GUI.Label(new Rect(10,10,1030,80),"Здесь будут записи и найденные сведения.",body);GUI.EndScrollView();return;}
            if(FerrymanChoiceOpen){Panel(new Rect(24,540,1232,204),Ink);GUI.Label(new Rect(53,558,1130,30),"РАНЕНЫЙ ЛОДОЧНИК",head);GUI.Label(new Rect(53,602,1130,62),"Его лихорадит. Можно отдать одно зелье из своих припасов или уйти и вернуться позже.",body);if(GUI.Button(new Rect(53,687,540,40),"[1] Дать зелье (−1) · в запасе "+game.Hero.Data.Stats.Potions,button))GiveFerrymanPotion();if(GUI.Button(new Rect(620,687,570,40),"[2] Пока не отдавать",button))LeaveFerryman();return;}
            if(dialogue!=null){Panel(new Rect(24,558,1232,186),Ink);GUI.Label(new Rect(53,576,1130,30),speaker,head);GUI.Label(new Rect(53,615,1130,84),dialogue[page],body);GUI.Label(new Rect(53,714,760,25),(page+1)+" / "+dialogue.Length+" · E / Enter — дальше",small);if(GUI.Button(new Rect(1030,707,190,32),"Дальше →",button)){AdvanceDialogue();}return;}if(nearby)InteractionPrompt2D.Draw(nearby.caption);
            }
    }
}
