using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Linq;

namespace Zmeika_Anohin
{
    public partial class MainForm : Form
    {
        Timer timer = new Timer();
        Timer bonusTimer = new Timer();

        List<Point> snake = new List<Point>();
        List<Point> obstacles = new List<Point>();

        Point food;
        Point bonus;

        Point portal1 = new Point(2, 2);
        Point portal2 = new Point(27, 17);

        int direction = 0;
        int score = 0;
        int apples = 0;

        int cellSize = 28;
        int width = 30;
        int height = 19;

        int level = 1;
        int selectedLevel = 1;

        int bonusType = 0;
        int bonusTime = 0;
        int effectTime = 0;

        bool bonusActive = false;
        bool ghostActive = false;

        int normalSpeed = 150;

        bool gameOver = false;
        bool paused = false;

        Label scoreLabel = new Label();
        Label levelLabel = new Label();
        Label applesLabel = new Label();
        Label helpLabel = new Label();

        // Панель окончания игры
        Panel gameOverPanel = new Panel();
        Label gameOverLabel = new Label();
        Label finalScoreLabel = new Label();

        Button restartButton = new Button();
        Button menuButton = new Button();

        Random random = new Random();

        // Текстуры игрового поля
        Bitmap grassTexture;
        Bitmap dirtTexture;
        Bitmap stoneTexture;
        Bitmap snakeTexture;
        Bitmap snakeHeadTexture;
        Bitmap appleTexture;
        Bitmap portalTexture;

        public MainForm() : this(1)
        {
        }

        public MainForm(int chosenLevel)
        {
            selectedLevel = chosenLevel;

            Text = "Змейка";
            ClientSize = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(91, 61, 35);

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
            helpLabel.Location = new Point(20, 575);
            helpLabel.Size = new Size(960, 25);
            helpLabel.Font = new Font("Arial", 10);

            // Оформление верхней панели в блочном стиле
            // Деревянные панели интерфейса
            scoreLabel.BackColor = Color.FromArgb(115, 72, 35);
            levelLabel.BackColor = Color.FromArgb(115, 72, 35);
            applesLabel.BackColor = Color.FromArgb(115, 72, 35);
            scoreLabel.ForeColor = Color.White;
            levelLabel.ForeColor = Color.White;
            applesLabel.ForeColor = Color.White;
            scoreLabel.TextAlign = ContentAlignment.MiddleCenter;
            levelLabel.TextAlign = ContentAlignment.MiddleCenter;
            applesLabel.TextAlign = ContentAlignment.MiddleCenter;
            scoreLabel.Font = new Font("Consolas", 12, FontStyle.Bold);
            levelLabel.Font = new Font("Consolas", 12, FontStyle.Bold);
            applesLabel.Font = new Font("Consolas", 12, FontStyle.Bold);
            scoreLabel.Size = new Size(180, 30);
            levelLabel.Size = new Size(180, 30);
            applesLabel.Size = new Size(180, 30);
            scoreLabel.Location = new Point(190, 3);
            levelLabel.Location = new Point(410, 3);
            applesLabel.Location = new Point(630, 3);
            scoreLabel.BorderStyle = BorderStyle.Fixed3D;
            levelLabel.BorderStyle = BorderStyle.Fixed3D;
            applesLabel.BorderStyle = BorderStyle.Fixed3D;
            helpLabel.ForeColor = Color.White;
            helpLabel.BackColor = Color.FromArgb(91, 61, 35);
            helpLabel.TextAlign = ContentAlignment.MiddleCenter;

            Controls.Add(scoreLabel);
            Controls.Add(levelLabel);
            Controls.Add(applesLabel);
            Controls.Add(helpLabel);

            // Панель окончания игры
            gameOverPanel.Size = new Size(300, 190);
            gameOverPanel.Location = new Point(350, 205);
            gameOverPanel.BackColor = Color.WhiteSmoke;
            gameOverPanel.BorderStyle = BorderStyle.FixedSingle;
            gameOverPanel.Visible = false;

            gameOverLabel.Text = "ИГРА ОКОНЧЕНА";
            gameOverLabel.Font = new Font("Arial", 17, FontStyle.Bold);
            gameOverLabel.TextAlign = ContentAlignment.MiddleCenter;
            gameOverLabel.Location = new Point(10, 15);
            gameOverLabel.Size = new Size(280, 35);

            finalScoreLabel.Text = "Счёт: 0";
            finalScoreLabel.Font = new Font("Arial", 13, FontStyle.Bold);
            finalScoreLabel.TextAlign = ContentAlignment.MiddleCenter;
            finalScoreLabel.Location = new Point(10, 55);
            finalScoreLabel.Size = new Size(280, 30);

            restartButton.Text = "Заново";
            restartButton.Size = new Size(120, 40);
            restartButton.Location = new Point(15, 120);
            restartButton.Font = new Font("Arial", 11, FontStyle.Bold);
            restartButton.Click += RestartButton_Click;

            menuButton.Text = "В меню";
            menuButton.Size = new Size(120, 40);
            menuButton.Location = new Point(165, 120);
            menuButton.Font = new Font("Arial", 11, FontStyle.Bold);
            menuButton.Click += MenuButton_Click;

            gameOverPanel.Controls.Add(gameOverLabel);
            gameOverPanel.Controls.Add(finalScoreLabel);
            gameOverPanel.Controls.Add(restartButton);
            gameOverPanel.Controls.Add(menuButton);

            Controls.Add(gameOverPanel);
            LoadTextures();
            this.KeyPreview = true;
            timer.Interval = normalSpeed;
            timer.Tick += Timer_Tick;

            bonusTimer.Interval = 1000;
            bonusTimer.Tick += BonusTimer_Tick;

            StartGame();
        }

