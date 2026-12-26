using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ders_Notu_ve_Basari_Analiz
{
    //başarı analizi: özyinelemeli (recursive) toplam ve başarı sayacı
    public static class Analiz
    {
        //özyinelemeli metot: dizinin ilk n elemanının toplamı
        public static double Toplam(double[] degerler, int n)
        {
            if (n == 0)
            {
                return 0;
            }
            return degerler[n - 1] + Toplam(degerler, n - 1);
        }

        //sınıf ortalaması (özyinelemeli Toplam metodunu kullanır)
        public static double SinifOrtalamasi(double[] ortalamalar, int sayi)
        {
            if (sayi == 0)
            {
                return 0;
            }
            return Toplam(ortalamalar, sayi) / sayi;
        }

        // özyinelemeli metot: geçen öğrenci sayısı
        public static int BasariliSayisi(double[] ortalamalar, int n)
        {
            if (n == 0)
            {
                return 0;
            }
            int bu = Hesaplama.GectiMi(ortalamalar[n - 1]) ? 1 : 0;
            return bu + BasariliSayisi(ortalamalar, n - 1);
        }

        //harf notlarınınn dağılımı (foreach)
        public static void HarfDagilimi(double[] ortalamalar, int sayi)
        {
            string[] harfler = { "AA", "BA", "BB", "CB", "CC", "DC", "DD", "FF" };

            Console.WriteLine("--- Harf Notu Dagilimi ---");
            foreach (string harf in harfler)
            {
                int adet = 0;
                for (int i = 0; i < sayi; i++)
                {
                    if (Hesaplama.HarfNotu(ortalamalar[i]) == harf)
                    {
                        adet++;
                    }
                }
                Console.WriteLine(harf + ": " + adet);
            }
        }

        //ortalamaya göre büyükten küçüğe sıralar (Array.Sort) ve yazdırır
        public static void SiralaVeYazdir(string[] isimler, double[] ortalamalar, int sayi)
        {
            //orijinal diziler bozulmasın diye kopya üzerinde çalışılır
            double[] siraliOrt = new double[sayi];
            string[] siraliIsim = new string[sayi];
            Array.Copy(ortalamalar, siraliOrt, sayi);
            Array.Copy(isimler, siraliIsim, sayi);

            Array.Sort(siraliOrt, siraliIsim);   //küçükten büyüğe, isimler ortalamayla birlikte taşınır
            Array.Reverse(siraliOrt);            // büyükten küçüğe çevir
            Array.Reverse(siraliIsim);

            Console.WriteLine("--- Basari Siralamasi ---");
            for (int i = 0; i < sayi; i++)
            {
                Console.WriteLine((i + 1) + ". " + siraliIsim[i] + " - " +
                    siraliOrt[i].ToString("F2") + " (" + Hesaplama.HarfNotu(siraliOrt[i]) + ")");
            }
        }

        //menüden cağrılan genel rapor
        public static void Rapor(string[] isimler, double[,] notlar, int sayi)
        {
            if (sayi == 0)
            {
                Console.WriteLine("Analiz icin once ogrenci ekleyin.");
                return;
            }

            double[] ort = Hesaplama.OrtalamalariHesapla(notlar, sayi);
            double sinifOrt = SinifOrtalamasi(ort, sayi);
            int gecen = BasariliSayisi(ort, sayi);

            Console.WriteLine("=== BASARI ANALIZ RAPORU ===");
            Console.WriteLine("Ogrenci sayisi   : " + sayi);
            Console.WriteLine("Sinif ortalamasi : " + sinifOrt.ToString("F2"));
            Console.WriteLine("Gecen / Kalan    : " + gecen + " / " + (sayi - gecen));
            Console.WriteLine("Basari orani     : %" + (100.0 * gecen / sayi).ToString("F1"));
            Console.WriteLine();

            HarfDagilimi(ort, sayi);
            Console.WriteLine();
            SiralaVeYazdir(isimler, ort, sayi);
        }
    }
}
