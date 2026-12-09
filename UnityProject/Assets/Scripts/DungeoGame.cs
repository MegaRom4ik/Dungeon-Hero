using DungeoHero.TwoD;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace DungeoHero {
    public sealed class DungeoGame : MonoBehaviour {
        public static DungeoGame Instance {get;private set;}
        public HeroController Hero {get;private set;}
        public EnemyController[] Enemies {get;private set;}
        Collectible[] items;
        SpikeHazard[] traps;
        public int Relics {get;private set;}
        enum State { Title, Playing, Paused, Won, Lost, Error }
        State state=State.Title;
        string notice="", error="";
        float noticeUntil;
        GUIStyle heading, text, small, button;
        readonly Dictionary<UnityEngine.Object,HealthVisual260> healthViews=new Dictionary<UnityEngine.Object,HealthVisual260>();
        HealthVisual260 HealthView(UnityEngine.Object actor,HeroStats stats){if(!healthViews.TryGetValue(actor,out var view)){view=new HealthVisual260();view.Observe(stats.Health,stats.MaxHealth,0);healthViews.Add(actor,view);}return view;}
        void LateUpdate(){float dt=state==State.Paused?0:Time.deltaTime;if(Hero&&Hero.Data!=null){var h=Hero.Data.Stats;HealthView(Hero,h).Observe(h.Health,h.MaxHealth,dt);}if(Enemies!=null)foreach(var e in Enemies)if(e&&e.Data!=null){var h=e.Data.Stats;HealthView(e,h).Observe(h.Health,h.MaxHealth,dt);}}
        readonly List<FloatingText> floats=new List<FloatingText>();
        struct FloatingText {public Vector3 pos;public string text;public Color color;public float until;}
        bool autoPlay, capture;
        float autoStarted, nextTrace;
        static bool verifyRestart;
        public bool Running => state==State.Playing;
        void Awake() {
            Instance=this;Time.timeScale=1;
            Physics.IgnoreLayerCollision(2,2,true); // Actors do not become moving platforms for each other.
            Application.targetFrameRate=60;
            Hero=FindFirstObjectByType<HeroController>();
            Enemies=FindObjectsByType<EnemyController>(FindObjectsSortMode.None);
            Array.Sort(Enemies,(a,b)=>a.transform.position.x.CompareTo(b.transform.position.x));
            items=FindObjectsByType<Collectible>(FindObjectsSortMode.None);
            traps=FindObjectsByType<SpikeHazard>(FindObjectsSortMode.None);
            try {
                Hero.Initialize();foreach(var enemy in Enemies) enemy.Initialize();
                Debug.Log("DUNGEO_NATIVE_READY HP="+Hero.Data.Stats.Health+" handles="+NativeActor.dh_active_handles());
            } catch(Exception e) {state=State.Error;error="Не удалось загрузить C++-библиотеку.\n"+e.Message;Debug.LogException(e);}
            var args=Environment.GetCommandLineArgs();
            autoPlay=Array.IndexOf(args,"--self-test")>=0;
            int index=Array.IndexOf(args,"--capture");capture=index>=0 && index+1<args.Length;
            if(state!=State.Error && (autoPlay || capture)) {state=State.Playing;autoStarted=Time.time;}
            if(autoPlay && verifyRestart) {
                bool clean=Hero.Data.Stats.Health==100 && Hero.Data.Stats.Experience==0 && Hero.Data.Stats.Potions==3 && Relics==0 && NativeActor.dh_active_handles()==4;
                Debug.Log(clean?"DUNGEO_RESTART_TEST_PASSED":"DUNGEO_RESTART_TEST_FAILED");
                verifyRestart=false;Application.Quit(clean?0:4);
            }
            if(capture) StartCoroutine(Capture(args[index+1]));
        }
        void Update() {
            if(state==State.Title && Input.GetKeyDown(KeyCode.Return)) state=State.Playing;
            if(Input.GetKeyDown(KeyCode.Escape) && (state==State.Playing || state==State.Paused)) {
                state=state==State.Playing?State.Paused:State.Playing;
                Time.timeScale=state==State.Paused?0:1;
            }
            if(state!=State.Playing) return;
            float move=(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0);
            bool jump=Input.GetKeyDown(KeyCode.Space), attack=Input.GetKeyDown(KeyCode.J), potion=Input.GetKeyDown(KeyCode.H);
            if(autoPlay) AutoInput(out move,out jump,out attack,out potion);
            Hero.Tick(move,jump,attack,potion);
            if(state!=State.Playing) return;
            foreach(var enemy in Enemies) {enemy.Tick(Hero);if(state!=State.Playing) break;}
            if(state!=State.Playing) return;
            foreach(var trap in traps) trap.Tick(Hero);
            foreach(var item in items) item.Tick(Hero);
            CheckState();
            if(autoPlay && Time.time>nextTrace) {
                nextTrace=Time.time+2;
                string trace="";foreach(var e in Enemies)trace+=" ["+e.transform.position.ToString("F2")+":"+e.Data.Stats.Health+"]";
                Debug.Log("AUTO hero="+Hero.transform.position.ToString("F2")+" hp="+Hero.Data.Stats.Health+" relics="+Relics+trace);
            }
            if(autoPlay && Time.time-autoStarted>45) {
                Debug.LogError("DUNGEO_PLAYTHROUGH_TIMEOUT x="+Hero.transform.position.x+" relics="+Relics);Application.Quit(2);
            }
        }
        void AutoInput(out float move,out bool jump,out bool attack,out bool potion) {
            move=1;jump=false;attack=false;potion=Hero.Data.Stats.Health<60;
            foreach(var e in Enemies) if(e.Alive && Mathf.Abs(e.transform.position.x-Hero.transform.position.x)<4) {
                float dx=e.transform.position.x-Hero.transform.position.x;
                float dy=Mathf.Abs(e.transform.position.y-Hero.transform.position.y);
                if(dy>0.8f) {
                    move=1;
                    if(dx>0.5f && dx<2 && Hero.Grounded) jump=true;
                } else {
                    float side=dx>=0?-1:1;
                    float toStand=e.transform.position.x+side*1.4f-Hero.transform.position.x;
                    move=Mathf.Abs(toStand)<0.12f?-side*0.015f:Mathf.Sign(toStand);
                    attack=Mathf.Abs(dx)<1.8f;
                }
                break;
            }
            float x=Hero.transform.position.x;
            float[] dangers={6,9.4f,14,16,23.4f,27.5f,28,30.4f};
            foreach(float front in dangers) if(front-x>0 && front-x<1.35f && Hero.Grounded && move>0.1f) jump=true;
        }
        public void CheckState() {
            if(state!=State.Playing) return;
            if(Hero.Data.Stats.Health<=0) state=State.Lost;
            else if(Hero.transform.position.x>=36 && Relics==3 && AliveCount()==0) state=State.Won;
            if(autoPlay && (state==State.Won || state==State.Lost)) {
                Debug.Log(state==State.Won?"DUNGEO_PLAYTHROUGH_WON":"DUNGEO_PLAYTHROUGH_LOST");
                if(state==State.Won) {verifyRestart=true;Restart();}
                else Application.Quit(3);
            }
        }
        int AliveCount() {int n=0;foreach(var e in Enemies)if(e.Alive)++n;return n;}
        public void CollectRelic() {++Relics;Notify("Реликвия найдена · "+Relics+" / 3",true);}
        public void Notify(string message,bool good) {notice=message;noticeUntil=Time.time+3;}
        public void SpawnText(Vector3 p,string message,Color color) {floats.Add(new FloatingText{pos=p,text=message,color=color,until=Time.time+0.9f});}
        public void Restart() {Time.timeScale=1;SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);}
        IEnumerator Capture(string path) {
            yield return new WaitForSeconds(0.8f);yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(path);
            for(int i=0;i<10;i++) yield return null;
            Debug.Log("DUNGEO_CAPTURE="+path);Application.Quit();
        }
        void Styles() {
            if(heading!=null) return;
            var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            heading=new GUIStyle{font=font,fontSize=32,fontStyle=FontStyle.Bold,normal={textColor=Color.white}};
            text=new GUIStyle{font=font,fontSize=18,normal={textColor=new Color(0.88f,0.91f,0.94f)}};
            small=new GUIStyle(text){fontSize=13};
            button=new GUIStyle(GUI.skin.button){font=font,fontSize=20,padding=new RectOffset(20,20,10,10)};
        }
        static readonly Color Ink=new Color(0.035f,0.055f,0.085f,0.96f);
        static readonly Color Gold=new Color(0.95f,0.72f,0.36f);
        static readonly Color Aqua=new Color(0.29f,0.88f,0.82f);
        void Panel(Rect rect,Color color) {GUI.color=color;GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=Color.white;}
        void OnGUI() {
            Styles();
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/800f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-800*scale)/2,0),Quaternion.identity,Vector3.one*scale);
            Panel(new Rect(0,0,1280,100),Ink);
            GUI.Label(new Rect(30,17,570,45),"DUNGEO HERO",heading);
            GUI.color=Gold;GUI.Label(new Rect(32,62,600,25),"ХРАНИЛИЩЕ ЯНТАРЯ  /  ПЕРВАЯ ЭКСПЕДИЦИЯ",small);GUI.color=Color.white;
            if(state==State.Error) {Overlay("ОШИБКА ПОДКЛЮЧЕНИЯ",error,false);return;}
            if(Hero==null || Hero.Data==null) return;
            var s=Hero.Data.Stats;
            HealthBars260.Hero(new Rect(936,8,324,86),HealthView(Hero,s),"ЗЕЛЬЯ "+s.Potions);
            Panel(new Rect(0,748,1280,52),Ink);
            GUI.color=Gold;GUI.Label(new Rect(30,760,800,26),"РЕЛИКВИИ  "+Relics+" / 3     СТРАЖИ  "+AliveCount()+"     ЗЕЛЬЯ  "+s.Potions,text);GUI.color=Color.white;
            if(state==State.Playing) {
                GUI.Label(new Rect(30,116,1150,30),"Соберите три реликвии, победите стражей и откройте ворота справа.",text);
                if(Time.time<noticeUntil) {GUI.color=Gold;GUI.Label(new Rect(30,153,1150,30),notice,text);GUI.color=Color.white;}
            }
            var cam=Camera.main;
            if(cam && state==State.Playing) foreach(var enemy in Enemies) if(enemy.Alive) {
                var p=cam.WorldToScreenPoint(enemy.transform.position+Vector3.up*2.35f);
                float gx=(p.x-(Screen.width-1280*scale)/2)/scale;
                float gy=((Screen.height-p.y)-(Screen.height-800*scale)/2)/scale;
                var es=enemy.Data.Stats;
                HealthBars260.Enemy(new Rect(gx-43,gy,86,9),HealthView(enemy,es),enemy.WindingUp,enemy.kind==3);
                if(enemy.WindingUp) {GUI.color=Gold;GUI.Label(new Rect(gx-5,gy-28,25,30),"!",text);GUI.color=Color.white;}
            }
            for(int i=floats.Count-1;i>=0;--i) {
                var f=floats[i];if(Time.time>f.until){floats.RemoveAt(i);continue;}
                if(!cam)continue;
                var p=cam.WorldToScreenPoint(f.pos+Vector3.up*(0.9f-(f.until-Time.time)));
                GUI.color=f.color;
                GUI.Label(new Rect((p.x-(Screen.width-1280*scale)/2)/scale-20,((Screen.height-p.y)-(Screen.height-800*scale)/2)/scale,160,30),f.text,text);
                GUI.color=Color.white;
            }
            if(state==State.Title) Overlay("DUNGEO HERO","Прыгайте через пропасти. Сражайтесь со стражами.\nВерните три реликвии из древнего хранилища.",true);
            else if(state==State.Paused) Overlay("ПАУЗА","Экспедиция ждёт вашего возвращения.",true);
            else if(state==State.Won) Overlay("ХРАНИЛИЩЕ ОТКРЫТО","Все стражи повержены. Все реликвии у вас.\nЭкспедиция завершена!",true);
            else if(state==State.Lost) Overlay("ЭКСПЕДИЦИЯ ПРЕРВАНА","Подземелье оказалось сильнее. Попробуйте ещё раз.",true);
        }
        void Overlay(string title,string subtitle,bool controls) {
            Panel(new Rect(0,100,1280,606),new Color(0.025f,0.04f,0.065f,0.88f));
            GUI.color=Gold;GUI.Label(new Rect(280,270,900,60),title,heading);GUI.color=Color.white;
            GUI.Label(new Rect(280,342,900,90),subtitle,text);
            if(!controls)return;
            string label=state==State.Title?"Начать экспедицию  [Enter]":state==State.Paused?"Продолжить  [Esc]":"Начать заново";
            if(GUI.Button(new Rect(280,442,430,55),label,button)) {
                if(state==State.Title||state==State.Paused){state=State.Playing;Time.timeScale=1;}else Restart();
            }
            if(GUI.Button(new Rect(280,512,190,45),"Выйти",button)) {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying=false;
#else
                Application.Quit();
#endif
            }
        }
        void OnDestroy(){healthViews.Clear();if(Instance==this){Time.timeScale=1;Instance=null;}}
    }
}
