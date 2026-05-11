/*******************************************************************************************************************************************************************************
*                                                                         SAKARYA ÜNİVERSİTESİ
*                                                               BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
*                                                                    BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ
*                                                                NESNEYE DAYALI PROGRAMLAMA DERSİ PROJESİ
*                                                                       
*
*
*
*
*
*  ÖDEV NUMARASI:PROJE
*  ÖĞRENCİ ADI:SEMİH ÖZTÜRK
*  ÖĞRENCİ NUMARASI:G221210003
*  DERS GRUBU:A
********************************************************************************************************************************************************************************/
namespace ödevi
{
    public class Class1  
    {
        public static class sekiller
        {
            public class Point
            {
                int x;
                int y;

                public Point()
                {
                    x = 0;
                    y = 0;
                }

                public Point(int X, int Y)
                {
                    x = X;
                    y = Y;

                }

                public int X { get => x; set => x = value; }
                public int Y { get => y; set => y = value; }
            }


            public class Point3d : Point
            {
                int z;

                public Point3d() : base()
                {
                    z = 0;

                }

                public Point3d(int X, int Y, int Z)
                {
                    z = Z;

                }

                public int Z { get => z; set => z = value; }


            }


            public class Daire
            {
                Point md;// merkez noktayı temsil ediyor 
                int rd;// yarıçapı temsil ediyor 

                public Daire()
                {
                    md = new Point();
                    rd = 0;


                }
                public Daire(Point Md, int Rd)
                {
                    md = Md;
                    rd = Rd;


                }

                public int Rd { get => rd; set => rd = value; }
                public Point Md { get => md; set => md = value; }


            }

            public class DikdortgenPrizma
            {
                public Point3d mdp; // dikdörtgen prizmanın merkezi
                public int w; // dikdörtgen prizmanın genişliği
                public int h; // dikdörtgen prizmanın yüksekliği
                public int d; // dikdörtgen prizmanın derinliği

                public DikdortgenPrizma()
                {
                    mdp = new Point3d();
                    w = 0;
                    h = 0;
                    d = 0;
                }

                public DikdortgenPrizma(Point3d Mdp, int W, int H, int D)
                {
                    mdp = Mdp;
                    w = W;
                    h = H;
                    d = D;
                }



                public Point3d Mdp { get => mdp; set => mdp = value; }

                public int W { get => w; set => w = value; }

                public int H { get => h; set => h = value; }

                public int D { get => d; set => d = value; }




            }

            public class Dikdortgen
            {
                // en ve boy kavramını kullanmama sebebim dikdörtgenin nasıl oluşturulacağını belirlemeyi girdiğim değerlere bırakmamdır 
                //örneğin genişlik dersem kısa mı uzun mu kenar olduğunu belirtmemiş olurum yani en de olabilir
                //eğer genişlik yükseklikten büyükse boy değilse en olur .
                Point solUst;
                int genislik;
                int yukseklik;


                public Dikdortgen()
                {

                    solUst = new Point();
                    genislik = 0;
                    yukseklik = 0;


                }

                public Dikdortgen(Point SolUst, int Genislik, int Yukseklik)
                {
                    solUst = SolUst;
                    genislik = Genislik;
                    yukseklik = Yukseklik;


                }

                public Point SolUst { get => solUst; set => solUst = value; }
                public int Genislik { get => genislik; set => genislik = value; }
                public int Yukseklik { get => yukseklik; set => yukseklik = value; }











            }

            public class Kure
            {
                public Point3d mk;//kürenin merkezi 
                public int rk;//kürenin yarıçapı

                public Kure()
                {
                    mk = new Point3d();
                    rk = 0;


                }

                public Kure(Point3d Mk, int Rk)
                {
                    mk = Mk;
                    rk = Rk;
                }

                public Point3d Mk { get => mk; set => mk = value; }
                public int Rk { get => rk; set => rk = value; }








            }
            public class Silindir
            {
                public Point3d ms;//silindirin merkezi 
                public int rs;// silindirin yarıçapı
                public int hs;//yüksekliği




                public Silindir()
                {

                    ms = new Point3d();
                    rs = 0;
                    hs = 0;



                }

                public Silindir(Point3d Ms, int Rs, int Hs)
                {

                    ms = Ms;
                    rs = Rs;
                    hs = Hs;


                }

                public Point3d Ms { get => ms; set => ms = value; }
                public int Rs { get => rs; set => rs = value; }
                public int Hs { get => hs; set => hs = value; }




            }

            public class Yuzey
            {
                Point3d baslangic;
                int genislik;
                int yukseklik;

                // dörtgen bir yüzey tanımlıyor 

                public Yuzey()
                {

                    baslangic = new Point3d();
                    genislik = 0;
                    yukseklik = 0;

                }






                public Yuzey(Point3d Baslangic, int Genislik, int Yukseklik)
                {
                    baslangic = Baslangic;
                    genislik = Genislik;
                    yukseklik = Yukseklik;
                }


                public Point3d Baslangic { get => baslangic; set => baslangic = value; }

                public int Genislik { get => genislik; set => genislik = value; }
                public int Yukseklik { get => yukseklik; set => yukseklik = value; }
            }










        }
    }
}