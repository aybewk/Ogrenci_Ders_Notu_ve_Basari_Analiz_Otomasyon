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
    }
}
