using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace duel
{
    public static class DamageModifiers
    {
        public static void ApplyBonusIfEnemyLow(ref int damage, DamageContext context)
        {
            if (context.EnemyHP < 30)
                damage += 5;
        }

        public static void ApplyPenaltyIfPlayerLow(ref int damage, DamageContext context)
        {
            if (context.PlayerHP < 40)
            {
                if (damage - 3 >= 1) damage -= 3;
                else damage = 1;
            }
                
        }
    }
}
