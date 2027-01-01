using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pomodoro
{
    public partial class Form1 : Form
    {
        int x, y, z = 0;
        double salise;
        double dakika;
        double saniye_onlar;

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            x = 0;

            salise = 0;
            saniye = 0;
            saniye_onlar = 0;

            dakika = 0;

            label1.Text = dakika.ToString();
            label4.Text = saniye.ToString();
            label3.Text = saniye_onlar.ToString();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (x == 0)
            {
                salise++;
                if (salise == 10)
                {
                    salise = 0;
                    saniye++;
                    if (saniye == 10)
                    {
                        saniye = 0;
                        saniye_onlar++;
                        if (saniye_onlar == 6)
                        {
                            saniye_onlar = 0;
                            dakika++;

                            if (dakika == 45)
                            {
                                timer1.Enabled = false;
                                MessageBox.Show("Tebrikler 45 dakika çalıştınız lütfen mola verin ");
                            }
                        }
                    }
                }
                label4.Text = saniye.ToString();
                label3.Text = saniye_onlar.ToString();
                label1.Text = dakika.ToString();
            }
            if (x == 1)
            {
                salise++;

                if (salise == 10)
                {
                    salise = 0;
                    if (salise == 0 && saniye == 0 && saniye_onlar == 0)
                    {
                        dakika--;
                        saniye_onlar = 5;
                        saniye = 10;
                    }

                    saniye--;
                    if (saniye < 0)
                    {
                        saniye = 9;
                        saniye_onlar--;
                        if (saniye_onlar < 0)
                        {
                            saniye_onlar = 5;
                            dakika--;
                            if (dakika < 0)
                            {

                                MessageBox.Show("MOLANIZ SONA ERDİ ");
                                timer1.Stop();
                            }
                        }
                    }
                }
                label4.Text = saniye.ToString();
                label3.Text = saniye_onlar.ToString();
                label1.Text = dakika.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            x = 1;
            timer1.Enabled = true;
            salise = 0;
            saniye = 0;
            saniye_onlar = 0;

            dakika = 15;
            label1.Text = dakika.ToString();
            label4.Text = saniye.ToString();
            label3.Text = saniye_onlar.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            timer1.Stop();

        }

        double saniye;

        public Form1()
        {
            InitializeComponent();
        }
    }
}
