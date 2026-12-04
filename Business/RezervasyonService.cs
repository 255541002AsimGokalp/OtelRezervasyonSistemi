using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using OtelRezervasyonSistemi.DataAccess;
using OtelRezervasyonSistemi.Entities;

namespace OtelRezervasyonSistemi.Business
{
    public class RezervasyonService
    {
        public List<Rezervasyon> TumunuGetir()
        {
            using var db = new OtelDbContext();
            return db.Rezervasyonlar
                .Include(r => r.Oda)
                .Include(r => r.Musteri)
                .ToList();
        }

        public void RezervasyonYap(int odaId, int musteriId, DateTime giris, DateTime cikis)
        {
            if (cikis.Date <= giris.Date)
                throw new Exception("Çıkış tarihi, giriş tarihinden sonra olmalıdır.");

            using var db = new OtelDbContext();
            var oda = db.Odalar.Find(odaId);
            if (oda == null)
                throw new Exception("Seçilen oda bulunamadı.");
            if (oda.DoluMu)
                throw new Exception("Bu oda şu an dolu.");

            int gunSayisi = (cikis.Date - giris.Date).Days;
            var rezervasyon = new Rezervasyon
            {
                OdaId = odaId,
                MusteriId = musteriId,
                GirisTarihi = giris.Date,
                CikisTarihi = cikis.Date,
                ToplamTutar = gunSayisi * oda.GunlukFiyat
            };

            oda.DoluMu = true;
            db.Rezervasyonlar.Add(rezervasyon);
            db.SaveChanges();
        }

        public void IptalEt(int rezervasyonId)
        {
            using var db = new OtelDbContext();
            var rez = db.Rezervasyonlar.Find(rezervasyonId);
            if (rez != null)
            {
                var oda = db.Odalar.Find(rez.OdaId);
                if (oda != null) oda.DoluMu = false;

                db.Rezervasyonlar.Remove(rez);
                db.SaveChanges();
            }
        }
    }
}