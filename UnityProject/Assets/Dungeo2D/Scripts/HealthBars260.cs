using UnityEngine;
namespace DungeoHero.TwoD {
    // Read-only presentation state; never writes to a character or the combat model.
    public sealed class HealthVisual260 {
        public int Health {get;private set;}
        public int Maximum {get;private set;}
        public float Fill {get;private set;}
        public float Trail {get;private set;}
        public float HitFlash {get;private set;}
        public float Clock {get;private set;}
        public float Ratio=>Maximum>0?Mathf.Clamp01((float)Health/Maximum):0;
        public bool Critical=>Maximum>0&&Health>0&&Ratio<=.25f;
        bool ready;float delay;
        public void Observe(int health,int maximum,float dt){maximum=Mathf.Max(0,maximum);health=Mathf.Clamp(health,0,maximum);dt=Mathf.Max(0,dt);
            if(!ready){Health=health;Maximum=maximum;Fill=Trail=Ratio;ready=true;return;}
            if(dt<=0)return;
            Clock+=dt;
            if(maximum!=Maximum){Health=health;Maximum=maximum;Fill=Trail=Ratio;HitFlash=delay=0;return;}
            if(health<Health){HitFlash=1;delay=.32f;Trail=Mathf.Max(Trail,Fill);}
            else if(health>Health){Trail=Fill;delay=0;HitFlash=0;}
            Health=health;Maximum=maximum;float target=Ratio;
            Fill=Mathf.Lerp(Fill,target,1-Mathf.Exp(-dt*16));if(Mathf.Abs(Fill-target)<.0005f)Fill=target;
            if(delay>0)delay=Mathf.Max(0,delay-dt);else Trail=Mathf.MoveTowards(Trail,target,dt*.7f);
            Trail=Mathf.Clamp01(Mathf.Max(Trail,Fill));HitFlash=Mathf.Max(0,HitFlash-dt*3.6f);
        }
    }
    public static class HealthBars260 {
        static Texture2D gradient,heart,crown;
        static GUIStyle label,number,tiny,bossName,right,enemyNumber;
        public static readonly Color HeroColor=new Color(.27f,.89f,.74f),EnemyColor=new Color(.94f,.35f,.38f),Gold=new Color(.97f,.73f,.39f),Ink=new Color(.025f,.041f,.065f,.97f);
        static void Initialize(){if(gradient)return;gradient=new Texture2D(2,32,TextureFormat.RGBA32,false){name="Health vertical light",filterMode=FilterMode.Bilinear,hideFlags=HideFlags.HideAndDontSave};for(int y=0;y<32;y++)for(int x=0;x<2;x++){float light=Mathf.Lerp(.66f,1,y/31f);gradient.SetPixel(x,y,new Color(light,light,light,1));}gradient.Apply();
            heart=Icon(false);crown=Icon(true);var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");label=new GUIStyle{font=font,fontSize=12,fontStyle=FontStyle.Bold,normal={textColor=new Color(.7f,.78f,.84f)},clipping=TextClipping.Clip};number=new GUIStyle(label){fontSize=19,normal={textColor=Color.white},alignment=TextAnchor.MiddleRight};tiny=new GUIStyle(label){fontSize=11,fontStyle=FontStyle.Normal};bossName=new GUIStyle(label){fontSize=19,normal={textColor=new Color(.97f,.93f,.87f)}};right=new GUIStyle(tiny){alignment=TextAnchor.MiddleRight};enemyNumber=new GUIStyle(tiny){fontSize=10,alignment=TextAnchor.MiddleCenter,normal={textColor=new Color(.86f,.9f,.94f)}};
        }
        static Texture2D Icon(bool isCrown){var t=new Texture2D(32,32,TextureFormat.RGBA32,false){name=isCrown?"Boss crown":"Health heart",filterMode=FilterMode.Bilinear,hideFlags=HideFlags.HideAndDontSave};for(int y=0;y<32;y++)for(int x=0;x<32;x++){float coverage=0;for(int sy=0;sy<2;sy++)for(int sx=0;sx<2;sx++){float u=(x+(sx+.5f)/2)/32f,v=(y+(sy+.5f)/2)/32f;bool inside;if(isCrown){float top=.4f+.4f*Mathf.Abs(Mathf.Cos((u-.5f)*Mathf.PI*2));inside=u>.1f&&u<.9f&&v>.16f&&v<top&&v<.85f;}else{float a=(u-.5f)*2.5f,b=(v-.48f)*2.5f;float q=a*a+b*b-1;inside=q*q*q-a*a*b*b*b<0;}if(inside)coverage+=.25f;}t.SetPixel(x,y,new Color(1,1,1,coverage));}t.Apply();return t;}
        static Rect Inset(Rect r,float amount)=>new Rect(r.x+amount,r.y+amount,Mathf.Max(0,r.width-amount*2),Mathf.Max(0,r.height-amount*2));
        public static void Round(Rect r,Color color,float radius=7){if(r.width<=0||r.height<=0)return;GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,Mathf.Min(radius,Mathf.Min(r.width,r.height)/2));}
        static void IconDraw(Rect r,Texture texture,Color color){var previous=GUI.color;GUI.color=color;GUI.DrawTexture(r,texture);GUI.color=previous;}
        static void Shell(Rect rect,Color accent,float flash=0){Round(new Rect(rect.x,rect.y+4,rect.width,rect.height),new Color(0,0,0,.28f),11);Round(rect,Color.Lerp(new Color(.16f,.22f,.29f,.96f),accent,flash*.65f),10);Round(Inset(rect,1),Ink,9);Round(new Rect(rect.x+1,rect.y+13,3,rect.height-26),new Color(accent.r,accent.g,accent.b,.7f),2);}
        static Color FillColor(HealthVisual260 state,Color healthy)=>state.Critical?new Color(1,.34f,.32f):healthy;
        static void Meter(Rect rect,HealthVisual260 state,Color color,int ticks){Round(new Rect(rect.x-1,rect.y-1,rect.width+2,rect.height+2),new Color(.015f,.022f,.032f),6);Round(rect,new Color(.10f,.14f,.19f),5);if(state.Trail>state.Fill+.001f)Round(new Rect(rect.x,rect.y,rect.width*state.Trail,rect.height),new Color(1,.68f,.39f,.72f),5);
            if(state.Fill>0){var fill=new Rect(rect.x,rect.y,rect.width*Mathf.Clamp01(state.Fill),rect.height);GUI.DrawTexture(fill,gradient,ScaleMode.StretchToFill,true,0,color,0,Mathf.Min(5,fill.width/2));Round(new Rect(fill.x+2,fill.y+1,Mathf.Max(0,fill.width-4),1),new Color(1,1,1,.28f),1);if(fill.width>5)Round(new Rect(fill.xMax-2,fill.y+2,1,fill.height-4),new Color(1,1,1,.55f),1);}
            for(int i=1;i<ticks;i++)Round(new Rect(rect.x+rect.width*i/ticks,rect.y+1,1,rect.height-2),new Color(.015f,.025f,.04f,.4f),0);
        }
        public static void Hero(Rect rect,HealthVisual260 state,string detail){Initialize();var color=FillColor(state,HeroColor);float pulse=state.Critical?.13f+.08f*Mathf.Sin(state.Clock*4):0;Shell(rect,color,Mathf.Max(state.HitFlash,pulse));Round(new Rect(rect.x+14,rect.y+14,27,27),new Color(color.r,color.g,color.b,.13f),8);IconDraw(new Rect(rect.x+19,rect.y+19,17,17),heart,color);GUI.Label(new Rect(rect.x+51,rect.y+14,130,19),"ГЕРОЙ",label);GUI.Label(new Rect(rect.x+165,rect.y+11,rect.width-183,27),state.Health+" / "+state.Maximum,number);Meter(new Rect(rect.x+17,rect.y+43,rect.width-34,13),state,color,4);GUI.Label(new Rect(rect.x+17,rect.y+65,rect.width-34,16),detail,tiny);}
        public static void Enemy(Rect rect,HealthVisual260 state,bool warning,bool elite){Initialize();Color accent=warning?Gold:EnemyColor;Round(new Rect(rect.x-5,rect.y-5,rect.width+10,30),new Color(0,0,0,.2f),6);Round(new Rect(rect.x-4,rect.y-4,rect.width+8,28),Color.Lerp(new Color(.035f,.052f,.078f,.94f),accent,state.HitFlash*.3f),5);if(warning)Round(new Rect(rect.x-4,rect.y-4,rect.width+8,2),Gold,1);Meter(rect,state,FillColor(state,EnemyColor),0);GUI.Label(new Rect(rect.x,rect.y+11,rect.width,13),(elite?"◆  ":"")+state.Health+" / "+state.Maximum,enemyNumber);}
        public static void Boss(Rect rect,HealthVisual260 state,string name,int phase,int phases,bool ancient=false){
            Initialize();
            Color accent=ancient?new Color(1,.48f,.22f):phase>=2?new Color(1,.43f,.31f):EnemyColor;
            Shell(rect,accent,state.HitFlash);
            Round(new Rect(rect.x+17,rect.y+13,30,29),new Color(accent.r,accent.g,accent.b,.13f),8);
            IconDraw(new Rect(rect.x+21,rect.y+16,22,21),crown,Gold);
            GUI.Label(new Rect(rect.x+59,rect.y+16,rect.width-360,25),name,bossName);
            if(phases>1)GUI.Label(new Rect(rect.xMax-290,rect.y+14,64,25),"ФАЗА "+phase+" / "+phases,right);
            GUI.Label(new Rect(rect.xMax-220,rect.y+13,rect.width>700?195:190,25),state.Health.ToString("N0")+" / "+state.Maximum.ToString("N0"),number);
            Meter(new Rect(rect.x+22,rect.y+47,rect.width-44,13),state,FillColor(state,accent),phases>1?4:0);
        }
        public static void Release(){foreach(var t in new[]{gradient,heart,crown})if(t)Object.Destroy(t);gradient=heart=crown=null;label=number=tiny=bossName=right=enemyNumber=null;}
    }
}
