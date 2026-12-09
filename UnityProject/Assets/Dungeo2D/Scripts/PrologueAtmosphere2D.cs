using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class PrologueAtmosphere2D : MonoBehaviour {
        public Sprite ash;
        Transform[] motes;float[] speed;
        AudioClip wind;
        AudioSource audio;
        void Start(){
            var rng=new System.Random(4027);motes=new Transform[65];speed=new float[motes.Length];
            for(int i=0;i<motes.Length;i++){
                var go=new GameObject("Falling ash");go.transform.SetParent(transform,false);motes[i]=go.transform;
                go.transform.position=new Vector3((float)rng.NextDouble()*32,(float)rng.NextDouble()*9,0);
                float size=0.012f+(float)rng.NextDouble()*0.025f;go.transform.localScale=new Vector3(size,size,1);
                var sr=go.AddComponent<SpriteRenderer>();sr.sprite=ash;sr.sortingOrder=25;sr.color=new Color(.66f,.69f,.73f,.2f+(float)rng.NextDouble()*.35f);
                speed[i]=.25f+(float)rng.NextDouble()*.45f;
            }
            // A quiet, filtered noise loop; no external sound recording or music.
            const int samples=22050*8;var data=new float[samples];float smooth=0;
            for(int i=0;i<samples;i++){smooth=Mathf.Lerp(smooth,(float)rng.NextDouble()*2-1,.035f);data[i]=smooth*.28f*(.65f+.35f*Mathf.Sin(i*Mathf.PI*2/samples));}
            // Crossfade the loop boundary to avoid a click.
            for(int i=0;i<512;i++)data[samples-512+i]=Mathf.Lerp(data[samples-512+i],data[i],i/511f);
            wind=AudioClip.Create("Ash village wind",samples,1,22050,false);wind.SetData(data,0);
            audio=gameObject.AddComponent<AudioSource>();audio.clip=wind;audio.loop=true;audio.volume=.18f*GameMenu240.EffectsGain;audio.spatialBlend=0;audio.Play();
        }
        void Update(){if(motes==null)return;audio.volume=.18f*GameMenu240.EffectsGain;for(int i=0;i<motes.Length;i++){var p=motes[i].position;p.x-=speed[i]*.4f*Time.deltaTime;p.y-=speed[i]*Time.deltaTime;if(p.y<-.5f){p.y=8.5f;p.x=Mathf.Repeat(p.x+9.73f,32);}if(p.x<0)p.x+=32;motes[i].position=p;}}
        void OnDestroy(){if(wind)Destroy(wind);}
    }
}
