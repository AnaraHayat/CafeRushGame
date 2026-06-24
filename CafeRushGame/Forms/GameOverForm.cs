using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CafeRushGame
{
    public partial class GameOverForm : Form
    {
        public GameOverForm(int totalCoins)
        {
            InitializeComponent();

            lbl_coinsearned.Text =
                "COINS EARNED: " + totalCoins.ToString();
        }
        private void btn_reply_Click(object sender, EventArgs e)
        {
            GameForm game = new GameForm();
            game.Show();
            this.Hide();
        }
        private void btn_mainmenu_Click(object sender, EventArgs e)
        {
            MainMenuForm menu = new MainMenuForm();
            menu.Show();
            this.Hide();
        }

        private void GameOverForm_Load(object sender, EventArgs e)
        {

        }

        private void lblreply_Click(object sender, EventArgs e)
        {

        }
    }
}
