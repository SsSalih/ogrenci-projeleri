using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sayı_tahmin_oyunu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int sayi = 0,tahmin_sayisi=0,puan=1000;

        private void button1_Click(object sender, EventArgs e)
        {
            int tahmin;
            tahmin_sayisi++;
            if (tahmin_sayisi <= 10)
            {
                tahmin = Convert.ToInt32(textBox1.Text);
                label6.Text = tahmin_sayisi.ToString();
                if (sayi < tahmin)
                {
                    label5.Text = "tahmininizi azaltın..";
                    puan -= 100;
                    label7.Text = puan.ToString();
                }

                else if (tahmin<sayi)
                {
                    label5.Text = "tahmininizi arttırınız..";
                    puan -= 100;
                    label7.Text = puan.ToString();

                }
                else
                {
                    label5.Text = "tebrikler " + label6.Text + "  defeda bilip " + label7.Text + " puan aldınız ";
                    button2.Enabled = true;
                    button1.Enabled = false;
                }
                textBox1.Text = "";
            }
            else
            {
                textBox1.Enabled = false;
                MessageBox.Show("tahmin hakkınız kalmadı oyun kapatılacak");
                this.Close();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            button1.Enabled = true;
            Random rnd = new Random();
            sayi = rnd.Next(0,100);
            label8.Text = sayi.ToString();
            label5.Text = "";
            label6.Text = "0";
            label7.Text = "1000";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button1.Enabled = false;

        }
    }
}
