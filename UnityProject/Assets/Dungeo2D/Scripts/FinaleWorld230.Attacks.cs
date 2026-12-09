using UnityEngine;

namespace DungeoHero.TwoD {
    public sealed partial class FinaleWorld230 {
        enum Effect { Jet, Debris, FallingStone, Eruption, Fissure }
        static readonly int EffectProperty=Shader.PropertyToID("_Effect");
        static readonly int SeedProperty=Shader.PropertyToID("_Seed");
        static readonly Color HotSpark=new Color(1,.76f,.34f,.92f);
        readonly SpriteRenderer[] attackLayers=new SpriteRenderer[8];
        Material attackMaterial;
        MaterialPropertyBlock attackProperties;
        float nextAttackSpark;

        void Layer(int slot,Effect kind,Vector2 center,Vector2 size,float phase,float opacity,float angle=0){
            if(!attackMaterial){
                var shader=Resources.Load<Shader>("DragonAttack");
                if(!shader||!shader.isSupported)return;
                attackMaterial=new Material(shader);
                attackProperties=new MaterialPropertyBlock();
            }
            var art=attackLayers[slot];
            if(!art){
                art=Art("Dragon effect "+slot,flat,Vector2.zero,Vector2.one,14,Color.white);
                art.sharedMaterial=attackMaterial;
                attackLayers[slot]=art;
            }
            art.sortingOrder=kind==Effect.Fissure?1:14;
            art.transform.SetPositionAndRotation(center,Quaternion.Euler(0,0,angle));
            art.transform.localScale=new Vector3(size.x,size.y,1);
            attackProperties.SetVector(EffectProperty,new Vector4((int)kind,clock,phase,opacity));
            attackProperties.SetFloat(SeedProperty,slot*7.3f);
            art.SetPropertyBlock(attackProperties);
            art.enabled=true;
        }

        public void Warn(FinaleChapter230.Attack attack,float target,float progress){
            float center,width;
            switch(attack){
                case FinaleChapter230.Attack.Breath:
                    center=-3.9f;
                    width=7;
                    breathGlow.transform.localScale=Vector3.one*Mathf.Lerp(1.4f,2.15f,progress);
                    break;
                case FinaleChapter230.Attack.Shockwave:
                    center=3.9f;
                    width=3.4f;
                    break;
                case FinaleChapter230.Attack.Meteors:
                    center=target;
                    width=2.9f;
                    break;
                default:
                    center=0;
                    width=15;
                    break;
            }
            Layer(0,Effect.Fissure,new Vector2(Origin+center,.12f),new Vector2(width,.38f),progress,
                Mathf.Lerp(.38f,.94f,progress));
        }

        public void Breath(float progress){
            HideLayer(0);
            Vector2 mouth=Mouth;
            Vector2 end=new Vector2(Origin-8,.46f);
            Vector2 direction=end-mouth;
            float angle=Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg;
            float release=Mathf.Lerp(.52f,1,Mathf.Clamp01(progress*9));
            float opacity=1-Mathf.SmoothStep(0,.70f,Mathf.InverseLerp(.82f,1,progress));
            Layer(1,Effect.Jet,mouth+direction*(release*.5f),new Vector2(direction.magnitude*release,3.15f),
                progress,opacity,angle);
            Layer(2,Effect.Fissure,new Vector2(Origin-3.9f,.11f),new Vector2(7,.4f),progress,opacity*.85f);
            breathGlow.transform.localScale=Vector3.one*2.1f;
            if(!SparkBeat(.055f))return;
            Emit(Vector2.Lerp(mouth,end,.16f+Mathf.Repeat(clock*1.45f,.71f)),5,HotSpark,2.1f,1.5f);
        }

        public void Shock(float progress){
            HideLayer(0);
            float front=Origin+3.9f-progress*16;
            Layer(1,Effect.Debris,new Vector2(front+.36f,.69f),new Vector2(2.9f,1.38f),progress,.97f);
            // A brief secondary rolling wake trails the damaging front.
            Layer(2,Effect.Debris,new Vector2(front+1.72f,.40f),new Vector2(2.8f,.85f),progress,.52f);
            Layer(3,Effect.Fissure,new Vector2(front+.95f,.08f),new Vector2(3.3f,.25f),progress,.92f);
            if(SparkBeat(.065f)){
                Emit(new Vector2(front,.16f),5,HotSpark,1.9f,1.5f);
                Emit(new Vector2(front+.75f,.18f),5,new Color(.55f,.32f,.22f,.84f),1.5f,2.25f);
            }
        }

        public void Meteor(float x,float progress){
            const float touchdown=.85f;
            var impactSite=new Vector2(Origin+x,.12f);
            if(progress>=touchdown){
                for(int i=1;i<=3;i++)HideLayer(i);
                float fade=Mathf.InverseLerp(touchdown,1,progress);
                Layer(4,Effect.Eruption,impactSite+Vector2.up*.66f,new Vector2(2.9f,1.43f),fade,1-fade*.76f);
                Layer(0,Effect.Fissure,impactSite,new Vector2(2.9f,.4f),fade,1);
                return;
            }

            float travel=Mathf.Pow(progress/touchdown,1.35f);
            for(int i=0;i<3;i++){
                Vector2 start=impactSite+new Vector2(2.4f+i*1.1f,7.8f+i*1.3f);
                Vector2 destination=impactSite+Vector2.right*((i-1)*.68f);
                Vector2 nose=Vector2.Lerp(start,destination,travel);
                Vector2 trail=(start-destination).normalized;
                float length=i==1?3.1f:2.35f;
                float angle=Mathf.Atan2(trail.y,trail.x)*Mathf.Rad2Deg;
                Layer(i+1,Effect.FallingStone,nose+trail*(length*.35f),new Vector2(length,i==1?.91f:.63f),
                    progress,i==1?1:.83f,angle);
            }
        }

        public void Cataclysm(float progress){
            HideLayer(0);
            Layer(1,Effect.Fissure,new Vector2(Origin,.16f),new Vector2(15,.65f),progress,1);
            for(int i=0;i<6;i++){
                float ignition=Mathf.InverseLerp(i*.045f,i*.045f+.27f,progress);
                float height=Mathf.Lerp(.12f,3.35f+Mathf.Abs(Mathf.Sin(i*1.7f))*2.25f,ignition);
                Layer(i+2,Effect.Eruption,new Vector2(Origin+6.2f-i*2.5f,height*.5f),new Vector2(3.05f,height),
                    progress,ignition);
            }
            if(SparkBeat(.065f)){
                float x=Mathf.Sin(clock*21)*6.8f;
                Emit(new Vector2(Origin+x,.36f),13,HotSpark,4.4f,2f);
            }
        }

        bool SparkBeat(float interval){
            if(clock<nextAttackSpark)return false;
            nextAttackSpark=clock+interval;
            return true;
        }

        void HideLayer(int slot){
            if(attackLayers[slot])attackLayers[slot].enabled=false;
        }

        public void ClearAttack(){
            for(int i=0;i<attackLayers.Length;i++)HideLayer(i);
            if(breathGlow)breathGlow.transform.localScale=Vector3.one*1.4f;
            nextAttackSpark=clock;
        }
    }
}
