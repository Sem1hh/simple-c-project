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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ödevi.Class1.sekiller;

namespace ödevi
{
    public class Class2 
    {
        public static class Carpısma
        {



            //Daire çarpışması




            public static bool DaireCarpisma(Daire daire1, Daire daire2)
            {
                // Dairelerin merkez noktalarının koordinatlarını aldım
                int x1 = daire1.Md.X;
                int y1 = daire1.Md.Y;
                int x2 = daire2.Md.X;
                int y2 = daire2.Md.Y;

                // Dairelerin yarıçaplarını aldım
                int r1 = daire1.Rd;
                int r2 = daire2.Rd;

                // Dairelerin merkez noktaları arasındaki mesafeyi hesapladım
                int mesafe = (int)Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));

                // Eğer iki dairenin merkez noktaları arasındaki mesafe, iki dairenin yarıçaplarının toplamından küçük veya eşitse, daireler çarpışmıştır
                if (mesafe <= r1 + r2)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }



            //Dikdörtgen çarpışması 



            public static bool DikdortgenlerCarpisma(Dikdortgen dikdortgen1, Dikdortgen dikdortgen2)
            {
                int dikdortgen1MerkezX = dikdortgen1.SolUst.X + dikdortgen1.Genislik / 2;
                int dikdortgen1MerkezY = dikdortgen1.SolUst.Y + dikdortgen1.Yukseklik / 2;
                int dikdortgen2MerkezX = dikdortgen2.SolUst.X + dikdortgen2.Genislik / 2;
                int dikdortgen2MerkezY = dikdortgen2.SolUst.Y + dikdortgen2.Yukseklik / 2;
                int dikdortgen1YariGenislik = dikdortgen1.Genislik / 2;
                int dikdortgen1YariYukseklik = dikdortgen1.Yukseklik / 2;
                int dikdortgen2YariGenislik = dikdortgen2.Genislik / 2;
                int dikdortgen2YariYukseklik = dikdortgen2.Yukseklik / 2;

                int mesafeX = Math.Abs(dikdortgen1MerkezX - dikdortgen2MerkezX);
                int mesafeY = Math.Abs(dikdortgen1MerkezY - dikdortgen2MerkezY);

                if (mesafeX <= (dikdortgen1YariGenislik + dikdortgen2YariGenislik) && mesafeY <= (dikdortgen1YariYukseklik + dikdortgen2YariYukseklik))
                {
                    return true;
                }
                else
                {
                    return false;
                }


            }




            public static bool DaireNoktaCarpisma(Daire daire, Point3d nokta)
            {
                int mesafeX = nokta.X - daire.Md.X;
                int mesafeY = nokta.Y - daire.Md.Y;
                int mesafe = (int)Math.Sqrt(Math.Pow(mesafeX, 2) + Math.Pow(mesafeY, 2));
                // int i kare kökten  çıkarken tam sayı çıksın diye koyduk
                return mesafe <= daire.Rd; // burada return ettiği değer eğer 1 ise if in içine yazıldığında true döndürecek 
                                           // ve ben bu fonksyionları kullandığımda cevap almak istiyorsam bunları if içine yazmalıyım 
            }










            public static bool DaireDikdortgenCarpisma(Daire daire, Dikdortgen dikdortgen)
            {
                // Dikdörtgenin sol üst noktasının koordinatları
                int dikdortgenx = dikdortgen.SolUst.X;
                int dikdortgeny = dikdortgen.SolUst.Y;

                // Dairenin merkez noktasının koordinatları
                int daireX = daire.Md.X;
                int daireY = daire.Md.Y;


                // Dairenin merkez noktası ve dikdörtgenin sol üst köşesi arasındaki mesafe
                int uzaklikX = Math.Abs(daireX - dikdortgenx - dikdortgen.Genislik / 2);
                int uzaklikY = Math.Abs(daireY - dikdortgeny - dikdortgen.Yukseklik / 2);

                // Dikdörtgenin yarı çapları
                int dikdortgenCapX = dikdortgen.Genislik / 2;
                int dikdortgenCapY = dikdortgen.Yukseklik / 2;

                // Dairenin yarıçapı
                int daireYaricap = daire.Rd;

                // Daire ve dikdörtgen arasındaki mesafe
                int uzaklikKare = (uzaklikX - dikdortgenCapX) * (uzaklikX - dikdortgenCapX) + (uzaklikY - dikdortgenCapY) * (uzaklikY - dikdortgenCapY);
                int yaricapKare = daireYaricap * daireYaricap;

                // Çarpışma kontrolü
                return (uzaklikKare <= yaricapKare);
            }





