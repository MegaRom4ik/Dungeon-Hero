#if UNITY_EDITOR
using UnityEngine;
using DungeoHero.TwoD;
public sealed class HealthHudPreviewDriver260 : MonoBehaviour {
    public bool Showcase;
    HealthVisual260 full,hit,critical,enemy,elite,bronn,ruler,dragon;
    GUIStyle title,small;
    HealthVisual260 Sample(int hp,int max,bool damaged=false){var v=new HealthVisual260();v.Observe(damaged?max:hp,max,0);if(damaged)v.Observe(hp,max,.11f);return v;}
    void OnGUI(){if(!Showcase){var game=Dungeo2DGame.Instance;if(game)game.DrawInterface();return;}
        if(full==null){full=Sample(100,100);hit=Sample(62,100,true);critical=Sample(22,100);enemy=Sample(31,50,true);elite=Sample(76,100);bronn=Sample(247,360,true);ruler=Sample(118,360,true);dragon=Sample(999981,999999);var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");title=new GUIStyle{font=font,fontSize=27,fontStyle=FontStyle.Bold,normal={textColor=new Color(.95f,.92f,.85f)}};small=new GUIStyle(title){fontSize=14,fontStyle=FontStyle.Normal,normal={textColor=new Color(.58f,.68f,.75f)}};}
        GUI.matrix=Matrix4x4.identity;HealthBars260.Round(new Rect(0,0,Screen.width,Screen.height),new Color(.018f,.03f,.048f),0);float s=Mathf.Min(Screen.width/1280f,Screen.height/800f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*s)/2,(Screen.height-800*s)/2,0),Quaternion.identity,Vector3.one*s);
        GUI.Label(new Rect(74,38,1130,45),"DUNGEON HERO  /  НОВЫЕ ИНДИКАТОРЫ ЗДОРОВЬЯ",title);GUI.Label(new Rect(76,92,1100,26),"ГЕРОЙ    ·    ПОЛНОЕ ЗДОРОВЬЕ / СЛЕД УРОНА / НИЗКОЕ ЗДОРОВЬЕ",small);
        HealthBars260.Hero(new Rect(76,133,324,86),full,"ЗЕЛЬЯ 3");HealthBars260.Hero(new Rect(478,133,324,86),hit,"ЗЕЛЬЯ 2");HealthBars260.Hero(new Rect(880,133,324,86),critical,"ЗЕЛЬЯ 1");
        GUI.Label(new Rect(76,257,1120,26),"ПРОТИВНИКИ    ·    ОКРУГЛЁННЫЙ КОНТУР / УРОН / ПРЕДУПРЕЖДЕНИЕ / ЭЛИТА",small);HealthBars260.Enemy(new Rect(95,309,86,9),full,false,false);HealthBars260.Enemy(new Rect(302,309,86,9),enemy,false,false);HealthBars260.Enemy(new Rect(509,309,86,9),enemy,true,false);HealthBars260.Enemy(new Rect(716,309,86,9),elite,false,true);
        HealthBars260.Boss(new Rect(76,376,1128,72),bronn,"БРОНН",1,2);HealthBars260.Boss(new Rect(76,483,1128,72),ruler,"РЕДКЛИФФ",2,2);HealthBars260.Boss(new Rect(76,590,1128,72),dragon,"ДРАКОН",0,0,ancient:true);GUI.Label(new Rect(76,726,1120,32),"Единый стиль для всех глав. Макет использует тот же код, что и игровой интерфейс.",small);
    }
}

#endif
