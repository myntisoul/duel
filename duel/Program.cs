namespace duel;
class Program
{
    static int Menu(string msg)
    {
        Console.WriteLine(msg);
        do
        {
            string n = Console.ReadLine();
            if (int.TryParse(n, out int val) && val >= 0 && val <= 4) { return val; }
            else { Console.WriteLine("ну введи нормальнаа"); }
        } while (true);
    }

    static void Main()
    {
        int playerHP = 100; int enemyHP = 100; int roundIndex = 1; int damage; int strength = 5;
        IPlayerAttackStrategy strategy; IEnemyAttackStrategy enemyStrategy = new AggressiveEnemyStrategy(); DamageContext context; PlayerDamagePipeline playerDamagePipeline = new PlayerDamagePipeline();
        playerDamagePipeline.Modifiers += DamageModifiers.ApplyBonusIfEnemyLow;
        playerDamagePipeline.Modifiers += DamageModifiers.ApplyPenaltyIfPlayerLow;
        while (playerHP > 0 && enemyHP > 0)
        {
            Console.WriteLine($"--- Раунд {roundIndex} | Игрок {playerHP} HP | Сила {strength} | Противник {enemyHP} HP | Стратегия: {enemyStrategy} ---");
            int menu = Menu("1 - Лёгкий удар\r\n2 - Тяжёлый удар\r\n3 - Отдых\r\n4 - Показать состояние\r\n0 - Выход\r\n");
            switch (menu)
            {
                case 0:
                    Environment.Exit(0);
                    break;
                case 1:
                    roundIndex++;
                    strategy = new LightPlayerAttackStrategy();
                    damage = strategy.GetPlayerDamage(roundIndex, playerHP, enemyHP);
                    context = new DamageContext(roundIndex, enemyHP, playerHP, strength);
                    playerDamagePipeline.Apply(ref damage, context);
                    enemyHP -= damage;  
                    break;
                case 2:
                    roundIndex++;
                    strategy = new HeavyPlayerAttackStrategy(12, 5, 2);
                    damage = strategy.GetPlayerDamage(roundIndex, enemyHP, enemyHP);
                    context = new DamageContext(roundIndex, enemyHP, playerHP, strength);
                    playerDamagePipeline.Apply(ref damage, context);
                    enemyHP -= damage;
                    break;
                case 3:
                    roundIndex++;
                    if (playerHP + 5 <= 100)
                        playerHP += 5;
                    else playerHP = 100;
                        break;
                case 4:
                    Console.WriteLine($"Игрок: {playerHP} HP | Противник: {enemyHP} HP | Сила: {strength} | Раунд: {roundIndex} | Стратегия: {enemyStrategy}");
                    break;
            }
            if (enemyHP > 25 && enemyHP <= 50)
            {
                enemyStrategy = new CarefulEnemyStrategy();
            }
            else if (enemyHP <= 25)
            {
                enemyStrategy = new RandomEnemyStrategy();
            }
            
            playerHP -= enemyStrategy.GetEnemyDamage(roundIndex, enemyHP, playerHP);

            if (enemyHP <= 0) Console.WriteLine("враг сдох");
            else if (playerHP <= 0) Console.WriteLine("вы сдохли");
        }
       
    }
}