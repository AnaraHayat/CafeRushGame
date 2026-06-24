namespace CafeRushGame
{
    partial class GameOverForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GameOverForm));
            this.btn_gameover = new System.Windows.Forms.PictureBox();
            this.btn_reply = new System.Windows.Forms.PictureBox();
            this.lblreply = new System.Windows.Forms.Label();
            this.lbl_coinsearned = new System.Windows.Forms.Label();
            this.coins = new System.Windows.Forms.PictureBox();
            this.btn_mainmenu = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.btn_gameover)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_reply)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.coins)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_mainmenu)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_gameover
            // 
            this.btn_gameover.BackColor = System.Drawing.Color.Transparent;
            this.btn_gameover.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_gameover.Image = ((System.Drawing.Image)(resources.GetObject("btn_gameover.Image")));
            this.btn_gameover.Location = new System.Drawing.Point(91, 164);
            this.btn_gameover.Name = "btn_gameover";
            this.btn_gameover.Size = new System.Drawing.Size(220, 70);
            this.btn_gameover.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn_gameover.TabIndex = 0;
            this.btn_gameover.TabStop = false;
            // 
            // btn_reply
            // 
            this.btn_reply.BackColor = System.Drawing.Color.Transparent;
            this.btn_reply.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_reply.Image = ((System.Drawing.Image)(resources.GetObject("btn_reply.Image")));
            this.btn_reply.Location = new System.Drawing.Point(154, 351);
            this.btn_reply.Name = "btn_reply";
            this.btn_reply.Size = new System.Drawing.Size(75, 75);
            this.btn_reply.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn_reply.TabIndex = 1;
            this.btn_reply.TabStop = false;
            this.btn_reply.Click += new System.EventHandler(this.btn_reply_Click);
            // 
            // lblreply
            // 
            this.lblreply.AutoSize = true;
            this.lblreply.BackColor = System.Drawing.Color.LightCoral;
            this.lblreply.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblreply.ForeColor = System.Drawing.Color.NavajoWhite;
            this.lblreply.Location = new System.Drawing.Point(149, 429);
            this.lblreply.Name = "lblreply";
            this.lblreply.Size = new System.Drawing.Size(87, 25);
            this.lblreply.TabIndex = 2;
            this.lblreply.Text = "REPLY";
            this.lblreply.Click += new System.EventHandler(this.lblreply_Click);
            // 
            // lbl_coinsearned
            // 
            this.lbl_coinsearned.AutoSize = true;
            this.lbl_coinsearned.BackColor = System.Drawing.Color.LightCoral;
            this.lbl_coinsearned.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_coinsearned.ForeColor = System.Drawing.Color.NavajoWhite;
            this.lbl_coinsearned.Location = new System.Drawing.Point(93, 259);
            this.lbl_coinsearned.Name = "lbl_coinsearned";
            this.lbl_coinsearned.Size = new System.Drawing.Size(209, 25);
            this.lbl_coinsearned.TabIndex = 3;
            this.lbl_coinsearned.Text = "COINS EARNED: 0";
            // 
            // coins
            // 
            this.coins.BackColor = System.Drawing.Color.Transparent;
            this.coins.Image = ((System.Drawing.Image)(resources.GetObject("coins.Image")));
            this.coins.Location = new System.Drawing.Point(54, 253);
            this.coins.Name = "coins";
            this.coins.Size = new System.Drawing.Size(38, 38);
            this.coins.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.coins.TabIndex = 4;
            this.coins.TabStop = false;
            // 
            // btn_mainmenu
            // 
            this.btn_mainmenu.BackColor = System.Drawing.Color.Transparent;
            this.btn_mainmenu.Image = ((System.Drawing.Image)(resources.GetObject("btn_mainmenu.Image")));
            this.btn_mainmenu.Location = new System.Drawing.Point(91, 486);
            this.btn_mainmenu.Name = "btn_mainmenu";
            this.btn_mainmenu.Size = new System.Drawing.Size(220, 70);
            this.btn_mainmenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn_mainmenu.TabIndex = 5;
            this.btn_mainmenu.TabStop = false;
            this.btn_mainmenu.Click += new System.EventHandler(this.btn_mainmenu_Click);
            // 
            // GameOverForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(404, 721);
            this.Controls.Add(this.lbl_coinsearned);
            this.Controls.Add(this.coins);
            this.Controls.Add(this.btn_mainmenu);
            this.Controls.Add(this.lblreply);
            this.Controls.Add(this.btn_reply);
            this.Controls.Add(this.btn_gameover);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "GameOverForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GameOverForm";
            this.Load += new System.EventHandler(this.GameOverForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.btn_gameover)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_reply)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.coins)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_mainmenu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox btn_gameover;
        private System.Windows.Forms.PictureBox btn_reply;
        private System.Windows.Forms.Label lblreply;
        private System.Windows.Forms.Label lbl_coinsearned;
        private System.Windows.Forms.PictureBox coins;
        private System.Windows.Forms.PictureBox btn_mainmenu;
    }
}