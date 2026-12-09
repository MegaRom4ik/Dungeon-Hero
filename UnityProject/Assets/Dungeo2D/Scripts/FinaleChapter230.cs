using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed partial class FinaleChapter230 : MonoBehaviour {
        public enum Stage {Dormant,LastWords,Choice,Rescue,Departure,Descent,Battle,Defeat,Hope,Doom}
        public enum Attack {Breath,Shockwave,Meteors,Cataclysm}
        public FinaleWorld230 world;
        public Stage State {get;private set;}
        public Attack Move {get;private set;}
        public bool Active=>State!=Stage.Dormant;
        public bool InBattle=>State==Stage.Battle;
        public bool Blocking=>Active&&!InBattle;
        public bool ShowingEndingText=>State==Stage.Hope||State==Stage.Doom;
        public bool Automated {get;set;}
        public int Page {get;private set;}
        public int DragonHealth {get;private set;}=999999;
        public int SwordHits {get;private set;}
        public int Attacks {get;private set;}
        public float BattleTime {get;private set;}
        public float Progress=>clock;
        Dungeo2DGame game;FinaleSound230 sound;float clock,attackClock,targetX,shake,flash;bool released,impact,doomShot;GUIStyle heading,body,small,choice,advanceButton;int attackIndex;Vector3 cameraHome;float initialCameraSize;
        readonly string[] lastWords={"РЕДКЛИФФ: Ты… одолел меня… Думаешь, это победа, герой? Я был всего лишь его слугой. Тварь, которую я призвал… Дракона… его уже не остановить!","Слышишь этот рёв? Это звучит твой приговор! Ты всё равно погибнешь, а твой дом никогда не поднимется из руин!","Лорд умирает. В твоей руке — ключ от клеток. За стенами ждут живые. На горизонте поднимается древняя Тьма."};
        readonly string[] rescueTitles={"У КЛЕТОК","ЧЕРЕЗ ТЁМНЫЙ ЛЕС","ПЕРВЫЙ НОВЫЙ ДОМ"};
        readonly string[] rescueLines={"— Ты вернулся… Мы знали, что ты не бросишь нас.\n— Идёмте. Теперь — домой.","К рассвету мы вышли из леса. Я обернулся и пересчитал всех. Никого больше не пришлось ждать.","Первый столб нового дома подняли вместе. Над пепелищем впервые за долгое время стало светло."};
        public const string HopeText="Слепая ярость не способна исправить прошлое. Но выбрав спасение живых, а не охоту за смертью, ты дал своему народу шанс на будущее. Месть окончена. Начинается созидание.";
        public const string DoomText="Ты поддался всепоглощающей ненависти. В погоне за абсолютным возмездием ты оставил свой народ запертым в тёмных казематах замка. Ты бросил вызов древней Тьме… и она поглотила тебя. Дракон остался невредим, деревня исчезла из истории, но твоя яростная месть навсегда останется пугающей легендой этого мира.";
        public void Open(){if(Active||!CampaignChoices2D.HasCellKey)return;game=GetComponent<Dungeo2DGame>();sound=gameObject.AddComponent<FinaleSound230>();sound.Initialize();State=Stage.LastWords;clock=0;Page=0;GetComponent<FieldChapter170>().effects.ClearWaves();GetComponent<FieldChapter170>().effects.SetStorm(false);game.Hero.SetInteractionBlocked(true);Camera.main.GetComponent<SideCamera2D>().enabled=false;cameraHome=Camera.main.transform.position;initialCameraSize=Camera.main.orthographicSize;sound.Cue(FinaleSound230.CueKind.Roar);}
        public bool Advance(){if(!Active||game.State!=Dungeo2DGame.GameState.Playing)return false;if(State==Stage.LastWords){clock=0;if(++Page==lastWords.Length){State=Stage.Choice;Page=0;}return true;}if(State==Stage.Rescue&&CanAdvanceRescue){NextRescue();return true;}if(State==Stage.Descent&&clock>1.5f){StartBattle();return true;}return false;}
        public bool Choose(bool rescue){
            if(State!=Stage.Choice||!CampaignChoices2D.ChooseFinale(rescue))return false;
            clock=0;Page=0;game.Hero.SetSimulation(false);
            endingHero=game.Hero.GetComponent<HeroDetailRenderer2D>();
            endingHeroSource=game.Hero.GetComponent<SpriteRenderer>();
            endingHeroOrder=endingHeroSource.sortingOrder;
            stowPose=Resources.Load<Sprite>("DungeonCarry/Stow");
            holdKeyPose=Resources.Load<Sprite>("DungeonCarry/Carry");
            turnKeyPose=Resources.Load<Sprite>("DungeonCarry/Lift");
            if(rescue){
                HideField();
                State=Stage.Rescue;
                world.ShowRescue(0);
                PositionHero(-4.3f);
            }else{
                HeroJournal290.Complete(9);
                State=Stage.Departure;
                departureStart=game.Hero.transform.position;
                droppedKey=GetComponent<FieldChapter170>().keySignal;
                droppedKey.transform.localScale*=.52f;
                sound.Cue(FinaleSound230.CueKind.Roar);
            }
            return true;
        }
        void HideField(){foreach(var renderer in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))if(!renderer.transform.IsChildOf(game.Hero.transform)&&!renderer.transform.IsChildOf(world.transform))renderer.enabled=false;GetComponent<FieldChapter170>().effects.enabled=false;}
        void PositionHero(float x,float y=-.052f){var h=game.Hero;h.Body.position=new Vector2(FinaleWorld230.Origin+x,y);h.transform.position=new Vector3(FinaleWorld230.Origin+x,y,0);h.Body.linearVelocity=Vector2.zero;h.PlayStoryMotion(0,1);Physics2D.SyncTransforms();}
        void StartBattle(){world.PoseDragon(0,1,0);State=Stage.Battle;clock=BattleTime=attackClock=0;attackIndex=0;released=impact=false;DragonHealth=999999;game.Hero.SetSimulation(true);game.Hero.SetInteractionBlocked(false);BeginAttack();}
        void NextRescue(){ShowEndingHeroPose(null);clock=0;if(++Page>=3){Page=2;ShowEnding(true);return;}world.ShowRescue(Page);PositionHero(Page==1?3.08f:-2.8f);if(Page==2)sound.Cue(FinaleSound230.CueKind.Hope);}
        void BeginAttack(){attackClock=0;released=impact=false;world.ClearAttack();Move=BattleTime>=42?Attack.Cataclysm:(Attack)(attackIndex++%3);targetX=Mathf.Clamp(game.Hero.transform.position.x-FinaleWorld230.Origin,-6.8f,6.8f);}
        public bool ReceiveSword(HeroPlayer2D hero){if(!InBattle||Mathf.Abs(hero.transform.position.x-world.DragonFoot.x)>2.2f||hero.Facing<0)return false;DragonHealth=Mathf.Max(1,DragonHealth-hero.Data.Stats.Damage);SwordHits++;world.Emit(hero.transform.position+new Vector3(1,.8f,0),20,new Color(1,.8f,.3f));sound.Cue(FinaleSound230.CueKind.Clang);shake=.07f;return true;}
        public void HeroFell(){if(!InBattle)return;State=Stage.Defeat;clock=0;DragonHealth=999999;game.Hero.Art.Die();game.Hero.SetSimulation(false);world.ClearAttack();sound.Cue(FinaleSound230.CueKind.Roar);shake=.18f;}
        public void ReplayChoice(){if(ShowingEndingText)return;FieldChapter170.RetryAtArena=false;FieldChapter170.RetryAtChoice=true;Time.timeScale=1;game.Restart();}
        void Update(){
            if(ShowingEndingText){
                if(Time.unscaledTimeAsDouble>=endingMenuAt){
                    endingMenuAt=double.PositiveInfinity;
                    var menu=GameMenu240.Ensure();
                    if(State==Stage.Doom)menu.ReturnAfterDragonDefeat();
                    else menu.ReturnToMainMenu();
                }
                return;
            }
            if(HeroJournal290.BlockInput)return;if(!Active||!game||game.State!=Dungeo2DGame.GameState.Playing)return;float dt=Time.deltaTime;float previousTime=clock;clock+=dt;shake=Mathf.MoveTowards(shake,0,dt*.4f);flash=Mathf.MoveTowards(flash,0,dt*.8f);sound.Advance(dt,State==Stage.Rescue||State==Stage.Hope);
            if(!Automated&&(Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Return)))Advance();
            if(State==Stage.LastWords||State==Stage.Choice)return;
            if(State==Stage.Departure){UpdateDeparture(previousTime);return;}
            world.Advance(dt);
            if(State==Stage.Rescue)UpdateRescue(previousTime);
            else if(State==Stage.Descent)UpdateDragonLanding();
            else if(InBattle){BattleTime+=dt;attackClock+=dt;world.PoseDragon(BattleTime,1,Mathf.Clamp01(BattleTime/28));world.SetSky(Mathf.SmoothStep(0,1,(BattleTime-13)/12));TickBattle();}
            else if(State==Stage.Defeat)UpdateDefeat();
        }
        void UpdateDragonLanding(){
            world.PoseDragonLanding(clock);
            if(!impact&&clock>=FinaleWorld230.DragonTouchdown){
                impact=true;
                world.DragonLandingImpact();
                shake=.29f;
                sound.Cue(FinaleSound230.CueKind.Impact);
            }
            if(!released&&clock>=FinaleWorld230.DragonRoar){
                released=true;
                shake=Mathf.Max(shake,.08f);
                sound.Cue(FinaleSound230.CueKind.Roar);
            }
            if(clock>=FinaleWorld230.DragonLandingDuration)StartBattle();
        }
        void TickBattle(){float windup=Move==Attack.Cataclysm?3:1.8f;float active=Move==Attack.Breath?2.6f:Move==Attack.Meteors?1.2f:1.3f;float x=game.Hero.transform.position.x-FinaleWorld230.Origin;float y=game.Hero.transform.position.y;
            if(attackClock<windup){world.Warn(Move,targetX,attackClock/windup);return;}
            float p=(attackClock-windup)/active;if(!released){released=true;Attacks++;sound.Cue(Move==Attack.Breath||Move==Attack.Cataclysm?FinaleSound230.CueKind.Fire:FinaleSound230.CueKind.Impact);shake=.12f;}
            if(p<1){if(Move==Attack.Breath){world.Breath(p);if(x<-.4f&&y<1.05f)game.Hero.ReceiveDragonStrike(24,world.Mouth.x);}else if(Move==Attack.Shockwave){world.Shock(p);float wave=3.9f-p*16;if(Mathf.Abs(x-wave)<1.1f&&y<.85f)game.Hero.ReceiveDragonStrike(30,world.DragonFoot.x);}else if(Move==Attack.Meteors){world.Meteor(targetX,p);if(p>.85f&&!impact){impact=true;world.Burst(targetX);shake=.18f;if(Mathf.Abs(x-targetX)<1.45f)game.Hero.ReceiveDragonStrike(34,FinaleWorld230.Origin+targetX);}}else{world.Cataclysm(p);flash=.13f;if(p>.65f){game.Hero.Data.Damage(100000);HeroFell();}}}else{world.ClearAttack();if(attackClock>windup+active+1.15f)BeginAttack();}}
        void LateUpdate(){
            if(!Active||!game||game.State==Dungeo2DGame.GameState.Paused)return;
            var cam=Camera.main;
            if(!cam)return;
            cam.GetComponent<SideCamera2D>().enabled=false;
            if(State==Stage.LastWords||State==Stage.Choice){
                cam.transform.position=cameraHome;
                cam.orthographicSize=initialCameraSize;
                return;
            }
            if(State==Stage.Departure){
                cam.transform.position=new Vector3(departureStart.x+.7f+Mathf.SmoothStep(0,1.35f,clock/3.45f),1.75f,-10);
                cam.orthographicSize=3.25f;
                return;
            }
            float size=4.8f, y=2.65f;
            float pan=0;
            UseEndingCamera(ref size,ref y,ref pan);
            float aspect=Mathf.Max(1.25f,cam.aspect);
            if(State==Stage.Descent||State==Stage.Battle){
                size=Mathf.Max(5.12f,9.25f/aspect);
                y=2.82f;
            }
            if(State==Stage.Descent){
                float approach=Mathf.SmoothStep(0,1,clock/FinaleWorld230.DragonTouchdown);
                float settle=Mathf.SmoothStep(0,1,Mathf.InverseLerp(6.4f,FinaleWorld230.DragonLandingDuration,clock));
                size=Mathf.Lerp(Mathf.Max(6.9f,10.65f/aspect),size,approach);
                y=Mathf.Lerp(6.05f,y,approach);
                pan=Mathf.Lerp(Mathf.Lerp(1.9f,.95f,approach),0,settle);
            }
            cam.backgroundColor=Color.black;
            cam.orthographicSize=size;
            cam.transform.position=new Vector3(FinaleWorld230.Origin+pan,y,-10)
                +new Vector3(Mathf.Sin(clock*67),Mathf.Sin(clock*79),0)*shake;
            if(State==Stage.Descent||State==Stage.Battle||State==Stage.Defeat)world.FrameDragonArena(cam);
        }
        static void Panel(Rect r,Color c){GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
        static readonly Color Gold=new Color(.97f,.75f,.39f),Ink=new Color(.025f,.028f,.045f,.95f);
        void Styles(){if(heading!=null)return;var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");heading=new GUIStyle{font=font,fontSize=32,fontStyle=FontStyle.Bold,wordWrap=true,normal={textColor=Gold}};body=new GUIStyle(heading){fontSize=21,fontStyle=FontStyle.Normal,normal={textColor=new Color(.93f,.92f,.89f)}};small=new GUIStyle(body){fontSize=15};choice=new GUIStyle(GUI.skin.button){font=font,fontSize=20,wordWrap=true,padding=new RectOffset(24,24,16,16),alignment=TextAnchor.MiddleLeft};
            advanceButton=new GUIStyle(choice){
                fontSize=18,fontStyle=FontStyle.Bold,wordWrap=false,alignment=TextAnchor.MiddleCenter,
                padding=new RectOffset(12,12,4,4),normal={textColor=new Color(1f,.95f,.85f)}
            };
        }
        public void DrawGUI(){Styles();float s=Mathf.Min(Screen.width/1280f,Screen.height/800f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*s)/2,(Screen.height-800*s)/2,0),Quaternion.identity,Vector3.one*s);
            if(game.State==Dungeo2DGame.GameState.Paused){Panel(new Rect(0,0,1280,800),Ink);GUI.Label(new Rect(100,210,1000,60),"ПАУЗА",heading);GUI.Label(new Rect(100,290,1050,70),"История подождёт. Все атаки и кат-сцены остановлены.",body);if(GUI.Button(new Rect(100,400,420,60),"Продолжить [Esc]",choice))game.TogglePause();return;}
            if(State==Stage.LastWords){
                var matrix=GUI.matrix;
                GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*s)/2,Screen.height-800*s,0),
                    Quaternion.identity,Vector3.one*s);
                HealthBars260.Round(new Rect(32,647,1216,130),new Color(.20f,.24f,.29f,.96f),12);
                HealthBars260.Round(new Rect(33,648,1214,128),Ink,11);
                GUI.Label(new Rect(56,661,930,26),"ПОСЛЕДНИЕ СЛОВА РЕДКЛИФФА",small);
                GUI.Label(new Rect(56,689,930,76),lastWords[Page],body);
                if(GUI.Button(new Rect(1023,708,200,46),"Далее [E]",advanceButton))Advance();
                GUI.matrix=matrix;
                return;
            }
            if(State==Stage.Choice){Panel(new Rect(0,0,1280,800),new Color(.015f,.018f,.03f,.9f));GUI.Label(new Rect(85,94,1100,54),"КЛЮЧ В ТВОИХ РУКАХ",heading);GUI.Label(new Rect(85,163,1100,90),"Месть людям свершилась. За стенами замка ещё ждут живые.\nДракон зовёт тебя на последнюю битву.",body);
                if(GUI.Button(new Rect(85,290,1110,145),"ВЕРНУТЬСЯ В ПОДЗЕМЕЛЬЕ И СПАСТИ ЛЮДЕЙ\n\nОхота на чудовище не вернёт погибших. Я могу спасти тех, кто ещё жив.",choice))Choose(true);
                if(GUI.Button(new Rect(85,461,1110,145),"ИДТИ ДАЛЬШЕ НА МОНСТРА\n\nТварь должна быть уничтожена, даже если это последнее, что я сделаю в жизни.",choice))Choose(false);
                GUI.Label(new Rect(85,660,1100,45),"Одно решение. Две судьбы.",small);return;}
            if(InBattle){Panel(new Rect(0,0,1280,91),Ink);GUI.Label(new Rect(30,16,800,36),"ДРЕВНЯЯ ТЬМА  /  ВЫЖЖЕННЫЙ КРАТЕР",body);string hint=Move==Attack.Breath?"ОГНЕННОЕ ДЫХАНИЕ — уйдите из левой части арены":Move==Attack.Shockwave?"УДАР О ЗЕМЛЮ — перепрыгните волну":Move==Attack.Meteors?"ПАДЕНИЕ УГЛЕЙ — покиньте отмеченное место":"НЕБО РАСКАЛЯЕТСЯ. ДРЕВНЮЮ ТЬМУ НЕ ОСТАНОВИТЬ.";GUI.Label(new Rect(120,631,1080,56),hint,body);if(BattleTime<6)GUI.Label(new Rect(40,120,900,70),"Меч звенит о чешую. Ни один шрам не остаётся.",body);}
            else if(State==Stage.Rescue){
                if(Page!=0||clock>FinaleWorld230.PrisonGateClearsAt)
                    DrawEndingCaption(rescueTitles[Page],rescueLines[Page],CanAdvanceRescue);
                DrawEndingFade(Mathf.Max(1-clock/.58f,(clock-8.37f)/.63f));
            }
            else if(State==Stage.Departure){
                if(clock>1.7f)DrawEndingCaption("КЛЮЧ ОСТАЛСЯ НА ПОЛЕ","Я оставил ключ в траве. Впереди был только дракон.");
                DrawEndingFade((clock-2.92f)/.53f);
            }
            else if(State==Stage.Descent){DrawDescent(s);return;}
            else if(State==Stage.Defeat){
                if(clock>DoomPrisonCut+.9f)DrawEndingCaption("В КАЗЕМАТАХ","За решёткой ещё слышны голоса. Ключ остался на поле.");
                float fade=clock<DoomPrisonCut?(clock-DoomPrisonCut+.68f)/.68f:1-(clock-DoomPrisonCut)/.74f;
                DrawEndingFade(fade);
            }
            else if(ShowingEndingText){
                bool rescued=State==Stage.Hope;
                DrawEndingFade(rescued?.76f:.84f);
                GUI.Label(new Rect(95,105,1090,60),rescued?"НАДЕЖДА":"ОБРЕЧЁННОСТЬ",heading);
                if(rescued)GUI.Label(new Rect(95,185,1090,50),"МЕСТЬ ОКОНЧЕНА. НАЧИНАЕТСЯ СОЗИДАНИЕ.",small);
                GUI.Label(new Rect(95,265,1090,235),rescued?HopeText:DoomText,body);
                DrawEndingFade(1-(float)(endingMenuAt-Time.unscaledTimeAsDouble)/.65f);
            }
            if(flash>0)Panel(new Rect(0,0,1280,800),new Color(1,.45f,.1f,flash));
        }
        void DrawDescent(float scale){
            var matrix=GUI.matrix;
            GUI.matrix=Matrix4x4.identity;
            var screen=new Rect(0,0,Screen.width,Screen.height);
            float fade=Mathf.Clamp01(1-clock/.65f);
            if(fade>0)Panel(screen,new Color(0,0,0,fade));
            if(flash>0)Panel(screen,new Color(1,.45f,.1f,flash));
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            Panel(new Rect(20,16,150,27),Ink);
            GUI.Label(new Rect(29,19,135,20),"ДРЕВНЯЯ ТЬМА",small);
            GUI.matrix=matrix;
        }
    }
}
