using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Zmeika_Anohin
{
    // Общие настройки игры. Их смогут использовать Menu и MainForm.
    public static class GameSettings
    {
        public static int SpeedPercent = 100;
        public static bool MusicEnabled = true;
        public static int MusicVolume = 50;
        public static int AccelerationPercent = 2;
        // 0 = 25x16, 1 = 30x19, 2 = 35x22
        public static int GridSize = 1;
        // 0 = по уровню, 1 = всегда проходить, 2 = всегда погибать
        public static int WallMode = 0;

        private static string SettingsPath
        {
            get { return Path.Combine(Application.StartupPath, "settings.txt"); }
        }

        public static void Load()
        {
            try
            {
                if (!File.Exists(SettingsPath))
                    return;

                string[] lines = File.ReadAllLines(SettingsPath);

                if (lines.Length > 0)
                {
                    int value;
                    if (int.TryParse(lines[0], out value))
                        SpeedPercent = Math.Max(50, Math.Min(150, value));
                }

                if (lines.Length > 1)
                {
                    bool value;
                    if (bool.TryParse(lines[1], out value))
                        MusicEnabled = value;
                }

                if (lines.Length > 2)
                {
                    int value;
                    if (int.TryParse(lines[2], out value))
                        MusicVolume = Math.Max(0, Math.Min(100, value));
                }

                if (lines.Length > 3)
                {
                    int value;
                    if (int.TryParse(lines[3], out value))
                        AccelerationPercent = Math.Max(0, Math.Min(10, value));
                }

                if (lines.Length > 4)
                {
                    int value;
                    if (int.TryParse(lines[4], out value))
                        GridSize = Math.Max(0, Math.Min(2, value));
                }

                if (lines.Length > 5)
                {
                    int value;
                    if (int.TryParse(lines[5], out value))
                        WallMode = Math.Max(0, Math.Min(2, value));
                }
            }
            catch
            {
                // Если файл настроек повреждён, остаются значения по умолчанию.
            }
        }

        public static void Save()
        {
            try
            {
                File.WriteAllLines(SettingsPath, new string[]
                {
                    SpeedPercent.ToString(),
                    MusicEnabled.ToString(),
                    MusicVolume.ToString(),
                    AccelerationPercent.ToString(),
                    GridSize.ToString(),
                    WallMode.ToString()
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить настройки: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    public partial class SettingsForm : Form
    {
        private TrackBar speedTrackBar;
        private TrackBar volumeTrackBar;
        private Label speedValueLabel;
        private Label volumeValueLabel;
        private Label accelerationValueLabel;
        private TrackBar accelerationTrackBar;
        private ComboBox gridComboBox;
        private ComboBox wallComboBox;
        private CheckBox musicCheckBox;

        public SettingsForm()
        {
            InitializeComponent();

            GameSettings.Load();

            Text = "Настройки";
            ClientSize = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(35, 55, 39);
            DoubleBuffered = true;

            string backgroundPath = Path.Combine(Application.StartupPath, "Textures", "menu_bg.png");
            if (File.Exists(backgroundPath))
            {
                BackgroundImage = Image.FromFile(backgroundPath);
                BackgroundImageLayout = ImageLayout.Stretch;
            }

            CreateSettingsControls();
        }

        private void CreateSettingsControls()
        {
            Panel panel = new Panel();
            panel.Size = new Size(720, 550);
            panel.Location = new Point(140, 25);
            panel.BackColor = Color.FromArgb(225, 25, 38, 29);
            Controls.Add(panel);

            Label title = new Label();
            title.Text = "НАСТРОЙКИ СЛОЖНОСТИ";
            title.Font = new Font("Consolas", 25, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.TextAlign = ContentAlignment.MiddleCenter;
            title.Size = new Size(680, 45);
            title.Location = new Point(20, 10);
            panel.Controls.Add(title);

            panel.Controls.Add(MakeLabel("БАЗОВАЯ СКОРОСТЬ", 45, 65));
            speedTrackBar = new TrackBar();
            speedTrackBar.Minimum = 50;
            speedTrackBar.Maximum = 150;
            speedTrackBar.Value = GameSettings.SpeedPercent;
            speedTrackBar.TickFrequency = 10;
            speedTrackBar.Size = new Size(430, 40);
            speedTrackBar.Location = new Point(45, 92);
            speedTrackBar.BackColor = Color.FromArgb(42, 57, 43);
            speedTrackBar.ValueChanged += SpeedTrackBar_ValueChanged;
            panel.Controls.Add(speedTrackBar);
            speedValueLabel = MakeValueLabel(GameSettings.SpeedPercent + "%", 500, 92);
            panel.Controls.Add(speedValueLabel);

            panel.Controls.Add(MakeLabel("УСКОРЕНИЕ ПОСЛЕ КАЖДОГО ОБЪЕКТА", 45, 140));
            accelerationTrackBar = new TrackBar();
            accelerationTrackBar.Minimum = 0;
            accelerationTrackBar.Maximum = 10;
            accelerationTrackBar.Value = GameSettings.AccelerationPercent;
            accelerationTrackBar.TickFrequency = 1;
            accelerationTrackBar.Size = new Size(430, 40);
            accelerationTrackBar.Location = new Point(45, 167);
            accelerationTrackBar.BackColor = Color.FromArgb(42, 57, 43);
            accelerationTrackBar.ValueChanged += AccelerationTrackBar_ValueChanged;
            panel.Controls.Add(accelerationTrackBar);
            accelerationValueLabel = MakeValueLabel(GameSettings.AccelerationPercent + "%", 500, 167);
            panel.Controls.Add(accelerationValueLabel);

            panel.Controls.Add(MakeLabel("РАЗМЕР ИГРОВОЙ СЕТКИ", 45, 215));
            gridComboBox = MakeComboBox(45, 242, 390);
            gridComboBox.Items.AddRange(new object[]
            {
                "25 x 16 — крупные клетки",
                "30 x 19 — стандартный размер",
                "35 x 22 — мелкие клетки"
            });
            gridComboBox.SelectedIndex = GameSettings.GridSize;
            panel.Controls.Add(gridComboBox);

            panel.Controls.Add(MakeLabel("ПРОХОЖДЕНИЕ СКВОЗЬ СТЕНЫ", 45, 290));
            wallComboBox = MakeComboBox(45, 317, 430);
            wallComboBox.Items.AddRange(new object[]
            {
                "По правилам выбранного уровня",
                "Всегда включено",
                "Всегда выключено"
            });
            wallComboBox.SelectedIndex = GameSettings.WallMode;
            panel.Controls.Add(wallComboBox);

            musicCheckBox = new CheckBox();
            musicCheckBox.Text = "МУЗЫКА ВКЛЮЧЕНА";
            musicCheckBox.Font = new Font("Consolas", 13, FontStyle.Bold);
            musicCheckBox.ForeColor = Color.White;
            musicCheckBox.BackColor = Color.Transparent;
            musicCheckBox.AutoSize = true;
            musicCheckBox.Location = new Point(45, 365);
            musicCheckBox.Checked = GameSettings.MusicEnabled;
            musicCheckBox.CheckedChanged += MusicCheckBox_CheckedChanged;
            panel.Controls.Add(musicCheckBox);

            panel.Controls.Add(MakeLabel("ГРОМКОСТЬ МУЗЫКИ", 45, 395));
            volumeTrackBar = new TrackBar();
            volumeTrackBar.Minimum = 0;
            volumeTrackBar.Maximum = 100;
            volumeTrackBar.Value = GameSettings.MusicVolume;
            volumeTrackBar.TickFrequency = 10;
            volumeTrackBar.Size = new Size(430, 40);
            volumeTrackBar.Location = new Point(45, 420);
            volumeTrackBar.BackColor = Color.FromArgb(42, 57, 43);
            volumeTrackBar.ValueChanged += VolumeTrackBar_ValueChanged;
            panel.Controls.Add(volumeTrackBar);
            volumeValueLabel = MakeValueLabel(GameSettings.MusicVolume + "%", 500, 420);
            panel.Controls.Add(volumeValueLabel);

            Button saveButton = MakeButton("СОХРАНИТЬ", 115, 485);
            saveButton.Click += SaveButton_Click;
            panel.Controls.Add(saveButton);

            Button backButton = MakeButton("НАЗАД", 390, 485);
            backButton.Click += BackButton_Click;
            panel.Controls.Add(backButton);
        }

        private ComboBox MakeComboBox(int x, int y, int width)
        {
            ComboBox combo = new ComboBox();
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Font = new Font("Consolas", 11, FontStyle.Bold);
            combo.BackColor = Color.FromArgb(55, 70, 55);
            combo.ForeColor = Color.White;
            combo.Location = new Point(x, y);
            combo.Size = new Size(width, 32);
            return combo;
        }

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label()
            {
                Text = text,
                Font = new Font("Consolas", 15, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(x, y)
            };
        }

        private Label MakeValueLabel(string text, int x, int y)
        {
            return new Label()
            {
                Text = text,
                Font = new Font("Consolas", 14, FontStyle.Bold),
                ForeColor = Color.LightGreen,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(x, y + 8)
            };
        }

        private Button MakeButton(string text, int x, int y)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = new Font("Consolas", 13, FontStyle.Bold);
            button.ForeColor = Color.White;
            button.BackColor = Color.FromArgb(75, 83, 75);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 190);
            button.FlatAppearance.BorderSize = 3;
            button.Size = new Size(190, 48);
            button.Location = new Point(x, y);
            button.Cursor = Cursors.Hand;
            return button;
        }

        private void SpeedTrackBar_ValueChanged(object sender, EventArgs e)
        {
            speedValueLabel.Text = speedTrackBar.Value + "%";
        }

        private void VolumeTrackBar_ValueChanged(object sender, EventArgs e)
        {
            volumeValueLabel.Text = volumeTrackBar.Value + "%";
        }

        private void AccelerationTrackBar_ValueChanged(object sender, EventArgs e)
        {
            accelerationValueLabel.Text = accelerationTrackBar.Value + "%";
        }

        private void MusicCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            musicCheckBox.Text = musicCheckBox.Checked ? "МУЗЫКА ВКЛЮЧЕНА" : "МУЗЫКА ВЫКЛЮЧЕНА";
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            GameSettings.SpeedPercent = speedTrackBar.Value;
            GameSettings.MusicEnabled = musicCheckBox.Checked;
            GameSettings.MusicVolume = volumeTrackBar.Value;
            GameSettings.AccelerationPercent = accelerationTrackBar.Value;
            GameSettings.GridSize = gridComboBox.SelectedIndex;
            GameSettings.WallMode = wallComboBox.SelectedIndex;
            GameSettings.Save();

            MessageBox.Show("Настройки сохранены!", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
