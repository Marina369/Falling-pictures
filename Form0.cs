using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace PadenieImages
{
    public partial class Form0 : Form
    {
        int flag = 0;
        public Form0()
        {
            InitializeComponent();

            this.Size = new Size(1020, 720);
            this.MinimumSize = new Size(1020, 720);
            this.MaximumSize = new Size(1020, 720);
            this.BackColor = Color.FromArgb(160, 161, 156);

            pictureBox1.Image = Image.FromFile("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\logo.png");
            pictureBox1.Location = new Point(10, 5);
            pictureBox1.Size = new Size(125, 160);
            pictureBox1.BackColor = Color.Transparent;

            // Кнопка выхода
            System.Windows.Forms.Button exitButton = new System.Windows.Forms.Button();
            exitButton.Text = "Выход";
            exitButton.Size = new Size(86, 28);
            exitButton.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            exitButton.Location = new Point(905, 640);
            exitButton.Click += exitButton_Click;
            this.Controls.Add(exitButton);

            label4.Hide();
            // Инфа о разработчике
            System.Windows.Forms.Button authorButton = new System.Windows.Forms.Button();
            authorButton.Text = "Об авторе";
            authorButton.Size = new Size(86, 28);
            authorButton.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            authorButton.Location = new Point(905, 603);
            authorButton.Click += label4_Click;
            this.Controls.Add(authorButton);

            button3.Text = "Зачёт";
            button1.Text = "Диф зачёт";
            button2.Text = "Экзамен";
        }

        private void exitButton_Click(object sender, EventArgs e) //Выход из игры
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 form3 = new Form3();
            form3.ShowDialog();
            this.Close();
        }
        private void button1_Click(object sender, EventArgs e) //Играть
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.ShowDialog();
            this.Close();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 form4 = new Form4();
            form4.ShowDialog();
            this.Close();
        }
        private void label4_Click(object sender, EventArgs e) //Инфа о разработчике
        {
            if (flag == 0)
            {
                label4.Show();
                label4.Location = new Point(800, 555);
                label4.Size = new Size(150, 70);
                flag = 1;
            }
            else
            {
                label4.Hide();
                flag = 0;
            }
        }
    }
}
