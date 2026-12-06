using DevExpress.XtraEditors;
using OtelRezervasyonSistemi.Business;
using OtelRezervasyonSistemi.Entities;
using System;
using System.Windows.Forms;

namespace OtelRezervasyonSistemi.Forms
{
    public partial class OdaForm : Form
    {
        private readonly OdaService _odaService;

        public OdaForm()
        {
            InitializeComponent();
            _odaService = new OdaService();

            // Oda tiplerini doldur
            cmbOdaTipi.Properties.Items.AddRange(new string[] { "Tek Kişilik", "Çift Kişilik", "Suit", "Aile Odası" });
            cmbOdaTipi.SelectedIndex = 0;

            // Buton tıklama olaylarını bağla
            btnEkle.Click += BtnEkle_Click;
            btnSil.Click += BtnSil_Click;

            OdalariListele();
        }

        private void OdalariListele()
        {
            gridOdalar.DataSource = _odaService.TumunuGetir();
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                var yeniOda = new Oda
                {
                    OdaNo = txtOdaNo.Text.Trim(),
                    Tip = cmbOdaTipi.Text,
                    GunlukFiyat = spnFiyat.Value,
                    DoluMu = false
                };

                _odaService.Ekle(yeniOda);
                OdalariListele();

                txtOdaNo.Text = "";
                spnFiyat.Value = 0;
                XtraMessageBox.Show("Oda başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            var seciliOda = gridView1.GetFocusedRow() as Oda;
            if (seciliOda == null)
            {
                XtraMessageBox.Show("Lütfen silmek için tablodan bir oda seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _odaService.Sil(seciliOda.Id);
            OdalariListele();
            XtraMessageBox.Show("Oda silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}