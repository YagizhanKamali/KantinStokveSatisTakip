# Kantin Stok ve Satış Takip Sistemi

Kantinde çalışan bir kişinin ürünleri listeleyebilmesi, aynı sepette birden fazla ürün satabilmesi ve satış sonrası kalan stoğu takip edebilmesi için geliştirdiğimiz C# konsol uygulaması.

**Manisa Celal Bayar Üniversitesi · Kırkağaç Meslek Yüksekokulu**  
Bilgisayar Programcılığı · BLI 1117 Programlama Temelleri · 2026–2027 Güz

## Çalıştırma

Visual Studio'da **.NET masaüstü geliştirme** bileşeni ve **.NET Framework 4.8** hedefleme paketi kurulu olmalıdır.

1. GitHub'da **Code → Download ZIP** seçeneğiyle projeyi indirin ve ZIP dosyasını ayıklayın.
2. Ana klasördeki `KantinStokTakip.slnx` dosyasını Visual Studio ile açın. Visual Studio sürümünüz bu biçimi desteklemiyorsa `KantinStokTakip` klasöründeki `KantinStokTakip.csproj` dosyasını açın.
3. **Ctrl + F5** ile programı çalıştırın. Ana menüde işlem numarasını yazıp **Enter** tuşuna basın.

Ürünler ve satışlar program çalıştığı sürece bellekte tutulur. Programı kapatıp yeniden açtığınızda stoklar başlangıç değerlerine döner ve satışlar sıfırlanır.

## Ana menü

| Seçim | İşlem | Açıklama |
| --- | --- | --- |
| 1 | Ürünleri listele | Ürün numarasını, adını, birim fiyatını ve kalan stoğu gösterir. |
| 2 | Satış yap | Sepete ürün ekler, indirim ve KDV hesaplar, stokları günceller ve fişi gösterir. |
| 3 | Kritik stok | Stoğu 5 adedin altına düşen ürünleri listeler. |
| 4 | Ürün ara | Ürün adının bir kısmıyla arama yapar. Örneğin `SİM` yazınca Simit bulunur. |
| 5 | Envanter ve ciro raporu | Kalan ürünlerin toplam değerini, KDV hariç ciroyu ve KDV dahil tahsilatı gösterir. |
| 0 | Çıkış | Programı kapatır. |

## Örnek satış

Yeni bir oturumda 2 tost ve 1 çay satmak için şu adımları izleyin.

1. Ana menüde `2` ile satış ekranını açın.
2. Tost için ürün numarası olarak `1`, adet olarak `2` girin.
3. Çay için ürün numarası olarak `3`, adet olarak `1` girin.
4. Ürün numarası sorulduğunda `0` girerek satışı tamamlayın. Sepeti iptal etmek için aynı ekranda `-1` girebilirsiniz. İptal edilen sepet stoğu değiştirmez.

Sepet toplamı **100 TL ve üzerindeyse %10 indirim** uygulanır. Program, indirimi düştükten sonra kalan tutar üzerinden **%20 KDV** hesaplar.

| Fiş kalemi | Hesaplama | Tutar |
| --- | --- | ---: |
| Ara toplam | 2 × 45 TL + 1 × 10 TL | 100,00 TL |
| İndirim | 100 TL × %10 | −10,00 TL |
| KDV | 90 TL × %20 | 18,00 TL |
| **Ödenecek tutar** | **90 TL + 18 TL** | **108,00 TL** |

Satıştan sonra menüde `1` seçildiğinde 10 tost ve 24 çay kalır. `5` seçildiğinde envanter değeri **1.180 TL**, ciro **90 TL** ve tahsilat **108 TL** olarak görünür.

## Kodun yapısı

Uygulamanın kaynak kodu [Program.cs](KantinStokTakip/Program.cs) dosyasındadır. Ana menüyü `while` döngüsü ve `switch` ile yönetiyoruz. Sayısal girişleri `int.TryParse` ile kontrol ediyoruz.

- **Stok takibi** — Ürün adını, fiyatını, kalan stoğunu ve satış bilgilerini ayrı dizilerde aynı sırada tutuyoruz. Aynı ürün sepete tekrar eklendiğinde daha önce eklenen adedi de stok kontrolüne katıyoruz.
- **Ürün arama** — `UrunAra` metodu baştaki ve sondaki boşlukları temizler. Türkçe büyük ve küçük harf kurallarına göre metinleri karşılaştırır.
- **Özyineleme** — `ToplamEnvanterDegeri` ve `ToplamCiro` metotları her çağrıda bir ürünün değerini sonraki ürünlerin toplamına ekler. Dizinin sonuna ulaştıklarında 0 döndürürler.

## Ekip ve görev dağılımı

| Ekip üyesi | GitHub | Katkı |
| --- | --- | --- |
| Yağızhan Kamalı | [@YagizhanKamali](https://github.com/YagizhanKamali) | Ekip liderliği, proje altyapısı, diziler, ana menü, ürün listeleme ve değişikliklerin birleştirilmesi |
| Halil Kurt | [@msms571](https://github.com/msms571) | Sepet, satış, indirim, KDV ve kritik stok kontrolü · [PR #1](https://github.com/YagizhanKamali/KantinStokveSatisTakip/pull/1) |
| Burak Alatepe | [@BurakAlatepe](https://github.com/BurakAlatepe) | Ürün arama, özyinelemeli envanter ve ciro hesaplama · [PR #2](https://github.com/YagizhanKamali/KantinStokveSatisTakip/pull/2) |

[Commit geçmişini görüntüle](https://github.com/YagizhanKamali/KantinStokveSatisTakip/commits/main/)
