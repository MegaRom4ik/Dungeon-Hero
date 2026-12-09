using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class CastleDrawbridge2D : MonoBehaviour {
        public Transform span;public BoxCollider2D crossing;public SpriteRenderer tether;
        public int Hits {get;private set;}
        public bool Lowered {get;private set;}
        public bool Moving=>Hits>=3&&!Lowered;
        float progress;
        public bool TrySword(HeroPlayer2D hero){
            var game=Dungeo2DGame.Instance;
            if(!game||!game.Running||!game.Castle||game.Castle.InSecretRoom||Hits>=3||!hero.Alive)return false;
            Vector2 target=(Vector2)transform.position+Vector2.up*.75f;Vector2 d=target-(Vector2)hero.transform.position;
            if(d.x*hero.Facing<-.08f||Mathf.Abs(d.x)>1.65f||Mathf.Abs(d.y)>.95f)return false;
            if(Physics2D.Linecast((Vector2)hero.transform.position+Vector2.up*.65f,target,hero.groundMask))return false;
            ++Hits;DungeonScore2D.Play(Hits==3?DungeonScore2D.Effect.BridgeSettle:DungeonScore2D.Effect.Metal);if(tether)tether.color=Hits==3?Color.clear:new Color(.8f,.64f,.4f,1-Hits*.2f);
            game.Notify(Hits==3?"Крепление разрублено — мост опускается":"Крепление повреждено: "+Hits+" / 3");return true;
        }
        void Update(){if(!Moving||!Dungeo2DGame.Instance||Dungeo2DGame.Instance.State!=Dungeo2DGame.GameState.Playing)return;progress=Mathf.MoveTowards(progress,1,Time.deltaTime/1.4f);span.localRotation=Quaternion.Euler(0,0,Mathf.Lerp(75,0,Mathf.SmoothStep(0,1,progress)));if(progress>=1){Lowered=true;crossing.enabled=true;}}
    }
}
