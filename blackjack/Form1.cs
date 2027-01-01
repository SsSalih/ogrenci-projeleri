namespace WinFormsApp11
{
    public partial class Form1 : Form
    {
        Random rastgele = new Random();
        int sayaç = 0;
        int oyuncupuan = 0;
        int pcpuan = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button4.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button2.Enabled = true;
            sayaç++;

            if (sayaç == 1)
            {

                int a1, a2, toplam = 0;
                a1 = rastgele.Next(1, 11);
                a2 = rastgele.Next(1, 11);
                label1.Text = a1.ToString();
                label2.Text = a2.ToString();
                toplam = toplam + a1 + a2;
                label9.Text = toplam.ToString();

            }

            if (sayaç == 2)
            {

                int a3, toplam = 0;
                a3 = rastgele.Next(1, 11);
                label3.Text = a3.ToString();

                toplam = Convert.ToInt32(label1.Text) + Convert.ToInt32(label2.Text) + a3;
                label9.Text = toplam.ToString();


            }
            if (sayaç == 3)
            {
                int a4, toplam = 0;
                a4 = rastgele.Next(1, 11);
                label4.Text = a4.ToString();

                toplam = Convert.ToInt32(label1.Text) + Convert.ToInt32(label2.Text) + Convert.ToInt32(label3.Text) + a4;
                label9.Text = toplam.ToString();

            }

            string[] dizi = new string[5];
            dizi[0] = "kart\\10.png";
            dizi[1] = "kart\\f.jpg";
            dizi[2] = "kart\\p.jpg";
            dizi[3] = "kart\\q.jpg";
            int a8 = rastgele.Next(0, 4);


            int a9 = 0, a10 = 0, a11 = 0,a12=0;
            a9 = Convert.ToInt32(label1.Text);
            a11 = Convert.ToInt32(label2.Text);
            a10 = Convert.ToInt32(label3.Text);
            a12 = Convert.ToInt32(label8.Text);
            int b5 = a9 + a10 + a11+a12;

            
            if (label1.Text=="1" && b5 <= 10)
            {
                int b6 = b5 + 10;
                label1.Text = "11";
                pictureBox1.ImageLocation = "kart\\1.png";
                label9.Text =b6.ToString();
               

            }
            
                
              else if(label1.Text=="1")
             
                {


                    pictureBox1.ImageLocation = "kart\\1.png";
                }

                if (label1.Text == "2")
                {
                    pictureBox1.ImageLocation = "kart\\2.png";
                }

                if (label1.Text == "3")
                {
                    pictureBox1.ImageLocation = "kart\\3.png";
                }


                if (label1.Text == "4")
                {
                    pictureBox1.ImageLocation = "kart\\4.png";
                }
                if (label1.Text == "5")
                {
                    pictureBox1.ImageLocation = "kart\\5.png";
                }
                if (label1.Text == "6")
                {
                    pictureBox1.ImageLocation = "kart\\6.png";
                }
                if (label1.Text == "7")
                {
                    pictureBox1.ImageLocation = "kart\\7.png";
                }

                if (label1.Text == "8")
                {
                    pictureBox1.ImageLocation = "kart\\8.png";
                }

                if (label1.Text == "9")
                {
                    pictureBox1.ImageLocation = "kart\\9.png";
                }

                if (label1.Text == "10")
                {
                    pictureBox1.ImageLocation = dizi[a8];
                }






            if (label2.Text == "1" && b5 <= 10)
            {
                int b6 = b5 + 10;
                label2.Text = "11";
                pictureBox2.ImageLocation = "kart\\1.png";
                label9.Text = b6.ToString();

            }


            else if (label2.Text == "1")

            {


                pictureBox2.ImageLocation = "kart\\1.png";
            }

            if (label2.Text == "2")
                {
                    pictureBox2.ImageLocation = "kart\\2.png";
                }

                if (label2.Text == "3")
                {
                    pictureBox2.ImageLocation = "kart\\3.png";
                }


                if (label2.Text == "4")
                {
                    pictureBox2.ImageLocation = "kart\\4.png";
                }
                if (label2.Text == "5")
                {
                    pictureBox2.ImageLocation = "kart\\5.png";
                }
                if (label2.Text == "6")
                {
                    pictureBox2.ImageLocation = "kart\\6.png";
                }
                if (label2.Text == "7")
                {
                    pictureBox2.ImageLocation = "kart\\7.png";
                }

                if (label2.Text == "8")
                {
                    pictureBox2.ImageLocation = "kart\\8.png";
                }

                if (label2.Text == "9")
                {
                    pictureBox2.ImageLocation = "kart\\9.png";
                }

                if (label2.Text == "10")
                {
                    pictureBox2.ImageLocation = dizi[a8];
                }







            if (label3.Text == "1" && b5 <= 10)
            {
                int b6 = b5 + 10;
                label3.Text = "11";
                pictureBox3.ImageLocation = "kart\\1.png";
                label9.Text = b6.ToString();

            }


            else if (label3.Text == "1")

            {


                pictureBox3.ImageLocation = "kart\\1.png";
            }

            if (label3.Text == "2")
                {
                    pictureBox3.ImageLocation = "kart\\2.png";
                }

                if (label3.Text == "3")
                {
                    pictureBox3.ImageLocation = "kart\\3.png";
                }


                if (label3.Text == "4")
                {
                    pictureBox3.ImageLocation = "kart\\4.png";
                }
                if (label3.Text == "5")
                {
                    pictureBox3.ImageLocation = "kart\\5.png";
                }
                if (label3.Text == "6")
                {
                    pictureBox3.ImageLocation = "kart\\6.png";
                }
                if (label3.Text == "7")
                {
                    pictureBox3.ImageLocation = "kart\\7.png";
                }

                if (label3.Text == "8")
                {
                    pictureBox3.ImageLocation = "kart\\8.png";
                }

                if (label3.Text == "9")
                {
                    pictureBox3.ImageLocation = "kart\\9.png";
                }

                if (label3.Text == "10")
                {
                    pictureBox3.ImageLocation = dizi[a8];
                }






            if (label4.Text == "1" && b5 <= 10)
            {
                int b6 = b5 + 10;
                label4.Text = "11";
                pictureBox4.ImageLocation = "kart\\1.png";
                label9.Text = b6.ToString();

            }


            else if (label4.Text == "1")

            {


                pictureBox1.ImageLocation = "kart\\1.png";
            }

            if (label4.Text == "2")
                {
                    pictureBox4.ImageLocation = "kart\\2.png";
                }

                if (label4.Text == "3")
                {
                    pictureBox4.ImageLocation = "kart\\3.png";
                }


                if (label4.Text == "4")
                {
                    pictureBox4.ImageLocation = "kart\\4.png";
                }
                if (label4.Text == "5")
                {
                    pictureBox4.ImageLocation = "kart\\5.png";
                }
                if (label4.Text == "6")
                {
                    pictureBox4.ImageLocation = "kart\\6.png";
                }
                if (label4.Text == "7")
                {
                    pictureBox4.ImageLocation = "kart\\7.png";
                }

                if (label4.Text == "8")
                {
                    pictureBox4.ImageLocation = "kart\\8.png";
                }

                if (label4.Text == "9")
                {
                    pictureBox4.ImageLocation = "kart\\9.png";
                }

               if (label4.Text == "10")
                {
                    pictureBox4.ImageLocation = dizi[a8];
                }
            }
        


        private void button2_Click(object sender, EventArgs e)
        {
            button3.Enabled = true;
            button2.Enabled = false;
            button1.Enabled = false;
            int a1, a2, toplam;
            sayaç++;

            string[] dizi = new string[5];
            dizi[0] = "kart\\10.png";
            dizi[1] = "kart\\f.jpg";
            dizi[2] = "kart\\p.jpg";
            dizi[3] = "kart\\q.jpg";
            dizi[4] = "kart\\1.png";

            int a8 = rastgele.Next(0, 5);

            a1 = rastgele.Next(1, 11);
            a2 = rastgele.Next(1, 11);
            label5.Text = a1.ToString();
            label6.Text = a2.ToString();
            toplam = a1 + a2;
            label11.Text = toplam.ToString();

            if (Convert.ToInt32(toplam) < 16)
            {
                int a3;
                a3 = rastgele.Next(1, 11);
                label7.Text = a3.ToString();
                toplam = toplam + a3;
                label11.Text = toplam.ToString();
            }
            if (toplam < 16 && toplam < 21)
            {
                int a4;
                a4 = rastgele.Next(1, 11);
                label8.Text = a4.ToString();
                toplam = toplam + a4;
                label11.Text = toplam.ToString();
            }

            int a9 = 0, a10 = 0, a11 = 0,a12=0;
            a9 = Convert.ToInt32(label5.Text);
            a11 = Convert.ToInt32(label6.Text);
            a10 = Convert.ToInt32(label7.Text);
            a12= Convert.ToInt32(label8.Text);
            int b5 = a9 + a10 + a11 +a12;
            if (label5.Text == "1" && b5 <= 10)
            {
                int b6 = b5 + 11;
                label5.Text = "11";
                pictureBox5.ImageLocation = "kart\\1.png";
                label11.Text = b6.ToString() ;

            }


            else if (label5.Text == "1")

            {


                pictureBox5.ImageLocation = "kart\\1.png";
            }

            if (label5.Text == "2")
                {
                    pictureBox5.ImageLocation = "kart\\2.png";
                }

                if (label5.Text == "3")
                {
                    pictureBox5.ImageLocation = "kart\\3.png";
                }


                if (label5.Text == "4")
                {
                    pictureBox5.ImageLocation = "kart\\4.png";
                }
                if (label5.Text == "5")
                {
                    pictureBox5.ImageLocation = "kart\\5.png";
                }
                if (label5.Text == "6")
                {
                    pictureBox5.ImageLocation = "kart\\6.png";
                }
                if (label5.Text == "7")
                {
                    pictureBox5.ImageLocation = "kart\\7.png";
                }

                if (label5.Text == "8")
                {
                    pictureBox5.ImageLocation = "kart\\8.png";
                }

                if (label5.Text == "9")
                {
                    pictureBox5.ImageLocation = "kart\\9.png";
                }

                if (label5.Text == "10")
                {
                    pictureBox5.ImageLocation = dizi[a8];
                }






            if (label6.Text == "1" && b5 <= 10)
            {
                int b6 = b5 + 11;
                label6.Text = "11";
                pictureBox6.ImageLocation = "kart\\1.png";
                label11.Text = b6.ToString();

            }


            else if (label6.Text == "1")

            {


                pictureBox6.ImageLocation = "kart\\1.png";
            }

            if (label6.Text == "2")
                {
                    pictureBox6.ImageLocation = "kart\\2.png";
                }

                if (label6.Text == "3")
                {
                    pictureBox6.ImageLocation = "kart\\3.png";
                }


                if (label6.Text == "4")
                {
                    pictureBox6.ImageLocation = "kart\\4.png";
                }
                if (label6.Text == "5")
                {
                    pictureBox6.ImageLocation = "kart\\5.png";
                }
                if (label6.Text == "6")
                {
                    pictureBox6.ImageLocation = "kart\\6.png";
                }
                if (label6.Text == "7")
                {
                    pictureBox6.ImageLocation = "kart\\7.png";
                }

                if (label6.Text == "8")
                {
                    pictureBox6.ImageLocation = "kart\\8.png";
                }

                if (label6.Text == "9")
                {
                    pictureBox6.ImageLocation = "kart\\9.png";
                }

                if (label6.Text == "10")
                {
                    pictureBox6.ImageLocation = dizi[a8];
                }






            if (label7.Text == "1" && b5 <= 10)
            {
                int b6 = b5 + 11;
                label7.Text = "11";
                pictureBox7.ImageLocation = "kart\\1.png";
                label11.Text = b6.ToString();

            }


            else if (label7.Text == "1")

            {


                pictureBox7.ImageLocation = "kart\\1.png";
            }

            if (label7.Text == "2")
                {
                    pictureBox7.ImageLocation = "kart\\2.png";
                }

                if (label7.Text == "3")
                {
                    pictureBox7.ImageLocation = "kart\\3.png";
                }


                if (label7.Text == "4")
                {
                    pictureBox7.ImageLocation = "kart\\4.png";
                }
                if (label7.Text == "5")
                {
                    pictureBox7.ImageLocation = "kart\\5.png";
                }
                if (label7.Text == "6")
                {
                    pictureBox7.ImageLocation = "kart\\6.png";
                }
                if (label7.Text == "7")
                {
                    pictureBox7.ImageLocation = "kart\\7.png";
                }

                if (label7.Text == "8")
                {
                    pictureBox7.ImageLocation = "kart\\8.png";
                }

                if (label7.Text == "9")
                {
                    pictureBox7.ImageLocation = "kart\\9.png";
                }

                if (label7.Text == "10")
                {
                    pictureBox7.ImageLocation = dizi[a8];
                }







            if (label8.Text == "1" && b5 <= 10)
            {
                int b6 = b5 + 11;
                label8.Text = "11";
                pictureBox8.ImageLocation = "kart\\1.png";
                label11.Text = b6.ToString();

            }


            else if (label8.Text == "1")

            {


                pictureBox8.ImageLocation = "kart\\1.png";
            }

            if (label8.Text == "2")
                {
                    pictureBox8.ImageLocation = "kart\\2.png";
                }

                if (label8.Text == "3")
                {
                    pictureBox8.ImageLocation = "kart\\3.png";
                }


                if (label8.Text == "4")
                {
                    pictureBox8.ImageLocation = "kart\\4.png";
                }
                if (label8.Text == "5")
                {
                    pictureBox8.ImageLocation = "kart\\5.png";
                }
                if (label8.Text == "6")
                {
                    pictureBox8.ImageLocation = "kart\\6.png";
                }
                if (label8.Text == "7")
                {
                    pictureBox8.ImageLocation = "kart\\7.png";
                }

                if (label8.Text == "8")
                {
                    pictureBox8.ImageLocation = "kart\\8.png";
                }

                if (label8.Text == "9")
                {
                    pictureBox8.ImageLocation = "kart\\9.png";
                }

                if (label8.Text == "10")
                {
                    pictureBox8.ImageLocation = dizi[a8];
                }

            }
        






            private void label2_Click(object sender, EventArgs e)
            {

            }

            private void label9_Click(object sender, EventArgs e)
            {

            }

            private void button3_Click(object sender, EventArgs e)
            {
                button1.Enabled = true;
                button2.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = true;
                int sonuçtoplam = 0, pctoplam = 0;

                sonuçtoplam = Convert.ToInt32(label9.Text);
                pctoplam = Convert.ToInt32(label11.Text);

                if (sonuçtoplam == 21 && (pctoplam < 21 || pctoplam > 21))
                {
                    oyuncupuan = oyuncupuan + 10;
                    label16.Text = oyuncupuan.ToString();
                }

            else
            {
                if (( sonuçtoplam > pctoplam || pctoplam > 21) && sonuçtoplam < 21)
                {

                    oyuncupuan = oyuncupuan + 10;
                    label16.Text = oyuncupuan.ToString();
                }

                if (pctoplam == 21 &&( sonuçtoplam < 21 || sonuçtoplam > 21))
                {

                    pcpuan = pcpuan + 10;
                    label19.Text = pcpuan.ToString();

                }
                else
                {

                   
                    if ((pctoplam > sonuçtoplam) && pctoplam < 21)
                    {
                        pcpuan = pcpuan + 10;
                        label19.Text = pcpuan.ToString();
                    }

                    }

                    if (pctoplam < 21 && sonuçtoplam > 21)
                    {
                       pcpuan = pcpuan + 10;
                        label19.Text = pcpuan.ToString();
                    }

                    //if (sonuçtoplam < 21 && pctoplam > 21)
                    //{
                    //    oyuncupuan = oyuncupuan + 10;
                    //    label16.Text = oyuncupuan.ToString();

                    //}

                    if (sonuçtoplam == pctoplam)
                    {
                        label14.Text = "beraberlik";


                    }

                    if (pctoplam > 21 && sonuçtoplam > 21)
                    {
                        label14.Text = "beraberlik";
                        label14.Text = "beraberlik";


                    }

                    if (oyuncupuan == 50)
                    {
                        label14.Text = "birinci oyuncu";
                    }

                    if (pcpuan == 50)
                    {
                        label14.Text = "birinci pc";
                    }

                }

            }
        


        private void button4_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            button1.Enabled = true;
            button3.Enabled=false;
            label14.Text = "";
            int b2 = 0, b3 = 0;
            b2 = Convert.ToInt32(label16.Text);
            b3 = Convert.ToInt32(label19.Text);
            if (b2 >= 50) { 
                
                oyuncupuan = 0;
                label1.Text = "0";
                label2.Text = "0";
                label3.Text = "0";
                label4.Text = "0";
                label5.Text = "0";
                label6.Text = "0";
                label7.Text = "0";
                label8.Text = "0";
                label9.Text = "0";
                label11.Text = "0";
                label16.Text = "0";
                label19.Text = "0";
                pictureBox1.ImageLocation = "kart\\sýrt.png";
                pictureBox2.ImageLocation = "kart\\sýrt.png";
                pictureBox3.ImageLocation = "kart\\sýrt.png";
                pictureBox4.ImageLocation = "kart\\sýrt.png";
                pictureBox5.ImageLocation = "kart\\sýrt.png";
                pictureBox6.ImageLocation = "kart\\sýrt.png";
                pictureBox7.ImageLocation = "kart\\sýrt.png";
                pictureBox8.ImageLocation = "kart\\sýrt.png";
            }
            if (b3 >= 50) { 
                
                pcpuan = 0;
                label1.Text = "0";
                label2.Text = "0";
                label3.Text = "0";
                label4.Text = "0";
                label5.Text = "0";
                label6.Text = "0";
                label7.Text = "0";
                label8.Text = "0";
                label9.Text = "0";
                label11.Text = "0";
                pictureBox1.ImageLocation = "kart\\sýrt.png";
                pictureBox2.ImageLocation = "kart\\sýrt.png";
                pictureBox3.ImageLocation = "kart\\sýrt.png";
                pictureBox4.ImageLocation = "kart\\sýrt.png";
                pictureBox5.ImageLocation = "kart\\sýrt.png";
                pictureBox6.ImageLocation = "kart\\sýrt.png";
                pictureBox7.ImageLocation = "kart\\sýrt.png";
                pictureBox8.ImageLocation = "kart\\sýrt.png";

            }  
            if (Convert.ToInt32(label19.Text) > 50)
            {
                label19.Text = "0";
                label16.Text = "0";
               
            }

            if(Convert.ToInt32(label16.Text) > 50)
            {
                label16.Text = "0";
                label19.Text = "0";

            }
            button3.Enabled = true;
            button4.Enabled = false;
            sayaç = 0;
            label1.Text = "0";
            label2.Text = "0";
            label3.Text = "0";
            label4.Text = "0";
            label5.Text = "0";
            label6.Text = "0";
            label7.Text = "0";
            label8.Text = "0";
            label9.Text = "0";
            label11.Text = "0";
            pictureBox1.ImageLocation = "kart\\sýrt.png";
            pictureBox2.ImageLocation = "kart\\sýrt.png";
            pictureBox3.ImageLocation = "kart\\sýrt.png";
            pictureBox4.ImageLocation = "kart\\sýrt.png";
            pictureBox5.ImageLocation = "kart\\sýrt.png";
            pictureBox6.ImageLocation = "kart\\sýrt.png";
            pictureBox7.ImageLocation = "kart\\sýrt.png";
            pictureBox8.ImageLocation = "kart\\sýrt.png";


        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }
    }
}