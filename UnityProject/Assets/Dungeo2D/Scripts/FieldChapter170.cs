using UnityEngine;
using UnityEngine.SceneManagement;
namespace DungeoHero.TwoD {
    public sealed class FieldChapter170 : MonoBehaviour {
        public enum Stage {Road,Intro,Fight,Victory,Complete}
        public Stage State {get;private set;}public RedcliffBoss170 boss;public BattleEffects170 effects;public BoxCollider2D westGate,eastGate;public SpriteRenderer keySignal;public SpriteRenderer[] background;
        public FinaleChapter230 Finale {get;private set;}
        public bool Blocking=>State==Stage.Intro||State==Stage.Complete||(Finale&&Finale.Blocking);public bool Automated {get;set;}public bool KeyTaken {get;private set;}public int Page {get;private set;}
        public bool CanFight(EnemyGuard2D actor)=>State==Stage.Fight;
        public static bool RetryAtChoice;public static bool RetryAtArena;Dungeo2DGame game;SideCamera2D follow;bool ready;float noticeUntil;string notice;GUIStyle head,body,small,button;Color[] originalBackground;
        readonly string[] intro={"РЕДКЛИФФ: Ты выбрался из темницы. Упорства тебе не занимать.","ГЕРОЙ: Здесь нет потайных дверей. Отдай ключ от клеток.","РЕДКЛИФФ: Тогда возьми его. Если сумеешь пережить мой клинок."};
        void Start(){
            Finale=GetComponent<FinaleChapter230>();
            game=GetComponent<Dungeo2DGame>();
            follow=Camera.main.GetComponent<SideCamera2D>();
            originalBackground=new Color[background.Length];
            for(int i=0;i<background.Length;i++)originalBackground[i]=background[i].color;
            CampaignChoices2D.ResetField();
            game.Begin();
            var bossActor=boss.GetComponent<EnemyGuard2D>();
            bossActor.SetSimulation(false);
            keySignal.enabled=false;
            westGate.enabled=false;
            eastGate.enabled=true;
            State=Stage.Road;
            ready=true;

            if((CampaignSave2D.ConsumeFinalChoice()||RetryAtChoice)&&Finale){
                RetryAtChoice=false;
                RetryAtArena=false;
                State=Stage.Victory;
                bossActor.Data.Damage(10000);
                bossActor.Hit(1);
                CampaignChoices2D.DefeatRedcliff();
                Place(42);
                Camera.main.transform.position=new Vector3(42,follow.height,-10);
                KeyTaken=true;
                CampaignChoices2D.TakeCellKey();
                HeroJournal290.Complete(8);
                Finale.Open();
            }else if(RetryAtArena){
                RetryAtArena=false;
                Place(38);
                BeginFight();
            }else Say("Служебный сток вывел за стены. Редклифф ждёт на поле справа.");
        }
        void Place(float x){game.Hero.Body.position=new Vector2(x,-.052f);game.Hero.transform.position=new Vector3(x,-.052f,0);game.Hero.Body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
        void Say(string line){notice=line;noticeUntil=Time.time+6;}
        public void BeginIntro(){if(State!=Stage.Road)return;State=Stage.Intro;Page=0;game.Hero.Tick(0,false,false,false);game.Hero.SetInteractionBlocked(true);follow.enabled=false;Camera.main.transform.position=new Vector3(42,2.3f,-10);}
        public bool Advance(){if(State!=Stage.Intro||game.State!=Dungeo2DGame.GameState.Playing)return false;if(++Page>=intro.Length)BeginFight();return true;}
        void BeginFight(){State=Stage.Fight;follow.enabled=false;Camera.main.transform.position=new Vector3(42,2.3f,-10);westGate.enabled=true;eastGate.enabled=true;game.Hero.SetInteractionBlocked(false);boss.Activate();}
        public void Rematch(){RetryAtArena=true;game.Restart();}
        public bool TakeKey(){if(State!=Stage.Victory||KeyTaken||Mathf.Abs(game.Hero.transform.position.x-boss.transform.position.x)>1.7f)return false;KeyTaken=true;DungeonScore2D.Play(DungeonScore2D.Effect.Key);keySignal.enabled=false;CampaignChoices2D.TakeCellKey();HeroJournal290.Complete(8);Say("Ключ от клеток получен.");if(Finale){CampaignSave2D.SaveFinalChoice(game);Finale.Open();}return true;}
        public bool Leave(){if(Finale&&KeyTaken){if(!Finale.Active)Finale.Open();return false;}if(State!=Stage.Victory||!KeyTaken||game.Hero.transform.position.x<68)return false;State=Stage.Complete;game.Hero.Tick(0,false,false,false);game.Hero.SetInteractionBlocked(true);CampaignChoices2D.CompleteField();return true;}
        void Update(){if(HeroJournal290.BlockInput||game&&game.Arriving)return;if(!ready||game.State!=Dungeo2DGame.GameState.Playing)return;if(Finale&&Finale.Active)return;if(State==Stage.Road&&game.Hero.transform.position.x>37.5f)BeginIntro();if(State==Stage.Intro){if(!Automated&&(Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Return)))Advance();return;}
            if(State==Stage.Fight){if(!boss.GetComponent<EnemyGuard2D>().Alive){State=Stage.Victory;westGate.enabled=eastGate.enabled=false;CampaignChoices2D.DefeatRedcliff();keySignal.transform.position=boss.transform.position+new Vector3(.6f,.3f,0);keySignal.enabled=true;Say("Редклифф повержен. Подберите ключ от клеток [E].");}}
            effects.SetStorm(State==Stage.Fight&&boss.Phase==2);for(int i=0;i<background.Length;i++)background[i].color=Color.Lerp(originalBackground[i],originalBackground[i]*new Color(.46f,.52f,.7f),effects.StormStrength);
            if(State==Stage.Victory){follow.enabled=true;follow.minX=6.56f;follow.maxX=65.44f;if(!Automated&&Input.GetKeyDown(KeyCode.E)){if(!TakeKey())Leave();}}
            if(State==Stage.Fight)Camera.main.transform.position=new Vector3(42,2.3f,-10);
        }
        void Styles(){if(head!=null)return;var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");head=new GUIStyle{font=font,fontSize=25,fontStyle=FontStyle.Bold,wordWrap=true,normal={textColor=new Color(.98f,.78f,.43f)}};body=new GUIStyle(head){fontSize=20,fontStyle=FontStyle.Normal,normal={textColor=Color.white}};small=new GUIStyle(body){fontSize=15};button=new GUIStyle(GUI.skin.button){font=font,fontSize=18};}
        static void Panel(Rect r){GUI.color=new Color(.025f,.03f,.045f,.95f);GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
        public void DrawGUI(){if(!ready)return;if(Finale&&Finale.Active){Finale.DrawGUI();return;}Styles();float s=Mathf.Min(Screen.width/1280f,Screen.height/800f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*s)/2,(Screen.height-800*s)/2,0),Quaternion.identity,Vector3.one*s);Panel(new Rect(0,0,1280,104));GUI.Label(new Rect(26,16,790,35),"ПОЛЕ У ЗАМКА / ГЛАВА IX",head);GUI.Label(new Rect(26,60,820,30),State==Stage.Fight?"Победите Редклиффа и заберите ключ от клеток.":"Путь к пленным",small);
            if(game.State==Dungeo2DGame.GameState.Error){Overlay("ОШИБКА C++","Не удалось загрузить боевой модуль. Подробности — в журнале Unity.");return;}
            if(game.State==Dungeo2DGame.GameState.Lost){Overlay("ГЕРОЙ ПАЛ","Запоминайте замахи: уходите с линии атаки и отвечайте во время восстановления.");if(GUI.Button(new Rect(130,505,410,50),"Повторить бой",button))Rematch();return;}
            if(game.State==Dungeo2DGame.GameState.Paused){Overlay("ПАУЗА","Бой и эффекты остановлены.");if(GUI.Button(new Rect(130,505,410,50),"Продолжить [Esc]",button))game.TogglePause();return;}
            if(State==Stage.Intro){Panel(new Rect(24,560,1232,176));GUI.Label(new Rect(52,590,1160,80),intro[Page],body);if(GUI.Button(new Rect(1015,690,200,32),"Далее [E]",button))Advance();return;}
            if(State==Stage.Victory){if(!KeyTaken&&Mathf.Abs(game.Hero.transform.position.x-boss.transform.position.x)<1.7f)InteractionPrompt2D.Draw("Забрать ключ от клеток");if(KeyTaken&&game.Hero.transform.position.x>67)InteractionPrompt2D.Draw("Вернуться к пленным");}
            if(State==Stage.Complete){Overlay("КЛЮЧ У ГЕРОЯ","Редклифф повержен на поле. Теперь можно вернуться в темницу и освободить жителей.\n\nЗаключительная глава ещё в разработке.");if(GUI.Button(new Rect(130,505,410,50),"Повторить бой",button))Rematch();return;}
            if(State!=Stage.Fight&&Time.time<noticeUntil){Panel(new Rect(24,112,1232,76));GUI.Label(new Rect(42,124,1190,64),notice,body);}
        }
        void Overlay(string heading,string text){Panel(new Rect(70,200,1140,425));GUI.Label(new Rect(130,250,1020,60),heading,head);GUI.Label(new Rect(130,330,1020,155),text,body);}
    }
}
