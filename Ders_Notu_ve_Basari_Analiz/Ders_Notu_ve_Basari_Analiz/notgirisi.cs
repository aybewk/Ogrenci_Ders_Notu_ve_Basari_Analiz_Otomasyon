using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ders_Notu_ve_Basari_Analiz
{
    // Veri girisi: ogrenci adi, vize ve final notu (TryParse ile dogrulama)
    public static class NotGirisi
    {
        // 0-100 arasinda gecerli bir not alana kadar tekrar sor (dongu+TryParse)
        public static double NotOku(string mesaj)
        {
            double deger;
            while (true)
            {
                Console.Write(mesaj);
                string giris = Console.ReadLine();

                if (double.TryParse(giris, out deger) && deger >= 0 && deger <= 100)
                {
                    return deger;
                }
                Console.WriteLine("Gecersiz deger! 0 ile 100 arasinda bir sayi girin (ondalik icin virgul kullanin).");
            }
        }

        // Bos olmayan bir isim alana kadar tekrar sorar
        public static string IsimOku()
        {
            while (true)
            {
                Console.Write("Ogrenci adi soyadi: ");
                string isim = Console.ReadLine();

                if (isim != null)
                {
                    isim = isim.Trim();
                }
                if (!string.IsNullOrEmpty(isim))
                {
                    return isim;
                }
                Console.WriteLine("Isim bos birakilamaz!");
            }
        }


        // Yeni ogrenci ekle, guncel ogrenci sayisini dondur
        public static int OgrenciEkle(string[] isimler, double[,] notlar, int sayi)
        {
            if (sayi >= isimler.Length)
            {
                Console.WriteLine("Kapasite doldu! En fazla " + isimler.Length + " ogrenci eklenebilir.");
                return sayi;
            }

            string isim = IsimOku();
            double vize = NotOku("Vize notu (0-100): ");
            double finalNotu = NotOku("Final notu (0-100): ");

            isimler[sayi] = isim;
            notlar[sayi, 0] = vize;
            notlar[sayi, 1] = finalNotu;

            Console.WriteLine(isim + " eklendi.");
            return sayi + 1;
        }

        // Tum ogrencileri tablo seklinde listele
        public static void Listele(string[] isimler, double[,] notlar, int sayi)
        {
            if (sayi == 0)
            {
                Console.WriteLine("Henuz ogrenci eklenmedi.");
                return;
            }

            Console.WriteLine("No  Ad Soyad              Vize   Final    Ort  Harf");
            Console.WriteLine("---------------------------------------------------");
            for (int i = 0; i < sayi; i++)
            {
                double vize = notlar[i, 0];
                double finalNotu = notlar[i, 1];
                double ort = Hesaplama.AgirlikliOrtalama(vize, finalNotu);
                string harf = Hesaplama.HarfNotu(ort);

                Console.WriteLine("{0,-3} {1,-20} {2,6:F1} {3,6:F1} {4,6:F1}  {5}",
                    i + 1, isimler[i], vize, finalNotu, ort, harf);
            }
        }
    }
}