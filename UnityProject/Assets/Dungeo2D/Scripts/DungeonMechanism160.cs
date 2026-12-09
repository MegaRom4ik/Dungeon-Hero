using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class DungeonMechanism160 : MonoBehaviour {
        public string speaker,reply;
        public static readonly Color ValveLampOff=new Color(.48f,.62f,.71f);
        public enum Kind {Clue,Bell,Valve,Timer,Dial,Weight,Socket,Exit,Secret,Prisoner}
        public Kind kind;public int slot;public string caption,text;public Transform handle;public SpriteRenderer lamp;public bool used;
        public void SetDialPose(int symbol){
            // Match the star on the left, crescent on the right and sun above the pivot.
            if(handle)handle.localRotation=Quaternion.Euler(0,0,symbol==0?90f:symbol==1?-90f:0f);
        }
        void Update(){if(kind==Kind.Bell&&handle&&Dungeo2DGame.Instance&&Dungeo2DGame.Instance.Running)handle.localRotation=Quaternion.RotateTowards(handle.localRotation,Quaternion.identity,Time.deltaTime*45);}
        public bool Near(HeroPlayer2D hero)=>Mathf.Abs(hero.transform.position.x-transform.position.x)<1.25f&&Mathf.Abs(hero.transform.position.y-transform.position.y)<1.7f;
    }
}