        private void SaveRecord()
        {
            string path = Path.Combine(Application.StartupPath, "records.txt");
            string record = score + ";" + apples + ";" + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            File.AppendAllText(path, record + Environment.NewLine);
        }
        private void StartGame()
        {
            timer.Stop();
            bonusTimer.Stop();

            gameOverPanel.Visible = false;

            snake.Clear();

            snake.Add(new Point(10, 10));
            snake.Add(new Point(9, 10));
            snake.Add(new Point(8, 10));

            score = 0;
            apples = 0;
            level = selectedLevel;

            if (level == 1)
                normalSpeed = 150;
            else if (level == 2)
                normalSpeed = 125;
            else
                normalSpeed = 100;

            direction = 0;

            gameOver = false;
            paused = false;

            effectTime = 0;
            ghostActive = false;
            timer.Interval = normalSpeed;

            scoreLabel.Text = "Счёт: 0";

            LoadLevel();

            timer.Start();
            bonusTimer.Start();

            Invalidate();
            this.ActiveControl = null;
        }

        private void LoadLevel()
        {
            obstacles.Clear();

            int length = snake.Count;
            snake.Clear();

            int startX = 15;

            if (level == 3)
                startX = 13;

            for (int i = 0; i < length; i++)
            {
                snake.Add(new Point(startX - i, 10));
            }

            direction = 0;

            if (level == 3)
            {
                for (int x = 5; x < 12; x++)
                    obstacles.Add(new Point(x, 6));

                for (int x = 18; x < 25; x++)
                    obstacles.Add(new Point(x, 13));

                for (int y = 8; y < 13; y++)
                    obstacles.Add(new Point(20, y));
            }

            ClearBonus();

            effectTime = 0;
            ghostActive = false;
            timer.Interval = normalSpeed;

            levelLabel.Text = "Уровень: " + level;

            UpdateApplesLabel();

            CreateFood();

            Invalidate();
        }

        private void UpdateApplesLabel()
        {
            applesLabel.Text = "Яблоки: " + apples;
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

        private void TryCreateBonus()
        {
            if (bonusActive)
                return;

            if (random.Next(0, 4) != 0)
                return;

            do
            {
                bonus = new Point(
                    random.Next(0, width),
                    random.Next(0, height)
                );
            }
            while (snake.Contains(bonus) ||
                   obstacles.Contains(bonus) ||
                   bonus == food ||
                   (level == 3 &&
                   (bonus == portal1 || bonus == portal2)));

            bonusType = random.Next(1, 5);

            bonusTime = 8;
            bonusActive = true;

            Invalidate();
        }

        private void ClearBonus()
        {
            bonusActive = false;
            bonusTime = 0;
            bonusType = 0;

            Invalidate();
        }

        private void BonusTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver || paused)
                return;

            if (bonusActive)
            {
                bonusTime--;

                if (bonusTime <= 0)
                    ClearBonus();
            }

            if (effectTime > 0)
            {
                effectTime--;

                if (effectTime <= 0)
                {
                    ghostActive = false;
                    timer.Interval = normalSpeed;
                }
            }

            Invalidate();
        }

