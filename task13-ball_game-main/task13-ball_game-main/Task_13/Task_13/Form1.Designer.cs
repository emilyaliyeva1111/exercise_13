namespace Task_13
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
            components = new System.ComponentModel.Container();
            ball = new PictureBox();
            player = new Panel();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)ball).BeginInit();
            SuspendLayout();
            // 
            // ball
            // 
            ball.Image = Properties.Resources.soccer_ball;
            ball.Location = new Point(25, 29);
            ball.Name = "ball";
            ball.Size = new Size(100, 68);
            ball.SizeMode = PictureBoxSizeMode.Zoom;
            ball.TabIndex = 0;
            ball.TabStop = false;
            ball.Click += ball_Click;
            // 
            // player
            // 
            player.BackColor = Color.DarkSlateGray;
            player.Location = new Point(248, 496);
            player.Name = "player";
            player.Size = new Size(174, 38);
            player.TabIndex = 1;
            player.Paint += player_Paint;
            // 
            // timer1
            // 
            timer1.Interval = 20;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Teal;
            ClientSize = new Size(699, 590);
            Controls.Add(player);
            Controls.Add(ball);
            KeyPreview = true;
            Name = "Form1";
            Text = "Game";
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            ((System.ComponentModel.ISupportInitialize)ball).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox ball;
        private Panel player;
        private System.Windows.Forms.Timer timer1;
    }
}