            public static bool DikdortgenNoktaCarpisma(Dikdortgen dikdortgen, Point3d nokta)
            {
                // Dikdörtgenin köşe noktalarını hesaplayalım
                Point sagAlt = new Point(dikdortgen.SolUst.X + dikdortgen.Genislik, dikdortgen.SolUst.Y + dikdortgen.Yukseklik);
                Point sagUst = new Point(sagAlt.X, dikdortgen.SolUst.Y);
                Point solAlt = new Point(dikdortgen.SolUst.X, sagAlt.Y);

                // Eğer nokta dikdörtgenin içinde ise çarpışma vardır
                if (nokta.X >= dikdortgen.SolUst.X && nokta.X <= sagAlt.X && nokta.Y >= dikdortgen.SolUst.Y && nokta.Y <= sagAlt.Y)
                {
                    return true;
                }
                // Eğer nokta dikdörtgenin köşelerinden birine eşit ise de çarpışma vardır
                else if (nokta == dikdortgen.SolUst || nokta == sagAlt || nokta == sagUst || nokta == solAlt)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }







            public static bool NoktaKureCarpisma(Point3d nokta, Kure kure)
            {
                // Kürenin merkez noktasının 2D koordinatları
                int xMk = kure.Mk.X;
                int yMk = kure.Mk.Y;

                // Noktanın 2D koordinatları
                int xNokta = nokta.X;
                int yNokta = nokta.Y;

                // Noktanın kürenin içinde mi yoksa dışında mı olduğunu kontrol ediyoruz.
                // Eğer noktanın küreden uzaklığı kürenin yarıçapından küçükse, nokta kürenin içindedir.
                int uzaklikKare = (xNokta - xMk) * (xNokta - xMk) + (yNokta - yMk) * (yNokta - yMk);
                int rKureKare = kure.Rk * kure.Rk;
                if (uzaklikKare <= rKureKare)
                {
                    return true; // çarpışma var
                }
                else
                {
                    return false; // çarpışma yok
                }
            }





            public static bool SilindirNoktaCarpisma(Silindir silindir, Point3d nokta)
            {
                // Silindirin merkez noktası ile nokta arasındaki mesafeyi hesapla
                int mesafe = (int)Math.Sqrt(Math.Pow(silindir.Ms.X - nokta.X, 2) + Math.Pow(silindir.Ms.Y - nokta.Y, 2) + Math.Pow(silindir.Ms.Z - nokta.Z, 2));

                // Eğer mesafe, silindirin yarıçapından küçük veya eşitse, nokta silindirin içinde eşitse yüzeyinde
                if (mesafe <= silindir.Rs)
                {
                    return true; // Çarpışma var
                }
                else
                {
                    return false; // Çarpışma yok
                }
            }



            public static bool SilindirCarpisma(Silindir s1, Silindir s2)
            {
                // İki silindirin merkez noktaları arasındaki mesafeyi hesapla
                int mesafe = (int)Math.Sqrt(Math.Pow(s1.Ms.X - s2.Ms.X, 2) + Math.Pow(s1.Ms.Y - s2.Ms.Y, 2) + Math.Pow(s1.Ms.Z - s2.Ms.Z, 2));

                // İki silindirin yarıçaplarının toplamını hesapla
                int rtoplam = s1.Rs + s2.Rs;

                // Eğer iki silindirin arasındaki mesafe, yarıçapların toplamından küçük veya eşitse, çarpışma vardır
                if (mesafe <= rtoplam)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }












            public static bool KureCarpisma(Kure k1, Kure k2)
            {
                int x1 = k1.Mk.X, y1 = k1.Mk.Y, z1 = k1.Mk.Z, r1 = k1.Rk;
                int x2 = k2.Mk.X, y2 = k2.Mk.Y, z2 = k2.Mk.Z, r2 = k2.Rk;

                int dx = x2 - x1;
                int dy = y2 - y1;
                int dz = z2 - z1;
                int mesafe = (int)Math.Sqrt(dx * dx + dy * dy + dz * dz);

                if (mesafe < r1 + r2)
                    return true;
                else
                    return false;
            }






