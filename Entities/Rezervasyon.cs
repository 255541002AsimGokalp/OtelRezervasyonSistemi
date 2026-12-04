using System;

namespace OtelRezervasyonSistemi.Entities
{
    public class Rezervasyon : BaseEntity
    {
        public int OdaId { get; set; }
        public Oda? Oda { get; set; }

        public int MusteriId { get; set; }
        public Musteri? Musteri { get; set; }

        public DateTime GirisTarihi { get; set; }
        public DateTime CikisTarihi { get; set; }
        public decimal ToplamTutar { get; set; }
    }
}
