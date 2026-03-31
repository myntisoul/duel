using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace duel
{
    public class RandomEnemyStrategy: IEnemyAttackStrategy
    {
        private int[] DamageArray = new int[3] { 10, 12, 14 };
        Random random = new Random(12345);
        public int GetEnemyDamage(int roundIndex, int enemyHp, int playerHp)
        {
            return DamageArray[random.Next(0, 3)];
        }
        public override string ToString()
        {
            return "Random";
        }
    }
}
