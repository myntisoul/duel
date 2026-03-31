using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace duel
{
    public class HeavyPlayerAttackStrategy: IPlayerAttackStrategy
    {
        private readonly int Base = 12;
        private readonly int Strength = 5;
        private readonly int Step = 2;

        public HeavyPlayerAttackStrategy(int Base, int strength, int step)
        {
            this.Base = Base;
            Strength = strength;
            Step = step;
        }

        public int GetPlayerDamage(int roundIndex, int playerHp, int enemyHp)
        {
            return Base + Strength * Step;
        }
    }
}
