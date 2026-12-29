using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ders_Notu_ve_Basari_Analiz
{
    internal class Program
    {
        //genel (sinif seviyesi) degiskenler, tum menu islemlerinde ortak kullanilir
        const int MaksOgrenci = 30;
        static string[] isimler = new string[MaksOgrenci];
        static double[,] notlar = new double[MaksOgrenci, 2];   // [ogrenci, 0] = vize, [ogrenci, 1] = final
        static int ogrenciSayisi = 0;

        static void Main(string[] args)
        {
            bool devam = true;   //yerel degisken (sadece main icinde gecerli)

            while (devam)
            {
                MenuYazdir();
                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        ogrenciSayisi = NotGirisi.OgrenciEkle(isimler, notlar, ogrenciSayisi);
                        break;
                    case "2":
                        NotGirisi.Listele(isimler, notlar, ogrenciSayisi);
                        break;
                    case "3":
                        Console.Write("Aranacak isim: ");
                        string aranan = Console.ReadLine();
                        Hesaplama.IsmeGoreAra(isimler, notlar, ogrenciSayisi, aranan);
                        break;
                    case "4":
                        Analiz.Rapor(isimler, notlar, ogrenciSayisi);
                        break;
                    case "0":
                        devam = false;
                        Console.WriteLine("Programdan cikiliyor...");
                        break;
                    default:
                        Console.WriteLine("Gecersiz secim! Lutfen menudeki numaralardan birini girin.");
                        break;
                }

                if (devam)
                {
                    Console.WriteLine();
                    Console.WriteLine("Devam etmek icin bir tusa basin...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void MenuYazdir()
        {
            Console.WriteLine("=== OGRENCI DERS NOTU VE BASARI ANALIZ OTOMASYONU ===");
            Console.WriteLine("1 - Ogrenci ekle (vize / final)");
            Console.WriteLine("2 - Ogrencileri listele");
            Console.WriteLine("3 - Isme gore ara");
            Console.WriteLine("4 - Basari analizi raporu");
            Console.WriteLine("0 - Cikis");
            Console.Write("Seciminiz: ");
        }
    }
}
