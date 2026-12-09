using System.Collections.Generic;
using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class FinaleSound230 : MonoBehaviour {
        public enum CueKind {Roar,Fire,Impact,Unlock,Clang,Hope}
        AudioSource source,bed;readonly List<AudioClip> clips=new List<AudioClip>();AudioClip[] cues;float time;
        public void Initialize(){if(source)return;source=gameObject.AddComponent<AudioSource>();source.playOnAwake=false;source.volume=.48f*GameMenu240.EffectsGain;source.spatialBlend=0;bed=gameObject.AddComponent<AudioSource>();bed.playOnAwake=false;bed.loop=true;bed.volume=.12f*GameMenu240.EffectsGain;bed.clip=Synth(-1,4);bed.Play();cues=new AudioClip[6];for(int i=0;i<6;i++)cues[i]=Synth(i,i==0?2.7f:i==1?2.8f:1.1f);}
        AudioClip Synth(int type,float seconds){const int rate=22050;var data=new float[(int)(seconds*rate)];uint seed=9817;float filtered=0;for(int i=0;i<data.Length;i++){float t=i/(float)rate,p=t/seconds;seed=1664525*seed+1013904223;float noise=((seed>>8)&65535)/32768f-1;filtered=Mathf.Lerp(filtered,noise,type==0?.04f:.2f);float envelope=Mathf.Sin(Mathf.PI*Mathf.Clamp01(p));float v;if(type==0)v=(filtered*2+Mathf.Sin(2*Mathf.PI*(62*t-6*t*t))*.35f)*envelope;else if(type==1)v=filtered*envelope;else if(type==2)v=(filtered*.7f+Mathf.Sin(t*180)*.5f)*Mathf.Exp(-t*6);else if(type==3||type==4)v=(Mathf.Sin(t*3500)*Mathf.Exp(-t*14)+Mathf.Sin(t*2320)*Mathf.Exp(-t*8))*.22f;else if(type==5)v=(Mathf.Sin(t*2*Mathf.PI*220)+Mathf.Sin(t*2*Mathf.PI*277.18f)+Mathf.Sin(t*2*Mathf.PI*329.63f))*.12f*envelope;else v=(Mathf.Sin(t*2*Mathf.PI*55)*.2f+filtered*.16f)*Mathf.Sin(Mathf.PI*p);data[i]=Mathf.Clamp(v,-.85f,.85f);}var clip=AudioClip.Create("Finale original synthesis "+type,data.Length,1,rate,false);clip.SetData(data,0);clips.Add(clip);return clip;}
        public void Cue(CueKind kind){Initialize();source.PlayOneShot(cues[(int)kind]);}
        public void Advance(float dt,bool hopeful){time+=dt;bed.pitch=hopeful?1.5f:.8f+Mathf.Sin(time*.1f)*.05f;}
        void Update(){var game=Dungeo2DGame.Instance;if(!game||!source)return;
            float gain=GameMenu240.EffectsGain;
            source.volume=.48f*gain;
            bed.volume=.12f*gain;
            if(game.State==Dungeo2DGame.GameState.Paused){source.Pause();bed.Pause();}else{source.UnPause();bed.UnPause();}}
        void OnDestroy(){foreach(var c in clips)if(c)Destroy(c);}
    }
}
