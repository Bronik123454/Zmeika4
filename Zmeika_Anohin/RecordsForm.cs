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
            Size = new Size(450, 400);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.DarkSeaGreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label title = new Label();
            title.Text = "ЛУЧШИЕ РЕЗУЛЬТАТЫ";
            title.Font = new Font("Arial", 16, FontStyle.Bold);
            title.TextAlign = ContentAlignment.MiddleCenter;
            title.Location = new Point(20, 15);
            title.Size = new Size(390, 40);

            recordsList.Location = new Point(30, 70);
            recordsList.Size = new Size(370, 220);
            recordsList.Font = new Font("Arial", 11);

            closeButton.Text = "Назад";
            closeButton.Location = new Point(145, 310);
            closeButton.Size = new Size(150, 35);
            closeButton.Font = new Font("Arial", 11);
            closeButton.Click += (sender, e) => Close();

            Controls.Add(title);
            Controls.Add(recordsList);
            Controls.Add(closeButton);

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
                .Select(parts => new
                {
                    Score = int.Parse(parts[0]),
                    Apples = int.Parse(parts[1]),
                    Date = parts[2]
                })
                .OrderByDescending(r => r.Score)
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
                    place + ". Счёт: " + record.Score +
                    " | Яблоки: " + record.Apples +
                    " | " + record.Date
                );

                place++;
            }
        }
    }
}
