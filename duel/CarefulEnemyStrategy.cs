using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace duel
{
    public class CarefulEnemyStrategy: IEnemyAttackStrategy
    {
        private const int Damage = 8;
        public int GetEnemyDamage(int roundIndex, int enemyHp, int playerHp)
        {
            return Damage;
        }
        public override string ToString()
        {
            return "Careful";
        }
    }
}
