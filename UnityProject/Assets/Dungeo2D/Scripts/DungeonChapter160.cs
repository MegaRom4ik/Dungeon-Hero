using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed partial class DungeonChapter160 : MonoBehaviour {
        public const int GateOpenSeconds = 5;
        public IReadOnlyList<string> JournalNotes=>journal;
        public DungeonGate160[] gates;public Transform carriedStone;
        public DungeonMechanism160[] Points {get;private set;}
        public readonly bool[] Solved=new bool[5];public readonly bool[] Valves=new bool[3];public readonly int[] Dials=new int[3];
        readonly DungeonBellSequence160 melody=new DungeonBellSequence160();public int Bells=>melody.Count;public int Falls {get;private set;}public int Checkpoint {get;private set;}
        public bool Carrying {get;private set;}public bool WeightPlaced {get;private set;}public bool SecretFound {get;private set;}public bool Complete {get;private set;}
        public bool Blocking=>Complete||journalOpen||speakerAtCell;public bool Automated {get;set;}
        public float TimerRemaining=>Mathf.Max(0,timedUntil-Time.time);public int SolvedCount=>Solved.Count(s=>s);
        Dungeo2DGame game;DungeonMechanism160 nearby;float timedUntil=-1,plateUntil=-1,noticeUntil,journalAt;string notice;bool journalOpen;readonly List<string> journal=new List<string>();Vector2 scroll;
        static readonly float[] saves={3,42,103,162,211,283,313,346};
        DungeonMechanism160 speakerAtCell;
        bool heroReply;
        GUIStyle head,body,small,button;static readonly Color Gold=new Color(.96f,.77f,.45f),Ink=new Color(.025f,.035f,.05f,.96f);
        void Start(){game=GetComponent<Dungeo2DGame>();Points=FindObjectsByType<DungeonMechanism160>(FindObjectsSortMode.None);CampaignChoices2D.ResetDungeon();game.Begin();InitializeWeight();Say("Пол обрушился. Ищите старый служебный выход: клетки откроются только ключом Редклиффа.");journal.Add("Управление: A/D — движение, Space — прыжок, E — взаимодействие, Tab — записи. Падение возвращает к последнему фонарю без потери здоровья. Решённые загадки сохраняются до перезапуска главы.");}
        void Say(string line){notice=line;noticeUntil=Time.time+7;}
        void Record(string line){journal.Add(line);Say(line);}
        public void Rescue(){
            var hero=game.Hero;
            if(!hero.Alive||Complete)return;
            Falls++;
            ResetWeightAfterFall();
            hero.ReturnToCheckpoint(new Vector2(saves[Checkpoint],-.052f));
            Say("Возврат к контрольному фонарю. Решённые механизмы сохранены.");
        }
        public void AdjustInput(ref float move,ref bool jump,ref bool attack){
            if(WeightAnimating){move=0;jump=attack=false;}
            else if(Carrying){move*=.65f;jump=attack=false;}
        }
        public void AdvancePrisonerDialogue(){
            if(!speakerAtCell||game.State!=Dungeo2DGame.GameState.Playing)return;
            if(!heroReply){
                heroReply=true;
                return;
            }
            speakerAtCell=null;
            game.Hero.SetInteractionBlocked(false);
        }
        public bool Use(DungeonMechanism160 p){if(!p||WeightAnimating||!p.Near(game.Hero)||!game.Running)return false;
            switch(p.kind){
                case DungeonMechanism160.Kind.Clue:if(!p.used){DungeonScore2D.Play(DungeonScore2D.Effect.Tablet);p.used=true;Record(p.text);}else Say(p.text);break;
                case DungeonMechanism160.Kind.Bell:if(Solved[0]){Say("Колокола уже открыли решётку.");break;}DungeonScore2D.RingBell(p.slot);if(melody.Strike(p.slot)){Solved[0]=true;Record("Колокола: верный порядок. Первая решётка открыта.");}else Say("Отзвук колокола · последовательность "+Bells+" / 3");if(p.handle)p.handle.localRotation=Quaternion.Euler(0,0,22);break;
                case DungeonMechanism160.Kind.Valve:if(Solved[1])break;DungeonScore2D.Play(DungeonScore2D.Effect.Valve);Valves[p.slot]=!Valves[p.slot];if(p.handle)p.handle.localRotation=Quaternion.Euler(0,0,Valves[p.slot]?65:0);if(p.lamp)p.lamp.color=Valves[p.slot]?Gold:DungeonMechanism160.ValveLampOff;if(Valves[0]&&!Valves[1]&&Valves[2]){Solved[1]=true;Record("Поток восстановлен. Средний канал закрыт, крайние открыты.");}else Say("Повернули каменный вентиль.");break;
                case DungeonMechanism160.Kind.Timer:DungeonScore2D.Play(DungeonScore2D.Effect.Lever);timedUntil=Time.time+GateOpenSeconds;Say($"Решётка открыта на {GateOpenSeconds} секунд. Прыгайте через ступени!");break;
                case DungeonMechanism160.Kind.Dial:if(Solved[3])break;DungeonScore2D.Play(DungeonScore2D.Effect.Seal);Dials[p.slot]=(Dials[p.slot]+1)%3;p.SetDialPose(Dials[p.slot]);if(p.lamp)p.lamp.color=new[]{new Color(.3f,.6f,.8f),Gold,new Color(.5f,.8f,.6f)}[Dials[p.slot]];if(Dials[0]==1&&Dials[1]==2&&Dials[2]==0){Solved[3]=true;Record("Три печати совпали: луна, солнце, звезда. Открыт проход в нижнюю галерею.");}else Say("Печать "+(p.slot+1)+": "+new[]{"ЗВЕЗДА","ЛУНА","СОЛНЦЕ"}[Dials[p.slot]]);break;
                case DungeonMechanism160.Kind.Weight:
                    if(WeightPlaced||!game.Hero.Grounded)return false;
                    BeginWeightMotion(Carrying?WeightMotion.Drop:WeightMotion.PickUp);
                    break;
                case DungeonMechanism160.Kind.Socket:
                    if(Carrying){
                        if(!game.Hero.Grounded)return false;
                        BeginWeightMotion(WeightMotion.Place);
                    }
                    else Say(WeightPlaced?"Каменный груз удерживает плиту.":"Пустая чаша. Нужен каменный груз из кладовой слева.");
                    break;
                case DungeonMechanism160.Kind.Secret:if(!SecretFound){SecretFound=true;DungeonScore2D.Play(DungeonScore2D.Effect.Satchel);p.used=true;Record("Тайник: план старого стока. Проход ведёт за стены замка, к полю.");}else Say("Тайник уже осмотрен.");break;
                case DungeonMechanism160.Kind.Prisoner:
                    if(!game.Hero.Grounded)return false;
                    speakerAtCell=p;
                    heroReply=false;
                    game.Hero.PlayStoryMotion(0,p.transform.position.x<game.Hero.transform.position.x?-1:1);
                    game.Hero.SetInteractionBlocked(true);
                    break;
                case DungeonMechanism160.Kind.Exit:if(SolvedCount<5){Say("Сначала откройте все пять механизмов служебного выхода.");return false;}DungeonScore2D.Play(DungeonScore2D.Effect.WoodDoor);Complete=true;CampaignChoices2D.CompleteDungeon();HeroJournal290.Complete(7);game.Hero.Tick(0,false,false,false);game.Hero.SetInteractionBlocked(true);Record("Пленные живы, но нужен ключ лорда. Служебный сток выведет на поле — туда ушёл Редклифф.");break;
            }return true;
        }
        void Update(){if(HeroJournal290.BlockInput||game&&game.Arriving)return;if(!game||game.State!=Dungeo2DGame.GameState.Playing||Complete)return;
            if(speakerAtCell){
                if(!Automated&&Input.GetKeyDown(KeyCode.E))AdvancePrisonerDialogue();
                return;
            }
            if(!Automated&&Input.GetKeyDown(KeyCode.Tab)){journalOpen=!journalOpen;game.Hero.SetInteractionBlocked(journalOpen);if(journalOpen)journalAt=Time.time;else {timedUntil+=Time.time-journalAt;plateUntil+=Time.time-journalAt;}}if(journalOpen)return;var hero=game.Hero;float x=hero.transform.position.x;
            for(int i=Checkpoint+1;i<saves.Length;i++)if(x>=saves[i]-.2f&&hero.Grounded){Checkpoint=i;Say("Контрольный фонарь зажжён · "+(i+1)+" / "+saves.Length);}
            if(hero.transform.position.y< -2.7f){Rescue();return;}
            UpdateWeight();
            if(!Solved[2]&&x>178){Solved[2]=true;Record("Успели пройти временную решётку. Обратный ход разблокирован.");}
            if(WeightPlaced&&x>299&&x<301&&hero.Grounded)plateUntil=Time.time+8;
            if(!Solved[4]&&WeightPlaced&&x>310){Solved[4]=true;Record("Обе плиты сработали. Последняя решётка закреплена в открытом положении.");}
            foreach(var gate in gates){bool open=Solved[gate.puzzle]||(gate.puzzle==2&&TimerRemaining>0)||(gate.puzzle==4&&plateUntil>Time.time);if(!open&&gate.Open&&Mathf.Abs(x-gate.transform.position.x)<.9f)open=true;gate.SetOpen(open);}
            nearby=Points.Where(p=>p.Near(hero)&&!(p.used&&p.kind==DungeonMechanism160.Kind.Secret)&&!(WeightPlaced&&p.kind==DungeonMechanism160.Kind.Weight)).OrderBy(p=>Mathf.Abs(p.transform.position.x-x)).FirstOrDefault();if(!Automated&&nearby&&Input.GetKeyDown(KeyCode.E))Use(nearby);
        }
        void Styles(){if(head!=null)return;var f=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");head=new GUIStyle{font=f,fontSize=24,fontStyle=FontStyle.Bold,wordWrap=true,normal={textColor=Gold}};body=new GUIStyle(head){fontSize=19,fontStyle=FontStyle.Normal,normal={textColor=Color.white}};small=new GUIStyle(body){fontSize=15};button=new GUIStyle(GUI.skin.button){font=f,fontSize=18};}
        static void Panel(Rect r){GUI.color=Ink;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
        public void DrawGUI(){if(!game)return;Styles();float s=Mathf.Min(Screen.width/1280f,Screen.height/800f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*s)/2,(Screen.height-800*s)/2,0),Quaternion.identity,Vector3.one*s);Panel(new Rect(0,0,1280,105));GUI.Label(new Rect(28,16,890,34),"ПОДЗЕМЕЛЬЕ / ГЛАВА VIII",head);GUI.Label(new Rect(28,60,875,36),"Найдите служебный выход. Читайте надписи у механизмов.",small);
            if(game.State==Dungeo2DGame.GameState.Error){Panel(new Rect(0,105,1280,645));GUI.Label(new Rect(150,330,1000,80),"Не удалось загрузить C++ модуль. Подробности в журнале Unity.",body);return;}
            if(game.State==Dungeo2DGame.GameState.Paused){Panel(new Rect(160,200,960,400));GUI.Label(new Rect(210,250,800,60),"ПАУЗА",head);if(GUI.Button(new Rect(210,350,400,45),"Продолжить",button))game.TogglePause();return;}
            if(Complete)return;
            if(speakerAtCell){
                Panel(new Rect(24,548,1232,189));
                GUI.DrawTexture(new Rect(24,548,1232,2),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,Gold,0,0);
                GUI.Label(new Rect(48,564,1160,30),heroReply?"ГЕРОЙ":speakerAtCell.speaker,head);
                GUI.Label(new Rect(48,603,1160,65),heroReply?speakerAtCell.reply:speakerAtCell.text,body);
                if(GUI.Button(new Rect(48,682,232,36),heroReply?"Закончить [E]":"Ответить [E]",button))AdvancePrisonerDialogue();
                return;
            }
            if(journalOpen){Panel(new Rect(100,130,1080,590));GUI.Label(new Rect(140,150,950,45),"НАДПИСИ И НАХОДКИ",head);scroll=GUI.BeginScrollView(new Rect(135,210,1010,450),scroll,new Rect(0,0,975,journal.Count*100));for(int i=0;i<journal.Count;i++)GUI.Label(new Rect(10,i*100,940,95),journal[i],body);GUI.EndScrollView();return;}
            if(Time.time<noticeUntil){Panel(new Rect(24,112,1232,75));GUI.Label(new Rect(42,124,1190,64),notice,body);}if(nearby&&!WeightAnimating)InteractionPrompt2D.Draw(nearby.caption);if(TimerRemaining>0&&!Solved[2])GUI.Label(new Rect(1040,205,210,35),TimerRemaining.ToString("0.0")+" сек",head);if(Carrying)GUI.Label(new Rect(28,215,1000,35),"НЕСЁТЕ ГРУЗ · прыжок и атака недоступны",small);
        }
    }
}
