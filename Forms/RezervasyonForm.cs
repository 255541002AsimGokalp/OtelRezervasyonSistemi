using DevExpress.XtraEditors;
using OtelRezervasyonSistemi.Business;
using System;
using System.Linq;
using System.Windows.Forms;

namespace OtelRezervasyonSistemi.Forms
{
    public partial class RezervasyonForm : Form
    {
        private readonly RezervasyonService _rezervasyonService;
        private readonly OdaService _odaService;
        private readonly MusteriService _musteriService;

        public RezervasyonForm()
        {
            InitializeComponent();
            _rezervasyonService = new RezervasyonService();
            _odaService = new OdaService();
            _musteriService = new MusteriService();

            // Varsayılan tarihler (Bugün - Yarın)
            dtGiris.DateTime = DateTime.Today;
            dtCikis.DateTime = DateTime.Today.AddDays(1);

            btnRezervasyonYap.Click += BtnRezervasyonYap_Click;
            btnIptalEt.Click += BtnIptalEt_Click;

            VerileriYukle();
        }

        private void VerileriYukle()
        {
            lkpOda.Properties.NullText = "Oda seçiniz...";
            lkpMusteri.Properties.NullText = "Müşteri seçiniz...";

            // Sadece müsait odaları getir
            lkpOda.Properties.DataSource = _odaService.MusaitOdalariGetir();
            lkpOda.Properties.DisplayMember = "OdaNo";
            lkpOda.Properties.ValueMember = "Id";
            lkpOda.EditValue = null;

            // Müşterileri getir
            lkpMusteri.Properties.DataSource = _musteriService.TumunuGetir();
            lkpMusteri.Properties.DisplayMember = "AdSoyad";
            lkpMusteri.Properties.ValueMember = "Id";
            lkpMusteri.EditValue = null;

            // Rezervasyonları tabloda okunaklı göster
            gridRezervasyonlar.DataSource = _rezervasyonService.TumunuGetir()
                .Select(r => new
                {
                    r.Id,
                    OdaNo = r.Oda != null ? r.Oda.OdaNo : "-",
                    Musteri = r.Musteri != null ? r.Musteri.AdSoyad : "-",
                    r.GirisTarihi,
                    r.CikisTarihi,
                    r.ToplamTutar
                })
                .ToList();
        }

        private void BtnRezervasyonYap_Click(object? sender, EventArgs e)
        {
            try
            {
                if (lkpOda.EditValue == null || lkpMusteri.EditValue == null)
                {
                    XtraMessageBox.Show("Lütfen oda ve müşteri seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int odaId = Convert.ToInt32(lkpOda.EditValue);
                int musteriId = Convert.ToInt32(lkpMusteri.EditValue);

                _rezervasyonService.RezervasyonYap(odaId, musteriId, dtGiris.DateTime, dtCikis.DateTime);
                VerileriYukle();

                XtraMessageBox.Show("Rezervasyon başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnIptalEt_Click(object? sender, EventArgs e)
        {
            var idObj = gridView1.GetFocusedRowCellValue("Id");
            if (idObj == null)
            {
                XtraMessageBox.Show("Lütfen iptal etmek için tablodan bir rezervasyon seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rezervasyonId = Convert.ToInt32(idObj);
            _rezervasyonService.IptalEt(rezervasyonId);
            VerileriYukle();

            XtraMessageBox.Show("Rezervasyon iptal edildi ve oda tekrar müsait duruma getirildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}