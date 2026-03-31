using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace duel
{
    public class DamageContext
    {
        private int roundIndex; public int RoundIndex { get { return roundIndex; } }
        private int enemyHP; public int EnemyHP { get { return enemyHP; } }
        private int playerHP; public int PlayerHP { get { return playerHP; } }
        private int strength; public int Strength { get { return strength; } }

        public DamageContext(int roundIndex, int enemyHP, int playerHP, int strength=5) 
        {
            this.roundIndex = roundIndex;
            this.enemyHP = enemyHP;
            this.playerHP = playerHP;
            this.strength = strength;
        }
    }
}
