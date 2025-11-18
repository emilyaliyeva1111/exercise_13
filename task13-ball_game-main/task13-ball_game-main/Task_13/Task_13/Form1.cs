namespace Task_13
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        int ballX;   // topun X istiqaməti
        int ballY;   // topun Y istiqaməti
        int score = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void ball_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StartRandomBall();
            score = 0;
            timer1.Start();
        }
        private void StartRandomBall()
        {
            ball.Left = 50;
            ball.Top = 50;

            // Random sağa və ya sola getsin
            ballX = rnd.Next(2) == 0 ? -6 : 6;

            // Hər zaman aşağı getsin
            ballY = 6;
        }

        private void player_Paint(object sender, PaintEventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Topun hərəkəti
            ball.Left += ballX;
            ball.Top += ballY;

            // Divara dəyib geri dönmə
            if (ball.Left <= 0 || ball.Right >= this.ClientSize.Width)
                ballX = -ballX;

            if (ball.Top <= 0)
                ballY = -ballY;

            // Panelə dəyib geri dönmə + score artırma
            if (ball.Bounds.IntersectsWith(player.Bounds))
            {
                ballY = -ballY;
                score++;
            }

            // Oyun bitmə şərti (top aşağı düşdü)
            if (ball.Bottom >= this.ClientSize.Height)
            {
                timer1.Stop();

                MessageBox.Show(
                    "Game Over!\nScore: " + score,
                    "Arkanoid"
                );

                DialogResult dr = MessageBox.Show(
                    "Yeni oyun başlasın?",
                    "Restart",
                    MessageBoxButtons.YesNo);

                if (dr == DialogResult.Yes)
                {
                    RestartGame();
                }
                else
                {
                    Application.Exit();
                }
            }
        }
        private void RestartGame()
        {
            score = 0;
            StartRandomBall();
            timer1.Start();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            {
                if (e.KeyCode == Keys.Left && player.Left > 0)
                    player.Left -= 20;

                if (e.KeyCode == Keys.Right && player.Right < this.ClientSize.Width)
                    player.Left += 20;
            }
        }
    }
}
