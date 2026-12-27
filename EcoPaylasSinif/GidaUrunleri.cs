using System;

namespace EcoPaylasSinif
{
    // Abstract Taban Sınıf + Çoklu Interface Uygulaması
    public abstract class GidaUrunu : IRaporlanabilir, IStokYonetilebilir
    {
        private double miktarKg;
        private decimal indirimliFiyat;
        private DateTime sonTuketimTarihi;

        // 1 kg gıdanın israftan kurtarılmasıyla engellenen tahmini CO2 (kg) katsayısı
        protected double karbonKatsayisi;

        public int Id { get; set; }
        public string UrunAdi { get; set; }
        public string IsletmeAdi { get; set; }
        public string EkleyenKullaniciAdi { get; set; }

        // Kapsülleme: Negatif veya mantıksız büyük stok girişi engellenir.
        public double MiktarKg
        {
            get { return miktarKg; }
            set
            {
                if (value < 0)
                    throw new Exception("Gıda miktarı 0'dan küçük olamaz!");
                if (value > 500)
                    throw new Exception("Tek seferde 500 kg üzerinde ürün girişi yapılamaz!");

                miktarKg = value;
            }
        }

        // Kapsülleme: Fiyat 0 (Ücretsiz bağış) olabilir ama negatif olamaz.
        public decimal IndirimliFiyat
        {
            get { return indirimliFiyat; }
            set
            {
                if (value < 0)
                    throw new Exception("Ürün fiyatı negatif olamaz! (Ücretsiz bağış için 0 giriniz)");

                indirimliFiyat = value;
            }
        }

        // Kapsülleme: Son tüketim zamanı geçmiş ürün sisteme eklenemez.
        public DateTime SonTuketimTarihi
        {
            get { return sonTuketimTarihi; }
            set
            {
                if (value < DateTime.Now.AddMinutes(-5))
                    throw new Exception("Son tüketim tarihi geçmiş gıda sisteme eklenemez!");

                sonTuketimTarihi = value;
            }
        }

        // IStokYonetilebilir implementasyonu
        public bool StokYeterliMi(double istenenKg)
        {
            return istenenKg > 0 && istenenKg <= miktarKg;
        }

        public void StokDus(double dusulenKg)
        {
            if (dusulenKg <= 0)
                throw new Exception("Rezerve edilecek miktar 0'dan büyük olmalıdır!");

            if (!StokYeterliMi(dusulenKg))
                throw new Exception($"Yetersiz stok! Mevcut stok: {miktarKg:F2} kg");

            miktarKg = Math.Round(miktarKg - dusulenKg, 2);
        }

        // Alt sınıfların zorunlu dolduracağı soyut özellik ve metotlar
        public abstract string KategoriAdi { get; }
        public abstract double KarbonTasarrufuHesapla();
        public abstract string UrunDetayGetir();

        // IRaporlanabilir implementasyonu (Virtual olarak tanımlandı)
        public virtual string RaporSatiriOlustur()
        {
            string fiyatBilgi = IndirimliFiyat == 0 ? "ÜCRETSİZ BAĞIŞ" : $"{IndirimliFiyat:N2} TL";
            return $"[{KategoriAdi}] {UrunAdi} ({IsletmeAdi}) | Kalan: {MiktarKg:F1} kg | {fiyatBilgi} | Potansiyel CO2 Tasarrufu: {KarbonTasarrufuHesapla():F2} kg";
        }
    }

    public class PismisYemek : GidaUrunu
    {
        private int porsiyonSayisi;

        public bool SicakServisMi { get; set; }

        public int PorsiyonSayisi
        {
            get { return porsiyonSayisi; }
            set
            {
                if (value <= 0)
                    throw new Exception("Porsiyon sayısı en az 1 olmalıdır!");
                porsiyonSayisi = value;
            }
        }

        public PismisYemek()
        {
            // Pişmiş yemeklerin enerji + pişirme ayak izi daha yüksektir (3.2 kg CO2 / kg)
            karbonKatsayisi = 3.2;
        }

        public override string KategoriAdi => "Pişmiş Yemek";

        public override double KarbonTasarrufuHesapla()
        {
            return Math.Round(MiktarKg * karbonKatsayisi, 2);
        }

        public override string UrunDetayGetir()
        {
            string servis = SicakServisMi ? "Sıcak Servis" : "Soğuk/Ilık";
            return $"{PorsiyonSayisi} Porsiyon • {servis}";
        }
    }

    public class PaketliGida : GidaUrunu
    {
        public string Marka { get; set; }
        public bool SogukZincirGerekliMi { get; set; }

        public PaketliGida()
        {
            // Fırın / paketli ürünlerin ortalama ayak izi (1.8 kg CO2 / kg)
            karbonKatsayisi = 1.8;
        }

        public override string KategoriAdi => "Paketli / Fırın";

        public override double KarbonTasarrufuHesapla()
        {
            return Math.Round(MiktarKg * karbonKatsayisi, 2);
        }

        public override string UrunDetayGetir()
        {
            string saklama = SogukZincirGerekliMi ? "Soğuk Zincir (+4°C)" : "Oda Sıcaklığı";
            return $"Marka: {Marka} • {saklama}";
        }
    }
}
