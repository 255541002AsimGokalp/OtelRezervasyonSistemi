using System;
using System.Collections.Generic;
using System.Linq;
using OtelRezervasyonSistemi.DataAccess;
using OtelRezervasyonSistemi.Entities;

namespace OtelRezervasyonSistemi.Business
{
    public class MusteriService
    {
        public List<Musteri> TumunuGetir()
        {
            using var db = new OtelDbContext();
            return db.Musteriler.ToList();
        }

        public void Ekle(Musteri musteri)
        {
            if (string.IsNullOrWhiteSpace(musteri.AdSoyad))
                throw new Exception("Müşteri adı soyadı boş olamaz.");
            if (string.IsNullOrWhiteSpace(musteri.TcKimlikNo))
                throw new Exception("TC Kimlik No boş olamaz.");

            using var db = new OtelDbContext();
            db.Musteriler.Add(musteri);
            db.SaveChanges();
        }

        public void Sil(int id)
        {
            using var db = new OtelDbContext();
            var musteri = db.Musteriler.Find(id);
            if (musteri != null)
            {
                db.Musteriler.Remove(musteri);
                db.SaveChanges();
            }
        }
    }
}