using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NAudio.Wave;
using NAudio.Mixer;
using NAudio.Wave.SampleProviders;
using System.Drawing.Imaging;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace PadenieImages
{
    public partial class Form1 : Form
    {
        System.Drawing.Image playerImg;
        System.Drawing.Image playerImg2;
        System.Drawing.Image RheartImg;
        private Image onImg, offImg;
        private Image againImg;

        private List<Point> spawnPoints; // Список начальных позиций картинок
        private List<string> imagePaths; // Список путей к изображениям
        private List<PictureBox> fallingImages = new List<PictureBox>(); // Список PictureBox для картинок
        private System.Windows.Forms.Timer timer, timer2;
        private int _timerCounter = 0;
        private Random random = new Random();

        private int score = 0; // Счетчик очков
        private Label scoreLabel;
        private Dictionary<string, int> imageScores;

        //звук
        private WaveOutEvent waveOut;
        private AudioFileReader backgroundMusic, soundEffect, soundEffect1, soundEffect2;

        private bool isGamePaused = false;

        int flag = 0, type = 1, cnt = 0, zashchita = 0, interval = 2;
        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;

            //форма
            this.Size = new Size(1020, 720);
            this.MinimumSize = new Size(1020, 720);
            this.MaximumSize = new Size(1020, 720);
            this.BackColor = Color.FromArgb(160, 161, 156);
            //логотип
            pictureBox6.Image = Image.FromFile("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\logo.png");
            pictureBox6.Location = new Point(10, 5);
            pictureBox6.Size = new Size(125, 160);
            pictureBox6.BackColor = Color.Transparent;
            //шкала баллов
            pictureBox5.Image = Image.FromFile("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\grade2.png");
            pictureBox5.Location = new Point(910, 160);
            pictureBox5.Size = new Size(70, 400);
            pictureBox5.BackColor = Color.Transparent;
            //жизни
            RheartImg = new Bitmap("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\red.png");
            pictureBox2.Image = RheartImg;
            pictureBox2.Location = new Point(955, 15);
            pictureBox2.BackColor = Color.Transparent;

            pictureBox3.Image = RheartImg;
            pictureBox3.Location = new Point(910, 15);
            pictureBox3.BackColor = Color.Transparent;

            pictureBox4.Image = RheartImg;
            pictureBox4.Location = new Point(865, 15);
            pictureBox4.BackColor = Color.Transparent;

            this.KeyPreview = true; //Разрешаем форме обрабатывать нажатия клавиш
            this.KeyDown += Form1_KeyDown;
            //смайл
            playerImg = new Bitmap("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\smile.png");
            playerImg2 = new Bitmap("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\smileShield.png");
            pictureBox1.Image = playerImg;
            pictureBox1.Location = new Point(457, 565);
            pictureBox1.Size = new Size(105, 105);
            pictureBox1.BackColor = Color.Transparent;

            // Инициализация точек спавна
            spawnPoints = new List<Point>() { new Point(150, -100), new Point(280, -100),
                new Point(410, -100), new Point(540, -100), new Point(670, -100), new Point(800, -100) };

            // Инициализация путей к изображениям
            imagePaths = new List<string>() { "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\book.png",
                "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\book2.png",
                "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\five.png",
                "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\four.png",
                "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\three.png",
                "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\two.png",
                "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\debt.png",
                "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\alcohol.png",
                "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\luck.png",
                "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\sad.png",
                "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\lazy.png",
                "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\shield.png",
                "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\pharmacy.png"};

            timer = new Timer(); //таймер
            timer.Interval = 1200; // 1,2 секунды
            timer.Tick += Timer_Tick;
            timer.Start();


            timer2 = new Timer(); //таймер

            imageScores = new Dictionary<string, int>() //баллы за предметы
            {
                { "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\luck.png", 5 },
                { "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\book.png", 10 },
                { "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\book2.png", 10 },
                { "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\five.png", 5 },
                { "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\four.png", 4 },
                { "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\three.png", 3 },
                { "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\two.png", -10 },
                { "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\lazy.png", -10 },
                { "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\alcohol.png", -10 },
                { "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\debt.png", -10 },
                { "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\sad.png", -10 },
                { "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\shield.png", 0 },
                { "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\pharmacy.png", 0 }
            };

            // Инициализация метки для отображения счета
            scoreLabel = new Label();
            scoreLabel.Location = new Point(900, 130);
            scoreLabel.Font = new Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            scoreLabel.Text = "Баллы: 0";
            this.Controls.Add(scoreLabel);
            
            try
            {
                // Загрузка фоновой музыки
                backgroundMusic = new AudioFileReader("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\fonMusic.mp3");
                
                // Загрузка звукового эффекта
                soundEffect = new AudioFileReader("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\bad.wav");
                soundEffect1 = new AudioFileReader("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\bad.wav");
                soundEffect2 = new AudioFileReader("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\bad.wav");

                waveOut = new WaveOutEvent();
                waveOut.Init(backgroundMusic);
                waveOut.Play();
            }
            catch (Exception ex) //ошибка
            {
                MessageBox.Show("Error loading audio files: " + ex.Message);
            }

            // Изображения вкл/выкл звука
            onImg = Image.FromFile("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\on.png");
            offImg = Image.FromFile("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\off.png");


            // Кнопка вкл/выкл звука
            Button imageButton = new Button();
            imageButton.Size = new Size(35, 35);
            imageButton.Location = new Point(905, 60);
            imageButton.Image = onImg;
            imageButton.FlatStyle = FlatStyle.Flat;
            imageButton.FlatAppearance.BorderSize = 0;
            imageButton.BackColor = Color.Transparent;
            imageButton.Click += ImageButton_Click;
            this.Controls.Add(imageButton);

            // Кнопка выхода
            System.Windows.Forms.Button exitButton = new System.Windows.Forms.Button();
            exitButton.Text = "Выход";
            exitButton.Size = new Size(86, 28);
            exitButton.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            exitButton.Location = new Point(905, 640);
            exitButton.Click += exitButton_Click;
            this.Controls.Add(exitButton);

            // Кнопка назад
            System.Windows.Forms.Button backButton = new System.Windows.Forms.Button();
            backButton.Text = "Назад";
            backButton.Size = new Size(86, 28);
            backButton.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            backButton.Location = new Point(905, 603);
            backButton.Click += backButton_Click;
            this.Controls.Add(backButton);

            // Кнопка обновить
            againImg = Image.FromFile("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\again.png");
            Button againButton = new Button();
            againButton.Size = new Size(35, 35);
            againButton.Location = new Point(950, 60);
            againButton.Image = againImg;
            againButton.FlatStyle = FlatStyle.Flat;
            againButton.FlatAppearance.BorderSize = 0;
            againButton.BackColor = Color.Transparent;
            againButton.Click += againButton_Click;
            this.Controls.Add(againButton);
        }

        void Form1_KeyDown(object sender, KeyEventArgs e) //Движение смайла
        {
            int x = pictureBox1.Location.X;
            int y = pictureBox1.Location.Y;
            int formWidth = this.ClientSize.Width;
            int pictureBoxWidth = pictureBox1.Width;
            switch (e.KeyCode)
            {
                case Keys.A: // Лево
                    if ((score < 11) && (x > 0))
                        x -= 8;
                    if ((score > 10) && (score < 26) && (x > 0))
                        x -= 9;
                    if ((score > 25) && (score < 56) && (x > 0))
                        x -= 10;
                    if ((score > 55) && (score < 81) && (x > 0))
                        x -= 11;
                    if ((score > 80) && (x > 0))
                        x -= 12;
                    break;
                case Keys.D: // Право
                    if ((score < 11) && (x + pictureBoxWidth < formWidth))
                        x += 8;
                    if ((score > 10) && (score < 26) && (x + pictureBoxWidth < formWidth))
                        x += 9;
                    if ((score > 25) && (score < 56) && (x + pictureBoxWidth < formWidth))
                        x += 10;
                    if ((score > 55) && (score < 81) && (x + pictureBoxWidth < formWidth))
                        x += 11;
                    if ((score > 80) && (x + pictureBoxWidth < formWidth))
                        x += 12;
                    break;
            }
            pictureBox1.Location = new Point(x, y);
        }

        private void Timer_Tick(object sender, EventArgs e) //Таймер
        {
            if (spawnPoints.Count > 0 && imagePaths.Count > 0)
            {
                int spawnPointIndex = random.Next(spawnPoints.Count);
                int imageIndex = random.Next(imagePaths.Count);
                SpawnImage(spawnPoints[spawnPointIndex], imagePaths[imageIndex]);
            }
        }
        private void SpawnImage(Point spawnPoint, string imagePath) //Падение предметов
        {
            try
            {
                PictureBox pictureBox = new PictureBox();
                pictureBox.Image = Image.FromFile(imagePath);
                pictureBox.Location = spawnPoint;
                pictureBox.SizeMode = PictureBoxSizeMode.AutoSize;
                pictureBox.BackColor = Color.Transparent; // Прозрачный фон

                // Добавляем обработчик события для перемещения изображения вниз
                pictureBox.Tag = new Timer(); //таймер для каждого изображения
                ((Timer)pictureBox.Tag).Interval = 5; //скорость падения
                ((Timer)pictureBox.Tag).Tick += (sender, e) =>
                {
                    pictureBox.Top += 4; // Скорость падения (пикселей в тике)
                    if (score > 10) pictureBox.Top += 1;
                    if (score > 25) pictureBox.Top += 1;
                    if (score > 55) pictureBox.Top += 1;
                    if (score > 80) pictureBox.Top += 1;
                    if (pictureBox.Bottom - 50 > this.Height)
                    {
                        ((Timer)pictureBox.Tag).Stop();
                        this.Controls.Remove(pictureBox); // Удаляем изображение, когда оно достигает низа
                        fallingImages.Remove(pictureBox);
                        pictureBox.Dispose(); // Освобождение ресурсов
                    }
                    if (pictureBox.Bounds.IntersectsWith(pictureBox1.Bounds))
                    {
                        ((Timer)pictureBox.Tag).Stop();
                        this.Controls.Remove(pictureBox);
                        fallingImages.Remove(pictureBox);
                        pictureBox.Dispose(); 
                        IncreaseScore(imagePath);
                    }
                    
                };
                ((Timer)pictureBox.Tag).Start();

                this.Controls.Add(pictureBox);
                fallingImages.Add(pictureBox);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading image {imagePath}: {ex.Message}");
            }
        }

        private void IncreaseScore(string imagePath) //Баллы и жизни
        {
            if (imageScores.ContainsKey(imagePath))
            {
                if (imageScores[imagePath] > 0)
                {
                    score += imageScores[imagePath];
                }
                
                scoreLabel.Text = $"Баллы: {score}";
                if (score < 51)
                {
                    pictureBox5.Image = Image.FromFile("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\grade2.png");
                }
                if ((score > 50) && (score < 75))
                {
                    pictureBox5.Image = Image.FromFile("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\grade3.png");
                }
                if ((score > 74) && (score < 85))
                {
                    pictureBox5.Image = Image.FromFile("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\grade4.png");
                }
                if (score > 84)
                {
                    pictureBox5.Image = Image.FromFile("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\grade5.png");
                }

                if ((score > 99) && (flag == 0))
                {
                    cnt = -1;
                    flag = 1;
                    timer.Stop();
                    waveOut.Stop();
                    waveOut.Dispose();
                    backgroundMusic.Dispose();
                    this.Hide();
                    Form2 form2 = new Form2(score, type);
                    form2.ShowDialog();
                    this.Close();
                }
            }
            if ((imageScores[imagePath] == -10) && (zashchita == 0))
            {   
                if (cnt == 2)
                {
                    PlaySoundEffect();
                    pictureBox2.Image = Image.FromFile("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\blue.png");
                    cnt++;
                }
                if (cnt == 1)
                {
                    PlaySoundEffect1();
                    pictureBox3.Image = Image.FromFile("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\blue.png");
                    cnt++;
                }
                if (cnt == 0)
                {
                    PlaySoundEffect2();
                    pictureBox4.Image = Image.FromFile("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\blue.png");
                    cnt++;
                }
            }

            if ((imageScores[imagePath] == 0) && (imagePath == "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\shield.png"))
            {
                zashchita = 1; // Защита поставлена
                playerImg2 = new Bitmap("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\smileShield.png");
                pictureBox1.Image = playerImg2;
                pictureBox1.Size = new Size(105, 105);
                pictureBox1.BackColor = Color.Transparent;
                StartCharacterActionTimer();
            }

            if ((imageScores[imagePath] == 0) && (imagePath == "C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\pharmacy.png") && (cnt > 0))
            {
                if (cnt == 1) pictureBox4.Image = Image.FromFile("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\red.png");
                if (cnt == 2) pictureBox3.Image = Image.FromFile("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\red.png");
                if (cnt == 3) pictureBox2.Image = Image.FromFile("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\red.png");
                cnt--; 
            }

            if ((cnt == 3) && (flag == 0)) //конец игры
            {
                flag = 1;
                timer.Stop();
                waveOut.Stop();
                waveOut.Dispose();
                backgroundMusic.Dispose();
                this.Hide();
                Form2 form2 = new Form2(score, type);
                form2.ShowDialog();
                this.Close();
            }
        }

        //Метод для запуска таймера
        public void StartCharacterActionTimer()
        {

            _timerCounter = 0;
            timer2.Enabled = true;
            timer2.Tick += timer2_Tick;
        }

        //Обработчик события таймера
        private void timer2_Tick(object sender, EventArgs e)
        {
            _timerCounter++;
            int second = 40, milisecond = 1, milisecond2 = 2;
            if (interval > 2) second = 50;
            if (interval > 2) milisecond *= interval; milisecond2 *= interval;

            if (_timerCounter == (second * interval))
            {
                zashchita = 0;
                timer2.Enabled = false; //Отключаем таймер
                _timerCounter = 0; //Обнуляем счетчик для следующего запуска

                playerImg = new Bitmap("C:\\Users\\Маришка\\source\\repos\\PadenieImages\\images\\smile.png");
                pictureBox1.Image = playerImg;
                pictureBox1.Size = new Size(105, 105);
                pictureBox1.BackColor = Color.Transparent;
                interval++;
            }
            if ((_timerCounter == 71) && (interval == 2)) pictureBox1.Image = playerImg;
            if ((_timerCounter == 72) && (interval == 2)) pictureBox1.Image = playerImg2;
            if ((_timerCounter == 74) && (interval == 2)) pictureBox1.Image = playerImg;
            if ((_timerCounter == 75) && (interval == 2)) pictureBox1.Image = playerImg2;
            if ((_timerCounter == 77) && (interval == 2)) pictureBox1.Image = playerImg;
            if ((_timerCounter == 78) && (interval == 2)) pictureBox1.Image = playerImg2;

            if ((_timerCounter == (second * interval - (interval * 3) - 2 * (3 * interval - 2))) && (interval > 2)) pictureBox1.Image = playerImg; //144
            if ((_timerCounter == (second * interval - (interval * 2) - 2 * (3 * interval - 2))) && (interval > 2)) pictureBox1.Image = playerImg2; //142

            if ((_timerCounter == (second * interval - (interval * 2) - 2 * (2 * interval - 1))) && (interval > 2)) pictureBox1.Image = playerImg; //139
            if ((_timerCounter == (second * interval - interval - 2 * (2 * interval - 1))) && (interval > 2)) pictureBox1.Image = playerImg2; //137

            if ((_timerCounter == (second * interval - interval - interval * 2)) && (interval > 2)) pictureBox1.Image = playerImg; //134
            if ((_timerCounter == (second * interval - interval * 2)) && (interval > 2)) pictureBox1.Image = playerImg2; //132
        }

        //Звуковые эффекты
        private void PlaySoundEffect()
        {
            if (soundEffect != null && waveOut != null && !isGamePaused)
            {
                // Создаем новый WaveOut для звукового эффекта
                WaveOutEvent effectWaveOut = new WaveOutEvent();
                effectWaveOut.Init(soundEffect);
                effectWaveOut.Play();
                effectWaveOut.PlaybackStopped += (sender, e) => { effectWaveOut.Dispose(); soundEffect.Dispose(); }; // Освобождение ресурсов
            }
        }

        private void PlaySoundEffect1()
        {
            if (soundEffect1 != null && waveOut != null && !isGamePaused)
            {
                // Создаем новый WaveOut для звукового эффекта
                WaveOutEvent effectWaveOut = new WaveOutEvent();
                effectWaveOut.Init(soundEffect1);
                effectWaveOut.Play();
                effectWaveOut.PlaybackStopped += (sender, e) => { effectWaveOut.Dispose(); soundEffect1.Dispose(); }; // Освобождение ресурсов
            }
        }
        private void PlaySoundEffect2()
        {
            if (soundEffect2 != null && waveOut != null && !isGamePaused)
            {
                // Создаем новый WaveOut для звукового эффекта
                WaveOutEvent effectWaveOut = new WaveOutEvent();
                effectWaveOut.Init(soundEffect2);
                effectWaveOut.Play();
                effectWaveOut.PlaybackStopped += (sender, e) => { effectWaveOut.Dispose(); soundEffect2.Dispose(); }; // Освобождение ресурсов
            }
        }

        private void exitButton_Click(object sender, EventArgs e) //Выход из игры
        {
            this.Close();
        }
        private void backButton_Click(object sender, EventArgs e) //Вернуться назад
        {
            cnt = -1;
            timer.Stop();
            waveOut.Stop();
            waveOut.Dispose();
            backgroundMusic.Dispose();
            soundEffect.Dispose();
            this.Hide();
            Form0 form0 = new Form0(); // Создаем экземпляр Form2 здесь
            form0.ShowDialog();
            this.Close();
        }
        private void againButton_Click(object sender, EventArgs e) //Начать сначала
        {
            cnt = -1;
            timer.Stop();
            waveOut.Stop();
            waveOut.Dispose();
            backgroundMusic.Dispose();
            soundEffect.Dispose();
            this.Hide();
            Form1 form1 = new Form1();
            form1.ShowDialog();
            this.Close();
        }
        private void ImageButton_Click(object sender, EventArgs e) //звук вкл/выкл
        {
            isGamePaused = !isGamePaused;
            Button button = (Button)sender;
            button.Image = (button.Image == onImg) ? offImg : onImg;

            // Управление звуком
            if (button.Image == onImg)
            {
                waveOut.Play();
            }
            else
            {
                waveOut.Stop();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (waveOut != null)
            {
                waveOut.Stop();
                waveOut.Dispose();
                backgroundMusic.Dispose();
                soundEffect.Dispose();
            }
        }
        
    }
}