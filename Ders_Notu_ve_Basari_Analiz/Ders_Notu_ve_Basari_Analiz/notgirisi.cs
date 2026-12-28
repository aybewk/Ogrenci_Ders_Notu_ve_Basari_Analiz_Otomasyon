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
    }
}
