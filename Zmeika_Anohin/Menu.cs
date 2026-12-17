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
        ComboBox levelComboBox = new ComboBox();

        public Menu()
        {
            Text = "Змейка";
            ClientSize = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(35, 55, 35);

            // Загружаем Minecraft-фон из папки с игрой.
            string backgroundPath = Path.Combine(Application.StartupPath, "Textures/menu_bg.png");

            if (File.Exists(backgroundPath))
            {
                BackgroundImage = Image.FromFile(backgroundPath);
                BackgroundImageLayout = ImageLayout.Stretch;
            }

            // Заголовок меню.
            Label title = new Label();
            title.Text = "ЗМЕЙКА";
            title.Font = new Font("Consolas", 30, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.BackColor = Color.FromArgb(170, 20, 35, 20);
            title.Location = new Point(625, 75);
            title.Size = new Size(300, 65);
            title.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(title);

            // Подпись выбора уровня.
            Label levelLabel = new Label();
            levelLabel.Text = "ВЫБЕРИ УРОВЕНЬ";
            levelLabel.Font = new Font("Consolas", 15, FontStyle.Bold);
            levelLabel.ForeColor = Color.White;
            levelLabel.BackColor = Color.FromArgb(190, 35, 45, 30);
            levelLabel.Location = new Point(625, 165);
            levelLabel.Size = new Size(300, 32);
            levelLabel.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(levelLabel);

            // Выбор уровня.
            levelComboBox.Location = new Point(625, 202);
            levelComboBox.Size = new Size(300, 38);
            levelComboBox.Font = new Font("Consolas", 14, FontStyle.Bold);
            levelComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            levelComboBox.BackColor = Color.FromArgb(55, 55, 55);
            levelComboBox.ForeColor = Color.White;
            levelComboBox.Items.Add("Уровень 1");
            levelComboBox.Items.Add("Уровень 2");
            levelComboBox.Items.Add("Уровень 3");
            levelComboBox.SelectedIndex = 0;
            Controls.Add(levelComboBox);

            // Кнопки меню.
            Button play = CreateMenuButton("▶  НОВАЯ ИГРА", 625, 265, Color.FromArgb(80, 155, 35));
            Button settings = CreateMenuButton("⚙  НАСТРОЙКИ", 625, 330, Color.FromArgb(95, 95, 95));
            Button records = CreateMenuButton("🏆  РЕКОРДЫ", 625, 395, Color.FromArgb(95, 95, 95));
            Button exit = CreateMenuButton("⇥  ВЫХОД", 625, 460, Color.FromArgb(95, 95, 95));

            Controls.Add(play);
            Controls.Add(settings);
            Controls.Add(records);
            Controls.Add(exit);

            play.Click += Play_Click;
            settings.Click += Settings_Click;
            records.Click += Records_Click;
            exit.Click += Exit_Click;
        }

        private Button CreateMenuButton(string text, int x, int y, Color color)
        {
            Button button = new Button();
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(300, 52);
            button.Font = new Font("Consolas", 15, FontStyle.Bold);
            button.ForeColor = Color.White;
            button.BackColor = color;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(25, 25, 25);
            button.FlatAppearance.BorderSize = 4;
            button.Cursor = Cursors.Hand;

            Color normalColor = color;
            button.MouseEnter += (s, e) =>
            {
                button.BackColor = Color.FromArgb(
                    Math.Min(normalColor.R + 30, 255),
                    Math.Min(normalColor.G + 30, 255),
                    Math.Min(normalColor.B + 30, 255));
            };
            button.MouseLeave += (s, e) => button.BackColor = normalColor;

            return button;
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
            int selectedLevel = levelComboBox.SelectedIndex + 1;
            MainForm game = new MainForm(selectedLevel);
            game.Show();
            this.Hide();
            game.FormClosed += (s, args) => this.Show();
        }
    }
}