        private void ApplyBonus(int type)
        {
            if (type == 1)
            {
                score += 50;
                apples++;

                scoreLabel.Text = "Счёт: " + score;

                effectTime = 5;
                timer.Interval = 100;
            }
            else if (type == 2)
            {
                for (int i = 0; i < 3; i++)
                {
                    if (snake.Count > 3)
                        snake.RemoveAt(snake.Count - 1);
                }
            }
            else if (type == 3)
            {
                effectTime = 5;
                ghostActive = false;
                timer.Interval = 250;
            }
            else if (type == 4)
            {
                effectTime = 6;
                ghostActive = true;
            }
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

            if (level == 1)
            {
                if (head.X < 0) head.X = width - 1;
                if (head.X >= width) head.X = 0;
                if (head.Y < 0) head.Y = height - 1;
                if (head.Y >= height) head.Y = 0;
            }
            else
            {
                if (head.X < 0 || head.X >= width ||
                    head.Y < 0 || head.Y >= height)
                {
                    EndGame();
                    return;
                }
            }

            if (level == 3)
            {
                if (head == portal1)
                    head = portal2;
                else if (head == portal2)
                    head = portal1;
            }

            bool eatFood = head == food;
            bool eatBonus = bonusActive && head == bonus;

            int collectedBonusType = bonusType;

            bool grow = eatFood ||
                        (eatBonus && collectedBonusType == 1);

            if (!ghostActive)
            {
                for (int i = 0; i < snake.Count; i++)
                {
                    if (head == snake[i])
                    {
                        if (!grow && i == snake.Count - 1)
                            continue;

                        EndGame();
                        return;
                    }
                }
            }

            if (obstacles.Contains(head))
            {
                EndGame();
                return;
            }

            snake.Insert(0, head);

            if (!grow)
                snake.RemoveAt(snake.Count - 1);

            if (eatFood)
            {
                score += 10;
                apples++;

                scoreLabel.Text = "Счёт: " + score;

                UpdateApplesLabel();

                CreateFood();
                TryCreateBonus();

            }

            if (eatBonus)
            {
                ClearBonus();

                ApplyBonus(collectedBonusType);

                if (collectedBonusType == 1)
                {
                    UpdateApplesLabel();

                }
            }

            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            // Пауза по Space
            if (e.KeyCode == Keys.Space)
            {
                if (!gameOver)
                {
                    paused = !paused;

                    if (paused)
                    {
                        timer.Stop();
                        bonusTimer.Stop();
                    }
                    else
                    {
                        timer.Start();

                        if (bonusActive || effectTime > 0)
                            bonusTimer.Start();
                    }

                    Invalidate();
                }
                e.Handled = true;
                e.SuppressKeyPress = true;

                return;
            }

            // Управление змейкой
            if (!gameOver && !paused)
            {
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
            }

            base.OnKeyDown(e);
        }

        // Показываем экран окончания игры
        private void EndGame()
        {
            gameOver = true;

            timer.Stop();
            bonusTimer.Stop();
            SaveRecord();

            finalScoreLabel.Text =
                "Счёт: " + score + " | Яблоки: " + apples;

            gameOverPanel.Visible = true;
            gameOverPanel.BringToFront();

            restartButton.Focus();

            Invalidate();
        }

        // Начать игру заново
        private void RestartButton_Click(object sender, EventArgs e)
        {
            StartGame();
            this.ActiveControl = null;
        }

        // Вернуться в главное меню
        private void MenuButton_Click(object sender, EventArgs e)
        {
            timer.Stop();
            bonusTimer.Stop();

            Close();
        }

