using UnityEngine;
namespace DungeoHero.TwoD {
    // Share a real sighting/hit deadline, never renew alarms by hearing our own echo.
    public sealed class EnemySquad270 {
        bool[] eligible;
        public void Refresh(Dungeo2DGame game){
            var enemies=game.Enemies;
            if(eligible==null||eligible.Length!=enemies.Length)eligible=new bool[enemies.Length];
            for(int i=0;i<enemies.Length;i++){
                var enemy=enemies[i];
                eligible[i]=enemy&&enemy.isActiveAndEnabled&&!enemy.Boss&&!enemy.Redcliff&&game.CanEnemyFight(enemy);
                if(eligible[i])enemy.Sense(game.Hero);
            }
            // Bounded relaxation also carries alerts along a small group in either array order.
            for(int pass=0;pass<enemies.Length;pass++){
                bool changed=false;
                for(int i=0;i<enemies.Length;i++)if(eligible[i]&&enemies[i].Engaged)
                    for(int j=0;j<enemies.Length;j++)if(i!=j&&eligible[j]&&enemies[j].AlertUntil<enemies[i].AlertUntil){
                        Vector2 delta=enemies[j].transform.position-enemies[i].transform.position;
                        if(Mathf.Abs(delta.x)>4.5f||Mathf.Abs(delta.y)>2)continue;
                        // Tall sealed walls separate encounters; low obstacles do not block a shout.
                        var a=(Vector2)enemies[i].transform.position+Vector2.up*1.6f;
                        var b=(Vector2)enemies[j].transform.position+Vector2.up*1.6f;
                        if(Physics2D.Linecast(a,b,enemies[i].groundMask))continue;
                        enemies[j].HearFight(enemies[i].AlertUntil);changed=true;
                    }
                if(!changed)break;
            }
        }
    }
}
