using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zmeika_Anohin
{
    public partial class MainForm : Form
    {
        Timer timer = new Timer();
        List<Point> snake = new List<Point>();
        Point food;
        int direction = 0;
        int score = 0;
        int cellSize = 20;
        int width = 30;
        int height = 20;
        bool gameOver = false;
        Label scoreLabel = new Label();
        public MainForm()
        {
            Text = "Змейка";
            ClientSize = new Size(620, 450);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.DarkSeaGreen;
            KeyPreview = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            scoreLabel.Text = "Счёт: 0";
            scoreLabel.Font = new Font("Arial",14, FontStyle.Bold);
            scoreLabel.Location = new Point(10, 5);
            scoreLabel.Size = new Size(150, 30);

            Controls.Add(scoreLabel);
            StartGame();
            timer.Interval = 150;
            timer.Tick += Timer_Tick;
            timer.Start();
            KeyDown += MainForm_KeyDown;
        }

        private void StartGame()
        {
            snake.Clear();

            snake.Add(new Point(10, 10));
            snake.Add(new Point(9, 10));
            snake.Add(new Point(8, 10));

            direction = 0;
            score = 0;
            gameOver = false;

            scoreLabel.Text = "Счёт: 0";
            CreateFood();
            Invalidate();
        }

        private void CreateFood()
        {

        }
    }
}
