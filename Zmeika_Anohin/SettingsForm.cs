using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Zmeika_Anohin
{
    public static class GameSettings
    {
        public static int SpeedPercent = 100;
        public static bool MusicEnabled = true;
        public static int MusicVolume = 50;
        public static int AccelerationPercent = 2;
        public static int GridSize = 1;
        public static int WallMode = 0;

        private static string SettingsPath => Path.Combine(Application.StartupPath, "settings.txt");

        public static void Load()
        {
            try
            {
                if (!File.Exists(SettingsPath)) return;
                string[] lines = File.ReadAllLines(SettingsPath);
                int number;
                bool flag;
                if (lines.Length > 0 && int.TryParse(lines[0], out number)) SpeedPercent = Math.Max(50, Math.Min(150, number));
                if (lines.Length > 1 && bool.TryParse(lines[1], out flag)) MusicEnabled = flag;
                if (lines.Length > 2 && int.TryParse(lines[2], out number)) MusicVolume = Math.Max(0, Math.Min(100, number));
                if (lines.Length > 3 && int.TryParse(lines[3], out number)) AccelerationPercent = Math.Max(0, Math.Min(10, number));
                if (lines.Length > 4 && int.TryParse(lines[4], out number)) GridSize = Math.Max(0, Math.Min(2, number));
                if (lines.Length > 5 && int.TryParse(lines[5], out number)) WallMode = Math.Max(0, Math.Min(2, number));
            }
            catch { }
        }

        public static void Save()
        {
            try
            {
                File.WriteAllLines(SettingsPath, new string[] { SpeedPercent.ToString(), MusicEnabled.ToString(), MusicVolume.ToString(), AccelerationPercent.ToString(), GridSize.ToString(), WallMode.ToString() });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить настройки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    // Самостоятельный пиксельный ползунок вместо стандартного Windows TrackBar.
    public class PixelSlider : Control
    {
        private bool dragging;
        private int value;
        public int Minimum { get; set; }
        public int Maximum { get; set; }
        public int Value
        {
            get { return value; }
            set { int v = Math.Max(Minimum, Math.Min(Maximum, value)); if (this.value != v) { this.value = v; Invalidate(); ValueChanged?.Invoke(this, EventArgs.Empty); } }
        }
        public event EventHandler ValueChanged;

        public PixelSlider(int min, int max, int current)
        {
            Minimum = min; Maximum = max; value = current;
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.Selectable |
                ControlStyles.SupportsTransparentBackColor,
                true);
            Height = 42; Width = 430; BackColor = Color.Transparent;
            TabStop = true; Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            int left = 10, right = Width - 14, y = 19;
            float percent = (float)(Value - Minimum) / (Maximum - Minimum);
            int knob = left + (int)((right - left) * percent);
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(20, 25, 20))) g.FillRectangle(shadow, left, y - 4, right - left, 10);
            using (SolidBrush track = new SolidBrush(Color.FromArgb(65, 75, 62))) g.FillRectangle(track, left, y - 5, right - left, 8);
            using (SolidBrush fill = new SolidBrush(Color.FromArgb(105, 190, 65))) g.FillRectangle(fill, left, y - 5, knob - left, 8);
            using (Pen edge = new Pen(Color.FromArgb(20, 30, 20), 2)) g.DrawRectangle(edge, left, y - 5, right - left, 8);
            Rectangle thumb = new Rectangle(knob - 9, y - 12, 18, 22);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(190, 210, 170))) g.FillRectangle(b, thumb);
            using (Pen p = new Pen(Color.FromArgb(30, 45, 25), 3)) g.DrawRectangle(p, thumb);
            using (Pen p = new Pen(Color.FromArgb(110, 150, 75), 2)) g.DrawLine(p, knob, y - 8, knob, y + 6);
        }

        private void SetFromMouse(int x)
        {
            int left = 10, right = Width - 14;
            float p = Math.Max(0, Math.Min(1, (float)(x - left) / (right - left)));
            Value = Minimum + (int)Math.Round(p * (Maximum - Minimum));
        }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); Focus(); dragging = true; SetFromMouse(e.X); }
        protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); if (dragging) SetFromMouse(e.X); }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); dragging = false; }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Down) Value--;
            else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Up) Value++;
            else if (e.KeyCode == Keys.Home) Value = Minimum;
            else if (e.KeyCode == Keys.End) Value = Maximum;
            else { base.OnKeyDown(e); return; }
            e.Handled = true;
        }
    }

    public partial class SettingsForm : Form
    {
        private PixelSlider speedTrackBar, volumeTrackBar, accelerationTrackBar;
        private Label speedValueLabel, volumeValueLabel, accelerationValueLabel;
        private ComboBox gridComboBox, wallComboBox;
        private CheckBox musicCheckBox;

        public SettingsForm()
        {
            InitializeComponent();
            GameSettings.Load();
            MusicPlayer.Initialize();
            Text = "Настройки"; ClientSize = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false;
            BackColor = Color.FromArgb(35, 55, 39); DoubleBuffered = true;
            string path = Path.Combine(Application.StartupPath, "Textures", "menu_bg.png");
            if (File.Exists(path)) { BackgroundImage = Image.FromFile(path); BackgroundImageLayout = ImageLayout.Stretch; }
            CreateSettingsControls();
        }

        private void CreateSettingsControls()
        {
            Panel panel = new Panel { Size = new Size(760, 550), Location = new Point(120, 25), BackColor = Color.FromArgb(225, 25, 38, 29) };
            Controls.Add(panel);
            Label title = new Label { Text = "НАСТРОЙКИ ИГРЫ", Font = new Font("Consolas", 25, FontStyle.Bold), ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter, Size = new Size(720, 45), Location = new Point(20, 10), BackColor = Color.Transparent };
            panel.Controls.Add(title);

            panel.Controls.Add(MakeLabel("БАЗОВАЯ СКОРОСТЬ", 55, 65));
            speedTrackBar = new PixelSlider(50, 150, GameSettings.SpeedPercent) { Location = new Point(55, 92) };
            speedTrackBar.ValueChanged += (s, e) => speedValueLabel.Text = speedTrackBar.Value + "%";
            panel.Controls.Add(speedTrackBar); speedValueLabel = MakeValueLabel(GameSettings.SpeedPercent + "%", 530, 98); panel.Controls.Add(speedValueLabel);

            panel.Controls.Add(MakeLabel("УСКОРЕНИЕ ПОСЛЕ КАЖДОГО ОБЪЕКТА", 55, 140));
            accelerationTrackBar = new PixelSlider(0, 10, GameSettings.AccelerationPercent) { Location = new Point(55, 167) };
            accelerationTrackBar.ValueChanged += (s, e) => accelerationValueLabel.Text = accelerationTrackBar.Value + "%";
            panel.Controls.Add(accelerationTrackBar); accelerationValueLabel = MakeValueLabel(GameSettings.AccelerationPercent + "%", 530, 173); panel.Controls.Add(accelerationValueLabel);

            panel.Controls.Add(MakeLabel("РАЗМЕР ИГРОВОЙ СЕТКИ", 55, 215));
            gridComboBox = MakeComboBox(55, 242, 500);
            gridComboBox.Items.AddRange(new object[] { "25 x 16   |   Крупные клетки", "30 x 19   |   Стандартный размер", "35 x 22   |   Мелкие клетки" });
            gridComboBox.SelectedIndex = GameSettings.GridSize; panel.Controls.Add(gridComboBox);

            panel.Controls.Add(MakeLabel("ПРОХОЖДЕНИЕ СКВОЗЬ СТЕНЫ", 55, 290));
            wallComboBox = MakeComboBox(55, 317, 500);
            wallComboBox.Items.AddRange(new object[] { "По правилам выбранного уровня", "Всегда включено", "Всегда выключено" });
            wallComboBox.SelectedIndex = GameSettings.WallMode; panel.Controls.Add(wallComboBox);

            musicCheckBox = new CheckBox { Text = GameSettings.MusicEnabled ? "МУЗЫКА ВКЛЮЧЕНА" : "МУЗЫКА ВЫКЛЮЧЕНА", Font = new Font("Consolas", 13, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent, AutoSize = true, Location = new Point(55, 365), Checked = GameSettings.MusicEnabled };
            musicCheckBox.CheckedChanged += (s, e) =>
            {
                musicCheckBox.Text = musicCheckBox.Checked ? "МУЗЫКА ВКЛЮЧЕНА" : "МУЗЫКА ВЫКЛЮЧЕНА";
                MusicPlayer.SetEnabled(musicCheckBox.Checked);
            };
            panel.Controls.Add(musicCheckBox);
            panel.Controls.Add(MakeLabel("ГРОМКОСТЬ МУЗЫКИ", 55, 395));
            volumeTrackBar = new PixelSlider(0, 100, GameSettings.MusicVolume) { Location = new Point(55, 420) };
            volumeTrackBar.ValueChanged += (s, e) =>
            {
                volumeValueLabel.Text = volumeTrackBar.Value + "%";
                MusicPlayer.SetVolume(volumeTrackBar.Value);
            };
            panel.Controls.Add(volumeTrackBar); volumeValueLabel = MakeValueLabel(GameSettings.MusicVolume + "%", 530, 426); panel.Controls.Add(volumeValueLabel);

            Button save = MakeButton("СОХРАНИТЬ", 145, 485); save.Click += SaveButton_Click; panel.Controls.Add(save);
            Button back = MakeButton("НАЗАД", 425, 485); back.Click += (s, e) => Close(); panel.Controls.Add(back);
        }

        private ComboBox MakeComboBox(int x, int y, int width)
        {
            ComboBox combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 30, Font = new Font("Consolas", 11, FontStyle.Bold), BackColor = Color.FromArgb(45, 62, 43), ForeColor = Color.White, Location = new Point(x, y), Size = new Size(width, 38), IntegralHeight = false, DropDownHeight = 150 };
            combo.DrawItem += (s, e) =>
            {
                if (e.Index < 0) return;
                bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
                Color bg = selected ? Color.FromArgb(91, 135, 55) : Color.FromArgb(45, 62, 43);
                using (SolidBrush b = new SolidBrush(bg)) e.Graphics.FillRectangle(b, e.Bounds);
                using (SolidBrush t = new SolidBrush(Color.White)) e.Graphics.DrawString(combo.Items[e.Index].ToString(), combo.Font, t, e.Bounds.Left + 10, e.Bounds.Top + 6);
                using (Pen p = new Pen(Color.FromArgb(25, 35, 25), 1)) e.Graphics.DrawRectangle(p, e.Bounds.Left, e.Bounds.Top, e.Bounds.Width - 1, e.Bounds.Height - 1);
                e.DrawFocusRectangle();
            };
            return combo;
        }

        private Label MakeLabel(string text, int x, int y) => new Label { Text = text, Font = new Font("Consolas", 14, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent, AutoSize = true, Location = new Point(x, y) };
        private Label MakeValueLabel(string text, int x, int y) => new Label { Text = text, Font = new Font("Consolas", 14, FontStyle.Bold), ForeColor = Color.LightGreen, BackColor = Color.Transparent, AutoSize = true, Location = new Point(x, y) };

        private Button MakeButton(string text, int x, int y)
        {
            Button b = new Button { Text = text, Font = new Font("Consolas", 13, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(75, 83, 75), FlatStyle = FlatStyle.Flat, Size = new Size(190, 48), Location = new Point(x, y), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 190); b.FlatAppearance.BorderSize = 3;
            b.MouseEnter += (s, e) => b.BackColor = Color.FromArgb(105, 145, 65);
            b.MouseLeave += (s, e) => b.BackColor = Color.FromArgb(75, 83, 75);
            return b;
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
            MusicPlayer.SetVolume(GameSettings.MusicVolume);
            MusicPlayer.SetEnabled(GameSettings.MusicEnabled);
            MessageBox.Show("Настройки сохранены!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
