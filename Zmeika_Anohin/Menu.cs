using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zmeika_Anohin
{
    public partial class Menu : Form
    {
private int selectedLevel = 1;
        private Label levelValue;

        public Menu()
        {
            Text = "Змейка";
            ClientSize = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(35, 55, 35);

            // Загружаем фон меню.
            string backgroundPath = Path.Combine(
                Application.StartupPath, "Textures", "menu_bg.png");

            if (File.Exists(backgroundPath))
            {
                using (Image image = Image.FromFile(backgroundPath))
                {
                    BackgroundImage = new Bitmap(image);
                }
                BackgroundImageLayout = ImageLayout.Stretch;
            }

            // Заголовок выбора уровня.
            PictureBox levelHeader = CreateTexturePictureBox(
                "level_header.png", 300, 150, 400, 69);
            Controls.Add(levelHeader);

            // Деревянная панель с номером уровня.
            PictureBox levelPanel = CreateTexturePictureBox(
                "level_panel.png", 380, 224, 240, 65);
            Controls.Add(levelPanel);

            // Текст размещается поверх деревянной панели.
            levelValue = new Label();
            levelValue.Text = "УРОВЕНЬ 1";
            levelValue.Font = new Font("Consolas", 16, FontStyle.Bold);
            levelValue.ForeColor = Color.White;
            levelValue.BackColor = Color.Transparent;
            levelValue.Dock = DockStyle.Fill;
            levelValue.TextAlign = ContentAlignment.MiddleCenter;
            levelValue.Parent = levelPanel;
            levelValue.BringToFront();

            // Стрелка влево.
            Button leftArrow = CreateTextureButton(
                "level_left_normal.png",
                "level_left_hover.png",
                "level_left_pressed.png",
                "◀", 318, 224, 62, 65);

            // Стрелка вправо.
            Button rightArrow = CreateTextureButton(
                "level_right_normal.png",
                "level_right_hover.png",
                "level_right_pressed.png",
                "▶", 620, 224, 62, 65);

            Controls.Add(leftArrow);
            Controls.Add(rightArrow);

            // Переключение уровней от 1 до 3.
            leftArrow.Click += (s, e) =>
            {
                selectedLevel--;
                if (selectedLevel < 1)
                    selectedLevel = 3;

                UpdateLevelText();
            };

            rightArrow.Click += (s, e) =>
            {
                selectedLevel++;
                if (selectedLevel > 3)
                    selectedLevel = 1;

                UpdateLevelText();
            };

            // Кнопка «Новая игра».
            Button play = CreateTextureButton(
                "new_game_normal.png",
                "new_game_hover.png",
                "new_game_pressed.png",
                "НОВАЯ ИГРА", 300, 295, 400, 55);

            // Кнопка «Настройки».
            Button settings = CreateTextureButton(
                "settings_normal.png",
                "settings_hover.png",
                "settings_pressed.png",
                "НАСТРОЙКИ", 300, 360, 400, 55);

            // Кнопка «Рекорды».
            Button records = CreateTextureButton(
                "records_normal.png",
                "records_hover.png",
                "records_pressed.png",
                "РЕКОРДЫ", 300, 425, 400, 55);

            // Кнопка «Выход».
            Button exit = CreateTextureButton(
                "exit_normal.png",
                "exit_hover.png",
                "exit_pressed.png",
                "ВЫХОД", 300, 490, 400, 55);

            Controls.Add(play);
            Controls.Add(settings);
            Controls.Add(records);
            Controls.Add(exit);

            play.Click += Play_Click;
            settings.Click += Settings_Click;
            records.Click += Records_Click;
            exit.Click += Exit_Click;
        }

        // Обновляет надпись выбранного уровня.
        private void UpdateLevelText()
        {
            levelValue.Text = "УРОВЕНЬ " + selectedLevel;
        }

        // Создаёт PictureBox и загружает PNG без блокировки файла.
        private PictureBox CreateTexturePictureBox(
            string fileName, int x, int y, int width, int height)
        {
            string path = Path.Combine(
                Application.StartupPath, "Textures", fileName);

            PictureBox picture = new PictureBox();
            picture.Location = new Point(x, y);
            picture.Size = new Size(width, height);
            picture.SizeMode = PictureBoxSizeMode.StretchImage;
            picture.BackColor = Color.Transparent;

            if (File.Exists(path))
                picture.Image = LoadImageWithoutLock(path);

            return picture;
        }

        // Создаёт кнопку с обычной, наведённой и нажатой текстурами.
        private Button CreateTextureButton(
            string normalFile,
            string hoverFile,
            string pressedFile,
            string fallbackText,
            int x, int y, int width, int height)
        {
            string textureFolder = Path.Combine(
                Application.StartupPath, "Textures");

            string normalPath = Path.Combine(textureFolder, normalFile);
            string hoverPath = Path.Combine(textureFolder, hoverFile);
            string pressedPath = Path.Combine(textureFolder, pressedFile);

            // Если текстуры отсутствуют, создаём обычную кнопку.
            if (!File.Exists(normalPath) ||
                !File.Exists(hoverPath) ||
                !File.Exists(pressedPath))
            {
                Button fallback = new Button();
                fallback.Text = fallbackText;
                fallback.Location = new Point(x, y);
                fallback.Size = new Size(width, height);
                fallback.Font = new Font("Consolas", 13, FontStyle.Bold);
                fallback.ForeColor = Color.White;
                fallback.BackColor = Color.FromArgb(95, 95, 95);
                fallback.FlatStyle = FlatStyle.Flat;
                fallback.FlatAppearance.BorderSize = 3;
                fallback.Cursor = Cursors.Hand;
                return fallback;
            }

            Image normalImage = LoadImageWithoutLock(normalPath);
            Image hoverImage = LoadImageWithoutLock(hoverPath);
            Image pressedImage = LoadImageWithoutLock(pressedPath);

            Button button = new Button();
            button.Text = "";
            button.Location = new Point(x, y);
            button.Size = new Size(width, height);
            button.BackgroundImage = normalImage;
            button.BackgroundImageLayout = ImageLayout.Stretch;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button.BackColor = Color.Transparent;
            button.Cursor = Cursors.Hand;
            button.TabStop = false;
            button.AccessibleName = fallbackText;

            button.MouseEnter += (s, e) =>
            {
                button.BackgroundImage = hoverImage;
            };

            button.MouseLeave += (s, e) =>
            {
                button.BackgroundImage = normalImage;
            };

            button.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                    button.BackgroundImage = pressedImage;
            };

            button.MouseUp += (s, e) =>
            {
                if (button.ClientRectangle.Contains(
                    button.PointToClient(Cursor.Position)))
                    button.BackgroundImage = hoverImage;
                else
                    button.BackgroundImage = normalImage;
            };

            button.Disposed += (s, e) =>
            {
                normalImage.Dispose();
                hoverImage.Dispose();
                pressedImage.Dispose();
            };

            return button;
        }

        // Загружает изображение в память и не блокирует исходный PNG.
        private Image LoadImageWithoutLock(string path)
        {
            using (Image source = Image.FromFile(path))
            {
                return new Bitmap(source);
            }
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Records_Click(object sender, EventArgs e)
        {
            RecordsForm records = new RecordsForm();
            records.ShowDialog();
        }

        private void Settings_Click(object sender, EventArgs e)
        {
            SettingsForm settings = new SettingsForm();
            settings.ShowDialog();
        }

        private void Play_Click(object sender, EventArgs e)
        {
            MainForm game = new MainForm(selectedLevel);
            game.Show();

            Hide();
            game.FormClosed += (s, args) => Show();
        }
    }
}
