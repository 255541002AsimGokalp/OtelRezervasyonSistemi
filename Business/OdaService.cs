using System;
using System.Collections.Generic;
using System.Linq;
using OtelRezervasyonSistemi.DataAccess;
using OtelRezervasyonSistemi.Entities;

namespace OtelRezervasyonSistemi.Business
{
    public class OdaService
    {
        public List<Oda> TumunuGetir()
        {
            using var db = new OtelDbContext();
            return db.Odalar.ToList();
        }

        public List<Oda> MusaitOdalariGetir()
        {
            using var db = new OtelDbContext();
            return db.Odalar.Where(o => !o.DoluMu).ToList();
        }

        public void Ekle(Oda oda)
        {
            if (string.IsNullOrWhiteSpace(oda.OdaNo))
                throw new Exception("Oda numarası boş olamaz.");
            if (oda.GunlukFiyat <= 0)
                throw new Exception("Günlük fiyat 0'dan büyük olmalıdır.");

            using var db = new OtelDbContext();
            if (db.Odalar.Any(o => o.OdaNo == oda.OdaNo))
                throw new Exception("Bu oda numarası zaten kayıtlı.");

            db.Odalar.Add(oda);
            db.SaveChanges();
        }

        public void Sil(int id)
        {
            using var db = new OtelDbContext();
            var oda = db.Odalar.Find(id);
            if (oda != null)
            {
                db.Odalar.Remove(oda);
                db.SaveChanges();
            }
        }
    }
}