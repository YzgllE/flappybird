
namespace flappybird
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pbBird = new PictureBox();
            pbPipeBotttom = new PictureBox();
            pbPipeTop = new PictureBox();
            gameTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pbBird).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPipeBotttom).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPipeTop).BeginInit();
            SuspendLayout();
            // 
            // pbBird
            // 
            pbBird.BackColor = Color.Transparent;
            pbBird.BackgroundImage = Properties.Resources.redbird_upflap;
            pbBird.BackgroundImageLayout = ImageLayout.Stretch;
            pbBird.Location = new Point(88, 216);
            pbBird.Name = "pbBird";
            pbBird.Size = new Size(107, 49);
            pbBird.TabIndex = 0;
            pbBird.TabStop = false;
            pbBird.Click += pictureBox1_Click;
            // 
            // pbPipeBotttom
            // 
            pbPipeBotttom.BackColor = Color.Transparent;
            pbPipeBotttom.BackgroundImage = Properties.Resources.pipe_red_;
            pbPipeBotttom.BackgroundImageLayout = ImageLayout.Stretch;
            pbPipeBotttom.Location = new Point(309, 303);
            pbPipeBotttom.Name = "pbPipeBotttom";
            pbPipeBotttom.Size = new Size(125, 148);
            pbPipeBotttom.TabIndex = 1;
            pbPipeBotttom.TabStop = false;
            // 
            // pbPipeTop
            // 
            pbPipeTop.BackColor = Color.Transparent;
            pbPipeTop.BackgroundImage = Properties.Resources.pipe_green;
            pbPipeTop.BackgroundImageLayout = ImageLayout.Stretch;
            pbPipeTop.Location = new Point(309, 1);
            pbPipeTop.Name = "pbPipeTop";
            pbPipeTop.Size = new Size(125, 167);
            pbPipeTop.TabIndex = 2;
            pbPipeTop.TabStop = false;
            // 
            // gameTimer
            // 
            gameTimer.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.background_day;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(pbPipeTop);
            Controls.Add(pbPipeBotttom);
            Controls.Add(pbBird);
            DoubleBuffered = true;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pbBird).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPipeBotttom).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPipeTop).EndInit();
            ResumeLayout(false);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        #endregion

        private PictureBox pbBird;
        private PictureBox pbPipeBotttom;
        private PictureBox pbPipeTop;
        private System.Windows.Forms.Timer gameTimer;
    }
}
