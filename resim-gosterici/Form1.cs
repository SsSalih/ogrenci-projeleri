using System;
using System.Drawing;
using System.Windows.Forms;

namespace resim
{
    public partial class Form1 : Form
    {
        private PictureBox pictureBox;
        
        private System.Windows.Forms.Timer timer;
        private string[] images;
        private int index = 0;
        private bool dragging = false;
        private Point dragCursorPoint;
        private Point dragFormPoint;

        public Form1()
        {
            InitializeComponent();

            // Form ayarlarý
            this.FormBorderStyle = FormBorderStyle.None; // Çerçeve yok
            this.TopMost = true; // Hep üstte
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Black;
            this.Size = new Size(300, 200);

            // PictureBox
            pictureBox = new PictureBox();
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            this.Controls.Add(pictureBox);

            // Resim dosyalarý
            images = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "image"), "*.jpg");

            // Ýlk resmi göster
            pictureBox.Image = Image.FromFile(images[index]);

            // Timer ile slider
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 6000;
            timer.Tick += Timer_Tick;
            timer.Start();

            // Mouse sürükleme eventleri
            pictureBox.MouseDown += Form1_MouseDown;
            pictureBox.MouseMove += Form1_MouseMove;
            pictureBox.MouseUp += Form1_MouseUp;



        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            index++;
            if (index >= images.Length) index = 0;
            pictureBox.Image = Image.FromFile(images[index]);
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            dragging = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                Point diff = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(diff));
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        

    }
}
