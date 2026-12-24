using System;

namespace KantinStokTakip
{
    class Program
    {
        // Program belleğinde tutulacak örnek veriler
        static string[] urunAdlari = { "Tost", "Ayran", "Çay", "Su", "Simit", "Kek" };
        static double[] urunFiyatlari = { 45.0, 15.0, 10.0, 7.5, 15.0, 20.0 };
        static int[] urunStoklari = { 12, 4, 25, 30, 3, 8 };
        static int[] satilanAdetler = new int[6];

        const double KDV_ORANI = 0.20;
        const int KRITIK_STOK_SINIRI = 5;

        static void Main(string[] args)
        {
            bool devam = true;

            while (devam)
            {
                Console.WriteLine("\n=== KANTİN STOK VE SATIŞ TAKİP SİSTEMİ ===");
                Console.WriteLine("1. Ürünleri ve Stokları Listele");
                Console.WriteLine("2. Satış Yap (Sepet & KDV Hesaplama)");
                Console.WriteLine("3. Kritik Stok Uyarısı");
                Console.WriteLine("4. Ürün Ara");
                Console.WriteLine("5. Toplam Envanter Değeri ve Ciro Raporu");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");

                string giris = Console.ReadLine();
                if (giris == null) return;

                if (!int.TryParse(giris, out int secim))
                {
                    Console.WriteLine("Lütfen geçerli bir sayı giriniz!");
                    continue;
                }

                switch (secim)
                {
                    case 1: UrunleriListele(); break;
                    case 2: Console.WriteLine("Satış eklenecek..."); break;
                    case 3: Console.WriteLine("Kritik stok eklenecek..."); break;
                    case 4: Console.WriteLine("Arama eklenecek..."); break;
                    case 5: Console.WriteLine("Rapor eklenecek..."); break;
                    case 0: devam = false; break;
                    default: Console.WriteLine("Geçersiz seçim!"); break;
                }
            }
        }

        static void UrunleriListele()
        {
            Console.WriteLine("\n--- ÜRÜN LİSTESİ ---");

            for (int i = 0; i < urunAdlari.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {urunAdlari[i]} - Fiyat: {urunFiyatlari[i]:F2} TL - Stok: {urunStoklari[i]}");
            }
        }
    }
}
