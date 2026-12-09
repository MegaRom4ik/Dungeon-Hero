using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class ThroneCollapse150 : MonoBehaviour {
        public Transform[] stones,dust;
        public SpriteRenderer[] cracks;
        Vector3[] stoneOrigins,dustOrigins;
        void Awake(){Initialize();}
        void Initialize(){if(stoneOrigins!=null)return;stoneOrigins=new Vector3[stones.Length];dustOrigins=new Vector3[dust.Length];for(int i=0;i<stones.Length;i++)stoneOrigins[i]=stones[i].position;for(int i=0;i<dust.Length;i++)dustOrigins[i]=dust[i].position;}
        public void Warn(float t){Initialize();for(int i=0;i<cracks.Length;i++)cracks[i].enabled=t>i/(float)cracks.Length;for(int i=0;i<stones.Length;i++)stones[i].position=stoneOrigins[i]+Vector3.up*(Mathf.Sin(t*80+i)*.018f*t);}
        public void Fall(float t){Initialize();foreach(var c in cracks)c.enabled=false;for(int i=0;i<stones.Length;i++){float u=Mathf.Clamp01((t-i*.025f)/.85f);stones[i].position=stoneOrigins[i]+new Vector3((i-3.5f)*u*.18f,-13*u*u,0);stones[i].rotation=Quaternion.Euler(0,0,(i%2==0?1:-1)*u*(30+i*7));}for(int i=0;i<dust.Length;i++){var sr=dust[i].GetComponent<SpriteRenderer>();float u=Mathf.Clamp01((t-(i%5)*.025f)*1.4f);dust[i].position=dustOrigins[i]+new Vector3(Mathf.Sin(i*3.7f)*u*2,-u*u*7,0);dust[i].localScale=Vector3.one*(.04f+u*.25f);sr.color=new Color(.5f,.45f,.4f,(1-u)*.3f);}}
        public void Land(float t){for(int i=0;i<dust.Length;i++){var sr=dust[i].GetComponent<SpriteRenderer>();float direction=i%2==0?1:-1;dust[i].position=new Vector3(18+direction*(.2f+t*(.8f+i*.03f)),-9.95f+Mathf.Sin(t*2)*.25f+(i%3)*.06f,0);dust[i].localScale=new Vector3(.15f+t*.55f,.04f+t*.12f,1);sr.color=new Color(.5f,.45f,.4f,Mathf.Max(0,.27f*(1-t)));}}
        public void Finish(){Initialize();foreach(var c in cracks)c.enabled=false;foreach(var s in stones)s.gameObject.SetActive(false);foreach(var d in dust)d.gameObject.SetActive(false);}
    }
}
