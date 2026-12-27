using System;

namespace EcoPaylasSinif
{
    // Abstract Taban Sınıf: Doğrudan "new Kullanici()" ile nesne üretilemez.
    public abstract class Kullanici : IGirisYapabilir
    {
        private string sifre;
        protected string yetkiKodu; // Sadece bu sınıf ve miras alan alt sınıflar erişebilir.

        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string KullaniciAdi { get; set; }

        public string YetkiKodu
        {
            get { return yetkiKodu; }
        }

        // Kapsülleme: Şifre en az 4 karakter olmalıdır.
        public string Sifre
        {
            get { return sifre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 4)
                {
                    throw new Exception("Şifre en az 4 karakter olmalıdır!");
                }
                sifre = value;
            }
        }

        public bool GirisDogrula(string kAdi, string girilenSifre)
        {
            return this.KullaniciAdi == kAdi && this.Sifre == girilenSifre;
        }

        // Soyut Metot: Alt sınıflar tarafından override edilmesi zorunludur.
        public abstract string YetkiBilgisiGetir();

        // Sanal Metot (Polymorphism): Alt sınıflar isterse override edebilir.
        public virtual string CikisYap()
        {
            return $"{AdSoyad} ({YetkiKodu}) oturumu güvenli şekilde sonlandırdı.";
        }
    }

    // Sealed Class: Güvenlik gereği Yonetici sınıfından başka bir sınıf türetilemez.
    public sealed class Yonetici : Kullanici
    {
        public string Departman { get; set; }

        public Yonetici()
        {
            yetkiKodu = "ADMIN";
        }

        public override string YetkiBilgisiGetir()
        {
            return $"Sistem Yöneticisi | Departman: {Departman}";
        }

        // Polymorphism & base anahtar sözcüğü kullanımı
        public override string CikisYap()
        {
            string temelMesaj = base.CikisYap();
            return temelMesaj + "\n[Güvenlik]: Yönetici önbelleği ve geçici oturum kayıtları temizlendi.";
        }
    }

    public class IsletmeKullanicisi : Kullanici
    {
        public string IsletmeAdi { get; set; }
        public string Adres { get; set; }

        public IsletmeKullanicisi()
        {
            yetkiKodu = "ISLETME";
        }

        public override string YetkiBilgisiGetir()
        {
            return $"Bağışçı İşletme | {IsletmeAdi} ({Adres})";
        }

        // Sealed Override: Bu sınıf miras alınsa bile CikisYap metodu tekrar ezilemez.
        public sealed override string CikisYap()
        {
            return base.CikisYap() + $"\n[İşletme]: {IsletmeAdi} aktif ilan durumu kaydedildi.";
        }
    }

    public class VatandasKullanicisi : Kullanici
    {
        public double KazandigiKarbonPuan { get; set; }

        public VatandasKullanicisi()
        {
            yetkiKodu = "VATANDAS";
        }

        public override string YetkiBilgisiGetir()
        {
            return $"Vatandaş / Öğrenci | Çevre Puanı: {KazandigiKarbonPuan:F1} kg CO2";
        }

        // CikisYap() override edilmediği için doğrudan taban sınıftaki virtual metot çalışır.
    }
}