            public static bool KureSilindirCarpisma(Kure kure, Silindir silindir)
            {

                Point3d pa = new Point3d(kure.Mk.X, kure.Mk.Y, kure.Mk.Z);//kure merkez
                Point3d pb = new Point3d(silindir.Ms.X, silindir.Ms.Y, silindir.Ms.Z);// silindir merkez 

                // Kürenin merkezi ile silindirin merkezi arasındaki uzaklık
                int d = (int)Math.Sqrt(Math.Pow((pa.X - pb.X), 2) + Math.Pow((pa.Y - pb.Y), 2) + Math.Pow((pa.Z - pb.Z), 2));

                // Kürenin yarıçapı ve silindirin yarıçapı toplamından küçükse çarpışma olur
                if ((kure.Rk + silindir.Rs) > d)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }





            public static bool NoktaDikdortgenPrizmaCarpisma(Point3d nokta, DikdortgenPrizma prizma)
            {
                // eşitlik alınmaz çünkü eşitlik söz konusu olursa yüzeyde olur nokta 
                // Noktanın dikdörtgen prizmanın sınırları içinde kalıp kalmadığını kontrol etmek için x, y ve z koordinatlarındaki değerleri kontrol ediyoruz.
                if (nokta.X < prizma.mdp.X - prizma.w / 2 || nokta.X > prizma.mdp.X + prizma.w / 2)
                {

                    return false;


                }


                else if (nokta.Y < prizma.mdp.Y - prizma.h / 2 || nokta.Y > prizma.mdp.Y + prizma.h / 2)

                {



                    return false;
                }


                else if (nokta.Z < prizma.mdp.Z - prizma.d / 2 || nokta.Z > prizma.mdp.Z + prizma.d / 2)
                {

                    return false;


                }

                else
                {

                    return true; // Eğer nokta sınırların içindeyse, dikdörtgen prizmayla çarpışıyor demektir.

                }





            }



            public static bool PrizmaCarpisma(DikdortgenPrizma prizma1, DikdortgenPrizma prizma2)
            {
                // Dikdörtgen prizma 1'in sınırlarını hesaplayın
                int prizma1MinX = prizma1.Mdp.X - prizma1.W / 2;
                int prizma1MaxX = prizma1.Mdp.X + prizma1.W / 2;
                int prizma1MinY = prizma1.Mdp.Y - prizma1.H / 2;
                int prizma1MaxY = prizma1.Mdp.Y + prizma1.H / 2;
                int prizma1MinZ = prizma1.Mdp.Z - prizma1.D / 2;
                int prizma1MaxZ = prizma1.Mdp.Z + prizma1.D / 2;

                // Dikdörtgen prizma 2'nin sınırlarını hesaplayın
                int prizma2MinX = prizma2.Mdp.X - prizma2.W / 2;
                int prizma2MaxX = prizma2.Mdp.X + prizma2.W / 2;
                int prizma2MinY = prizma2.Mdp.Y - prizma2.H / 2;
                int prizma2MaxY = prizma2.Mdp.Y + prizma2.H / 2;
                int prizma2MinZ = prizma2.Mdp.Z - prizma2.D / 2;
                int prizma2MaxZ = prizma2.Mdp.Z + prizma2.D / 2;

                // Çarpışma kontrolü
                bool carpisma = (prizma1MinX <= prizma2MaxX && prizma1MaxX >= prizma2MinX) ||
                                 (prizma1MinY <= prizma2MaxY && prizma1MaxY >= prizma2MinY) ||
                                 (prizma1MinZ <= prizma2MaxZ && prizma1MaxZ >= prizma2MinZ);

                return carpisma;
            }











            public static bool KureYuzeyCarpisma(Kure kure, Yuzey yuzey)
            {
                // Kürenin merkezi
                Point3d kureMerkezi = kure.Mk;

                // Yüzeyin başlangıç noktası
                Point3d yuzeyBaslangic = yuzey.Baslangic;

                // Yüzeyin bitiş noktası
                Point3d yuzeyBitis = new Point3d(yuzeyBaslangic.X + yuzey.Genislik, yuzeyBaslangic.Y + yuzey.Yukseklik, yuzeyBaslangic.Z);

                // Çarpışma kontrolü
                if (kureMerkezi.X >= yuzeyBaslangic.X && kureMerkezi.X <= yuzeyBitis.X &&
                    kureMerkezi.Y >= yuzeyBaslangic.Y && kureMerkezi.Y <= yuzeyBitis.Y &&
                    kureMerkezi.Z >= yuzeyBaslangic.Z && kureMerkezi.Z <= yuzeyBitis.Z)
                {
                    return true; // Çarpışma var
                }
                else
                {
                    return false; // Çarpışma yok
                }
            }







