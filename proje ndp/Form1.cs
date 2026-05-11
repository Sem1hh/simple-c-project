/*******************************************************************************************************************************************************************************
*                                                                         SAKARYA ÜNÝVERSÝTESÝ
*                                                               BÝLGÝSAYAR VE BÝLÝÞÝM BÝLÝMLERÝ FAKÜLTESÝ
*                                                                    BÝLGÝSAYAR MÜHENDÝSLÝÐÝ BÖLÜMÜ
*                                                                NESNEYE DAYALI PROGRAMLAMA DERSÝ PROJESÝ
*                                                                       
*
*
*
*
*
*  ÖDEV NUMARASI:PROJE
*  ÖÐRENCÝ ADI:SEMÝH ÖZTÜRK
*  ÖÐRENCÝ NUMARASI:G221210003
*  DERS GRUBU:A
********************************************************************************************************************************************************************************/
using ödevi;
using static ödevi.Class1.sekiller;
using static ödevi.Class2;

namespace proje_ndp
{


    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                textBox1.Enabled = true;
                textBox2.Enabled = true;
                textBox3.Enabled = true;
                textBox4.Enabled = false;
                textBox5.Enabled = false;
                textBox6.Enabled = false;

                label5.Text = "Yarý Çap";
                label6.Text = "Merkezinin x";
                label7.Text = "Merkezinin y";
                label8.Text = "--";
                label9.Text = "--";
                label10.Text = "--";




            }

            else if (comboBox1.SelectedIndex == 1)
            {
                textBox1.Enabled = true;
                textBox2.Enabled = true;
                textBox3.Enabled = true;
                textBox4.Enabled = true;
                textBox5.Enabled = true;
                textBox6.Enabled = false;

                label5.Text = "Yarý Çap";
                label6.Text = "Yükseklik";
                label7.Text = "Merkezinin x";
                label8.Text = "Merkezin y";
                label9.Text = "Merkezin z";
                label10.Text = "--";
            }

            else if (comboBox1.SelectedIndex == 2)
            {
                textBox1.Enabled = true;
                textBox2.Enabled = true;
                textBox3.Enabled = true;
                textBox4.Enabled = true;
                textBox5.Enabled = true;
                textBox6.Enabled = true;

                label5.Text = "Yükseklik";
                label6.Text = "Derinlik";
                label7.Text = "Geniþlik";
                label8.Text = "Merkezin x";
                label9.Text = "Merkezin y";
                label10.Text = "Merkezin z";

            }
            else if (comboBox1.SelectedIndex == 3)
            {
                textBox1.Enabled = true;
                textBox2.Enabled = true;
                textBox3.Enabled = true;
                textBox4.Enabled = true;
                textBox5.Enabled = false;
                textBox6.Enabled = false;

                label5.Text = "Yarý Çap";
                label6.Text = "Merkezin x";
                label7.Text = "Merkezin y";
                label8.Text = "Merkezin z";
                label9.Text = "--";
                label10.Text = "--";
            }
            else if (comboBox1.SelectedIndex == 4)
            {
                textBox1.Enabled = true;
                textBox2.Enabled = true;
                textBox3.Enabled = true;
                textBox4.Enabled = true;
                textBox5.Enabled = false;
                textBox6.Enabled = false;

                label5.Text = "Uzun Kenar";
                label6.Text = "Kýsa Kenar";
                label7.Text = "Merkezin x";
                label8.Text = "Merkezin y";
                label9.Text = "--";
                label10.Text = "--";


            }
            else if (comboBox1.SelectedIndex == 5)
            {
                textBox1.Enabled = true;
                textBox2.Enabled = true;
                textBox3.Enabled = true;
                textBox4.Enabled = false;
                textBox5.Enabled = false;
                textBox6.Enabled = false;

                label5.Text = "x";
                label6.Text = "y";
                label7.Text = "z";
                label8.Text = "--";
                label9.Text = "--";
                label10.Text = "--";


            }
            else if (comboBox1.SelectedIndex == 6)
            {
                textBox1.Enabled = true;
                textBox2.Enabled = true;
                textBox3.Enabled = true;
                textBox4.Enabled = true;
                textBox5.Enabled = true;
                textBox6.Enabled = false;

                label5.Text = "Kenar 1";
                label6.Text = "Kenar 2";
                label7.Text = "Merkezin x";
                label8.Text = "Merkezin y";
                label9.Text = "Merkezin z";
                label10.Text = "--";


            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == 0)
            {
                textBox8.Enabled = true;
                textBox7.Enabled = true;
                textBox9.Enabled = true;
                textBox10.Enabled = false;
                textBox11.Enabled = false;
                textBox12.Enabled = false;

                label11.Text = "Yarý Çap";
                label14.Text = "Merkezinin x";
                label12.Text = "Merkezinin y";
                label15.Text = "--";
                label13.Text = "--";
                label16.Text = "--";




            }

            else if (comboBox2.SelectedIndex == 1)
            {
                textBox8.Enabled = true;
                textBox7.Enabled = true;
                textBox9.Enabled = true;
                textBox10.Enabled = true;
                textBox11.Enabled = true;
                textBox12.Enabled = false;

                label11.Text = "Yarý Çap";
                label14.Text = "Yükseklik";
                label12.Text = "Merkezinin x";
                label15.Text = "Merkezinin y";
                label13.Text = "Merkezinin x";
                label16.Text = "--";
            }

            else if (comboBox2.SelectedIndex == 2)
            {
                textBox8.Enabled = true;
                textBox7.Enabled = true;
                textBox9.Enabled = true;
                textBox10.Enabled = true;
                textBox11.Enabled = true;
                textBox12.Enabled = true;

                label11.Text = "Yükseklik";
                label14.Text = "Derinlik";
                label12.Text = "Geniþlik";
                label15.Text = "Merkezinin x";
                label13.Text = "Merkezinin y";
                label16.Text = "Merkezinin z";
            }
            else if (comboBox2.SelectedIndex == 3)
            {
                textBox8.Enabled = true;
                textBox7.Enabled = true;
                textBox9.Enabled = true;
                textBox10.Enabled = true;
                textBox11.Enabled = false;
                textBox12.Enabled = false;

                label11.Text = "Yarý Çap";
                label14.Text = "Merkezinin x";
                label12.Text = "Merkezinin y";
                label15.Text = "Merkezinin z";
                label13.Text = "--";
                label16.Text = "--";
            }
            else if (comboBox2.SelectedIndex == 4)
            {
                textBox8.Enabled = true;
                textBox7.Enabled = true;
                textBox9.Enabled = true;
                textBox10.Enabled = false;
                textBox11.Enabled = false;
                textBox12.Enabled = false;

                label11.Text = "Uzun Kenar";
                label14.Text = "Kýsa Kenar";
                label12.Text = "Merkezinin x";
                label15.Text = "Merkezinin y";
                label13.Text = "--";
                label16.Text = "--";


            }
            else if (comboBox2.SelectedIndex == 5)
            {
                textBox8.Enabled = true;
                textBox7.Enabled = true;
                textBox9.Enabled = true;
                textBox10.Enabled = false;
                textBox11.Enabled = false;
                textBox12.Enabled = false;

                label11.Text = "x";
                label14.Text = "y";
                label12.Text = "z";
                label15.Text = "--";
                label13.Text = "--";
                label16.Text = "--";


            }
            else if (comboBox2.SelectedIndex == 6)
            {
                textBox8.Enabled = true;
                textBox7.Enabled = true;
                textBox9.Enabled = true;
                textBox10.Enabled = false;
                textBox11.Enabled = false;
                textBox12.Enabled = false;

                label11.Text = "Kenar 1";
                label14.Text = "Kenar 2";
                label12.Text = "Merkezinin x";
                label15.Text = "Merkezinin y";
                label13.Text = "Merkezinin z";
                label16.Text = "--";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {


            if (comboBox1.SelectedIndex == 0 && comboBox2.SelectedIndex == 0)
            {



                Daire daire1 = new Daire();

                daire1.Md.X = Convert.ToInt32(textBox1.Text);
                daire1.Md.Y = Convert.ToInt32(textBox2.Text);
                daire1.Rd = Convert.ToInt32(textBox3.Text);




                Daire daire2 = new Daire();

                daire2.Md.X = Convert.ToInt32(textBox7.Text);
                daire2.Md.Y = Convert.ToInt32(textBox8.Text);
                daire2.Rd = Convert.ToInt32(textBox9.Text);


                if (Carpýsma.DaireCarpisma(daire1, daire2))


                {

                    label17.Text = "Daireler Carpisti";



                }
                else { label17.Text = "Daireler Carpismadi"; }








            }//Daire daire carpisma

            if (comboBox1.SelectedIndex == 4 && comboBox2.SelectedIndex == 4)
            {



                Dikdortgen dikdortgen1 = new Dikdortgen();

                dikdortgen1.SolUst.X = Convert.ToInt32(textBox3.Text);
                dikdortgen1.SolUst.Y = Convert.ToInt32(textBox4.Text);
                dikdortgen1.Genislik = Convert.ToInt32(textBox1.Text);
                dikdortgen1.Yukseklik = Convert.ToInt32(textBox2.Text);



                Dikdortgen dikdortgen2 = new Dikdortgen();

                dikdortgen2.SolUst.X = Convert.ToInt32(textBox7.Text);
                dikdortgen2.SolUst.Y = Convert.ToInt32(textBox8.Text);
                dikdortgen2.Genislik = Convert.ToInt32(textBox9.Text);
                dikdortgen2.Yukseklik = Convert.ToInt32(textBox10.Text);



                if (Carpýsma.DikdortgenlerCarpisma(dikdortgen1, dikdortgen2))
                {


                    label17.Text = "Dikdortgenler Carpisti";



                }

                else { label17.Text = "Dikdortgenler Carpismadi"; }










            }//dikdörtgen dikdörtgen çarpýþma



            if (comboBox1.SelectedIndex == 0 && comboBox2.SelectedIndex == 5)
            {



                Daire daire1 = new Daire();

                daire1.Md.X = Convert.ToInt32(textBox1.Text);
                daire1.Md.Y = Convert.ToInt32(textBox2.Text);
                daire1.Rd = Convert.ToInt32(textBox3.Text);


                Point3d point2 = new Point3d();

                point2.X = Convert.ToInt32(textBox7.Text);
                point2.Y = Convert.ToInt32(textBox8.Text);
                point2.Z = Convert.ToInt32(textBox9.Text);

                if (Carpýsma.DaireNoktaCarpisma(daire1, point2))
                {


                    label17.Text = "Daire Nokta Carpisti";




                }

                else { label17.Text = "Daire Nokta Carpismadi"; }


            }// daire nokta çarpýþma 


            if (comboBox1.SelectedIndex == 5 && comboBox2.SelectedIndex == 0)
            {



                Point3d point1 = new Point3d();

                point1.X = Convert.ToInt32(textBox1.Text);
                point1.Y = Convert.ToInt32(textBox2.Text);
                point1.Z = Convert.ToInt32(textBox3.Text);


                Daire daire2 = new Daire();

                daire2.Md.X = Convert.ToInt32(textBox7.Text);
                daire2.Md.Y = Convert.ToInt32(textBox8.Text);
                daire2.Rd = Convert.ToInt32(textBox9.Text);


                if (Carpýsma.DaireNoktaCarpisma(daire2, point1))
                {

                    label17.Text = "Daire Nokta Carpisti";


                }
                else { label17.Text = "Daire Nokta Carpismadi"; }




            }//daire nokta carpsma denetimi 



            if (comboBox1.SelectedIndex == 0 && comboBox2.SelectedIndex == 4)
            {

                Daire daire1 = new Daire();

                daire1.Md.X = Convert.ToInt32(textBox1.Text);
                daire1.Md.Y = Convert.ToInt32(textBox2.Text);
                daire1.Rd = Convert.ToInt32(textBox3.Text);


                Dikdortgen dikdortgen2 = new Dikdortgen();

                dikdortgen2.SolUst.X = Convert.ToInt32(textBox7.Text);
                dikdortgen2.SolUst.Y = Convert.ToInt32(textBox8.Text);
                dikdortgen2.Genislik = Convert.ToInt32(textBox9.Text);
                dikdortgen2.Yukseklik = Convert.ToInt32(textBox10.Text);


                if (Carpýsma.DaireDikdortgenCarpisma(daire1, dikdortgen2))
                {

                    label17.Text = "Daire Dikdortgen Carpisti";


                }
                else { label17.Text = "Daire Dikdortgen Carpismadi"; }







            }//daire dikdörtgen carpisma denetimi combo1 daire




            if (comboBox1.SelectedIndex == 4 && comboBox2.SelectedIndex == 0)
            {
                Dikdortgen dikdortgen1 = new Dikdortgen();

                dikdortgen1.SolUst.X = Convert.ToInt32(textBox1.Text);
                dikdortgen1.SolUst.Y = Convert.ToInt32(textBox2.Text);
                dikdortgen1.Genislik = Convert.ToInt32(textBox3.Text);
                dikdortgen1.Yukseklik = Convert.ToInt32(textBox4.Text);


                Daire daire2 = new Daire();

                daire2.Md.X = Convert.ToInt32(textBox7.Text);
                daire2.Md.Y = Convert.ToInt32(textBox8.Text);
                daire2.Rd = Convert.ToInt32(textBox9.Text);


                if (Carpýsma.DaireDikdortgenCarpisma(daire2, dikdortgen1))
                {
                    label17.Text = "Daire Dikdortgen Carpisti";




                }
                else { label17.Text = "Daire Dikdortgen Carpismadi"; }





            }//daire dikdörtgen çarpýþma denetimi combo1 dikdörtgen



            if (comboBox1.SelectedIndex == 4 && comboBox2.SelectedIndex == 5)
            {

                Dikdortgen dikdortgen1 = new Dikdortgen();

                dikdortgen1.SolUst.X = Convert.ToInt32(textBox1.Text);
                dikdortgen1.SolUst.Y = Convert.ToInt32(textBox2.Text);
                dikdortgen1.Genislik = Convert.ToInt32(textBox3.Text);
                dikdortgen1.Yukseklik = Convert.ToInt32(textBox4.Text);

                Point3d point2 = new Point3d();

                point2.X = Convert.ToInt32(textBox7.Text);
                point2.Y = Convert.ToInt32(textBox8.Text);
                point2.Z = Convert.ToInt32(textBox9.Text);


                if (Carpýsma.DikdortgenNoktaCarpisma(dikdortgen1, point2))
                {

                    label17.Text = "Dikdortgen Nokta Carpisti";


                }
                else { label17.Text = "Dikdortgen Nokta Carpismadi"; }





            }//dikdörtgen nokta çarpýþma denetimi combo 1 dikdörtgen


            if (comboBox1.SelectedIndex == 5 && comboBox2.SelectedIndex == 4)
            {

                Point3d point1 = new Point3d();

                point1.X = Convert.ToInt32(textBox1.Text);
                point1.Y = Convert.ToInt32(textBox2.Text);
                point1.Z = Convert.ToInt32(textBox3.Text);

                Dikdortgen dikdortgen2 = new Dikdortgen();

                dikdortgen2.SolUst.X = Convert.ToInt32(textBox7.Text);
                dikdortgen2.SolUst.Y = Convert.ToInt32(textBox8.Text);
                dikdortgen2.Genislik = Convert.ToInt32(textBox9.Text);
                dikdortgen2.Yukseklik = Convert.ToInt32(textBox10.Text);


                if (Carpýsma.DikdortgenNoktaCarpisma(dikdortgen2, point1))
                {

                    label17.Text = "Dikdortgen Nokta Carpisti";



                }
                else { label17.Text = "Dikdortgen Nokta Carpismadi"; }






            }//dikdörtgen nokta çarpýþma denetimi combo 1 nokta




            if (comboBox1.SelectedIndex == 3 && comboBox2.SelectedIndex == 5)
            {



                Kure kure1 = new Kure();

                kure1.Mk.X = Convert.ToInt32(textBox1.Text);
                kure1.Mk.Y = Convert.ToInt32(textBox2.Text);
                kure1.Mk.Z = Convert.ToInt32(textBox3.Text);
                kure1.Rk = Convert.ToInt32(textBox4.Text);

                Point3d point2 = new Point3d();

                point2.X = Convert.ToInt32(textBox7.Text);
                point2.Y = Convert.ToInt32(textBox8.Text);
                point2.Z = Convert.ToInt32(textBox9.Text);

                if (Carpýsma.NoktaKureCarpisma(point2, kure1))
                {

                    label17.Text = "Nokta Kure Carpisti";


                }

                else { label17.Text = "Nokta Kure Carpismadi"; }








            }//kure nokta çarpýþmasý combo1 kure 

            if (comboBox1.SelectedIndex == 5 && comboBox2.SelectedIndex == 3)
            {


                Point3d point1 = new Point3d();

                point1.X = Convert.ToInt32(textBox1.Text);
                point1.Y = Convert.ToInt32(textBox2.Text);
                point1.Z = Convert.ToInt32(textBox3.Text);

                Kure kure2 = new Kure();

                kure2.Mk.X = Convert.ToInt32(textBox7.Text);
                kure2.Mk.Y = Convert.ToInt32(textBox8.Text);
                kure2.Mk.Z = Convert.ToInt32(textBox9.Text);
                kure2.Rk = Convert.ToInt32(textBox10.Text);



                if (Carpýsma.NoktaKureCarpisma(point1, kure2))
                {

                    label17.Text = "Nokta Kure Carpisti";


                }
                else { label17.Text = "Nokta Kure Carpismadi"; }





            }//Kure nokta carpismasi combo1 point


            if (comboBox1.SelectedIndex == 5 && comboBox2.SelectedIndex == 1 )
            {
                Point3d point1 = new Point3d();

                point1.X = Convert.ToInt32(textBox1.Text);
                point1.Y = Convert.ToInt32(textBox2.Text);
                point1.Z = Convert.ToInt32(textBox3.Text);

                Silindir silindir2 = new Silindir();

                silindir2.Ms.X = Convert.ToInt32(textBox7.Text);
                silindir2.Ms.Y = Convert.ToInt32(textBox8.Text);
                silindir2.Ms.Z = Convert.ToInt32(textBox9.Text);
                silindir2.Rs = Convert.ToInt32(textBox10.Text);
                silindir2.Hs = Convert.ToInt32(textBox11.Text);

                if (Carpýsma.SilindirNoktaCarpisma(silindir2, point1))
                {

                    label17.Text = "Silindir Nokta Carpisti";




                }
                else { label17.Text = "Silindir Nokta Carpismadi"; }


            }// silindir nokta çarpýþmasý combo1 nokta

            if (comboBox1.SelectedIndex == 1 && comboBox2.SelectedIndex == 5)
            {



                Silindir silindir1 = new Silindir();

                silindir1.Ms.X = Convert.ToInt32(textBox1.Text);
                silindir1.Ms.Y = Convert.ToInt32(textBox2.Text);
                silindir1.Ms.Z = Convert.ToInt32(textBox3.Text);
                silindir1.Rs = Convert.ToInt32(textBox4.Text);
                silindir1.Hs = Convert.ToInt32(textBox5.Text);


                Point3d point2 = new Point3d();

                point2.X = Convert.ToInt32(textBox7.Text);
                point2.Y = Convert.ToInt32(textBox8.Text);
                point2.Z = Convert.ToInt32(textBox9.Text);

                if (Carpýsma.SilindirNoktaCarpisma(silindir1, point2))
                {
                    label17.Text = "Silindir Nokta Carpisti";
                }


                else { label17.Text = "Silindir Nokta Carpismadi"; }


            }//silindir nokta çarpýmý combo1 silindir



            if (comboBox1.SelectedIndex == 1 && comboBox2.SelectedIndex == 1)
            {
                Silindir silindir1 = new Silindir();
                silindir1.Ms.X = Convert.ToInt32(textBox1.Text);
                silindir1.Ms.Y = Convert.ToInt32(textBox2.Text);
                silindir1.Ms.Z = Convert.ToInt32(textBox3.Text);
                silindir1.Rs = Convert.ToInt32(textBox4.Text);
                silindir1.Hs = Convert.ToInt32(textBox5.Text);

                Silindir silindir2 = new Silindir();
                silindir2.Ms.X = Convert.ToInt32(textBox7.Text);
                silindir2.Ms.Y = Convert.ToInt32(textBox8.Text);
                silindir2.Ms.Z = Convert.ToInt32(textBox9.Text);
                silindir2.Rs = Convert.ToInt32(textBox10.Text);
                silindir2.Hs = Convert.ToInt32(textBox11.Text);


                if (Carpýsma.SilindirCarpisma(silindir1, silindir2))
                {

                    label17.Text = "Silindirler Carpisti";


                }
                else { label17.Text = "Silindirler Carpismadi"; }


            }


            if (comboBox1.SelectedIndex == 3 && comboBox2.SelectedIndex == 3)
            {
                Kure kure1 = new Kure();

                kure1.Mk.X = Convert.ToInt32(textBox1.Text);
                kure1.Mk.Y = Convert.ToInt32(textBox2.Text);
                kure1.Mk.Z = Convert.ToInt32(textBox3.Text);
                kure1.Rk = Convert.ToInt32(textBox4.Text);




                Kure kure2 = new Kure();

                kure2.Mk.X = Convert.ToInt32(textBox7.Text);
                kure2.Mk.Y = Convert.ToInt32(textBox8.Text);
                kure2.Mk.Z = Convert.ToInt32(textBox9.Text);
                kure2.Rk = Convert.ToInt32(textBox10.Text);



                if (Carpýsma.KureCarpisma(kure1, kure2))
                {
                    label17.Text = "Kureler Carpisti";
                }
                else { label17.Text = "Kureler Carpisti"; }


            }

            if (comboBox1.SelectedIndex == 3 && comboBox2.SelectedIndex == 1)
            {

                Kure kure1 = new Kure();

                kure1.Mk.X = Convert.ToInt32(textBox1.Text);
                kure1.Mk.Y = Convert.ToInt32(textBox2.Text);
                kure1.Mk.Z = Convert.ToInt32(textBox3.Text);
                kure1.Rk = Convert.ToInt32(textBox4.Text);

                Silindir silindir2 = new Silindir();
                silindir2.Ms.X = Convert.ToInt32(textBox7.Text);
                silindir2.Ms.Y = Convert.ToInt32(textBox8.Text);
                silindir2.Ms.Z = Convert.ToInt32(textBox9.Text);
                silindir2.Rs = Convert.ToInt32(textBox10.Text);
                silindir2.Hs = Convert.ToInt32(textBox11.Text);

                if (Carpýsma.KureSilindirCarpisma(kure1, silindir2))
                {

                    label17.Text = "Kure Silindir Carpisti";


                }
                else { label17.Text = "Kure Silindir Carpismadi"; }


            }


            if (comboBox1.SelectedIndex == 1 && comboBox2.SelectedIndex == 3)
            {
                Silindir silindir1 = new Silindir();

                silindir1.Ms.X = Convert.ToInt32(textBox1.Text);
                silindir1.Ms.Y = Convert.ToInt32(textBox2.Text);
                silindir1.Ms.Z = Convert.ToInt32(textBox3.Text);
                silindir1.Rs = Convert.ToInt32(textBox4.Text);
                silindir1.Hs = Convert.ToInt32(textBox5.Text);



                Kure kure2 = new Kure();

                kure2.Mk.X = Convert.ToInt32(textBox7.Text);
                kure2.Mk.Y = Convert.ToInt32(textBox8.Text);
                kure2.Mk.Z = Convert.ToInt32(textBox9.Text);
                kure2.Rk = Convert.ToInt32(textBox10.Text);


                if (Carpýsma.KureSilindirCarpisma(kure2, silindir1))
                {

                    label17.Text = "Kure Silindir Carpisti";


                }
                else { label17.Text = "Kure Silindir Carpismadi"; }




            }


            if (comboBox1.SelectedIndex == 2 && comboBox2.SelectedIndex == 5)
            {
                DikdortgenPrizma prizma1 = new DikdortgenPrizma();


                prizma1.Mdp.X = Convert.ToInt32(textBox1.Text);
                prizma1.Mdp.Y = Convert.ToInt32(textBox2.Text);
                prizma1.Mdp.Z = Convert.ToInt32(textBox3.Text);
                prizma1.W = Convert.ToInt32(textBox4.Text);
                prizma1.H = Convert.ToInt32(textBox5.Text);
                prizma1.D = Convert.ToInt32(textBox6.Text);

                Point3d point2 = new Point3d();

                point2.X = Convert.ToInt32(textBox7.Text);
                point2.Y = Convert.ToInt32(textBox8.Text);
                point2.Z = Convert.ToInt32(textBox9.Text);

                if (Carpýsma.NoktaDikdortgenPrizmaCarpisma(point2, prizma1))
                {

                    label17.Text = "Nokta Prizma Carpisti";



                }
                else { label17.Text = "Nokta Prizma Carpismadi"; }



            }



            if (comboBox1.SelectedIndex == 5 && comboBox2.SelectedIndex == 2)
            {


                Point3d point1 = new Point3d();

                point1.X = Convert.ToInt32(textBox1.Text);
                point1.Y = Convert.ToInt32(textBox2.Text);
                point1.Z = Convert.ToInt32(textBox3.Text);


                DikdortgenPrizma prizma2 = new DikdortgenPrizma();


                prizma2.Mdp.X = Convert.ToInt32(textBox7.Text);
                prizma2.Mdp.Y = Convert.ToInt32(textBox8.Text);
                prizma2.Mdp.Z = Convert.ToInt32(textBox9.Text);
                prizma2.W = Convert.ToInt32(textBox10.Text);
                prizma2.H = Convert.ToInt32(textBox11.Text);
                prizma2.D = Convert.ToInt32(textBox12.Text);




                if (Carpýsma.NoktaDikdortgenPrizmaCarpisma(point1, prizma2))
                {

                    label17.Text = "Nokta Prizma Carpisti";


                }
                else { label17.Text = "Nokta Prizma Carpismadi"; };

            }


            if (comboBox1.SelectedIndex == 2 && comboBox2.SelectedIndex == 2)
            {

                DikdortgenPrizma prizma2 = new DikdortgenPrizma();


                prizma2.Mdp.X = Convert.ToInt32(textBox7.Text);
                prizma2.Mdp.Y = Convert.ToInt32(textBox8.Text);
                prizma2.Mdp.Z = Convert.ToInt32(textBox9.Text);
                prizma2.W = Convert.ToInt32(textBox10.Text);
                prizma2.H = Convert.ToInt32(textBox11.Text);
                prizma2.D = Convert.ToInt32(textBox12.Text);

                DikdortgenPrizma prizma1 = new DikdortgenPrizma();


                prizma1.Mdp.X = Convert.ToInt32(textBox1.Text);
                prizma1.Mdp.Y = Convert.ToInt32(textBox2.Text);
                prizma1.Mdp.Z = Convert.ToInt32(textBox3.Text);
                prizma1.W = Convert.ToInt32(textBox4.Text);
                prizma1.H = Convert.ToInt32(textBox5.Text);
                prizma1.D = Convert.ToInt32(textBox6.Text);

                if (Carpýsma.PrizmaCarpisma(prizma1, prizma2))
                {
                    label17.Text = "Prizmalar Carpisti";
                }
                else { label17.Text = "Prizmalar Carpismadi"; }


            }

            if (comboBox1.SelectedIndex == 3 && comboBox2.SelectedIndex == 6)
            {

                Kure kure1 = new Kure();

                kure1.Mk.X = Convert.ToInt32(textBox1.Text);
                kure1.Mk.Y = Convert.ToInt32(textBox2.Text);
                kure1.Mk.Z = Convert.ToInt32(textBox3.Text);
                kure1.Rk = Convert.ToInt32(textBox4.Text);

                Yuzey yuzey2 = new Yuzey();

                yuzey2.Baslangic.X = Convert.ToInt32(textBox7.Text);
                yuzey2.Baslangic.Y = Convert.ToInt32(textBox8.Text);
                yuzey2.Baslangic.Z = Convert.ToInt32(textBox9.Text);
                yuzey2.Genislik = Convert.ToInt32(textBox10.Text);
                yuzey2.Yukseklik = Convert.ToInt32(textBox11.Text);


                if (Carpýsma.KureYuzeyCarpisma(kure1, yuzey2))
                {

                    label17.Text = "Kure Yuzey Carpisti";

                }
                else { label17.Text = "Kure Yuzey Carpismadi"; }



            }


            if (comboBox1.SelectedIndex == 6 && comboBox2.SelectedIndex == 3)
            {

                Yuzey yuzey1 = new Yuzey();

                yuzey1.Baslangic.X = Convert.ToInt32(textBox1.Text);
                yuzey1.Baslangic.Y = Convert.ToInt32(textBox2.Text);
                yuzey1.Baslangic.Z = Convert.ToInt32(textBox3.Text);
                yuzey1.Genislik = Convert.ToInt32(textBox4.Text);
                yuzey1.Yukseklik = Convert.ToInt32(textBox5.Text);

                Kure kure2 = new Kure();

                kure2.Mk.X = Convert.ToInt32(textBox7.Text);
                kure2.Mk.Y = Convert.ToInt32(textBox8.Text);
                kure2.Mk.Z = Convert.ToInt32(textBox9.Text);
                kure2.Rk = Convert.ToInt32(textBox10.Text);

                if (Carpýsma.KureYuzeyCarpisma(kure2, yuzey1))
                {
                    label17.Text = "Kure Yuzey Carpisti";
                }
                else { label17.Text = "Kure Yuzey Carpismadi"; }



            }


            if (comboBox1.SelectedIndex == 6 && comboBox2.SelectedIndex == 1)
            {

                Yuzey yuzey1 = new Yuzey();

                yuzey1.Baslangic.X = Convert.ToInt32(textBox1.Text);
                yuzey1.Baslangic.Y = Convert.ToInt32(textBox2.Text);
                yuzey1.Baslangic.Z = Convert.ToInt32(textBox3.Text);
                yuzey1.Genislik = Convert.ToInt32(textBox4.Text);
                yuzey1.Yukseklik = Convert.ToInt32(textBox5.Text);



                Silindir silindir2 = new Silindir();
                silindir2.Ms.X = Convert.ToInt32(textBox7.Text);
                silindir2.Ms.Y = Convert.ToInt32(textBox8.Text);
                silindir2.Ms.Z = Convert.ToInt32(textBox9.Text);
                silindir2.Rs = Convert.ToInt32(textBox10.Text);
                silindir2.Hs = Convert.ToInt32(textBox11.Text);


                if (Carpýsma.SilindirYuzeyCarpisma(silindir2, yuzey1))
                {

                    label17.Text = "Silindir Yuzey Carpisti";

                }
                else { label17.Text = "Silindir Yuzey Carpismadi"; }





            }




            if (comboBox1.SelectedIndex == 1 && comboBox2.SelectedIndex == 6)
            {


                Silindir silindir1 = new Silindir();

                silindir1.Ms.X = Convert.ToInt32(textBox1.Text);
                silindir1.Ms.Y = Convert.ToInt32(textBox2.Text);
                silindir1.Ms.Z = Convert.ToInt32(textBox3.Text);
                silindir1.Rs = Convert.ToInt32(textBox4.Text);
                silindir1.Hs = Convert.ToInt32(textBox5.Text);


                Yuzey yuzey2 = new Yuzey();

                yuzey2.Baslangic.X = Convert.ToInt32(textBox7.Text);
                yuzey2.Baslangic.Y = Convert.ToInt32(textBox8.Text);
                yuzey2.Baslangic.Z = Convert.ToInt32(textBox9.Text);
                yuzey2.Genislik = Convert.ToInt32(textBox10.Text);
                yuzey2.Yukseklik = Convert.ToInt32(textBox11.Text);


                if (Carpýsma.SilindirYuzeyCarpisma(silindir1, yuzey2))
                {

                    label17.Text = "Silindir Yuzey Carpisti";

                }
                else { label17.Text = "Silindir Yuzey Carpismadi"; }



            }


            if (comboBox1.SelectedIndex == 6 && comboBox2.SelectedIndex == 2)
            {
                Yuzey yuzey1 = new Yuzey();

                yuzey1.Baslangic.X = Convert.ToInt32(textBox1.Text);
                yuzey1.Baslangic.Y = Convert.ToInt32(textBox2.Text);
                yuzey1.Baslangic.Z = Convert.ToInt32(textBox3.Text);
                yuzey1.Genislik = Convert.ToInt32(textBox4.Text);
                yuzey1.Yukseklik = Convert.ToInt32(textBox5.Text);

                DikdortgenPrizma prizma2 = new DikdortgenPrizma();


                prizma2.Mdp.X = Convert.ToInt32(textBox7.Text);
                prizma2.Mdp.Y = Convert.ToInt32(textBox8.Text);
                prizma2.Mdp.Z = Convert.ToInt32(textBox9.Text);
                prizma2.W = Convert.ToInt32(textBox10.Text);
                prizma2.H = Convert.ToInt32(textBox11.Text);
                prizma2.D = Convert.ToInt32(textBox12.Text);

                if (Carpýsma.DikdortgenPrizmaYuzeyCarpisma(prizma2, yuzey1))
                {
                    label17.Text = "Prizma Yuzey Carpisti";

                }
                else { label17.Text = "Prizma Yuzey Carpismadi"; }


            }

            if (comboBox1.SelectedIndex == 6 && comboBox2.SelectedIndex == 2)
            {

                Yuzey yuzey2 = new Yuzey();

                yuzey2.Baslangic.X = Convert.ToInt32(textBox7.Text);
                yuzey2.Baslangic.Y = Convert.ToInt32(textBox8.Text);
                yuzey2.Baslangic.Z = Convert.ToInt32(textBox9.Text);
                yuzey2.Genislik = Convert.ToInt32(textBox10.Text);
                yuzey2.Yukseklik = Convert.ToInt32(textBox11.Text);

                DikdortgenPrizma prizma1 = new DikdortgenPrizma();


                prizma1.Mdp.X = Convert.ToInt32(textBox1.Text);
                prizma1.Mdp.Y = Convert.ToInt32(textBox2.Text);
                prizma1.Mdp.Z = Convert.ToInt32(textBox3.Text);
                prizma1.W = Convert.ToInt32(textBox4.Text);
                prizma1.H = Convert.ToInt32(textBox5.Text);
                prizma1.D = Convert.ToInt32(textBox6.Text);




                if (Carpýsma.DikdortgenPrizmaYuzeyCarpisma(prizma1, yuzey2))
                {
                    label17.Text = "Prizma Yuzey Carpisti";

                }
                else { label17.Text = "Prizma Yuzey Carpismadi"; }







            }



            if (comboBox1.SelectedIndex == 2 && comboBox2.SelectedIndex == 3)
            {
                DikdortgenPrizma prizma1 = new DikdortgenPrizma();


                prizma1.Mdp.X = Convert.ToInt32(textBox1.Text);
                prizma1.Mdp.Y = Convert.ToInt32(textBox2.Text);
                prizma1.Mdp.Z = Convert.ToInt32(textBox3.Text);
                prizma1.W = Convert.ToInt32(textBox4.Text);
                prizma1.H = Convert.ToInt32(textBox5.Text);
                prizma1.D = Convert.ToInt32(textBox6.Text);

                Kure kure2 = new Kure();

                kure2.Mk.X = Convert.ToInt32(textBox7.Text);
                kure2.Mk.Y = Convert.ToInt32(textBox8.Text);
                kure2.Mk.Z = Convert.ToInt32(textBox9.Text);
                kure2.Rk = Convert.ToInt32(textBox10.Text);

                if (Carpýsma.KureDikdortgenPrizmaCarpisma(kure2, prizma1))
                {

                    label17.Text = "Kure Prizma Carpisti";
                }
                else { label17.Text = "Kure Prizma Carpismadi"; }





            }

            if (comboBox1.SelectedIndex == 2 && comboBox2.SelectedIndex == 3)
            {

                DikdortgenPrizma prizma2 = new DikdortgenPrizma();


                prizma2.Mdp.X = Convert.ToInt32(textBox7.Text);
                prizma2.Mdp.Y = Convert.ToInt32(textBox8.Text);
                prizma2.Mdp.Z = Convert.ToInt32(textBox9.Text);
                prizma2.W = Convert.ToInt32(textBox10.Text);
                prizma2.H = Convert.ToInt32(textBox11.Text);
                prizma2.D = Convert.ToInt32(textBox12.Text);



                Kure kure1 = new Kure();

                kure1.Mk.X = Convert.ToInt32(textBox1.Text);
                kure1.Mk.Y = Convert.ToInt32(textBox2.Text);
                kure1.Mk.Z = Convert.ToInt32(textBox3.Text);
                kure1.Rk = Convert.ToInt32(textBox4.Text);



                if (Carpýsma.KureDikdortgenPrizmaCarpisma(kure1, prizma2))
                {

                    label17.Text = "Kure Prizma Carpisti";
                }
                else { label17.Text = "Kure Prizma Carpismadi"; }


            }








}   }   }         