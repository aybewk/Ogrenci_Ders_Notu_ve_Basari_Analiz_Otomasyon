using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ders_Notu_ve_Basari_Analiz
{
    //hesaplama islemleri: agirlikli ortalama, harf notu, gecme durumu
    public static class Hesaplama
    {
        //sabitler
        public const double VizeAgirlik = 0.4;
        public const double FinalAgirlik = 0.6;
        public const double GecmeNotu = 50;

        //agirlikli ortalama: %40 vize + %60 final
        public static double AgirlikliOrtalama(double vize, double finalNotu)
        {
            return vize * VizeAgirlik + finalNotu * FinalAgirlik;
        }

        //harf notu belirleme
        public static string HarfNotu(double ortalama)
        {
            if (ortalama >= 90)
            {
                return "AA";
            }
            else if (ortalama >= 85)
            {
                return "BA";
            }
            else if (ortalama >= 80)
            {
                return "BB";
            }
            else if (ortalama >= 75)
            {
                return "CB";
            }
            else if (ortalama >= 70)
            {
                return "CC";
            }
            else if (ortalama >= 60)
            {
                return "DC";
            }
            else if (ortalama >= 50)
            {
                return "DD";
            }
            else
            {
                return "FF";
            }
        }

        //gecti mi
        public static bool GectiMi(double ortalama)
        {
            return ortalama >= GecmeNotu;
        }

        //tum ogrencilerin ortalamalarini tek boyutlu bir dizi olarak dondurur
        public static double[] OrtalamalariHesapla(double[,] notlar, int sayi)
        {
            double[] ortalamalar = new double[sayi];
            for (int i = 0; i < sayi; i++)
            {
                ortalamalar[i] = AgirlikliOrtalama(notlar[i, 0], notlar[i, 1]);
            }
            return ortalamalar;
        }

        //isme gore arama (string metotlari Trim, IndexOf)
        public static void IsmeGoreAra(string[] isimler, double[,] notlar, int sayi, string aranan)
        {
            if (aranan == null)
            {
                aranan = "";
            }
            aranan = aranan.Trim();

            if (aranan.Length == 0)
            {
                Console.WriteLine("Aranacak isim bos olamaz.");
                return;
            }

            int bulunan = 0;
            for (int i = 0; i < sayi; i++)
            {
                if (isimler[i].IndexOf(aranan, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    double ort = AgirlikliOrtalama(notlar[i, 0], notlar[i, 1]);
                    Console.WriteLine("{0}. {1} | Vize: {2} | Final: {3} | Ort: {4:F2} | Harf: {5}",
                        i + 1, isimler[i], notlar[i, 0], notlar[i, 1], ort, HarfNotu(ort));
                    bulunan++;
                }
            }

            if (bulunan == 0)
            {
                Console.WriteLine("Eslesen ogrenci bulunamadi.");
            }
        }
    }
}
