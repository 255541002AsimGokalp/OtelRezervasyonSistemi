using DevExpress.XtraEditors;
using OtelRezervasyonSistemi.Business;
using OtelRezervasyonSistemi.Entities;
using System;
using System.Windows.Forms;

namespace OtelRezervasyonSistemi.Forms
{
    public partial class MusteriForm : Form
    {
        private readonly MusteriService _musteriService;

        public MusteriForm()
        {
            InitializeComponent();
            _musteriService = new MusteriService();

            btnEkle.Click += BtnEkle_Click;
            btnSil.Click += BtnSil_Click;

            MusterileriListele();
        }

        private void MusterileriListele()
        {
            gridMusteriler.DataSource = _musteriService.TumunuGetir();
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                var yeniMusteri = new Musteri
                {
                    AdSoyad = txtAdSoyad.Text.Trim(),
                    Telefon = txtTelefon.Text.Trim(),
                    TcKimlikNo = txtTcKimlikNo.Text.Trim()
                };

                _musteriService.Ekle(yeniMusteri);
                MusterileriListele();

                txtAdSoyad.Text = "";
                txtTelefon.Text = "";
                txtTcKimlikNo.Text = "";
                XtraMessageBox.Show("Müşteri başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            var seciliMusteri = gridView1.GetFocusedRow() as Musteri;
            if (seciliMusteri == null)
            {
                XtraMessageBox.Show("Lütfen silmek için tablodan bir müşteri seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _musteriService.Sil(seciliMusteri.Id);
            MusterileriListele();
            XtraMessageBox.Show("Müşteri silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
