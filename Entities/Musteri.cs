namespace OtelRezervasyonSistemi.Entities
{
    public class Musteri : BaseEntity
    {
        public string AdSoyad { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string TcKimlikNo { get; set; } = string.Empty;
    }
}