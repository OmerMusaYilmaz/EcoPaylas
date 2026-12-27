using System;
using System.Collections.Generic;
using System.Linq;

namespace EcoPaylasSinif
{
    public static class VeriDeposu
    {
        public static List<Kullanici> Kullanicilar { get; private set; } = new List<Kullanici>();
        public static List<GidaUrunu> Urunler { get; private set; } = new List<GidaUrunu>();
        public static List<string> IslemLoglari { get; private set; } = new List<string>();

        public static double ToplamKurtarilanKg { get; private set; } = 18.5;
        public static double ToplamKarbonTasarrufuKg { get; private set; } = 46.2;

        private static int sonrakiKullaniciId = 1;
        private static int sonrakiUrunId = 1;
        private static bool yuklendiMi = false;

        public static void BaslangicVerileriniYukle()
        {
            if (yuklendiMi) return;
            yuklendiMi = true;

            // 1. Örnek Kullanıcılar (3 Yetki Seviyesi)
            Kullanicilar.Add(new Yonetici
            {
                Id = sonrakiKullaniciId++,
                AdSoyad = "Sistem Yöneticisi",
                KullaniciAdi = "admin",
                Sifre = "1234",
                Departman = "Sürdürülebilirlik Koordinatörlüğü"
            });

            Kullanicilar.Add(new IsletmeKullanicisi
            {
                Id = sonrakiKullaniciId++,
                AdSoyad = "Ahmet Usta",
                KullaniciAdi = "firin",
                Sifre = "1234",
                IsletmeAdi = "Kötekli Taş Fırın & Lokanta",
                Adres = "Menteşe / Muğla"
            });

            Kullanicilar.Add(new VatandasKullanicisi
            {
                Id = sonrakiKullaniciId++,
                AdSoyad = "Ömer Yılmaz",
                KullaniciAdi = "ogrenci",
                Sifre = "1234",
                KazandigiKarbonPuan = 12.4
            });

            // 2. Örnek Gıda İlanları (Polymorphic List<GidaUrunu>)
            Urunler.Add(new PismisYemek
            {
                Id = sonrakiUrunId++,
                UrunAdi = "Mercimek Çorbası & Pilav Menüsü",
                IsletmeAdi = "Kötekli Taş Fırın & Lokanta",
                EkleyenKullaniciAdi = "firin",
                MiktarKg = 6.0,
                IndirimliFiyat = 35,
                SonTuketimTarihi = DateTime.Now.AddHours(5),
                PorsiyonSayisi = 12,
                SicakServisMi = true
            });

            Urunler.Add(new PismisYemek
            {
                Id = sonrakiUrunId++,
                UrunAdi = "Zeytinyağlı Taze Fasulye",
                IsletmeAdi = "Kampüs Yemekhane",
                EkleyenKullaniciAdi = "admin",
                MiktarKg = 4.5,
                IndirimliFiyat = 0, // Ücretsiz bağış
                SonTuketimTarihi = DateTime.Now.AddHours(4),
                PorsiyonSayisi = 10,
                SicakServisMi = false
            });

            Urunler.Add(new PaketliGida
            {
                Id = sonrakiUrunId++,
                UrunAdi = "Ekşi Mayalı Tam Buğday Ekmeği",
                IsletmeAdi = "Kötekli Taş Fırın & Lokanta",
                EkleyenKullaniciAdi = "firin",
                MiktarKg = 8.0,
                IndirimliFiyat = 10,
                SonTuketimTarihi = DateTime.Now.AddHours(18),
                Marka = "Taş Fırın Günlük",
                SogukZincirGerekliMi = false
            });

            Urunler.Add(new PaketliGida
            {
                Id = sonrakiUrunId++,
                UrunAdi = "Günlük Çiftlik Yoğurdu (Kova)",
                IsletmeAdi = "Ege Yerel Market",
                EkleyenKullaniciAdi = "admin",
                MiktarKg = 5.0,
                IndirimliFiyat = 45,
                SonTuketimTarihi = DateTime.Now.AddDays(1),
                Marka = "Ege Süt",
                SogukZincirGerekliMi = true
            });

            IslemLoglari.Add($"[{DateTime.Now:HH:mm}] Sistem başlatıldı ve başlangıç SKA verileri yüklendi.");
        }

