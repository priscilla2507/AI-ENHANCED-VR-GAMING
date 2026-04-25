using System;

namespace AI_VR_Simulation
{
    // Simulates AI difficulty manager
    public class AIManager
    {
        public double Difficulty { get; private set; } = 0.0; // 0 = easy, 1 = hard

        // Weights
        private readonly double killWeight = 0.4;
        private readonly double accuracyWeight = 0.4;
        private readonly double timeWeight = 0.2;

        private readonly int targetKillsForMaxDifficulty = 50;
        private readonly int targetTimeForMaxDifficulty = 300; // seconds (5 min)

        private readonly DateTime startTime;

        public AIManager()
        {
            startTime = DateTime.Now;
        }

        public void UpdateDifficulty(Player player)
        {
            double accuracy = player.ShotsFired > 0
                ? (double)player.ShotsHit / player.ShotsFired
                : 0.0;

            double normalizedKills = Math.Min(1.0, (double)player.Kills / targetKillsForMaxDifficulty);
            double elapsedSeconds = (DateTime.Now - startTime).TotalSeconds;
            double normalizedTime = Math.Min(1.0, elapsedSeconds / targetTimeForMaxDifficulty);

            double diff =
                normalizedKills * killWeight +
                accuracy * accuracyWeight +
                normalizedTime * timeWeight;

            Difficulty = Math.Min(1.0, Math.Max(0.0, diff));
        }

        public double GetEnemySpawnMultiplier()
        {
            // up to 3x more enemies
            return 1.0 + 2.0 * Difficulty;
        }

        public double GetEnemyDamageMultiplier()
        {
            // up to 2x damage
            return 1.0 + Difficulty;
        }
    }

    // Player stats
    public class Player
    {
        public int Health { get; private set; } = 100;
        public int Kills { get; private set; }
        public int ShotsFired { get; private set; }
        public int ShotsHit { get; private set; }

        public bool IsDead => Health <= 0;

        public void TakeDamage(int amount)
        {
            Health -= amount;
            if (Health < 0) Health = 0;
        }

        public void RegisterShot(bool hit)
        {
            ShotsFired++;
            if (hit) ShotsHit++;
        }

        public void RegisterKill()
        {
            Kills++;
        }

        public double GetAccuracy()
        {
            return ShotsFired > 0 ? (double)ShotsHit / ShotsFired : 0.0;
        }
    }

    // Very simple enemy
    public class Enemy
    {
        public int Health { get; private set; } = 20;
        public int Damage { get; }

        public Enemy(int damage)
        {
            Damage = damage;
        }

        public bool IsDead => Health <= 0;

        public void TakeHit(int amount)
        {
            Health -= amount;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "AI Enhanced VR Gaming - Console Simulation";

            Player player = new Player();
            AIManager ai = new AIManager();
            Random random = new Random();

            int round = 1;

            Console.WriteLine("=== AI ENHANCED VR GAMING SIMULATION (CONSOLE VERSION) ===\n");
            Console.WriteLine("Press any key to start...");
            Console.ReadKey();

            while (!player.IsDead && round <= 50) // 50 rounds max
            {
                Console.Clear();
                Console.WriteLine($"Round {round}");

                // --- AI decides difficulty-based parameters ---
                ai.UpdateDifficulty(player);
                double difficulty = ai.Difficulty;

                int baseEnemies = 2;
                int enemiesToSpawn = (int)Math.Round(baseEnemies * ai.GetEnemySpawnMultiplier());

                int baseDamage = 5;
                int enemyDamage = (int)Math.Round(baseDamage * ai.GetEnemyDamageMultiplier());

                Console.WriteLine($"AI Difficulty: {difficulty:0.00}");
                Console.WriteLine($"Enemies this round: {enemiesToSpawn}");
                Console.WriteLine($"Enemy damage: {enemyDamage}\n");

                // Spawn enemies
                Enemy[] enemies = new Enemy[enemiesToSpawn];
                for (int i = 0; i < enemiesToSpawn; i++)
                {
                    enemies[i] = new Enemy(enemyDamage);
                }

                // Simulate a simple fight:
                // For each enemy: player fires 3 shots, then enemy attacks once.
                foreach (var enemy in enemies)
                {
                    if (player.IsDead) break;

                    // Player attacks
                    for (int shot = 0; shot < 3 && !enemy.IsDead; shot++)
                    {
                        // Simulate hit chance: better player = higher chance
                        // Base 60% + bonus from previous accuracy
                        double baseHitChance = 0.6;
                        double bonus = player.GetAccuracy() * 0.3; // up to +30%
                        double hitChance = Math.Min(0.95, baseHitChance + bonus);

                        bool hit = random.NextDouble() < hitChance;
                        player.RegisterShot(hit);

                        if (hit)
                        {
                            enemy.TakeHit(10); // each hit reduces 10 HP
                            if (enemy.IsDead)
                            {
                                player.RegisterKill();
                                Console.WriteLine("Player killed an enemy!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Player missed a shot.");
                        }
                    }

                    // Enemy attacks if still alive
                    if (!enemy.IsDead)
                    {
                        player.TakeDamage(enemy.Damage);
                        Console.WriteLine($"Enemy hit player for {enemy.Damage} damage. Player HP: {player.Health}");
                    }

                    Thread.Sleep(150); // small delay so text is readable
                }

                // End of round stats
                Console.WriteLine("\n--- End of Round Stats ---");
                Console.WriteLine($"Player HP: {player.Health}");
                Console.WriteLine($"Kills: {player.Kills}");
                Console.WriteLine($"Shots Fired: {player.ShotsFired}");
                Console.WriteLine($"Accuracy: {player.GetAccuracy() * 100:0.0}%");
                Console.WriteLine($"Current AI Difficulty: {ai.Difficulty:0.00}");

                if (player.IsDead)
                {
                    Console.WriteLine("\nPlayer died. Simulation over.");
                    break;
                }

                Console.WriteLine("\nPress any key for next round, or Q to quit...");
                var key = Console.ReadKey();
                if (key.Key == ConsoleKey.Q) break;

                round++;
            }

            Console.WriteLine("\n\n=== Simulation Finished ===");
            Console.WriteLine("Press any key to close...");
            Console.ReadKey();
        }
    }
}
