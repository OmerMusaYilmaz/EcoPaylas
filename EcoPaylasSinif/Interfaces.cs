namespace EcoPaylasSinif
{
    // Giriş doğrulama sözleşmesi
    public interface IGirisYapabilir
    {
        bool GirisDogrula(string kullaniciAdi, string sifre);
    }

    // Sürdürülebilirlik raporu oluşturma sözleşmesi
    public interface IRaporlanabilir
    {
        string RaporSatiriOlustur();
    }

    // Gıda stok yönetimi sözleşmesi
    public interface IStokYonetilebilir
    {
        bool StokYeterliMi(double istenenKg);
        void StokDus(double dusulenKg);
    }
}
