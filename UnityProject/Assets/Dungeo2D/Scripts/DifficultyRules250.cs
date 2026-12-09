using UnityEngine;
namespace DungeoHero.TwoD {
    public readonly struct DifficultyProfile250 {
        public readonly int DamagePercent;
        readonly int bronnDamagePercent;
        public readonly float AggroRange,MoveMultiplier,WindupMultiplier,RecoveryMultiplier,BossRecoveryMultiplier,BossWindupMultiplier;
        public readonly bool Ranged;
        public DifficultyProfile250(int damage,float aggro,float move,float windup,float recovery,float bossRecovery,float bossWindup,bool ranged,int? bronnDamage=null){DamagePercent=damage;bronnDamagePercent=bronnDamage??damage;AggroRange=aggro;MoveMultiplier=move;WindupMultiplier=windup;RecoveryMultiplier=recovery;BossRecoveryMultiplier=bossRecovery;BossWindupMultiplier=bossWindup;Ranged=ranged;}
        public int Damage(int baseDamage,int attackPercent=100,bool isBronn=false)=>baseDamage<=0||attackPercent<=0?0:Mathf.Max(1,baseDamage*attackPercent*(isBronn?bronnDamagePercent:DamagePercent)/10000);
        public float BossRecovery(float seconds)=>Mathf.Max(.3f,seconds*BossRecoveryMultiplier);
        public float BossWindup(float seconds)=>Mathf.Max(.22f,seconds*BossWindupMultiplier);
    }
    public static class DifficultyRules250 {
        static readonly DifficultyProfile250 Easy=new DifficultyProfile250(70,4.5f,.78f,1.25f,1.65f,1.25f,1.15f,false);
        static readonly DifficultyProfile250 Normal=new DifficultyProfile250(70,7.5f,1.15f,.95f,.85f,1,1,false,bronnDamage:100);
        static readonly DifficultyProfile250 Hard=new DifficultyProfile250(150,9,1.35f,.82f,.65f,.42f,.9f,true);
        public static DifficultyProfile250 For(GameDifficulty240 level)=>level==GameDifficulty240.Easy?Easy:level==GameDifficulty240.Hard?Hard:Normal;
        public static DifficultyProfile250 Current=>For(GameMenu240.Difficulty);
        public static int EnemyDamage(EnemyGuard2D enemy,int attackPercent){
            var level=GameMenu240.Difficulty;
            // Kinds 5–6 are the swamp creatures; kind 7 is the stone golem.
            if(attackPercent>0&&enemy.kind>=5&&enemy.kind<=7){
                if(level==GameDifficulty240.Normal)return 20;
                if(level==GameDifficulty240.Hard)return 40;
            }
            int damage=For(level).Damage(enemy.Data.Stats.Damage,attackPercent,isBronn:enemy.Boss!=null);
            bool duelBoss=enemy.Boss||enemy.Redcliff;
            if(level==GameDifficulty240.Hard&&duelBoss)return damage*2;
            return level==GameDifficulty240.Normal&&!duelBoss?damage*3:damage;
        }
        public static bool HardMode=>GameMenu240.Difficulty==GameDifficulty240.Hard;
        public static bool CanThrow(EnemyGuard2D enemy)=>Current.Ranged&&enemy&&!enemy.Boss&&!enemy.Redcliff&&(enemy.kind==7||(enemy.swampArchetype==EnemyGuard2D.SwampArchetype.None&&(enemy.kind==1||enemy.kind==3)&&enemy.GetComponent<BanditDetailRenderer2D>()));
        public static string Description(GameDifficulty240 level)=>level==GameDifficulty240.Easy?"Слабые удары. Враги медленнее сближаются, реже атакуют и дольше восстанавливаются.":level==GameDifficulty240.Normal?"Обычные враги наносят больше урона, замечают героя дальше и чаще атакуют.":"Враги наносят повышенный урон и действуют агрессивнее. Времени для контратаки меньше — каждый бой требует точности и быстрой реакции.";
    }
}
