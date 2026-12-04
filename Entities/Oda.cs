namespace OtelRezervasyonSistemi.Entities
{
    public class Oda : BaseEntity
    {
        public string OdaNo { get; set; } = string.Empty;
        public string Tip { get; set; } = string.Empty;
        public decimal GunlukFiyat { get; set; }
        public bool DoluMu { get; set; }
    }
}