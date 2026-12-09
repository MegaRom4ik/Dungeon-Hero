using UnityEngine;

namespace DungeoHero.TwoD {
    public sealed partial class FinaleWorld230 {
        public const float PrisonLockX=-1.16f, PrisonLockY=.66f;
        public const float PrisonUnlockTime=2.9f, PrisonGateOpensAt=3.25f, PrisonGateClearsAt=4.7f;
        const float GateCenter=.86f, GateWidth=2.96f, GateHeight=2.64f, PrisonThreshold=-.02f;
        Transform prison, gate;
        SpriteRenderer key, doorLight, lockGlow;

        void BuildPrison(){
            prison=new GameObject("Finale prison set").transform;
            prison.SetParent(scenery,false);
            gate=new GameObject("Prison grille on vertical rails").transform;
            gate.SetParent(prison,false);
            ForgedGrille2D.Create(gate,new Vector2(Origin+GateCenter,PrisonThreshold),
                new Vector2(GateWidth,GateHeight),new Color(.80f,.83f,.87f),12,true);
            var stone=Resources.Load<Sprite>("Gate350/StoneGateFrame");
            var frame=Art("Prison stone frame",stone,new Vector2(GateCenter,1.5f),
                new Vector2(GateWidth/.645f,GateHeight/.82f),13,new Color(.82f,.83f,.89f),prison);
            frame.transform.position+=Vector3.up*(PrisonThreshold-frame.bounds.min.y);

            Art("Cell interior shadow",soft,new Vector2(GateCenter,1.37f),
                new Vector2(GateWidth*1.42f,GateHeight*1.8f),3,new Color(.012f,.018f,.028f,.88f),prison);
            doorLight=Art("Lantern light through the prison doorway",soft,new Vector2(-.85f,1.05f),
                new Vector2(5.2f,3.7f),5,Color.clear,prison);

            if(prisonFloor){
                for(int i=-2;i<2;i++){
                    const float tileWidth=6;
                    float height=tileWidth*prisonFloor.bounds.size.y/prisonFloor.bounds.size.x;
                    // Use the same art origin as the playable dungeon, including the transparent margin.
                    Art("Prison stone walkway",prisonFloor,new Vector2(i*tileWidth,-1.4642f),
                        new Vector2(tileWidth,height),1,new Color(.69f,.72f,.80f),prison);
                }
            }
            BuildLock();
            key=Art("Key in the hero's hand",cellKey,new Vector2(PrisonLockX,PrisonLockY),
                new Vector2(.30f,.30f*cellKey.bounds.size.y/cellKey.bounds.size.x),16,Color.white,prison);
        }

        void BuildLock(){
            Vector2 lockCenter=new Vector2(PrisonLockX,PrisonLockY);
            Art("Iron lock plate",flat,lockCenter,new Vector2(.24f,.31f),14,new Color(.19f,.155f,.12f),prison);
            Art("Inset bronze lock",flat,lockCenter,new Vector2(.18f,.23f),15,new Color(.33f,.27f,.20f),prison);
            Art("Lock bevel",flat,lockCenter+new Vector2(0,.108f),new Vector2(.18f,.015f),16,new Color(.60f,.49f,.31f),prison);
            foreach(float x in new[]{-.065f,.065f})
                Art("Brass lock rivet",soft,lockCenter+new Vector2(x,.076f),new Vector2(.035f,.035f),16,new Color(.70f,.58f,.39f),prison);
            Art("Keyhole",soft,lockCenter,new Vector2(.078f,.14f),16,new Color(.027f,.022f,.02f),prison);
            lockGlow=Art("Glint on the lock",soft,lockCenter,new Vector2(.49f,.45f),15,Color.clear,prison);
        }

        public void PosePrison(float time,bool rescue){
            if(scene!=0)return;
            float opening=rescue?Mathf.SmoothStep(0,1,Mathf.InverseLerp(PrisonGateOpensAt,PrisonGateClearsAt,time)):0;
            gate.localPosition=Vector3.up*(opening*(GateHeight+.05f));
            float lockedLight=.16f+Mathf.Sin(time*7.4f)*.025f;
            float fading=rescue?1:Mathf.Lerp(1,.29f,Mathf.SmoothStep(0,1,time/3.5f));
            doorLight.color=new Color(.94f,.50f,.18f,(lockedLight+.23f*opening)*fading);
            lockGlow.color=new Color(1,.66f,.29f,rescue?.55f*Mathf.Clamp01(1-Mathf.Abs(time-PrisonUnlockTime)*3):0);

            key.enabled=rescue&&time>=1.91f&&time<3.31f;
            float insert=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.91f,2.62f,time));
            float turn=Mathf.SmoothStep(0,1,Mathf.InverseLerp(2.62f,PrisonUnlockTime,time));
            key.transform.rotation=Quaternion.Euler(0,0,Mathf.Lerp(6,-37,turn));
            var keyhole=new Vector3(Origin+PrisonLockX-.085f*(1-insert),Mathf.Lerp(.80f,PrisonLockY,insert),0);
            key.transform.position=keyhole-key.transform.TransformVector(Vector3.right*(cellKey.bounds.size.x*.40f));

            for(int i=0;i<people.Count;i++){
                var person=people[i];
                float inside=-.12f+i*.43f;
                float step=rescue?Mathf.SmoothStep(0,1,Mathf.InverseLerp(PrisonGateClearsAt+.12f+i*.18f,7.05f+i*.21f,time)):0;
                float x=Mathf.Lerp(inside,-6.45f+i*.69f,step);
                person.transform.position=new Vector3(Origin+x,PrisonThreshold,0);
                person.transform.rotation=Quaternion.Euler(0,0,step>0&&step<1?Mathf.Sin(time*9+i*.9f)*2.3f:0);
                person.flipX=false;
                person.sortingOrder=10;
                var insideTint=rescue?new Color(.58f,.55f,.54f):new Color(.31f,.34f,.43f)*Mathf.Lerp(1,.62f,1-fading);
                insideTint.a=1;
                person.color=Color.Lerp(insideTint,new Color(.95f,.85f,.71f),rescue?Mathf.Max(step,opening*.4f):0);
            }
        }
    }
}
