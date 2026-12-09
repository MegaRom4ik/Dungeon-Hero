using UnityEngine;
namespace DungeoHero.TwoD {
    // A staged conversation and escape. Redcliffe has no combat actor in this scene.
    public sealed class ThroneScene2D : MonoBehaviour {
        public enum Stage {Arrival,Dialogue,Opening,Fleeing,Closing,Cracking,Falling,Landing,Aftermath,Complete}
        public RedcliffSceneActor2D ruler;public Transform secretPanel;public ThroneCollapse150 collapse;
        [Min(0)] public float panelLift=2.6f;
        public Stage State {get;private set;}
        public bool Ready=>initialized;
        public bool Complete=>State==Stage.Complete;
        public bool Blocking=>true;
        public bool DialogueOpen=>State==Stage.Dialogue||State==Stage.Aftermath;
        public bool Automated {get;set;}
        public float SkipProgress {get;private set;}
        public int Page {get;private set;}
        public float DialogueProgress=>Page/(float)(lines.Length-1);
        Dungeo2DGame game;Camera camera;float elapsed,arrivalStartX;Vector3 closed;bool initialized;
        AudioSource collapseAudio;
        GUIStyle title,head,body,small,button;
        static readonly Color Ink=new Color(.035f,.035f,.06f,.97f),Gold=new Color(.96f,.78f,.47f);
        readonly string[] names={"РЕДКЛИФФ","ГЕРОЙ","РЕДКЛИФФ","ГЕРОЙ","РЕДКЛИФФ"};
        readonly string[] lines={"Бронн не сумел тебя остановить. Значит, слухи о твоём мече не лгут.","Где жители деревни? Я видел твои приказы. Открой клетки — и ответишь за всё перед ними.","Они живы. Пока живы. Под этим двором куда больше дверей, чем ты успеешь проверить.","Ты разрушил наш дом, продал их свободу и прячешься за каменными стенами. На этот раз ты не уйдёшь.","Тогда догоняй. Только подумай, что случится с пленными, пока ты гоняешься за мной."};
        readonly string[] aftermath={"Ловушка… Редклифф закрыл проход и обрушил пол. Я в подземелье под замком.","За решётками слышны голоса. Жители здесь. Найду путь к клеткам; с Редклиффом разберусь позже, на поле."};
        void Start(){game=GetComponent<Dungeo2DGame>();camera=Camera.main;camera.GetComponent<SideCamera2D>().enabled=false;closed=secretPanel.localPosition;CampaignChoices2D.ResetThrone();game.Begin();game.Hero.SetSimulation(false);State=Stage.Arrival;Page=0;elapsed=0;initialized=true;ruler.Initialize();arrivalStartX=game.Arriving?Dungeo2DGame.ArrivalStartX(camera,2.5f):2.5f;PlaceHero(new Vector2(arrivalStartX,-.052f));SetHeroPose(true,1);}
        void PlaceHero(Vector2 position){game.Hero.Body.position=position;game.Hero.transform.position=new Vector3(position.x,position.y,0);game.Hero.Body.linearVelocity=Vector2.zero;}
        void SetHeroPose(bool walking,int facing){game.Hero.PlayStoryMotion(walking?2.5f:0,facing);}
        void Change(Stage stage){State=stage;elapsed=0;Page=0;SkipProgress=0;}
        void PlayCollapseSound(DungeonScore2D.Effect effect){
            if(!collapseAudio){
                collapseAudio=gameObject.AddComponent<AudioSource>();
                collapseAudio.playOnAwake=false;
                collapseAudio.spatialBlend=0;
            }
            collapseAudio.volume=.70f*GameMenu240.EffectsGain;
            DungeonScore2D.PlaySceneEffect(collapseAudio,effect);
        }
        public bool AdvanceDialogue(){if(!initialized||game.State!=Dungeo2DGame.GameState.Playing||!DialogueOpen)return false;
            if(State==Stage.Dialogue){if(++Page<lines.Length)return true;Change(Stage.Opening);ruler.Pose(false,-1);}
            else {if(++Page<aftermath.Length)return true;Finish();}return true;
        }
        public void HoldSkip(float delta){if(!initialized||Complete||game.State!=Dungeo2DGame.GameState.Playing)return;SkipProgress=Mathf.Clamp01(SkipProgress+Mathf.Max(0,delta));if(SkipProgress>=1)Finish();}
        void Finish(){if(collapseAudio)collapseAudio.Stop();State=Stage.Complete;Page=0;elapsed=0;SkipProgress=0;PlaceHero(new Vector2(18,-10.052f));SetHeroPose(false,1);ruler.transform.position=new Vector3(22,-.03f,0);ruler.Pose(false,1);ruler.SetVisible(false);secretPanel.localPosition=closed;collapse.Finish();camera.transform.position=new Vector3(18,-8.2f,-10);game.Hero.SetSimulation(false);CampaignChoices2D.CompleteThrone();HeroJournal290.Complete(6);Debug.Log("DUNGEO_THRONE130_COMPLETE fled="+CampaignChoices2D.LordFledCastle);}
        void Update(){
            if(!initialized||Complete)return;
            bool paused=HeroJournal290.BlockInput||game.State!=Dungeo2DGame.GameState.Playing;
            if(collapseAudio){
                collapseAudio.volume=.70f*GameMenu240.EffectsGain;
                if(paused)collapseAudio.Pause();
                else collapseAudio.UnPause();
            }
            if(paused)return;
            if(!Automated){if(Input.GetKey(KeyCode.Space))HoldSkip(Time.unscaledDeltaTime);else SkipProgress=0;if(Complete)return;if(DialogueOpen&&(Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Return)))AdvanceDialogue();}
            elapsed+=Time.deltaTime;
            if(State==Stage.Arrival){float t=Mathf.SmoothStep(0,1,Mathf.Clamp01(elapsed/1.8f));PlaceHero(new Vector2(Mathf.Lerp(arrivalStartX,8,t),-.052f));camera.transform.position=new Vector3(Mathf.Lerp(6.56f,11.7f,t),1.8f,-10);if(elapsed>=1.8f){SetHeroPose(false,1);Change(Stage.Dialogue);}}
            else if(State==Stage.Opening){secretPanel.localPosition=closed+Vector3.up*Mathf.SmoothStep(0,panelLift,Mathf.Clamp01(elapsed/.8f));if(elapsed>=.8f){Change(Stage.Fleeing);ruler.Pose(true,1);SetHeroPose(true,1);}}
            else if(State==Stage.Fleeing){float t=Mathf.SmoothStep(0,1,Mathf.Clamp01(elapsed/2.6f));ruler.transform.position=new Vector3(Mathf.Lerp(15,22,t),-.03f,0);PlaceHero(new Vector2(Mathf.Lerp(8,18,t),-.052f));camera.transform.position=new Vector3(Mathf.Lerp(11.7f,17,t),1.8f,-10);if(elapsed>=2.6f){ruler.SetVisible(false);SetHeroPose(false,1);Change(Stage.Closing);}}
            else if(State==Stage.Closing){
                secretPanel.localPosition=closed+Vector3.up*Mathf.SmoothStep(panelLift,0,Mathf.Clamp01(elapsed/.8f));
                if(elapsed>=.8f){
                    Change(Stage.Cracking);
                    collapse.Warn(0);
                    PlayCollapseSound(DungeonScore2D.Effect.FloorCrack);
                }
            }
            else if(State==Stage.Cracking){
                collapse.Warn(elapsed/.85f);
                camera.transform.position=new Vector3(17+Mathf.Sin(elapsed*50)*.025f,1.8f,-10);
                if(elapsed>=.85f){
                    Change(Stage.Falling);
                    game.Hero.PlayStoryFall();
                    PlayCollapseSound(DungeonScore2D.Effect.ThroneFall);
                }
            }
            else if(State==Stage.Falling){
                float t=Mathf.Clamp01(elapsed/1.65f);
                collapse.Fall(t);
                PlaceHero(new Vector2(18,-.052f-10*t*t));
                game.Hero.PlayStoryFall();
                camera.transform.position=new Vector3(Mathf.Lerp(17,18,t),Mathf.Lerp(1.8f,-8.2f,t*t),-10);
                if(t>=1){
                    SetHeroPose(false,1);
                    Change(Stage.Landing);
                    PlayCollapseSound(DungeonScore2D.Effect.ThroneLanding);
                }
            }
            else if(State==Stage.Landing){collapse.Land(elapsed);camera.transform.position=new Vector3(18+Mathf.Sin(elapsed*42)*.06f*Mathf.Exp(-elapsed*6),-8.2f+Mathf.Sin(elapsed*36)*.04f*Mathf.Exp(-elapsed*6),-10);if(elapsed>=1){collapse.Finish();camera.transform.position=new Vector3(18,-8.2f,-10);Change(Stage.Aftermath);}}
        }
        void Styles(){if(title!=null)return;var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");title=new GUIStyle{font=font,fontSize=34,fontStyle=FontStyle.Bold,wordWrap=true,normal={textColor=Color.white}};head=new GUIStyle(title){fontSize=21,normal={textColor=Gold}};body=new GUIStyle(title){fontSize=21,fontStyle=FontStyle.Normal};small=new GUIStyle(body){fontSize=15};button=new GUIStyle(GUI.skin.button){font=font,fontSize=18,wordWrap=true};}
        static void Panel(Rect r){GUI.color=Ink;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
        public void DrawGUI(){if(!initialized)return;Styles();float scale=Mathf.Min(Screen.width/1280f,Screen.height/800f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-800*scale)/2,0),Quaternion.identity,Vector3.one*scale);
            Panel(new Rect(0,0,1280,100));GUI.Label(new Rect(28,20,1190,35),"ВНУТРЕННИЕ ПОКОИ / ГЛАВА VII",head);GUI.Label(new Rect(28,61,1190,28),State>=Stage.Falling?"Ловушка под тронным залом":"Встреча с Редклиффом",small);
            if(game.State==Dungeo2DGame.GameState.Error){Overlay("ОШИБКА C++","Не удалось запустить игровой модуль.");return;}
            if(game.State==Dungeo2DGame.GameState.Paused){Overlay("ПАУЗА","Кат-сцена остановлена.");if(GUI.Button(new Rect(110,510,390,50),"Продолжить [Esc]",button))game.TogglePause();return;}
            if(Complete)return;
            if(DialogueOpen){Panel(new Rect(24,550,1232,194));GUI.Label(new Rect(52,570,1150,32),State==Stage.Dialogue?names[Page]:"ГЕРОЙ",head);GUI.Label(new Rect(52,614,1150,90),State==Stage.Dialogue?lines[Page]:aftermath[Page],body);if(GUI.Button(new Rect(1030,708,180,30),"Дальше →",button))AdvanceDialogue();}
            if(SkipProgress>0){GUI.color=Gold;GUI.DrawTexture(new Rect(28,738,1224*SkipProgress,5),Texture2D.whiteTexture);GUI.color=Color.white;}
        }
        void Overlay(string heading,string text){Panel(new Rect(0,100,1280,650));GUI.Label(new Rect(110,220,1060,65),heading,title);GUI.Label(new Rect(110,320,1060,190),text,body);}
    }
}
