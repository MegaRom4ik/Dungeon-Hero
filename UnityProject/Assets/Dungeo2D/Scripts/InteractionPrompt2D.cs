using UnityEngine;

namespace DungeoHero.TwoD {
    public static class InteractionPrompt2D {
        static readonly GUIContent Caption=new GUIContent();
        static readonly Color Border=new Color(.30f,.38f,.46f,.96f);
        static readonly Color Surface=new Color(.075f,.11f,.15f,.95f);
        static readonly Color KeyEdge=new Color(.68f,.48f,.26f);
        static readonly Color KeyFace=new Color(.26f,.19f,.12f);
        static GUIStyle captionStyle,keyStyle,statusStyle;

        public static void Draw(string caption,bool inspected=false,float bottomMargin=20){
            if(string.IsNullOrEmpty(caption))return;
            Initialize();
            Caption.text=caption;
            float width=Mathf.Clamp(Mathf.Ceil(captionStyle.CalcSize(Caption).x)+73,180,560);
            float textWidth=width-73;
            float textHeight=Mathf.Ceil(captionStyle.CalcHeight(Caption,textWidth));
            float contentHeight=textHeight+(inspected?17:0);
            float height=Mathf.Max(52,contentHeight+22);

            var matrix=GUI.matrix;
            var color=GUI.color;
            GUI.color=Color.white;
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/800f);
            GUI.matrix=Matrix4x4.TRS(new Vector3(22*scale,Screen.height-(bottomMargin+height)*scale,0),
                Quaternion.identity,Vector3.one*scale);

            HealthBars260.Round(new Rect(0,4,width,height),new Color(0,0,0,.30f),13);
            HealthBars260.Round(new Rect(0,0,width,height),Border,13);
            HealthBars260.Round(new Rect(1,1,width-2,height-2),Surface,12);

            float keyY=(height-31)*.5f;
            HealthBars260.Round(new Rect(12,keyY,32,31),KeyEdge,8);
            HealthBars260.Round(new Rect(13,keyY+1,30,28),KeyFace,7);
            GUI.Label(new Rect(12,keyY,32,30),"E",keyStyle);

            float textY=(height-contentHeight)*.5f;
            GUI.Label(new Rect(57,textY,textWidth,textHeight),Caption,captionStyle);
            if(inspected)GUI.Label(new Rect(57,textY+textHeight,textWidth,17),"Осмотрено",statusStyle);
            GUI.matrix=matrix;
            GUI.color=color;
        }

        static void Initialize(){
            if(captionStyle!=null)return;
            var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            captionStyle=new GUIStyle{
                font=font,fontSize=17,fontStyle=FontStyle.Bold,wordWrap=true,alignment=TextAnchor.MiddleLeft,
                normal={textColor=new Color(.95f,.94f,.89f)}
            };
            keyStyle=new GUIStyle(captionStyle){
                fontSize=16,wordWrap=false,alignment=TextAnchor.MiddleCenter,
                normal={textColor=new Color(.99f,.83f,.59f)}
            };
            statusStyle=new GUIStyle(captionStyle){
                fontSize=13,fontStyle=FontStyle.Normal,wordWrap=false,
                normal={textColor=new Color(.65f,.79f,.76f)}
            };
        }
    }
}
