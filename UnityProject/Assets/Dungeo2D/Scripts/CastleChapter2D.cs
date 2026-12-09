using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class CastleChapter2D : MonoBehaviour {
        public IReadOnlyList<string> JournalNotes=>journal;
        public const int EncounterCount=4;
        public const int SecretDoorAfter=2;
        public const float EmblemDiameter=.98f;
        public CastleDrawbridge2D drawbridge;public CastlePressureGate2D pressureGate;public SpriteRenderer[] dials;public Sprite[] emblemSprites;public Material[] emblemMaterials;public SpriteRenderer secretNiche;
        public bool Automated {get;set;}
        public bool InSecretRoom {get;private set;}
        public bool Complete {get;private set;}
        public bool DialogueOpen=>pages!=null;
        public bool Blocking=>DialogueOpen||journalOpen||Complete;
        public bool SecretFound {get;private set;}
        public bool EscapeOrderRead {get;private set;}
        public bool ThroneRouteReady {get;private set;}
        public int EngagedWaves {get;private set;}
        public int ClearedWaves=>guards==null?0:guards.Count(e=>!e.Alive);
        public HeraldicPuzzle120 Puzzle {get;private set;}=new HeraldicPuzzle120();
        public CastlePoint2D[] Points {get;private set;}
        Dungeo2DGame game;EnemyGuard2D[] guards;CastlePoint2D nearby;SideCamera2D cameraFollow;Vector2 returnPosition;string[] pages;string speaker;int page,reported;bool ready,journalOpen;float roomNoticeUntil;string roomNotice;
        readonly List<string> journal=new List<string>();Vector2 scroll;GUIStyle title,head,body,small,button;
        static readonly Color Ink=new Color(.035f,.045f,.07f,.96f),Gold=new Color(.95f,.76f,.44f);
        static readonly Color[] EmblemColors={new Color(.62f,.67f,.85f),new Color(.85f,.69f,.4f),new Color(.55f,.78f,.65f)};
        void Start(){game=GetComponent<Dungeo2DGame>();guards=game.Enemies;Points=FindObjectsByType<CastlePoint2D>(FindObjectsSortMode.None);cameraFollow=Camera.main.GetComponent<SideCamera2D>();foreach(var p in Points)if(p.kind==CastlePoint2D.Kind.SecretLetter&&p.signal)p.signal.enabled=false;ready=true;CampaignChoices2D.ResetCastle();RefreshDials();game.Begin();
            Speak("ГЕРОЙ","Ключ Бронна подошёл к служебным воротам. Где-то за стенами держат наших людей. Нужно найти проход к внутренним покоям.","На камнях следы повозок. Стража ещё не знает, что я здесь. Во дворе есть нажимная решётка и старый подъёмный мост — ищите, как устроены механизмы.");}
        void Freeze(){game.Hero.SetInteractionBlocked(true);foreach(var e in guards)e.SetSimulation(false);}
        void Resume(){if(Blocking||game.State!=Dungeo2DGame.GameState.Playing)return;game.Hero.SetInteractionBlocked(false);foreach(var e in guards)e.SetSimulation(CanFight(e));}
        public bool CanFight(EnemyGuard2D e){int i=Array.IndexOf(guards,e);return !InSecretRoom&&!Complete&&i>=0&&i<EngagedWaves;}
        void Speak(string who,params string[] text){speaker=who;pages=text;page=0;nearby=null;Freeze();}
        public void AdvanceDialogue(){if(pages==null)return;if(++page<pages.Length)return;pages=null;page=0;Resume();}
        public void ToggleJournal(){if(DialogueOpen||Complete)return;journalOpen=!journalOpen;if(journalOpen)Freeze();else Resume();}
        public bool PointAvailable(CastlePoint2D p){if(!p||p.room!=InSecretRoom)return false;if(p.kind==CastlePoint2D.Kind.SecretLetter)return Puzzle.Solved&&!p.Read;if(p.kind==CastlePoint2D.Kind.SecretDoor)return ClearedWaves>=SecretDoorAfter&&EngagedWaves==ClearedWaves;if(p.kind==CastlePoint2D.Kind.EscapeOrder)return ThroneRouteReady&&!p.Read;if(p.kind==CastlePoint2D.Kind.Exit)return ClearedWaves==EncounterCount&&ThroneRouteReady;return p.kind!=CastlePoint2D.Kind.Reaction&&(!p.Read||p.kind==CastlePoint2D.Kind.Dial||p.kind==CastlePoint2D.Kind.ReturnDoor);}
        public string Caption(CastlePoint2D p)=>p.kind==CastlePoint2D.Kind.Dial?(Puzzle.Solved?"Герб установлен":"Повернуть герб "+(p.slot+1)+": "+HeraldicPuzzle120.Name(Puzzle.Symbol(p.slot))):p.caption;
        public string Objective=>Complete?"Двор пройден. Войдите во внутренние покои.":InSecretRoom?(Puzzle.Solved?(SecretFound?"Тайна раскрыта. Вернитесь во двор через дверь.":"Стенной тайник открыт — осмотрите запись у стола."):"Осмотрите каменную плиту и выставьте три герба в нужном порядке."):ThroneRouteReady?(EscapeOrderRead?"Подойдите к дверям тронного зала.":"Осмотрите караульный приказ перед входом."):EngagedWaves>ClearedWaves?"Победите стражу на этом участке двора.":"Пройдите через двор к внутренним покоям. Осматривайте необычные детали.";
        void Update(){if(HeroJournal290.BlockInput||game&&game.Arriving)return;
            if(!ready||game.State!=Dungeo2DGame.GameState.Playing)return;
            if(DialogueOpen){if(!Automated&&(Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space)))AdvanceDialogue();return;}
            if(!Automated&&Input.GetKeyDown(KeyCode.Tab)){ToggleJournal();return;}if(journalOpen||Complete)return;
            float x=game.Hero.transform.position.x,y=game.Hero.transform.position.y;
            if(!InSecretRoom){
                if((x>152&&x<160&&y< -1.1f)||StoneCrossing2D.CastleCourtyard.ContainsFall(x,y)){game.Hero.Trap(x);Teleport(new Vector2(x<160?149:254,-.052f));if(game.Hero.Alive)Speak("ГЕРОЙ","Камни скользкие. Я выбрался, но потерял здоровье. Нужно подготовить переправу и прыгать с края берега.");return;}
                float[] starts={26,115,223,295};if(EngagedWaves<EncounterCount&&x>starts[EngagedWaves]){EngagedWaves++;Speak("СТРАЖА",EngagedWaves%2==0?"Приказ лорда: никого к темнице не пускать! Закрыть внутренние ворота!":"Чужак во дворе! Держите проход — лорд не должен узнать, что мы его пропустили.");return;}
                if(ClearedWaves>reported){
                    reported=ClearedWaves;
                    if(reported==SecretDoorAfter)journal.Add("На левой стене свежие царапины. За знаменем будто есть дверь...");
                    Resume();
                }
                if(!ThroneRouteReady&&ClearedWaves==EncounterCount&&x>319){ThroneRouteReady=true;Speak("ГЕРОЙ","Стражи больше нет. За дверями слышен голос Редклиффа — он ещё в своих покоях. Нужно войти и потребовать ответов.");return;}
                foreach(var p in Points)if(p.kind==CastlePoint2D.Kind.Reaction&&!p.Read&&Mathf.Abs(p.transform.position.x-x)<3){p.Read=true;journal.Add(p.text);break;}
            }
            nearby=Points.Where(p=>PointAvailable(p)&&p.Near(game.Hero)).OrderByDescending(p=>p.kind==CastlePoint2D.Kind.PuzzleClue)
                .ThenBy(p=>Mathf.Abs(p.transform.position.x-x)).FirstOrDefault();
            if(nearby&&!Automated&&Input.GetKeyDown(KeyCode.E))Interact(nearby);
        }
        public bool Interact(CastlePoint2D p){
            if(!ready||Blocking||!game.Running||!PointAvailable(p)||!p.Near(game.Hero))return false;
            switch(p.kind){
                case CastlePoint2D.Kind.SecretDoor:return EnterRoom();
                case CastlePoint2D.Kind.ReturnDoor:return LeaveRoom();
                case CastlePoint2D.Kind.Dial:
                    if(!Puzzle.Rotate(p.slot))return false;DungeonScore2D.Play(DungeonScore2D.Effect.Seal);RefreshDials();
                    if(Puzzle.Solved){
                        if(secretNiche)secretNiche.color=Color.white;
                        foreach(var pnt in Points)if(pnt.kind==CastlePoint2D.Kind.SecretLetter&&pnt.signal)pnt.signal.enabled=true;
                        roomNotice="Каменная плита сдвинулась. За стеной спрятана запись.";
                        roomNoticeUntil=Time.time+6;
                        journal.Add(roomNotice);
                    }else{
                        roomNotice="Герб "+(p.slot+1)+": "+HeraldicPuzzle120.Name(Puzzle.Symbol(p.slot));
                        roomNoticeUntil=Time.time+3;
                    }
                    return true;
                case CastlePoint2D.Kind.Winch:Speak("ГЕРОЙ",drawbridge.Hits>=3?"Мост уже опускается. Подождём, пока цепи натянутся.":"Верёвка удерживает противовес. Три точных удара мечом по креплению — и мост должен опуститься. [J / ЛКМ]");return true;
                case CastlePoint2D.Kind.SecretLetter:
                    p.Read=true;DungeonScore2D.Play(DungeonScore2D.Effect.Paper);SecretFound=true;CampaignChoices2D.DiscoverCastleSecret();game.Hero.Data.AddPotion();if(p.signal)p.signal.enabled=false;journal.Add(p.text);Speak("ТАЙНАЯ ЗАПИСЬ",p.text,"В нише также осталось одно лечебное зелье. Эта запись поможет выбрать путь к пленным.");return true;
                case CastlePoint2D.Kind.Exit:
                    if(!EscapeOrderRead){Speak("ГЕРОЙ","Нужно прочитать оставленный приказ. Он может указать, где держат жителей.");return true;}Complete=true;Freeze();CampaignChoices2D.CompleteCastle();HeroJournal290.Complete(5);Debug.Log("DUNGEO_CASTLE120_COMPLETE secret="+SecretFound);return true;
                case CastlePoint2D.Kind.Cache:DungeonScore2D.Play(DungeonScore2D.Effect.Crate);p.Read=true;game.Hero.Data.AddPotion();if(p.signal)p.signal.color=new Color(.5f,.5f,.5f);Speak("ПРИПАСЫ","В ящике осталось запечатанное лечебное зелье. Взял его с собой.");return true;
                case CastlePoint2D.Kind.Camp:DungeonScore2D.Play(DungeonScore2D.Effect.Cloth);p.Read=true;int heal=game.Hero.Data.Rest();game.Hero.Data.AddPotion();Speak("ПЕРЕВЯЗКА","В караульной остались чистые бинты. Перевязка: +"+heal+" HP. Взято одно зелье.");return true;
                case CastlePoint2D.Kind.EscapeOrder:if(!ThroneRouteReady)return false;EscapeOrderRead=true;break;
            }
            if(!p.Read){
                if(p.kind==CastlePoint2D.Kind.PuzzleClue)DungeonScore2D.Play(DungeonScore2D.Effect.Tablet);
                else if(p.kind==CastlePoint2D.Kind.Order||p.kind==CastlePoint2D.Kind.EscapeOrder)DungeonScore2D.Play(DungeonScore2D.Effect.Paper);
            }
            p.Read=true;journal.Add(p.caption+"\n"+p.text);Speak(p.kind==CastlePoint2D.Kind.PuzzleClue?"КАМЕННАЯ ПЛИТА":"ГЕРОЙ",p.text);return true;
        }
        void RefreshDials(){
            for(int i=0;i<dials.Length;i++){
                var dial=dials[i];
                if(!dial)continue;
                int symbol=Puzzle.Symbol(i);
                dial.color=EmblemColors[symbol];
                if(emblemSprites!=null&&emblemSprites.Length==3&&emblemSprites[symbol]){
                    dial.sprite=emblemSprites[symbol];
                    var size=dial.sprite.bounds.size;
                    dial.transform.localScale=Vector3.one*(EmblemDiameter/Mathf.Max(size.x,size.y));
                }
                if(emblemMaterials!=null&&emblemMaterials.Length==3)dial.sharedMaterial=emblemMaterials[symbol];
            }
        }
        void Teleport(Vector2 pos){game.Hero.Body.linearVelocity=Vector2.zero;game.Hero.Body.position=pos;game.Hero.transform.position=new Vector3(pos.x,pos.y,0);Physics2D.SyncTransforms();}
        public bool EnterRoom(){if(InSecretRoom||ClearedWaves<SecretDoorAfter||EngagedWaves!=ClearedWaves)return false;returnPosition=game.Hero.Body.position;InSecretRoom=true;DungeonScore2D.Play(DungeonScore2D.Effect.WoodDoor);nearby=null;Teleport(new Vector2(-78.45f,-.052f));SetRoomCamera(true);foreach(var e in guards)e.SetSimulation(false);Speak("ГЕРОЙ","Здесь давно никто не был. Пыль на полу нетронута, но у стены вытерты три круглых герба. Кто-то пользовался этим механизмом.");return true;}
        public bool LeaveRoom(){if(!InSecretRoom)return false;InSecretRoom=false;DungeonScore2D.Play(DungeonScore2D.Effect.WoodDoor);nearby=null;Teleport(returnPosition);SetRoomCamera(false);Resume();return true;}
        void SetRoomCamera(bool room){Camera.main.orthographicSize=4.1f;cameraFollow.minX=room?-75:6.56f;cameraFollow.maxX=room?-75:329.44f;cameraFollow.lookAhead=room?1:2.1f;cameraFollow.height=room?1.9f:2.3f;Camera.main.transform.position=new Vector3(room?cameraFollow.minX:Mathf.Clamp(returnPosition.x+2.1f,6.56f,329.44f),cameraFollow.height,-10);}
        public void AutomaticInput(out float move,out bool jump,out bool attack,out bool potion){move=0;jump=false;attack=false;potion=false;}
        void Styles(){if(title!=null)return;var f=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");title=new GUIStyle{font=f,fontSize=34,fontStyle=FontStyle.Bold,wordWrap=true,normal={textColor=Color.white}};head=new GUIStyle(title){fontSize=21,normal={textColor=Gold}};body=new GUIStyle(title){fontSize=20,fontStyle=FontStyle.Normal};small=new GUIStyle(body){fontSize=15};button=new GUIStyle(GUI.skin.button){font=f,fontSize=18};}
        static void Panel(Rect r){GUI.color=Ink;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
        public void DrawGUI(){if(!ready)return;Styles();float scale=Mathf.Min(Screen.width/1280f,Screen.height/800f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-800*scale)/2,0),Quaternion.identity,Vector3.one*scale);
            Panel(new Rect(0,0,1280,104));GUI.Label(new Rect(28,15,900,32),InSecretRoom?"ТАЙНАЯ КОМНАТА / ГЛАВА VI":"ЗАМОК РЕДКЛИФФА / ГЛАВА VI",head);GUI.Label(new Rect(28,58,880,36),Objective,small);
            if(game.State==Dungeo2DGame.GameState.Error){Overlay("ОШИБКА C++","Не удалось запустить боевой модуль.");return;}
            if(game.State==Dungeo2DGame.GameState.Paused||game.State==Dungeo2DGame.GameState.Lost){Overlay(game.State==Dungeo2DGame.GameState.Paused?"ПАУЗА":"ГЕРОЙ ПАЛ","Используйте укрытия и переправы, берегите зелья.");if(GUI.Button(new Rect(110,510,390,50),game.State==Dungeo2DGame.GameState.Paused?"Продолжить":"Начать заново",button)){if(game.State==Dungeo2DGame.GameState.Paused)game.TogglePause();else game.Restart();}return;}
            if(Complete)return;
            if(journalOpen){Panel(new Rect(65,135,1150,590));GUI.Label(new Rect(95,160,1000,35),"ДНЕВНИК / ЗАМОК",head);scroll=GUI.BeginScrollView(new Rect(90,210,1095,480),scroll,new Rect(0,0,1060,Mathf.Max(470,journal.Count*95)));float y=0;foreach(var n in journal){GUI.Label(new Rect(10,y,1030,88),n,small);y+=95;}GUI.EndScrollView();return;}
            if(DialogueOpen){Panel(new Rect(24,550,1232,194));GUI.Label(new Rect(52,569,1150,30),speaker,head);GUI.Label(new Rect(52,610,1150,91),pages[page],body);if(GUI.Button(new Rect(1010,705,210,30),"Дальше [E]",button))AdvanceDialogue();return;}
            if(InSecretRoom){
                for(int i=0;i<3;i++)GUI.Label(new Rect(340+i*200,118,200,28),(i+1)+": "+HeraldicPuzzle120.Name(Puzzle.Symbol(i)),small);
                if(Time.time<roomNoticeUntil){Panel(new Rect(120,605,1040,58));GUI.Label(new Rect(140,616,1000,48),roomNotice,small);}
            }
            if(nearby&&PointAvailable(nearby))InteractionPrompt2D.Draw(Caption(nearby));
            if(!InSecretRoom&&pressureGate.Remaining>0&&Mathf.Abs(game.Hero.transform.position.x-98)<14)GUI.Label(new Rect(30,122,900,32),"Решётка открыта: "+Mathf.CeilToInt(pressureGate.Remaining)+" с",head);
        }
        void Overlay(string h,string text){Panel(new Rect(0,104,1280,646));GUI.Label(new Rect(110,250,1060,60),h,title);GUI.Label(new Rect(110,340,1060,170),text,body);}
    }
}
