using System;

namespace Game
{
    public class GameEngine
    {
        public Player Hero { get; private set; }
        public Enemy Guard { get; private set; }
        public GameStatus Status { get; private set; }

        public GameEngine()
        {
            Hero = new Player("Hero");
            Guard = new Enemy("Gatekeeper", 24, 10);
            Status = GameStatus.Playing;
        }

        public string Attack()
        {
            if (Status != GameStatus.Playing)
            {
                return "The game is over. [RESTART] and try again?";
            }

            if (Guard.Health <= 0)
            {
                return $"{Guard.Name} is already dead!" + Environment.NewLine;
            }
            int prevHealth = Guard.Health;

            Guard.TakeDamage(Hero.AttackPower);

            int dmgTaken = prevHealth - Guard.Health;

            string result = $"{Hero.Name} attacked {Guard.Name} for {dmgTaken} damage!" + Environment.NewLine;

            if (Guard.Health <= 0)
            {
                return result + Environment.NewLine + $"{Guard.Name} was defeated!" + Environment.NewLine;
            }

            return result + Environment.NewLine + EnemyTurn();
        }

        public string DrinkPotion()
        {
            if (Status != GameStatus.Playing)
            {
                return "The game is over. [RESTART] and try again?";
            }
            int prevHealth = Hero.Health;

            bool potionAction = Hero.UsePotion();

            if (potionAction)
            {
                int healed = Hero.Health - prevHealth;
                string result = $"{Hero.Name} used a potion and healed for {healed} health!" + Environment.NewLine;
                return result + Environment.NewLine + EnemyTurn();
            }
            else if (!potionAction)
            {
                string result = "You cannot use a potion right now." + Environment.NewLine;
                return result;
            }
            else return "";
        }

        public string SearchRoom()
        {
            if (Status != GameStatus.Playing)
            {
                return "The game is over. [RESTART] and try again?";
            }

            if (Hero.HasKey)
            {
                return "The key has been collected. There is nothing else to find here" + Environment.NewLine;
            }

            Hero.CollectKey();
            Item note = new Item("Old Note", "The note is torn, but you can still read something about defeating the gatekeeper and finding the key to escape through the door.");
            Hero.AddItem(note);
            return $"{Hero.Name} found a brass key lying on the ground." + Environment.NewLine + EnemyTurn();
        }

        public string TryExit()
        {
            if (Status != GameStatus.Playing)
            {
                return "The game is over. [RESTART] and try again?";
            }

            if (Guard.Health > 0)
            {
                return $"{Guard.Name} is blocking the exit" + Environment.NewLine;
            }

            if (!Hero.HasKey)
            {
                return "The door is locked!" + Environment.NewLine;
            }

            Status = GameStatus.Won;

            return $"{Hero.Name} has successfully escaped!";
        }

        private string EnemyTurn()
        {
            if (Guard.Health > 0)
            {
                Hero.TakeDamage(Guard.AttackPower);
                string result = $"{Guard.Name} attacked {Hero.Name} for {Guard.AttackPower} damage!";

                if (Hero.Health <= 0)
                {
                    Status = GameStatus.Lost;

                    return result + $"{Hero.Name} was defeated!" + Environment.NewLine + "GAME OVER";
                }

                return result;
            }
            return "";
        }
    }
}