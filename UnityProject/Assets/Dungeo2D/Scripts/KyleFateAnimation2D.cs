using System;
using UnityEngine;
namespace DungeoHero.TwoD {
    // Registered poses share one scale, so the body gets lower as Kyle falls.
    public sealed class KyleFateAnimation2D : MonoBehaviour {
        public Sprite[] frames;
        public bool Playing {get;private set;}
        public bool Finished {get;private set;}
        public int PoseIndex {get;private set;}=-1;
        public float Elapsed {get;private set;}
        SpriteRenderer artwork;Action completed;
        public bool Play(HeroPlayer2D hero,Action done){
            if(Playing||Finished||frames==null||frames.Length!=4||Array.Exists(frames,f=>!f))return false;
            artwork=GetComponent<SpriteRenderer>();if(!artwork)return false;
            completed=done;Elapsed=0;Playing=true;hero.PlayStoryStrike(transform.position);return true;
        }
        public void ApplyPose(int index){artwork=GetComponent<SpriteRenderer>();PoseIndex=index;artwork.sprite=frames[index];artwork.color=Color.white;}
        void Update(){
            if(!Playing || !Dungeo2DGame.Instance || Dungeo2DGame.Instance.State!=Dungeo2DGame.GameState.Playing)return;
            Elapsed+=Time.deltaTime;
            int pose=Elapsed<.18f?-1:Elapsed<.42f?0:Elapsed<.67f?1:Elapsed<.94f?2:3;
            if(pose>=0 && pose!=PoseIndex)ApplyPose(pose);
            if(Elapsed<1.35f)return;
            Playing=false;Finished=true;var done=completed;completed=null;done?.Invoke();
        }
        void OnDisable(){Playing=false;completed=null;}
    }
}
