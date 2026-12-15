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

            Button play = new Button();
            play.Text = "Новая игра";
            play.Size = new Size(200, 45);
            play.Location = new Point(190, 120);
            Controls.Add(play);

            Button settings = new Button();
            settings.Text = "Настройки";
            settings.Size = new Size(200, 45);
            settings.Location = new Point(190, 180);
            Controls.Add(settings);

            Button records = new Button();
            records.Text = "Рекорды";
            records.Size = new Size(200, 45);
            records.Location = new Point(190, 240);
            Controls.Add(records);

            Button exit = new Button();
            exit.Text = "Выход";
            exit.Size = new Size(200, 45);
            exit.Location = new Point(190, 300);
            Controls.Add(exit);
            InitializeComponent();

        }
    }
}