        private void LoadTextures()
        {
            string folder = Path.Combine(Application.StartupPath, "Textures");

            try
            {
                grassTexture = new Bitmap(Path.Combine(folder, "grass.png"));
                dirtTexture = new Bitmap(Path.Combine(folder, "dirt.png"));
                stoneTexture = new Bitmap(Path.Combine(folder, "stone.png"));
                snakeTexture = new Bitmap(Path.Combine(folder, "snake.png"));
                snakeHeadTexture = new Bitmap(Path.Combine(folder, "snake_head.png"));
                appleTexture = new Bitmap(Path.Combine(folder, "apple.png"));
                portalTexture = new Bitmap(Path.Combine(folder, "portal.png"));
            }
            catch
            {
                MessageBox.Show("Не найдены текстуры! Проверь папку Textures рядом с игрой.",
                    "Текстуры", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private int GetBoardX()
        {
            return (ClientSize.Width - width * cellSize) / 2;
        }

        private int GetBoardY()
        {
            return 35;
        }

        private void DrawTile(Graphics g, Bitmap texture, Point cell, Brush fallback)
        {
            int x = GetBoardX() + cell.X * cellSize;
            int y = GetBoardY() + cell.Y * cellSize;

            if (texture != null)
                g.DrawImage(texture, x, y, cellSize, cellSize);
            else
                g.FillRectangle(fallback, x, y, cellSize, cellSize);
        }

        private void DrawGame(Graphics g)
        {
            int boardX = GetBoardX();
            int boardY = GetBoardY();
            int boardWidth = width * cellSize;
            int boardHeight = height * cellSize;
            int border = 8;

            // Земляная рамка вокруг поля
            if (dirtTexture != null)
            {
                g.DrawImage(dirtTexture, boardX - border, boardY - border,
                    boardWidth + border * 2, border);
                g.DrawImage(dirtTexture, boardX - border, boardY + boardHeight,
                    boardWidth + border * 2, border);
                g.DrawImage(dirtTexture, boardX - border, boardY,
                    border, boardHeight);
                g.DrawImage(dirtTexture, boardX + boardWidth, boardY,
                    border, boardHeight);
            }
            else
            {
                using (SolidBrush dirtBrush = new SolidBrush(Color.SaddleBrown))
                    g.FillRectangle(dirtBrush, boardX - border, boardY - border,
                        boardWidth + border * 2, boardHeight + border * 2);
            }

            // Верхний травяной край рамки
            if (grassTexture != null)
            {
                g.DrawImage(grassTexture, boardX - border, boardY - border,
                    boardWidth + border * 2, 8);
            }

            // Травяные блоки игрового поля
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    DrawTile(g, grassTexture, new Point(x, y), Brushes.ForestGreen);
                }
            }

            // Убрали яркую сетку: оставили тонкие тёмные границы блоков
            using (Pen gridPen = new Pen(Color.FromArgb(22, 20, 35, 15), 1))
            {
                for (int x = 0; x <= width; x++)
                    g.DrawLine(gridPen, boardX + x * cellSize, boardY,
                        boardX + x * cellSize, boardY + boardHeight);
                for (int y = 0; y <= height; y++)
                    g.DrawLine(gridPen, boardX, boardY + y * cellSize,
                        boardX + boardWidth, boardY + y * cellSize);
            }

            // Каменные препятствия
            foreach (Point block in obstacles)
                DrawTile(g, stoneTexture, block, Brushes.Gray);

            // Порталы
            if (level == 3)
            {
                DrawTile(g, portalTexture, portal1, Brushes.Blue);
                DrawTile(g, portalTexture, portal2, Brushes.Blue);
            }

            // Змейка
            for (int i = 0; i < snake.Count; i++)
            {
                if (i == 0)
                    DrawTile(g, snakeHeadTexture, snake[i], Brushes.LimeGreen);
                else
                    DrawTile(g, snakeTexture, snake[i], Brushes.DarkGreen);
            }

            // Яблоко
            DrawTile(g, appleTexture, food, Brushes.Red);

            // Бонусы
            if (bonusActive)
            {
                Brush bonusBrush = Brushes.Gold;
                string symbol = "★";

                if (bonusType == 1) { bonusBrush = Brushes.Gold; symbol = "★"; }
                else if (bonusType == 2) { bonusBrush = Brushes.Gray; symbol = "✂"; }
                else if (bonusType == 3) { bonusBrush = Brushes.DeepSkyBlue; symbol = "❄"; }
                else if (bonusType == 4) { bonusBrush = Brushes.MediumPurple; symbol = "G"; }

                int bx = boardX + bonus.X * cellSize;
                int by = boardY + bonus.Y * cellSize;
                g.FillRectangle(bonusBrush, bx + 2, by + 2, cellSize - 4, cellSize - 4);
                g.DrawRectangle(Pens.Black, bx + 2, by + 2, cellSize - 4, cellSize - 4);

                using (Font bonusFont = new Font("Arial", 12, FontStyle.Bold))
                    g.DrawString(symbol, bonusFont, Brushes.White, bx + 5, by + 4);
            }
        }

        private void DrawBlurredGame(Graphics g)
        {
            using (Bitmap smallImage = new Bitmap(100, 60))
            using (Graphics smallGraphics = Graphics.FromImage(smallImage))
            {
                smallGraphics.Clear(BackColor);
                smallGraphics.ScaleTransform(0.1f, 0.1f);
                DrawGame(smallGraphics);

                g.InterpolationMode =
                    System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;

                g.DrawImage(smallImage, 0, 0, ClientSize.Width, ClientSize.Height);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            if (paused)
            {
                g.Clear(Color.FromArgb(65, 85, 65));

                using (SolidBrush overlay = new SolidBrush(Color.FromArgb(100, 0, 0, 0)))
                {
                    g.FillRectangle(overlay, 0, 0, ClientSize.Width, ClientSize.Height);
                }

                using (Font pauseFont = new Font("Arial", 42, FontStyle.Bold))
                {
                    string pauseText = "ПАУЗА";
                    SizeF textSize = g.MeasureString(pauseText, pauseFont);
                    float x = (ClientSize.Width - textSize.Width) / 2;
                    float y = (ClientSize.Height - textSize.Height) / 2;
                    g.DrawString(pauseText, pauseFont, Brushes.White, x, y);
                }
                scoreLabel.Visible = false;
                levelLabel.Visible = false;
                applesLabel.Visible = false;
                helpLabel.Visible = false;
            }
            else
            {
                scoreLabel.Visible = true;
                levelLabel.Visible = true;
                applesLabel.Visible = true;
                helpLabel.Visible = true;
                DrawGame(g);
            }
        }
    }
}
