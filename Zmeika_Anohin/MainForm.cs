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
        List<Point> obstacles = new List<Point>();

        Point food;

        Point portal1 = new Point(2, 2);
        Point portal2 = new Point(27, 17);

        int direction = 0;
        int score = 0;
        int apples = 0;

        int cellSize = 20;
        int width = 30;
        int height = 20;

        int level = 1;

        bool gameOver = false;
        bool paused = false;

        Label scoreLabel = new Label();
        Label levelLabel = new Label();
        Label applesLabel = new Label();
        Label helpLabel = new Label();

        Random random = new Random();

        public MainForm()
        {
            Text = "Змейка";
            ClientSize = new Size(620, 490);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.DarkSeaGreen;

            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            KeyPreview = true;
            DoubleBuffered = true;

            scoreLabel.Text = "Счёт: 0";
            scoreLabel.Location = new Point(10, 5);
            scoreLabel.Size = new Size(130, 30);
            scoreLabel.Font = new Font("Arial", 12, FontStyle.Bold);

            levelLabel.Text = "Уровень: 1";
            levelLabel.Location = new Point(180, 5);
            levelLabel.Size = new Size(130, 30);
            levelLabel.Font = new Font("Arial", 12, FontStyle.Bold);

            applesLabel.Text = "Яблоки: 0/15";
            applesLabel.Location = new Point(380, 5);
            applesLabel.Size = new Size(220, 30);
            applesLabel.Font = new Font("Arial", 12, FontStyle.Bold);

            helpLabel.Text = "WASD или стрелки — движение | Space — пауза";
            helpLabel.Location = new Point(10, 445);
            helpLabel.Size = new Size(600, 30);
            helpLabel.Font = new Font("Arial", 10);

            Controls.Add(scoreLabel);
            Controls.Add(levelLabel);
            Controls.Add(applesLabel);
            Controls.Add(helpLabel);

            timer.Interval = 150;
            timer.Tick += Timer_Tick;

            StartGame();
        }

        private void StartGame()
        {
            snake.Clear();

            snake.Add(new Point(10, 10));
            snake.Add(new Point(9, 10));
            snake.Add(new Point(8, 10));

            score = 0;
            apples = 0;
            level = 1;

            direction = 0;

            gameOver = false;
            paused = false;

            scoreLabel.Text = "Счёт: 0";

            LoadLevel();

            timer.Start();
        }

        private void LoadLevel()
        {
            obstacles.Clear();

            // Возвращаем змейку на стартовую позицию
            int length = snake.Count;
            snake.Clear();

            for (int i = 0; i < length; i++)
            {
                snake.Add(new Point(15 - i, 10));
            }

            direction = 0;

            // Препятствия третьего уровня
            if (level == 3)
            {
                for (int x = 5; x < 12; x++)
                    obstacles.Add(new Point(x, 6));

                for (int x = 18; x < 25; x++)
                    obstacles.Add(new Point(x, 13));

                for (int y = 8; y < 13; y++)
                    obstacles.Add(new Point(15, y));
            }

            levelLabel.Text = "Уровень: " + level;

            UpdateApplesLabel();

            CreateFood();

            Invalidate();
        }

        private void UpdateApplesLabel()
        {
            if (level == 1)
            {
                applesLabel.Text = "Яблоки: " + apples + "/15";
            }
            else if (level == 2)
            {
                applesLabel.Text = "Яблоки: " + apples + "/30";
            }
            else
            {
                applesLabel.Text = "Яблоки: " + apples + "/30";
            }
        }

        private void CreateFood()
        {
            do
            {
                food = new Point(
                    random.Next(0, width),
                    random.Next(0, height)
                );
            }
            while (snake.Contains(food) ||
                   obstacles.Contains(food) ||
                   (level == 3 &&
                   (food == portal1 || food == portal2)));
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (gameOver || paused)
                return;

            Point head = snake[0];

            if (direction == 0)
                head.X++;

            if (direction == 1)
                head.X--;

            if (direction == 2)
                head.Y--;

            if (direction == 3)
                head.Y++;

            // Первый уровень: переход через края
            if (level == 1)
            {
                if (head.X < 0)
                    head.X = width - 1;

                if (head.X >= width)
                    head.X = 0;

                if (head.Y < 0)
                    head.Y = height - 1;

                if (head.Y >= height)
                    head.Y = 0;
            }
            else
            {
                // На втором и третьем уровнях стены смертельны
                if (head.X < 0 || head.X >= width ||
                    head.Y < 0 || head.Y >= height)
                {
                    EndGame();
                    return;
                }
            }

            // Порталы третьего уровня
            if (level == 3)
            {
                if (head == portal1)
                    head = portal2;
                else if (head == portal2)
                    head = portal1;
            }

            bool eatFood = head == food;

            // Проверка столкновения со змейкой
            for (int i = 0; i < snake.Count; i++)
            {
                if (head == snake[i])
                {
                    if (!eatFood && i == snake.Count - 1)
                        continue;

                    EndGame();
                    return;
                }
            }

            // Проверка препятствий
            if (obstacles.Contains(head))
            {
                EndGame();
                return;
            }

            snake.Insert(0, head);

            if (eatFood)
            {
                score += 10;
                apples++;

                scoreLabel.Text = "Счёт: " + score;

                // Переход на второй уровень
                if (level == 1 && apples >= 15)
                {
                    level = 2;

                    MessageBox.Show(
                        "Ты съел 15 яблок!\nПереход на второй уровень.",
                        "Новый уровень"
                    );

                    LoadLevel();
                    return;
                }

                // Переход на третий уровень
                if (level == 2 && apples >= 30)
                {
                    level = 3;

                    MessageBox.Show(
                        "Ты съел 30 яблок!\nПереход на третий уровень.",
                        "Новый уровень"
                    );

                    LoadLevel();
                    return;
                }

                UpdateApplesLabel();
                CreateFood();
            }
            else
            {
                snake.RemoveAt(snake.Count - 1);
            }

            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && !gameOver)
            {
                paused = !paused;

                if (paused)
                    timer.Stop();
                else
                    timer.Start();
            }

            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D)
            {
                if (direction != 1)
                    direction = 0;
            }
            else if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A)
            {
                if (direction != 0)
                    direction = 1;
            }
            else if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W)
            {
                if (direction != 3)
                    direction = 2;
            }
            else if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S)
            {
                if (direction != 2)
                    direction = 3;
            }

            if (e.KeyCode == Keys.Enter && gameOver)
                StartGame();

            base.OnKeyDown(e);
        }

        private void EndGame()
        {
            gameOver = true;
            timer.Stop();

            MessageBox.Show(
                "Игра окончена!\nСчёт: " + score +
                "\nСъедено яблок: " + apples,
                "Конец игры"
            );
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            // Игровая сетка
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    g.DrawRectangle(
                        Pens.Gray,
                        x * cellSize,
                        y * cellSize + 35,
                        cellSize,
                        cellSize
                    );
                }
            }

            // Препятствия
            foreach (Point block in obstacles)
            {
                g.FillRectangle(
                    Brushes.Gray,
                    block.X * cellSize,
                    block.Y * cellSize + 35,
                    cellSize - 1,
                    cellSize - 1
                );
            }

            // Порталы
            if (level == 3)
            {
                g.FillEllipse(
                    Brushes.Blue,
                    portal1.X * cellSize,
                    portal1.Y * cellSize + 35,
                    cellSize - 1,
                    cellSize - 1
                );

                g.FillEllipse(
                    Brushes.Blue,
                    portal2.X * cellSize,
                    portal2.Y * cellSize + 35,
                    cellSize - 1,
                    cellSize - 1
                );
            }

            // Змейка
            foreach (Point part in snake)
            {
                g.FillRectangle(
                    Brushes.DarkGreen,
                    part.X * cellSize,
                    part.Y * cellSize + 35,
                    cellSize - 1,
                    cellSize - 1
                );
            }

            // Яблоко
            Image apple = Image.FromFile("Textures/apple.png");
            g.DrawImage(
                apple,
                food.X * cellSize,
                food.Y * cellSize + 35,
                cellSize,
                cellSize
            );

            // Пауза
            if (paused)
            {
                g.DrawString(
                    "ПАУЗА",
                    new Font("Arial", 30, FontStyle.Bold),
                    Brushes.Black,
                    220,
                    200
                );
            }
        }
    }
}
