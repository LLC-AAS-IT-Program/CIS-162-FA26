namespace Game
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblPlayer = new Label();
            lblHealth = new Label();
            lblEnemy = new Label();
            lblPotions = new Label();
            btnAttack = new Button();
            btnHeal = new Button();
            btnExit = new Button();
            btnRestart = new Button();
            txtLog = new TextBox();
            lblStatus = new Label();
            lblKey = new Label();
            btnSearch = new Button();
            btnInventory = new Button();
            SuspendLayout();
            // 
            // lblPlayer
            // 
            lblPlayer.AutoSize = true;
            lblPlayer.Location = new Point(21, 29);
            lblPlayer.Name = "lblPlayer";
            lblPlayer.Size = new Size(71, 15);
            lblPlayer.TabIndex = 0;
            lblPlayer.Text = "Player: Hero";
            lblPlayer.Click += label1_Click;
            // 
            // lblHealth
            // 
            lblHealth.AutoSize = true;
            lblHealth.Location = new Point(21, 56);
            lblHealth.Name = "lblHealth";
            lblHealth.Size = new Size(77, 15);
            lblHealth.TabIndex = 1;
            lblHealth.Text = "Health: 30/30";
            // 
            // lblEnemy
            // 
            lblEnemy.AutoSize = true;
            lblEnemy.Location = new Point(661, 32);
            lblEnemy.Name = "lblEnemy";
            lblEnemy.Size = new Size(103, 15);
            lblEnemy.TabIndex = 3;
            lblEnemy.Text = "Gatekeeper: 24 HP";
            // 
            // lblPotions
            // 
            lblPotions.AutoSize = true;
            lblPotions.Location = new Point(23, 95);
            lblPotions.Name = "lblPotions";
            lblPotions.Size = new Size(59, 15);
            lblPotions.TabIndex = 5;
            lblPotions.Text = "Potions: 2";
            // 
            // btnAttack
            // 
            btnAttack.Location = new Point(200, 326);
            btnAttack.Name = "btnAttack";
            btnAttack.Size = new Size(133, 41);
            btnAttack.TabIndex = 6;
            btnAttack.Text = "Attack";
            btnAttack.UseVisualStyleBackColor = true;
            btnAttack.Click += btnAttack_Click_1;
            // 
            // btnHeal
            // 
            btnHeal.Location = new Point(338, 326);
            btnHeal.Name = "btnHeal";
            btnHeal.Size = new Size(133, 41);
            btnHeal.TabIndex = 7;
            btnHeal.Text = "Use Potion";
            btnHeal.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(200, 374);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(133, 41);
            btnExit.TabIndex = 8;
            btnExit.Text = "Use Exit";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // btnRestart
            // 
            btnRestart.Location = new Point(476, 420);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(133, 20);
            btnRestart.TabIndex = 10;
            btnRestart.Text = "Restart";
            btnRestart.UseVisualStyleBackColor = true;
            // 
            // txtLog
            // 
            txtLog.Location = new Point(174, 29);
            txtLog.Margin = new Padding(3, 2, 3, 2);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(461, 284);
            txtLog.TabIndex = 12;
            txtLog.TextChanged += textBox1_TextChanged;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(21, 173);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(84, 15);
            lblStatus.TabIndex = 13;
            lblStatus.Text = "Status: Playing";
            lblStatus.Click += lblStatus_Click;
            // 
            // lblKey
            // 
            lblKey.AutoSize = true;
            lblKey.Location = new Point(23, 136);
            lblKey.Name = "lblKey";
            lblKey.Size = new Size(73, 15);
            lblKey.TabIndex = 14;
            lblKey.Text = "Key: Missing";
            lblKey.Click += label1_Click_1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(476, 326);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(133, 41);
            btnSearch.TabIndex = 15;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnInventory
            // 
            btnInventory.Location = new Point(338, 373);
            btnInventory.Name = "btnInventory";
            btnInventory.Size = new Size(133, 41);
            btnInventory.TabIndex = 16;
            btnInventory.Text = "Inventory";
            btnInventory.UseVisualStyleBackColor = true;
            btnInventory.Click += btnInventory_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnInventory);
            Controls.Add(btnSearch);
            Controls.Add(lblKey);
            Controls.Add(lblStatus);
            Controls.Add(txtLog);
            Controls.Add(btnRestart);
            Controls.Add(btnExit);
            Controls.Add(btnHeal);
            Controls.Add(btnAttack);
            Controls.Add(lblPotions);
            Controls.Add(lblEnemy);
            Controls.Add(lblHealth);
            Controls.Add(lblPlayer);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPlayer;
        private Label lblHealth;
        private Label lblRoom;
        private Label lblEnemy;
        private Label lblPotions;
        private Button btnAttack;
        private Button btnHeal;
        private Button btnRun;
        private Button btnSave;
        private Button btnRestart;
        private Button btnExit;
        private TextBox txtLog;
        private Label lblStatus;
        private Label lblKey;
        private Button btnSearch;
        private Button btnInventory;
    }
}
