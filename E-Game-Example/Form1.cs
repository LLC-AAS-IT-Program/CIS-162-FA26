using System;

namespace Game
{
    public partial class Form1 : Form
    {
        private GameEngine game = new GameEngine();

        public Form1()
        {
            InitializeComponent();
            btnAttack.Click += btnAttack_Click;
            btnHeal.Click += btnHeal_Click;
            btnSearch.Click += btnSearch_Click;
            btnExit.Click += btnExit_Click;
            btnRestart.Click += btnRestart_Click;

            ShowOpening();
            UpdateDisplay();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void lblEnemy_Click(object sender, EventArgs e)
        {

        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }

        private void btnAttack_Click(object? sender, EventArgs e)
        {
            AppendLog(game.Attack());
            UpdateDisplay();
        }

        private void btnHeal_Click(object? sender, EventArgs e)
        {
            AppendLog(game.DrinkPotion());
            UpdateDisplay();
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            AppendLog(game.SearchRoom());
            UpdateDisplay();
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            AppendLog(game.TryExit());
            UpdateDisplay();
        }

        private void btnRestart_Click(object? sender, EventArgs e)
        {
            game = new GameEngine();
            txtLog.Clear();
            ShowOpening();
            UpdateDisplay();
        }

        private void AppendLog(string message)
        {
            txtLog.AppendText(message + Environment.NewLine + Environment.NewLine);
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.ScrollToCaret();
        }

        private void UpdateDisplay()
        {
            lblPlayer.Text = $"Player: {game.Hero.Name}";
            lblHealth.Text = $"Health: {game.Hero.Health}/{game.Hero.MaxHealth}";
            lblPotions.Text = $"Potions: {game.Hero.Potions}";
            lblKey.Text = game.Hero.HasKey ? "Key: Collected" : "Key: Missing";
            lblEnemy.Text = $"{game.Guard.Name}: {game.Guard.Health} HP";
            lblStatus.Text = $"Status: {game.Status}";

            bool playing = game.Status == GameStatus.Playing;
            btnAttack.Enabled = playing && game.Guard.Health > 0;
            btnHeal.Enabled = playing && game.Hero.Potions > 0 && game.Hero.Health < game.Hero.MaxHealth;
            btnSearch.Enabled = playing && !game.Hero.HasKey;
            btnExit.Enabled = playing;
            btnInventory.Enabled = playing;
        }

        private void UpdateInventoryDisplay()
        {
            string inventory = "";

            if (game.Hero.Inventory.Count == 0)
            {
                inventory = "Your inventory is empty.";
                return;
            }

            foreach (Item item in game.Hero.Inventory)
            {
                inventory = inventory + (item.Name + Environment.NewLine);
                inventory = inventory + (item.Description + Environment.NewLine + Environment.NewLine);
            }

            AppendLog(inventory);
        }

        private void ShowOpening()
        {
            AppendLog($"Having awoken in a dark corridor... {game.Hero.Name} must find the key and defeat the {game.Guard.Name} to proceed!");

        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            UpdateInventoryDisplay();
        }

        private void btnAttack_Click_1(object sender, EventArgs e)
        {

        }
    }
}
