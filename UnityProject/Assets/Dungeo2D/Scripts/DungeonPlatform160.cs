using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class DungeonPlatform160 : MonoBehaviour {
        public enum Motion {Horizontal,Vertical,Crumble}
        public Motion motion;public float distance=2,period=4;public Rigidbody2D body;public BoxCollider2D surface;
        [SerializeField] SpriteRenderer[] suspensionChains;
        [SerializeField] float suspensionY;
        Vector2 home;float clock,stood,reset;bool fallen;
        public bool Fallen=>fallen;
        void Awake(){home=transform.position;}
        public void SetSuspension(SpriteRenderer[] chains,float height){
            suspensionChains=chains;
            suspensionY=height;
            RefreshSuspension();
        }
        void LateUpdate()=>RefreshSuspension();
        void RefreshSuspension(){
            if(suspensionChains==null||suspensionChains.Length==0)return;
            float bottom=transform.position.y-.055f;
            float length=suspensionY-bottom;
            foreach(var chain in suspensionChains){
                var position=chain.transform.position;
                position.y=(bottom+suspensionY)*.5f;
                chain.transform.position=position;
                chain.size=new Vector2(chain.size.x,length/chain.transform.lossyScale.y);
            }
        }
        void FixedUpdate(){var game=Dungeo2DGame.Instance;if(!game||!game.Running)return;float dt=Time.fixedDeltaTime;clock+=dt;var hero=game.Hero;var bounds=hero.GetComponent<BoxCollider2D>().bounds;var deck=surface.bounds;bool rider=surface.enabled&&bounds.max.x>deck.min.x+.05f&&bounds.min.x<deck.max.x-.05f&&Mathf.Abs(bounds.min.y-deck.max.y)<.18f&&hero.Body.linearVelocity.y<.2f;
            if(motion==Motion.Crumble){if(fallen){reset+=dt;body.MovePosition(home+Vector2.down*(reset*reset*5));if(reset>2.2f){fallen=false;reset=stood=0;body.position=home;surface.enabled=true;}}else {stood=rider?stood+dt:Mathf.Max(0,stood-dt);body.MovePosition(home+Vector2.right*(stood>.12f?Mathf.Sin(clock*55)*.02f:0));if(stood>.5f){fallen=true;surface.enabled=false;reset=0;}}return;}
            Vector2 offset=(motion==Motion.Horizontal?Vector2.right:Vector2.up)*((1-Mathf.Cos(clock*Mathf.PI*2/period))*.5f*distance);Vector2 target=home+offset,delta=target-body.position;if(rider){hero.Body.position+=delta;}body.MovePosition(target);
        }
    }
}
