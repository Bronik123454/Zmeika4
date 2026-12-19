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

        // Переключатели и ворота второго и третьего уровней
        List<Point> redPlates = new List<Point>();
        List<Point> bluePlates = new List<Point>();
        List<Point> redGates = new List<Point>();
        List<Point> blueGates = new List<Point>();

        bool redGatesClosed = true;
        bool blueGatesClosed = true;
        bool portalForward = true;

        // Таймер динамической перестройки арены третьего уровня
        int arenaShiftCountdown = 18;
        int arenaShiftDirection = 1;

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

        // Дополнительный множитель скорости: 1 — ускорение, -1 — заморозка
        int speedEffect = 0;

        int level = 1;
        int selectedLevel = 1;

        int bonusType = 0;
        int bonusTime = 0;
        int effectTime = 0;

        bool bonusActive = false;
        bool ghostActive = false;

        // Сообщение о подобранном бонусе
        string bonusMessage = "";
        int bonusMessageTime = 0;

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
            GameSettings.Load();
            MusicPlayer.Initialize();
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

            // Выбираем размер игрового поля из настроек
            if (GameSettings.GridSize == 0)
            {
                width = 25;
                height = 16;
                cellSize = 33;
            }
            else if (GameSettings.GridSize == 2)
            {
                width = 35;
                height = 22;
                cellSize = 24;
            }
            else
            {
                width = 30;
                height = 19;
                cellSize = 28;
            }

            // Порталы располагаются относительно размера поля
            portal1 = new Point(width / 10, height / 10);
            portal2 = new Point(width - 3, height - 2);

            snake.Clear();

            int centerX = width / 2;
            int centerY = height / 2;
            snake.Add(new Point(centerX, centerY));
            snake.Add(new Point(centerX - 1, centerY));
            snake.Add(new Point(centerX - 2, centerY));

            score = 0;
            apples = 0;
            level = selectedLevel;
            arenaShiftCountdown = 18;
            arenaShiftDirection = 1;

            if (level == 1)
                normalSpeed = 150;
            else if (level == 2)
                normalSpeed = 125;
            else
                normalSpeed = 100;

            normalSpeed = normalSpeed * 100 / GameSettings.SpeedPercent;
            direction = 0;

            gameOver = false;
            paused = false;

            effectTime = 0;
            ghostActive = false;
            speedEffect = 0;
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

            int startX = width / 2;
            int startY = height / 2;

            for (int i = 0; i < length; i++)
            {
                snake.Add(new Point(startX - i, startY));
            }

            direction = 0;

            if (level == 3)
            {
                int row1 = height / 3;
                int row2 = height * 2 / 3;
                int blockStart1 = width / 6;
                int blockEnd1 = width * 2 / 5;
                int blockStart2 = width * 3 / 5;
                int blockEnd2 = width * 5 / 6;
                int verticalX = width * 2 / 3;

                for (int x = blockStart1; x < blockEnd1; x++)
                    obstacles.Add(new Point(x, row1));

                for (int x = blockStart2; x < blockEnd2; x++)
                    obstacles.Add(new Point(x, row2));

                for (int y = height * 2 / 5; y < height * 3 / 5; y++)
                    obstacles.Add(new Point(verticalX, y));
            }

            SetupDynamicField();
            arenaShiftCountdown = 18;

            ClearBonus();

            effectTime = 0;
            ghostActive = false;
            timer.Interval = normalSpeed;

            levelLabel.Text = "Уровень: " + level;

            if (level >= 2)
                helpLabel.Text = "WASD/стрелки — движение | Space — пауза | R — красная плита | B — синяя плита";
            else
                helpLabel.Text = "WASD или стрелки — движение | Space — пауза";

            UpdateApplesLabel();

            CreateFood();

            Invalidate();
        }

        private void SetupDynamicField()
        {
            redPlates.Clear();
            bluePlates.Clear();
            redGates.Clear();
            blueGates.Clear();

            redGatesClosed = true;
            blueGatesClosed = true;
            portalForward = true;

            // Переключатели и ворота появляются со второго уровня.
            if (level < 2)
                return;

            redPlates.Add(new Point(width / 4, height / 2));
            bluePlates.Add(new Point(width * 3 / 4, height / 2));

            redGates.Add(new Point(width / 2, Math.Max(1, height / 2 - 2)));
            blueGates.Add(new Point(width / 2, Math.Min(height - 2, height / 2 + 2)));
        }

        private bool IsClosedGate(Point point)
        {
            return (redGatesClosed && redGates.Contains(point)) ||
                   (blueGatesClosed && blueGates.Contains(point));
        }

        private void ActivatePressurePlate(Point head)
        {
            if (level < 2)
                return;

            bool activated = false;

            if (redPlates.Contains(head))
            {
                redGatesClosed = !redGatesClosed;
                activated = true;
            }
            else if (bluePlates.Contains(head))
            {
                blueGatesClosed = !blueGatesClosed;
                activated = true;
            }

            if (activated)
            {
                // Каждая плита меняет направление односторонних порталов.
                portalForward = !portalForward;
                Invalidate();
            }
        }

        private void UpdateGameSpeed()
        {
            // Каждое съеденное яблоко постепенно ускоряет змейку.
            double acceleration = 1.0 +
                (apples * GameSettings.AccelerationPercent / 100.0);

            int speed = (int)(normalSpeed / acceleration);

            // Дополнительный эффект золотого яблока или заморозки.
            if (speedEffect == 1)
                speed = (int)(speed * 0.7);
            else if (speedEffect == -1)
                speed = (int)(speed * 1.7);

            timer.Interval = Math.Max(45, speed);
        }

        private bool IsWallPassEnabled()
        {
            if (GameSettings.WallMode == 1)
                return true;

            if (GameSettings.WallMode == 2)
                return false;

            // Стандартные правила: первый уровень — телепортация,
            // второй и третий — столкновение со стенами.
            return level == 1;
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
                   redPlates.Contains(food) || bluePlates.Contains(food) ||
                   redGates.Contains(food) || blueGates.Contains(food) ||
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
                   redPlates.Contains(bonus) || bluePlates.Contains(bonus) ||
                   redGates.Contains(bonus) || blueGates.Contains(bonus) ||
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
                    speedEffect = 0;
                    UpdateGameSpeed();
                }
            }

            // На третьем уровне арена перестраивается каждые 18 секунд.
            if (level == 3)
            {
                arenaShiftCountdown--;

                if (arenaShiftCountdown <= 0)
                {
                    ShiftArena();
                    arenaShiftCountdown = 18;
                }
            }

            // Показываем название бонуса несколько секунд
            if (bonusMessageTime > 0)
            {
                bonusMessageTime--;

                if (bonusMessageTime <= 0)
                    bonusMessage = "";
            }

            Invalidate();
        }

        private void ShiftArena()
        {
            if (level != 3 || obstacles.Count == 0)
                return;

            // Блоки лабиринта сдвигаются на одну клетку по горизонтали.
            // Если новый маршрут занят змейкой или важным объектом,
            // направление сдвига меняется на противоположное.
            int directionStep = arenaShiftDirection;

            for (int attempt = 0; attempt < 2; attempt++)
            {
                List<Point> shifted = new List<Point>();
                bool canShift = true;

                foreach (Point block in obstacles)
                {
                    int newX = block.X + directionStep;

                    // Перемещение внутри поля, не затрагивая внешнюю границу.
                    if (newX < 1)
                        newX = width - 2;
                    else if (newX > width - 2)
                        newX = 1;

                    Point newBlock = new Point(newX, block.Y);

                    if (snake.Contains(newBlock) ||
                        newBlock == food ||
                        (bonusActive && newBlock == bonus) ||
                        redPlates.Contains(newBlock) ||
                        bluePlates.Contains(newBlock) ||
                        redGates.Contains(newBlock) ||
                        blueGates.Contains(newBlock) ||
                        newBlock == portal1 || newBlock == portal2)
                    {
                        canShift = false;
                        break;
                    }

                    shifted.Add(newBlock);
                }

                if (canShift)
                {
                    obstacles.Clear();
                    obstacles.AddRange(shifted);
                    arenaShiftDirection = -directionStep;

                    bonusMessage = "АРЕНА ПЕРЕСТРОЕНА!";
                    bonusMessageTime = 3;
                    Invalidate();
                    return;
                }

                directionStep = -directionStep;
            }

            // Если оба направления заняты, пробуем перестроить арену позже.
            arenaShiftDirection = -arenaShiftDirection;
            bonusMessage = "АРЕНА НЕ МОЖЕТ СДВИНУТЬСЯ!";
            bonusMessageTime = 2;
        }

        private void ApplyBonus(int type)
        {
            if (type == 1)
                SoundEffects.Play("gold");
            else if (type == 2)
                SoundEffects.Play("scissors");
            else if (type == 3)
                SoundEffects.Play("freeze");
            else if (type == 4)
                SoundEffects.Play("ghost");

            if (type == 1)
                bonusMessage = "ЗОЛОТОЕ ЯБЛОКО! +50 ОЧКОВ";
            else if (type == 2)
                bonusMessage = "НОЖНИЦЫ! ЗМЕЙКА СТАЛА КОРОЧЕ";
            else if (type == 3)
                bonusMessage = "ЗАМОРОЗКА! ЗМЕЙКА ЗАМЕДЛЕНА";
            else if (type == 4)
                bonusMessage = "ПРИЗРАК! ПРОХОД СКВОЗЬ ХВОСТ";

            bonusMessageTime = 3;

            if (type == 1)
            {
                score += 50;
                apples++;

                scoreLabel.Text = "Счёт: " + score;
                UpdateApplesLabel();

                effectTime = 5;
                speedEffect = 1;
                UpdateGameSpeed();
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
                speedEffect = -1;
                UpdateGameSpeed();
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

            if (IsWallPassEnabled())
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

            // Проверяем нажимную плиту до перемещения через портал.
            ActivatePressurePlate(head);

            // Односторонние порталы: направление меняется после активации плиты.
            if (level == 3)
            {
                if (portalForward && head == portal1)
                {
                    head = portal2;
                    SoundEffects.Play("portal");
                }
                else if (!portalForward && head == portal2)
                {
                    head = portal1;
                    SoundEffects.Play("portal");
                }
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

            if (obstacles.Contains(head) || IsClosedGate(head))
            {
                EndGame();
                return;
            }

            snake.Insert(0, head);

            if (!grow)
                snake.RemoveAt(snake.Count - 1);

            if (eatFood)
            {
                SoundEffects.Play("eat");
                score += 10;
                apples++;

                scoreLabel.Text = "Счёт: " + score;

                UpdateApplesLabel();
                UpdateGameSpeed();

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
                    SoundEffects.Play("pause");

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
            if (gameOver)
                return;

            SoundEffects.Play("lose");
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

        private void DrawCellText(Graphics g, Point cell, string text, Color color)
        {
            int x = GetBoardX() + cell.X * cellSize;
            int y = GetBoardY() + cell.Y * cellSize;

            using (Font font = new Font("Arial", Math.Max(8, cellSize / 2), FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(color))
            {
                SizeF size = g.MeasureString(text, font);
                g.DrawString(text, font, brush,
                    x + (cellSize - size.Width) / 2,
                    y + (cellSize - size.Height) / 2);
            }
        }

        private void DrawOpenGate(Graphics g, Point cell, Color color)
        {
            int x = GetBoardX() + cell.X * cellSize;
            int y = GetBoardY() + cell.Y * cellSize;

            using (Pen pen = new Pen(color, 3))
            {
                g.DrawRectangle(pen, x + 3, y + 3, cellSize - 6, cellSize - 6);
                g.DrawLine(pen, x + 5, y + cellSize / 2,
                    x + cellSize - 5, y + cellSize / 2);
            }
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

            // Нажимные плиты и цветные ворота
            if (level >= 2)
            {
                foreach (Point plate in redPlates)
                {
                    DrawTile(g, null, plate, Brushes.Firebrick);
                    DrawCellText(g, plate, "R", Color.White);
                }

                foreach (Point plate in bluePlates)
                {
                    DrawTile(g, null, plate, Brushes.RoyalBlue);
                    DrawCellText(g, plate, "B", Color.White);
                }

                foreach (Point gate in redGates)
                {
                    if (redGatesClosed)
                        DrawTile(g, null, gate, Brushes.DarkRed);
                    else
                        DrawOpenGate(g, gate, Color.IndianRed);
                }

                foreach (Point gate in blueGates)
                {
                    if (blueGatesClosed)
                        DrawTile(g, null, gate, Brushes.DarkBlue);
                    else
                        DrawOpenGate(g, gate, Color.DeepSkyBlue);
                }
            }

            // Порталы
            if (level == 3)
            {
                DrawTile(g, portalTexture, portal1, Brushes.Blue);
                DrawTile(g, portalTexture, portal2, Brushes.Blue);

                string portalDirectionText = portalForward ? "→" : "←";
                int px = GetBoardX() + (width / 2) * cellSize - 12;
                int py = GetBoardY() + 4;

                using (Font portalFont = new Font("Arial", 16, FontStyle.Bold))
                    g.DrawString("ПОРТАЛЫ " + portalDirectionText,
                        portalFont, Brushes.White, px, py);

                using (Font shiftFont = new Font("Arial", 10, FontStyle.Bold))
                    g.DrawString("ПЕРЕСТРОЙКА: " + arenaShiftCountdown + " сек.",
                        shiftFont, Brushes.Gold, boardX + 8, boardY + 8);
            }

            // Змейка
            for (int i = 0; i < snake.Count; i++)
            {
                if (i == 0)
                    DrawTile(g, snakeHeadTexture, snake[i], Brushes.LimeGreen);
                else
                    DrawTile(g, snakeTexture, snake[i], Brushes.DarkGreen);

                // Во время действия призрака окрашиваем змейку в фиолетовый
                if (ghostActive)
                {
                    int sx = boardX + snake[i].X * cellSize;
                    int sy = boardY + snake[i].Y * cellSize;

                    using (SolidBrush purpleBrush =
                        new SolidBrush(Color.FromArgb(155, 148, 0, 211)))
                    {
                        g.FillRectangle(purpleBrush, sx + 1, sy + 1,
                            cellSize - 2, cellSize - 2);
                    }
                }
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

            // Сообщение о подобранном бонусе
            if (bonusMessageTime > 0 && bonusMessage != "")
            {
                using (Font messageFont = new Font("Consolas", 16, FontStyle.Bold))
                using (SolidBrush messageBackground =
                    new SolidBrush(Color.FromArgb(210, 35, 25, 45)))
                using (SolidBrush messageBrush = new SolidBrush(Color.White))
                using (Pen messageBorder = new Pen(Color.MediumPurple, 3))
                {
                    SizeF textSize = g.MeasureString(bonusMessage, messageFont);
                    float messageWidth = textSize.Width + 40;
                    float messageX = boardX + (boardWidth - messageWidth) / 2;
                    float messageY = boardY + 12;

                    RectangleF messageRect = new RectangleF(
                        messageX, messageY, messageWidth, 42);

                    g.FillRectangle(messageBackground, messageRect);
                    g.DrawRectangle(messageBorder, messageX, messageY,
                        messageWidth, 42);
                    g.DrawString(bonusMessage, messageFont, messageBrush,
                        messageX + 20, messageY + 9);
                }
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
