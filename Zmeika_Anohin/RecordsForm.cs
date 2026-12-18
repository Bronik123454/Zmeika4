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
    public partial class RecordsForm : Form
    {
        ListBox recordsList = new ListBox();
        Button closeButton = new Button();

        public RecordsForm()
        {
            Text = "Рекорды";
            ClientSize = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(35, 55, 35);

            // Используем тот же фон, что и в главном меню.
            string backgroundPath = Path.Combine(
                Application.StartupPath,
                "Textures/menu_bg.png"
            );

            if (File.Exists(backgroundPath))
            {
                BackgroundImage = Image.FromFile(backgroundPath);
                BackgroundImageLayout = ImageLayout.Stretch;
            }

            // Центральная панель с заголовком и рекордами.
            Panel recordsPanel = new Panel();
            recordsPanel.Location = new Point(200, 55);
            recordsPanel.Size = new Size(600, 490);
            recordsPanel.BackColor = Color.FromArgb(225, 35, 55, 35);
            recordsPanel.BorderStyle = BorderStyle.FixedSingle;

            Label title = new Label();
            title.Text = "ЛУЧШИЕ РЕЗУЛЬТАТЫ";
            title.Font = new Font("Consolas", 25, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.BackColor = Color.FromArgb(55, 75, 45);
            title.TextAlign = ContentAlignment.MiddleCenter;
            title.Location = new Point(35, 25);
            title.Size = new Size(530, 55);

            recordsList.Location = new Point(45, 105);
            recordsList.Size = new Size(510, 285);
            recordsList.Font = new Font("Consolas", 12, FontStyle.Bold);
            recordsList.ForeColor = Color.White;
            recordsList.BackColor = Color.FromArgb(35, 45, 35);
            recordsList.BorderStyle = BorderStyle.FixedSingle;
            recordsList.IntegralHeight = false;
            recordsList.HorizontalScrollbar = true;

            closeButton.Text = "◀  НАЗАД";
            closeButton.Location = new Point(175, 415);
            closeButton.Size = new Size(250, 50);
            closeButton.Font = new Font("Consolas", 16, FontStyle.Bold);
            closeButton.ForeColor = Color.White;
            closeButton.BackColor = Color.FromArgb(105, 105, 105);
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.FlatAppearance.BorderColor = Color.FromArgb(25, 25, 25);
            closeButton.FlatAppearance.BorderSize = 4;
            closeButton.Cursor = Cursors.Hand;

            Color normalColor = closeButton.BackColor;

            closeButton.MouseEnter += (sender, e) =>
            {
                closeButton.BackColor = Color.FromArgb(140, 140, 140);
            };

            closeButton.MouseLeave += (sender, e) =>
            {
                closeButton.BackColor = normalColor;
            };

            closeButton.Click += (sender, e) => Close();

            recordsPanel.Controls.Add(title);
            recordsPanel.Controls.Add(recordsList);
            recordsPanel.Controls.Add(closeButton);

            Controls.Add(recordsPanel);

            LoadRecords();
        }

        private void LoadRecords()
        {
            string path = Path.Combine(
                Application.StartupPath,
                "records.txt"
            );

            recordsList.Items.Clear();

            if (!File.Exists(path))
            {
                recordsList.Items.Add("Пока рекордов нет.");
                return;
            }

            var records = File.ReadAllLines(path)
                .Select(line => line.Split(';'))
                .Where(parts => parts.Length == 3)
                .Select(parts =>
                {
                    int score;
                    int apples;

                    if (!int.TryParse(parts[0], out score) ||
                        !int.TryParse(parts[1], out apples))
                    {
                        return null;
                    }

                    return new
                    {
                        Score = score,
                        Apples = apples,
                        Date = parts[2]
                    };
                })
                .Where(record => record != null)
                .OrderByDescending(record => record.Score)
                .Take(10)
                .ToList();

            if (records.Count == 0)
            {
                recordsList.Items.Add("Пока рекордов нет.");
                return;
            }

            int place = 1;

            foreach (var record in records)
            {
                recordsList.Items.Add(
                    place + ".  Счёт: " + record.Score +
                    "  |  Яблоки: " + record.Apples +
                    "  |  " + record.Date
                );

                place++;
            }
        }
    }
}
