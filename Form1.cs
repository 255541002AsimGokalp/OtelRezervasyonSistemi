using OtelRezervasyonSistemi.Business;
using System;
using System.Linq;
using System.Windows.Forms;

namespace OtelRezervasyonSistemi
{
    public partial class Form1 : Form
    {
        private readonly OdaService _odaService = new OdaService();
        private readonly MusteriService _musteriService = new MusteriService();
        private readonly RezervasyonService _rezervasyonService = new RezervasyonService();

        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            btnMusteriler.Click += (s, e) =>
            {
                using var musteriForm = new Forms.MusteriForm();
                musteriForm.ShowDialog();
                IstatistikleriGuncelle();
            };

            btnRezervasyonlar.Click += (s, e) =>
            {
                using var rezervasyonForm = new Forms.RezervasyonForm();
                rezervasyonForm.ShowDialog();
                IstatistikleriGuncelle();
            };

            IstatistikleriGuncelle();
        }

        private void btnOdalar_Click(object sender, EventArgs e)
        {
            using var odaForm = new Forms.OdaForm();
            odaForm.ShowDialog();
            IstatistikleriGuncelle();
        }

        private void IstatistikleriGuncelle()
        {
            var odalar = _odaService.TumunuGetir();
            var musteriler = _musteriService.TumunuGetir();
            var rezervasyonlar = _rezervasyonService.TumunuGetir();

            int toplamOda = odalar.Count;
            int musaitOda = odalar.Count(o => !o.DoluMu);
            decimal toplamGelir = rezervasyonlar.Sum(r => r.ToplamTutar);

            lblToplamOda.Text = $"Toplam Oda: {toplamOda}";
            lblMusaitOda.Text = $"Müsait Oda: {musaitOda}";
            lblMusteriSayisi.Text = $"Kayıtlı Müşteri: {musteriler.Count}";
            lblToplamGelir.Text = $"Toplam Gelir: {toplamGelir:N2} TL";
        }
    }
}
