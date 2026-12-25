using System;

namespace KantinStokTakip
{
    class Program
    {
        // Program belleğinde tutulacak örnek veriler
       static string[] urunAdlari = { "Tost", "Ayran", "Çay", "Su", "Simit", "Kek" };
static decimal[] urunFiyatlari = { 45.0m, 15.0m, 10.0m, 7.5m, 15.0m, 20.0m };
static int[] urunStoklari = { 12, 4, 25, 30, 3, 8 };
static int[] satilanAdetler = new int[urunAdlari.Length];
static decimal[] satisTutarlari = new decimal[urunAdlari.Length];

const decimal KDV_ORANI = 0.20m;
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
                    case 2: SatisYap(); break;
                    case 3: KritikStokKontrol(); break;
                    case 4: UrunAra(); break;
                    case 5: RaporGoster(); break;
                    case 0: devam = false; break;
                    default: Console.WriteLine("Geçersiz seçim!"); break;
                }
            }
        }
        static void SatisYap()
{
    int[] sepet = new int[urunAdlari.Length];
    decimal araToplam = 0;

    UrunleriListele();

    while (true)
    {
        Console.Write("Ürün no (0: tamamla, -1: iptal): ");
        string giris = Console.ReadLine();

        if (giris == null || giris == "-1")
            return;

        if (!int.TryParse(giris, out int no) ||
            no < 0 || no > urunAdlari.Length)
        {
            Console.WriteLine("Geçersiz ürün numarası.");
            continue;
        }

        if (no == 0)
            break;

        int i = no - 1;

        Console.Write("Adet: ");

        if (!int.TryParse(Console.ReadLine(), out int adet)
            || adet <= 0)
        {
            Console.WriteLine("Pozitif tam sayı giriniz.");
            continue;
        }

        // Stok kontrolü
        if (adet > urunStoklari[i] - sepet[i])
        {
            Console.WriteLine("Yetersiz stok!");
            continue;
        }

        sepet[i] += adet;
        araToplam += adet * urunFiyatlari[i];

        Console.WriteLine($"Sepet: {araToplam:F2} TL");
    }

    if (araToplam == 0)
    {
        Console.WriteLine("Sepet boş.");
        return;
    }

    // İndirim ve KDV hesaplama
    decimal oran = araToplam >= 100m ? 0.10m : 0m;
    decimal indirim = araToplam * oran;
    decimal kdv = (araToplam - indirim) * KDV_ORANI;

    Console.WriteLine("--- SATIŞ FİŞİ ---");

    for (int i = 0; i < sepet.Length; i++)
    {
        if (sepet[i] == 0)
            continue;

        urunStoklari[i] -= sepet[i];
        satilanAdetler[i] += sepet[i];

        decimal tutar = urunFiyatlari[i] * sepet[i];

        satisTutarlari[i] += tutar * (1m - oran);

        Console.WriteLine(
            $"{urunAdlari[i]} x {sepet[i]} = {tutar:F2} TL");
    }

    Console.WriteLine($"Ara toplam: {araToplam:F2} TL");
    Console.WriteLine($"İndirim: {indirim:F2} TL");
    Console.WriteLine($"KDV: {kdv:F2} TL");
    Console.WriteLine($"Ödenecek: {araToplam - indirim + kdv:F2} TL");
}
        static void KritikStokKontrol()
{
    bool bulundu = false;

    Console.WriteLine("\n--- KRİTİK STOK LİSTESİ ---");

    for (int i = 0; i < urunAdlari.Length; i++)
    {
        if (urunStoklari[i] < KRITIK_STOK_SINIRI)
        {
            Console.WriteLine(
                $"Kritik stok: {urunAdlari[i]} - {urunStoklari[i]} adet");

            bulundu = true;
        }
    }

    if (!bulundu)
    {
        Console.WriteLine("Kritik stok yok.");
    }
}
        static void UrunAra()
{
    Console.Write("Aranacak ürün adını giriniz: ");
    string aranan = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(aranan))
    {
        Console.WriteLine("Ürün adı boş olamaz.");
        return;
    }

    var turkce = System.Globalization.CultureInfo
        .GetCultureInfo("tr-TR");

    aranan = aranan.Trim().ToLower(turkce);

    bool bulundu = false;

    for (int i = 0; i < urunAdlari.Length; i++)
    {
        if (urunAdlari[i].ToLower(turkce).Contains(aranan))
        {
            Console.WriteLine(
                $"{urunAdlari[i]} - Fiyat: {urunFiyatlari[i]:F2} TL - Stok: {urunStoklari[i]}");

            bulundu = true;
        }
    }

    if (!bulundu)
    {
        Console.WriteLine("Ürün bulunamadı.");
    }
}
        static decimal ToplamEnvanterDegeri(int i)
{
    if (i >= urunAdlari.Length)
        return 0m;

    return urunStoklari[i] * urunFiyatlari[i]
        + ToplamEnvanterDegeri(i + 1);
}

static decimal ToplamCiro(int i)
{
    if (i >= satisTutarlari.Length)
        return 0m;

    return satisTutarlari[i] + ToplamCiro(i + 1);
}

static void RaporGoster()
{
    Console.WriteLine("\n--- ENVANTER VE CİRO RAPORU ---");

    decimal envanter = ToplamEnvanterDegeri(0);
    decimal ciro = ToplamCiro(0);
    decimal tahsilat = ciro * (1m + KDV_ORANI);

    Console.WriteLine(
        $"Toplam Envanter Değeri: {envanter:F2} TL");

    Console.WriteLine(
        $"Toplam Ciro (KDV Hariç): {ciro:F2} TL");

    Console.WriteLine(
        $"Toplam Tahsilat (KDV Dahil): {tahsilat:F2} TL");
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
