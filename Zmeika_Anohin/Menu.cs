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
    public partial class Menu : Form
    {
        ComboBox levelComboBox = new ComboBox();
        public Menu()
        {
            Text = "Змейка";
            Size = new Size(600, 450);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.DarkSeaGreen;

            Label title = new Label();
            title.Text = "ЗМЕЙКА";
            title.Font = new Font("Arial", 28, FontStyle.Bold);
            title.ForeColor = Color.DarkGreen;
            title.Location = new Point(190, 40);
            title.Size = new Size(220, 50);
            title.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(title);

            Label levelLabel = new Label();
            levelLabel.Text = "Выберите уровень:";
            levelLabel.Location = new Point(190, 105);
            levelLabel.Size = new Size(200, 25);
            levelLabel.Font = new Font("Arial",12,FontStyle.Bold);

            levelComboBox.Location = new Point(190, 130);
            levelComboBox.Size = new Size(200, 30);
            levelComboBox.Font = new Font("Arial", 11);
            levelComboBox.DropDownStyle = ComboBoxStyle.DropDownList;

            levelComboBox.Items.Add("Уровень 1");
            levelComboBox.Items.Add("Уровень 2");
            levelComboBox.Items.Add("Уровень 3");

            levelComboBox.SelectedIndex = 0;
            Controls.Add(levelLabel);
            Controls.Add(levelComboBox);

            Button play = new Button();
            play.Text = "ИГРАТЬ";
            play.Size = new Size(200, 45);
            play.Location = new Point(190, 175);
            Controls.Add(play);

            Button settings = new Button();
            settings.Text = "Настройки";
            settings.Size = new Size(200, 45);
            settings.Location = new Point(190, 235);
            Controls.Add(settings);

            Button records = new Button();
            records.Text = "Рекорды";
            records.Size = new Size(200, 45);
            records.Location = new Point(190, 295);
            Controls.Add(records);

            Button exit = new Button();
            exit.Text = "Выход";
            exit.Size = new Size(200, 45);
            exit.Location = new Point(190, 355);
            Controls.Add(exit);

            play.Click += Play_Click;
            settings.Click += Settings_Click;
            records.Click += Records_Click;
            exit.Click += Exit_Click;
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
