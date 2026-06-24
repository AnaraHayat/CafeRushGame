using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CafeRushGame
{
    public partial class GameForm : Form
    {
        // Stores total coins earned by player
        int coins = 0;

        // Stores number of customers served
        int servedCustomers = 0;

        // Total game time in seconds
        int timeLeft = 30;

        // Checks whether game is paused or not
        bool isPaused = false;

        // Stores currently selected food item
        string selectedFood = "";

        // Stores orders of all three customers
        string order1 = "";
        string order2 = "";
        string order3 = "";

        // Random object used for generating random orders
        Random rnd = new Random();

        // Patience values for customers
        int patienceValue1 = 100;
        int patienceValue2 = 100;
        int patienceValue3 = 100;

        // Constructor
        public GameForm()
        {
            InitializeComponent();

            // Top panel background colors
            lblCoins.BackColor = Color.FromArgb(41, 25, 12);
            lblTimer.BackColor = Color.FromArgb(41, 25, 12);
            lblCustomerServed.BackColor = Color.FromArgb(41, 25, 12);

            // Pause button color
            btnPause.BackColor = Color.FromArgb(65, 37, 20);

            // Panel colors
            menu_items.BackColor = Color.FromArgb(107, 56, 26);
            serving_tray.BackColor = Color.FromArgb(107, 56, 26);
            trash_box.BackColor = Color.FromArgb(107, 56, 26);

            // Food button colors
            btn_coke.BackColor = Color.FromArgb(65, 37, 20);
            btn_fries.BackColor = Color.FromArgb(65, 37, 20);
            btn_coffee.BackColor = Color.FromArgb(65, 37, 20);
            btn_juice.BackColor = Color.FromArgb(65, 37, 20);
            btn_cake.BackColor = Color.FromArgb(65, 37, 20);
            btn_icecream.BackColor = Color.FromArgb(65, 37, 20);
            btn_fries.BackColor = Color.FromArgb(65, 37, 20);
            btn_burger.BackColor = Color.FromArgb(65, 37, 20);

            // Trash area colors
            btn_trash.BackColor = Color.FromArgb(41, 25, 12);
            lbl_trash.BackColor = Color.FromArgb(41, 25, 12);

            // Serving tray picture background
            picSelectedFood.BackColor = Color.FromArgb(240, 220, 192);

            // Hide selected food image initially
            picSelectedFood.Visible = false;

            // Initial label values
            lblCoins.Text = "0";
            lblCustomerServed.Text = "0";

            // Start game timer
            gameTimer.Start();

            // Generate initial customer orders
            GenerateOrder1();
            GenerateOrder2();
            GenerateOrder3();
        }

        // Form load event
        private void GameForm_Load(object sender, EventArgs e)
        {

        }

        // Pause button click event
        private void btnPause_Click(object sender, EventArgs e)
        {
            // If game is running
            if (isPaused == false)
            {
                // Stop timer
                gameTimer.Stop();

                // Show paused text
                lblTimer.Text = "PAUSED";

                // Update pause status
                isPaused = true;
            }
            else
            {
                // Resume timer
                gameTimer.Start();

                // Update pause status
                isPaused = false;
            }
        }

        // Burger button click
        private void btn_burger_Click(object sender, EventArgs e)
        {
            // Display burger in tray
            picSelectedFood.Image = btn_burger.Image;

            picSelectedFood.Visible = true;

            // Store selected food
            selectedFood = "Burger";
        }

        // Coke button click
        private void btn_coke_Click(object sender, EventArgs e)
        {
            picSelectedFood.Image = btn_coke.Image;

            picSelectedFood.Visible = true;

            selectedFood = "Coke";
        }

        // Coffee button click
        private void btn_coffee_Click(object sender, EventArgs e)
        {
            picSelectedFood.Image = btn_coffee.Image;

            picSelectedFood.Visible = true;

            selectedFood = "Coffee";
        }

        // Fries button click
        private void btn_fries_Click(object sender, EventArgs e)
        {
            picSelectedFood.Image = btn_fries.Image;

            picSelectedFood.Visible = true;

            selectedFood = "Fries";
        }

        // Juice button click
        private void btn_juice_Click(object sender, EventArgs e)
        {
            picSelectedFood.Image = btn_juice.Image;

            picSelectedFood.Visible = true;

            selectedFood = "Orange Juice";
        }

        // Cake button click
        private void btn_cake_Click(object sender, EventArgs e)
        {
            picSelectedFood.Image = btn_cake.Image;

            picSelectedFood.Visible = true;

            selectedFood = "Strawberry Cake";
        }

        // Ice cream button click
        private void btn_icecream_Click(object sender, EventArgs e)
        {
            picSelectedFood.Image = btn_icecream.Image;

            picSelectedFood.Visible = true;

            selectedFood = "Ice Cream";
        }

        // Serve button click
        private void btnserve_Click(object sender, EventArgs e)
        {
            // Check if no food selected
            if (selectedFood == "")
            {
                MessageBox.Show("Select food first!");
                return;
            }

            // Variable to check correct order
            bool correct = false;

            // CUSTOMER 1

            if (selectedFood == order1)
            {
                correct = true;

                // Reset patience
                patienceValue1 = 100;

                // Generate new order
                GenerateOrder1();
            }

            // CUSTOMER 2

            else if (selectedFood == order2)
            {
                correct = true;

                patienceValue2 = 100;

                GenerateOrder2();
            }

            // CUSTOMER 3

            else if (selectedFood == order3)
            {
                correct = true;

                patienceValue3 = 100;

                GenerateOrder3();
            }

            // If correct order served
            if (correct == true)
            {
                // Add coins
                coins += 10;

                // Increase served count
                servedCustomers++;

                // Update labels
                lblCoins.Text = coins.ToString();

                lblCustomerServed.Text =
                    servedCustomers.ToString();
            }
            else
            {
                // Show wrong order message
                MessageBox.Show("Wrong Order!");
            }

            // Clear tray
            picSelectedFood.Image = null;

            picSelectedFood.Visible = false;

            selectedFood = "";
        }

        // Trash button click
        private void btn_trash_Click(object sender, EventArgs e)
        {
            // Remove selected food from tray
            picSelectedFood.Image = null;

            picSelectedFood.Visible = false;

            selectedFood = "";
        }

        // Generate order for customer 1
        private void GenerateOrder1()
        {
            int random = rnd.Next(1, 8);

            if (random == 1)
            {
                orderbubble1.Image = btn_burger.Image;
                order1 = "Burger";
            }

            if (random == 2)
            {
                orderbubble1.Image = btn_fries.Image;
                order1 = "Fries";
            }

            if (random == 3)
            {
                orderbubble1.Image = btn_coffee.Image;
                order1 = "Coffee";
            }

            if (random == 4)
            {
                orderbubble1.Image = btn_coke.Image;
                order1 = "Coke";
            }

            if (random == 5)
            {
                orderbubble1.Image = btn_icecream.Image;
                order1 = "Ice Cream";
            }

            if (random == 6)
            {
                orderbubble1.Image = btn_juice.Image;
                order1 = "Orange Juice";
            }

            if (random == 7)
            {
                orderbubble1.Image = btn_cake.Image;
                order1 = "Strawberry Cake";
            }
        }

        // Generate order for customer 2
        private void GenerateOrder2()
        {
            int random = rnd.Next(1, 8);

            if (random == 1)
            {
                orderbubble2.Image = btn_burger.Image;
                order2 = "Burger";
            }

            if (random == 2)
            {
                orderbubble2.Image = btn_fries.Image;
                order2 = "Fries";
            }

            if (random == 3)
            {
                orderbubble2.Image = btn_coffee.Image;
                order2 = "Coffee";
            }

            if (random == 4)
            {
                orderbubble2.Image = btn_coke.Image;
                order2 = "Coke";
            }

            if (random == 5)
            {
                orderbubble2.Image = btn_icecream.Image;
                order2 = "Ice Cream";
            }

            if (random == 6)
            {
                orderbubble2.Image = btn_juice.Image;
                order2 = "Orange Juice";
            }

            if (random == 7)
            {
                orderbubble2.Image = btn_cake.Image;
                order2 = "Strawberry Cake";
            }
        }

        // Generate order for customer 3
        private void GenerateOrder3()
        {
            int random = rnd.Next(1, 8);

            if (random == 1)
            {
                orderbubble3.Image = btn_burger.Image;
                order3 = "Burger";
            }

            if (random == 2)
            {
                orderbubble3.Image = btn_fries.Image;
                order3 = "Fries";
            }

            if (random == 3)
            {
                orderbubble3.Image = btn_coffee.Image;
                order3 = "Coffee";
            }

            if (random == 4)
            {
                orderbubble3.Image = btn_coke.Image;
                order3 = "Coke";
            }

            if (random == 5)
            {
                orderbubble3.Image = btn_icecream.Image;
                order3 = "Ice Cream";
            }

            if (random == 6)
            {
                orderbubble3.Image = btn_juice.Image;
                order3 = "Orange Juice";
            }

            if (random == 7)
            {
                orderbubble3.Image = btn_cake.Image;
                order3 = "Strawberry Cake";
            }
        }

        // Game timer tick event
        private void gameTimer_Tick_1(object sender, EventArgs e)
        {
            // Decrease game time
            timeLeft--;

            // Reduce patience values
            patienceValue1 -= 4;
            patienceValue2 -= 4;
            patienceValue3 -= 4;

            // CUSTOMER 1 PATIENCE COLOR

            if (patienceValue1 > 60)
            {
                patience1.BackColor = Color.LimeGreen;
            }
            else if (patienceValue1 > 30)
            {
                patience1.BackColor = Color.Gold;
            }
            else
            {
                patience1.BackColor = Color.Red;
            }

            // CUSTOMER 2 PATIENCE COLOR

            if (patienceValue2 > 60)
            {
                patience2.BackColor = Color.LimeGreen;
            }
            else if (patienceValue2 > 30)
            {
                patience2.BackColor = Color.Gold;
            }
            else
            {
                patience2.BackColor = Color.Red;
            }

            // CUSTOMER 3 PATIENCE COLOR

            if (patienceValue3 > 60)
            {
                patience3.BackColor = Color.LimeGreen;
            }
            else if (patienceValue3 > 30)
            {
                patience3.BackColor = Color.Gold;
            }
            else
            {
                patience3.BackColor = Color.Red;
            }

            // Convert seconds into minutes and seconds
            int minutes = timeLeft / 60;

            int seconds = timeLeft % 60;

            // Update timer label
            lblTimer.Text =
                minutes.ToString("00") + ":" + seconds.ToString("00");

            // GAME OVER

            if (timeLeft <= 0)
            {
                // Stop timer
                gameTimer.Stop();

                // Open game over screen
                GameOverForm over = new GameOverForm(coins);

                over.Show();

                // Hide current game form
                this.Hide();
            }
        }

        // Menu items panel click event
        private void menu_items_Click(object sender, EventArgs e)
        {

        }

        private void patience1_Click(object sender, EventArgs e)
        {

        }

        private void patience2_Click(object sender, EventArgs e)
        {

        }

        private void patience3_Click(object sender, EventArgs e)
        {

        }
    }
}