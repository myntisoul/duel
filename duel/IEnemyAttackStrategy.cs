using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace duel
{
    public interface IEnemyAttackStrategy
    {
        int GetEnemyDamage(int roundIndex, int enemyHp, int playerHp);
        string ToString();
    }

}
