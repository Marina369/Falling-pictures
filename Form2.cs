using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;

namespace PadenieImages
{
    public partial class Form2 : Form
    {
        private string file_name = "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\records.txt";
        string game;
        int flag = 0;
        public Form2(int score, int type)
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

            int grade = 0;
            
            if (score > 100) score = 100; //тк больше 100 не может быть

            if ((score < 51) && ((type == 1) || (type == 4))) grade = 2;
            if ((score > 50) && (score < 75) && ((type == 1) || (type == 4))) grade = 3;
            if ((score > 74) && (score < 85) && ((type == 1) || (type == 4))) grade = 4;
            if ((score > 84) && ((type == 1) || (type == 4))) grade = 5;

            if (type == 1) game = $"Баллы за диф. зачёт: {score}. Оценка: {grade}";
            if ((type == 3) && (score < 60)) game = $"Баллы за зачёт: {score}. Незачёт";
            if ((type == 3) && (score > 59)) game = $"Баллы за зачёт: {score}. Зачёт";
            if (type == 4) game = $"Баллы за экзамен: {score}. Оценка: {grade}";
            AppendLogEntry(game);

            label3.Text = $"Ваш результат: {score}";
            label3.Location = new Point(425, 200);
            label3.Size = new Size(150, 70);

            if (score < 51)
            {
                if (type == 1) label2.Text = "Эх... Диф зачёт не сдан! Не отчаивайся, попробуй его пересдать, чтобы избежать отчисления.";
                if (type == 4) label2.Text = "Эх... Экзамен не сдан! Не отчаивайся, попробуй его пересдать, чтобы избежать отчисления.";
            }
            if ((score > 50) && (score < 75))
            {
                if (type == 1) label2.Text = "Неплохо! Диф зачёт ты закрыл, правда на троечку))) Верю, что ты способен на большее! Попробуешь улучшить результат?";
                if (type == 4) label2.Text = "Неплохо! Экзамен ты закрыл, правда на троечку))) Верю, что ты способен на большее! Попробуешь улучшить результат?";
            }
            if ((score > 74) && (score < 85))
            {
                if (type == 1) label2.Text = "Хороший результат, диф зачёт закрыт на четвёрку. А ведь мог бы стать отличником, ты уверенно шёл к цели, тебе не хватило всего несколько баллов.\nПопробуешь ещё раз сдать? Хорошист хорошо, но отличник лучше!";
                if (type == 4) label2.Text = "Хороший результат, экзамен закрыт на четвёрку. А ведь мог бы стать отличником, ты уверенно шёл к цели, тебе не хватило всего несколько баллов.\nПопробуешь ещё раз сдать экзамен? Хорошист хорошо, но отличник лучше!";
            }
            if (((score > 84) && ((type == 1) || (type == 4))) || ((type == 3) && (score > 59)))
            {
                label2.Text = "Супер! Поздравляю! Отличный результат! Тебе нравится учиться! Что может быть лучше отличного результата? Правильно, отличный результат, полученный СНОВА))) Помнишь, повторение-мать учения!\nГотов пройти студенческие испытания в погоне за баллами ещё раз?";
            }
            if ((type == 3) && (score < 60)) label2.Text = "Эх... Зачёт не сдан! Не отчаивайся, попробуй его пересдать, чтобы избежать отчисления.";

            // Кнопка выхода
            System.Windows.Forms.Button exitButton = new System.Windows.Forms.Button();
            exitButton.Text = "Выход";
            exitButton.Size = new Size(86, 28);
            exitButton.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            exitButton.Location = new Point(905, 640);
            exitButton.Click += exitButton_Click;
            this.Controls.Add(exitButton);

            // Кнопка правил
            Button rulesButton = new Button();
            rulesButton.Text = "Правила";
            rulesButton.Size = new Size(86, 28);
            rulesButton.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            rulesButton.Location = new Point(905, 603);
            rulesButton.Click += rulesButton_Click;
            this.Controls.Add(rulesButton);

            // Кнопка результата
            Button resultButton = new Button();
            resultButton.Text = "Предыдущий результат";
            resultButton.Size = new Size(180, 28);
            resultButton.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            resultButton.Location = new Point(20, 640);
            resultButton.Click += resultButton_Click;
            this.Controls.Add(resultButton);

            label4.Hide();
            label4.Location = new Point(230, 643);

            button3.Text = "Зачёт";
            button1.Text = "Диф зачёт";
            button2.Text = "Экзамен";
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
        private void exitButton_Click(object sender, EventArgs e) //Выход из игры
        {
            this.Close();
        }
        private void rulesButton_Click(object sender, EventArgs e) //Правила
        {
            this.Hide();
            Form0 form0 = new Form0(); // Создаем экземпляр Form2 здесь
            form0.ShowDialog();
            this.Close();
        }
        private void resultButton_Click(object sender, EventArgs e) //Выход из игры
        {
            if (flag == 0)
            {
                label4.Show();
                string[] lines = File.ReadAllLines(file_name);
                label4.Text = lines[lines.Length - 2];
                flag = 1;
            }
            else
            {
                label4.Hide();
                flag = 0;
            }
        }
        private void AppendLogEntry(string game)
        {
            try
            {
                File.AppendAllText(file_name, game + Environment.NewLine);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Error writing to log file: {ex.Message}");
            }
        }
    }
}
