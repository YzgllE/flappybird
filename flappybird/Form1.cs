using System;
using System.Drawing;
using System.Windows.Forms;

namespace flappybird
{
    public partial class Form1 : Form
    {
        // Oyun ayarlarý
        private int gravity = 2;          // kuþun aþaðý düþme hýzý
        private int flapStrength = 20;    // zýplama gücü
        private int pipeSpeed = 4;        // borularýn sola akma hýzý

        private int gapSize = 140;        // üst-alt boru arasý boþluk
        private int pipeMinTop = -120;    // üst borunun Y için minimum
        private int pipeMaxTop = -10;     // üst borunun Y için maksimum

        private readonly Random rng = new Random();

        public Form1()
        {
            InitializeComponent();

            // Skor istemiyorsun: label varsa gizleyelim (hata vermez)
            

            this.DoubleBuffered = true;
            this.KeyPreview = true;

            // Kontroller
            this.KeyDown += Form1_KeyDown;
            this.MouseDown += Form1_MouseDown;

            // Timer
            gameTimer.Interval = 20; // daha akýcý
            gameTimer.Tick += GameTimer_Tick;

            ResetGame();
        }

        private void ResetGame()
        {
            // Kuþu baþlangýç konumuna al
            pbBird.Left = 120;
            pbBird.Top = this.ClientSize.Height / 2 - pbBird.Height / 2;

            // Borularý sað tarafa diz
            int startX = this.ClientSize.Width + 80;
            pbPipeTop.Left = startX;
            pbPipeBotttom.Left = startX;

            // Boru boþluðunu rastgele ayarla
            RandomizePipes();

            // Timer baþlat
            gameTimer.Start();
        }

        private void RandomizePipes()
        {
            // Üst borunun Y'sini rastgele seç
            int topY = rng.Next(pipeMinTop, pipeMaxTop);

            pbPipeTop.Top = topY;
            pbPipeBotttom.Top = pbPipeTop.Bottom + gapSize;
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            // Kuþ düþüþ
            pbBird.Top += gravity;

            // Borular sola kay
            pbPipeTop.Left -= pipeSpeed;
            pbPipeBotttom.Left -= pipeSpeed;

            // Borular ekrandan çýktýysa saða geri al + yeni boþluk üret
            if (pbPipeTop.Right < 0)
            {
                int newX = this.ClientSize.Width + 80;
                pbPipeTop.Left = newX;
                pbPipeBotttom.Left = newX;
                RandomizePipes();
            }

            // Çarpýþma kontrolü
            if (pbBird.Bounds.IntersectsWith(pbPipeTop.Bounds) ||
                pbBird.Bounds.IntersectsWith(pbPipeBotttom.Bounds))
            {
                RestartOnCrash();
                return;
            }

            // Ekranýn üstüne/altýna deðerse de reset
            if (pbBird.Top < 0 || pbBird.Bottom > this.ClientSize.Height)
            {
                RestartOnCrash();
                return;
            }
        }

        private void RestartOnCrash()
        {
            gameTimer.Stop();
            ResetGame();
        }

        private void Flap()
        {
            // Kuþu yukarý it
            pbBird.Top -= flapStrength;

            // Üstten taþmayý engelle
            if (pbBird.Top < 0) pbBird.Top = 0;
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                Flap();
                e.Handled = true;
            }
        }

        private void Form1_MouseDown(object? sender, MouseEventArgs e)
        {
            // Sol týk ile de zýpla
            if (e.Button == MouseButtons.Left)
                Flap();
        }
    }
}