            public static bool SilindirYuzeyCarpisma(Silindir silindir, Yuzey yuzey)
            {
                // Silindirin merkezi
                Point3d silindirMerkezi = silindir.Ms;

                // Silindirin taban düzlemi ile yüzeyin başlangıç noktası arasındaki uzaklık
                double uzaklik = Math.Abs(silindirMerkezi.Z - yuzey.Baslangic.Z);

                // Yüzeyin bitiş noktası
                Point3d yuzeyBitis = new Point3d(yuzey.Baslangic.X + yuzey.Genislik, yuzey.Baslangic.Y + yuzey.Yukseklik, yuzey.Baslangic.Z);

                // Çarpışma kontrolü
                if (silindirMerkezi.X >= yuzey.Baslangic.X && silindirMerkezi.X <= yuzeyBitis.X &&
                    silindirMerkezi.Y >= yuzey.Baslangic.Y && silindirMerkezi.Y <= yuzeyBitis.Y &&
                    uzaklik <= silindir.Hs / 2)
                {
                    return true; // Çarpışma var
                }
                else
                {
                    return false; // Çarpışma yok
                }
            }







            public static bool DikdortgenPrizmaYuzeyCarpisma(DikdortgenPrizma prizma, Yuzey yuzey)
            {
                // Dikdörtgen prizmanın sınırları
                int prizmaSol = prizma.Mdp.X - prizma.W / 2;
                int prizmaSag = prizma.Mdp.X + prizma.W / 2;
                int prizmaAlt = prizma.Mdp.Y - prizma.H / 2;
                int prizmaUst = prizma.Mdp.Y + prizma.H / 2;
                int prizmaDerinlikAlt = prizma.Mdp.Z - prizma.D / 2;
                int prizmaDerinlikUst = prizma.Mdp.Z + prizma.D / 2;

                // Yüzeyin sınırları
                int yuzeySol = yuzey.Baslangic.X;
                int yuzeySag = yuzey.Baslangic.X + yuzey.Genislik;
                int yuzeyAlt = yuzey.Baslangic.Y;
                int yuzeyUst = yuzey.Baslangic.Y + yuzey.Yukseklik;
                int yuzeyDerinlikAlt = yuzey.Baslangic.Z;
                int yuzeyDerinlikUst = yuzey.Baslangic.Z;

                // Çarpışma kontrolü
                bool carpismaX = (prizmaSag >= yuzeySol) && (prizmaSol <= yuzeySag);
                bool carpismaY = (prizmaUst >= yuzeyAlt) && (prizmaAlt <= yuzeyUst);
                bool carpismaZ = (prizmaDerinlikUst >= yuzeyDerinlikAlt) && (prizmaDerinlikAlt <= yuzeyDerinlikUst);

                return carpismaX && carpismaY && carpismaZ;
            }


            public static bool KureDikdortgenPrizmaCarpisma(Kure kure, DikdortgenPrizma prizma)
            {
                // Kurenin merkezi
                Point3d kureMerkezi = kure.Mk;
                // Kurenin yarıçapı
                int kureYaricap = kure.Rk;

                // Dikdörtgen prizmanın sınırları
                double prizmaSol = prizma.Mdp.X - prizma.W / 2;
                double prizmaSag = prizma.Mdp.X + prizma.W / 2;
                double prizmaAlt = prizma.Mdp.Y - prizma.H / 2;
                double prizmaUst = prizma.Mdp.Y + prizma.H / 2;
                double prizmaDerinlikAlt = prizma.Mdp.Z - prizma.D / 2;
                double prizmaDerinlikUst = prizma.Mdp.Z + prizma.D / 2;

                // Kurenin dikdörtgen prizma sınırları içinde olma durumu kontrolü
                bool xCarpisma = (kureMerkezi.X >= prizmaSol - kureYaricap) && (kureMerkezi.X <= prizmaSag + kureYaricap);
                bool yCarpisma = (kureMerkezi.Y >= prizmaAlt - kureYaricap) && (kureMerkezi.Y <= prizmaUst + kureYaricap);
                bool zCarpisma = (kureMerkezi.Z >= prizmaDerinlikAlt - kureYaricap) && (kureMerkezi.Z <= prizmaDerinlikUst + kureYaricap);

                return xCarpisma && yCarpisma && zCarpisma; // hepsi olursa tam anlamıyla çarpışma gerçekleşir
            }
    }   }



}