        public static Kullanici GirisYap(string kullaniciAdi, string sifre)
        {
            return Kullanicilar.FirstOrDefault(k => k.GirisDogrula(kullaniciAdi, sifre));
        }

        public static void UrunEkle(GidaUrunu urun)
        {
            if (string.IsNullOrWhiteSpace(urun.UrunAdi))
                throw new Exception("Ürün adı boş bırakılamaz!");

            urun.Id = sonrakiUrunId++;
            Urunler.Add(urun);
            IslemLoglari.Add($"[{DateTime.Now:HH:mm}] İLAN EKLENDİ: {urun.RaporSatiriOlustur()}");
        }

        public static void UrunSil(int urunId, Kullanici islemYapan)
        {
            GidaUrunu urun = Urunler.FirstOrDefault(u => u.Id == urunId);
            if (urun == null)
                throw new Exception("Silinecek ürün bulunamadı.");

            // Yetki kontrolü: İşletme sadece kendi eklediği ilanı silebilir, Admin hepsini silebilir.
            if (islemYapan.YetkiKodu != "ADMIN" && urun.EkleyenKullaniciAdi != islemYapan.KullaniciAdi)
                throw new Exception("Sadece kendi eklediğiniz ilanları silebilirsiniz!");

            Urunler.Remove(urun);
            IslemLoglari.Add($"[{DateTime.Now:HH:mm}] İLAN SİLİNDİ: {urun.UrunAdi} (İşlem: {islemYapan.KullaniciAdi})");
        }

        public static double UrunRezerveEt(int urunId, double miktarKg, Kullanici alici)
        {
            GidaUrunu urun = Urunler.FirstOrDefault(u => u.Id == urunId);
            if (urun == null)
                throw new Exception("Seçili ürün bulunamadı.");

            // Stok düşmeden önce birim karbon oranını hesapla
            double oncekiStok = urun.MiktarKg;
            double toplamKarbon = urun.KarbonTasarrufuHesapla();
            double birimKarbon = oncekiStok > 0 ? (toplamKarbon / oncekiStok) : 0;

            // Interface metodu üzerinden stok düşülür (hata varsa Exception fırlatır)
            urun.StokDus(miktarKg);

            double kurtarilanCO2 = Math.Round(miktarKg * birimKarbon, 2);
            ToplamKurtarilanKg = Math.Round(ToplamKurtarilanKg + miktarKg, 2);
            ToplamKarbonTasarrufuKg = Math.Round(ToplamKarbonTasarrufuKg + kurtarilanCO2, 2);

            if (alici is VatandasKullanicisi vatandas)
            {
                vatandas.KazandigiKarbonPuan = Math.Round(vatandas.KazandigiKarbonPuan + kurtarilanCO2, 2);
            }

            IslemLoglari.Add($"[{DateTime.Now:HH:mm}] KURTARILDI: {alici.AdSoyad}, {miktarKg:F1} kg '{urun.UrunAdi}' teslim aldı (+{kurtarilanCO2:F2} kg CO2 tasarrufu).");

            if (urun.MiktarKg <= 0)
            {
                Urunler.Remove(urun);
                IslemLoglari.Add($"[{DateTime.Now:HH:mm}] STOK TÜKENDİ: '{urun.UrunAdi}' tamamen kurtarıldı ve listeden kaldırıldı.");
            }

            return kurtarilanCO2;
        }

        public static void KullaniciEkle(Kullanici yeniKullanici)
        {
            if (string.IsNullOrWhiteSpace(yeniKullanici.AdSoyad))
                throw new Exception("Ad Soyad alanı boş bırakılamaz!");

            if (string.IsNullOrWhiteSpace(yeniKullanici.KullaniciAdi))
                throw new Exception("Kullanıcı adı boş bırakılamaz!");

            if (Kullanicilar.Any(k => k.KullaniciAdi.Equals(yeniKullanici.KullaniciAdi, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("Bu kullanıcı adı zaten kayıtlı!");

            yeniKullanici.Id = sonrakiKullaniciId++;
            Kullanicilar.Add(yeniKullanici);
            IslemLoglari.Add($"[{DateTime.Now:HH:mm}] YENİ KULLANICI: {yeniKullanici.AdSoyad} ({yeniKullanici.YetkiKodu}) sisteme eklendi.");
        }
    }
}
