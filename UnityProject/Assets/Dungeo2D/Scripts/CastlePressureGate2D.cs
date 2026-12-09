using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class CastlePressureGate2D : MonoBehaviour {
        const float PlateSeconds=3f;
        public Transform bars;public BoxCollider2D barrier;public SpriteRenderer westPlate,eastPlate;
        public float westX=89,eastX=105;
        public bool Open=>progress>=.94f;
        public float Remaining=>Mathf.Max(0,openUntil-Time.time);
        float progress,openUntil,safeUntil;
        void Update(){var g=Dungeo2DGame.Instance;if(!g||!g.Hero||!g.Castle||g.Castle.InSecretRoom||g.State!=Dungeo2DGame.GameState.Playing)return;
            float x=g.Hero.transform.position.x,y=g.Hero.transform.position.y;
            bool west=Mathf.Abs(x-westX)<.7f&&y<.25f,east=Mathf.Abs(x-eastX)<.7f&&y<.25f;
            if(west||east)openUntil=Time.time+PlateSeconds;
            if(progress>.2f&&Mathf.Abs(x-transform.position.x)<1.2f)safeUntil=Time.time+1.1f;
            bool raising=Time.time<Mathf.Max(openUntil,safeUntil);
            if((raising&&progress==0)||(!raising&&progress==1))DungeonScore2D.Play(raising?DungeonScore2D.Effect.Gate:DungeonScore2D.Effect.GateClose,.46f);
            progress=Mathf.MoveTowards(progress,raising?1:0,Time.deltaTime*1.5f);bars.localPosition=Vector3.up*Mathf.SmoothStep(0,3.5f,progress);barrier.enabled=!Open;
            var on=new Color(.9f,.65f,.25f);var off=new Color(.42f,.38f,.32f);westPlate.color=west?on:off;eastPlate.color=east?on:off;
        }
    }
}
