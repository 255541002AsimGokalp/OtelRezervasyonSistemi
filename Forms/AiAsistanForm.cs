using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using OtelRezervasyonSistemi.Business;

namespace OtelRezervasyonSistemi.Forms
{
    public class AiAsistanForm : XtraForm
    {
        private readonly AiAsistanService _aiService = new AiAsistanService();
        private readonly OdaService _odaService = new OdaService();
        private readonly MusteriService _musteriService = new MusteriService();
        private readonly RezervasyonService _rezervasyonService = new RezervasyonService();

        // Oda Öneri Kontrolleri
        private MemoEdit txtIhtiyac = null!;
        private DateEdit dtGiris = null!;
        private DateEdit dtCikis = null!;
        private SimpleButton btnOner = null!;
        private GridControl gridOneriler = null!;
        private GridView gridViewOneriler = null!;
        private LabelControl lblMotorDurum = null!;

        // Sohbet Botu Kontrolleri
        private MemoEdit txtSohbetGecmisi = null!;
        private TextEdit txtSoru = null!;
        private SimpleButton btnGonder = null!;

        public AiAsistanForm()
        {
            Text = "AI Oda Asistanı & Sohbet";
            Size = new Size(950, 620);
            ArayuzuKur();
        }

        private void ArayuzuKur()
        {
            var tabControl = new XtraTabControl { Dock = DockStyle.Fill };

            // --- SEKME 1: ODA ÖNERİ ASİSTANI ---
            var tabOneri = new XtraTabPage { Text = "Akıllı Oda Öneri Asistanı" };
            var panelUst = new PanelControl { Dock = DockStyle.Top, Height = 215, Padding = new Padding(12) };

            var lblIhtiyac = new LabelControl { Text = "İhtiyacınız (örn: 2 kişilik ekonomik oda veya geniş aile suiti):", Location = new Point(14, 12) };
            txtIhtiyac = new MemoEdit
            {
                Location = new Point(14, 32),
                Size = new Size(880, 58),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            txtIhtiyac.Properties.NullValuePrompt = "Örn: Bütçe dostu, sessiz bir oda arıyorum...";

            var lblGiris = new LabelControl { Text = "Giriş Tarihi:", Location = new Point(14, 102) };
            dtGiris = new DateEdit { Location = new Point(100, 99), Width = 180, DateTime = DateTime.Today };

            var lblCikis = new LabelControl { Text = "Çıkış Tarihi:", Location = new Point(300, 102) };
            dtCikis = new DateEdit { Location = new Point(386, 99), Width = 180, DateTime = DateTime.Today.AddDays(3) };

            btnOner = new SimpleButton
            {
                Text = "Yapay Zeka ile Oda Öner",
                Location = new Point(14, 142),
                Size = new Size(880, 38),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            btnOner.Appearance.BackColor = Color.FromArgb(46, 125, 50);
            btnOner.Appearance.ForeColor = Color.White;
            btnOner.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnOner.Appearance.Options.UseBackColor = true;
            btnOner.Appearance.Options.UseForeColor = true;
            btnOner.Appearance.Options.UseFont = true;
            btnOner.Click += BtnOner_Click;

            var lblOneriler = new LabelControl { Text = "Önerilen Odalar:", Location = new Point(14, 190) };
            panelUst.Controls.AddRange(new Control[] { lblIhtiyac, txtIhtiyac, lblGiris, dtGiris, lblCikis, dtCikis, btnOner, lblOneriler });

            gridOneriler = new GridControl { Dock = DockStyle.Fill };
            gridViewOneriler = new GridView(gridOneriler);
            gridOneriler.MainView = gridViewOneriler;
            gridViewOneriler.OptionsBehavior.Editable = false;
            gridViewOneriler.OptionsView.ShowAutoFilterRow = true;

            lblMotorDurum = new LabelControl
            {
                Text = "Motor: Hazır (Google Gemini AI + Kural Tabanlı Yedek)",
                Dock = DockStyle.Bottom,
                Padding = new Padding(10, 6, 10, 6)
            };

            tabOneri.Controls.Add(gridOneriler);
            tabOneri.Controls.Add(panelUst);
            tabOneri.Controls.Add(lblMotorDurum);

            // --- SEKME 2: AI SOHBET BOTU ---
            var tabSohbet = new XtraTabPage { Text = "AI Otel Sohbet Botu" };

            txtSohbetGecmisi = new MemoEdit { Dock = DockStyle.Fill };
            txtSohbetGecmisi.Properties.ReadOnly = true;
            txtSohbetGecmisi.Properties.ScrollBars = ScrollBars.Vertical;
            txtSohbetGecmisi.Properties.Appearance.Font = new Font("Segoe UI", 10);
            txtSohbetGecmisi.Text = "🤖 Otel AI Asistanı: Merhaba! Müsait odalar, fiyatlar veya genel otel durumu hakkında bana her şeyi sorabilirsiniz.\r\n\r\n";

            var panelAltSohbet = new PanelControl { Dock = DockStyle.Bottom, Height = 56, Padding = new Padding(10) };
            txtSoru = new TextEdit
            {
                Location = new Point(10, 14),
                Size = new Size(760, 28),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top
            };
            txtSoru.Properties.NullValuePrompt = "Sorunuzu yazın (örn: Şu an kaç müsait oda var?) ve Enter'a basın...";
            txtSoru.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; BtnGonder_Click(s, e); } };

            btnGonder = new SimpleButton
            {
                Text = "Gönder",
                Location = new Point(780, 12),
                Size = new Size(120, 30),
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };
            btnGonder.Click += BtnGonder_Click;

            panelAltSohbet.Controls.AddRange(new Control[] { txtSoru, btnGonder });
            tabSohbet.Controls.Add(txtSohbetGecmisi);
            tabSohbet.Controls.Add(panelAltSohbet);

            tabControl.TabPages.Add(tabOneri);
            tabControl.TabPages.Add(tabSohbet);
            Controls.Add(tabControl);
        }

        private async void BtnOner_Click(object? sender, EventArgs e)
        {
            btnOner.Enabled = false;
            lblMotorDurum.Text = "Yapay zeka odaları analiz ediyor...";

            try
            {
                int gunSayisi = Math.Max(1, (dtCikis.DateTime.Date - dtGiris.DateTime.Date).Days);

                var musaitOdalar = _odaService.TumunuGetir()
                    .Where(o => !o.DoluMu)
                    .Select(o => new OdaOzet
                    {
                        Id = o.Id,
                        OdaNo = o.OdaNo,
                        Tip = o.Tip,
                        GunlukFiyat = o.GunlukFiyat
                    }).ToList();

                var (oneriler, motorBilgisi) = await _aiService.OdaOnerAsync(txtIhtiyac.Text, gunSayisi, musaitOdalar);
                gridOneriler.DataSource = oneriler;
                lblMotorDurum.Text = motorBilgisi;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Hata oluştu: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnOner.Enabled = true;
            }
        }

        private async void BtnGonder_Click(object? sender, EventArgs e)
        {
            var soru = txtSoru.Text.Trim();
            if (string.IsNullOrEmpty(soru)) return;

            txtSoru.Text = "";
            btnGonder.Enabled = false;
            txtSohbetGecmisi.Text += $"👤 Siz: {soru}\r\n";

            try
            {
                var odalar = _odaService.TumunuGetir();
                var musteriler = _musteriService.TumunuGetir();
                var rezervasyonlar = _rezervasyonService.TumunuGetir();

                var ozet = $"Toplam Oda: {odalar.Count}, Müsait Oda: {odalar.Count(o => !o.DoluMu)}, " +
                           $"Kayıtlı Müşteri: {musteriler.Count}, Toplam Rezervasyon: {rezervasyonlar.Count}. " +
                           $"Müsait Odalar: " + string.Join(", ", odalar.Where(o => !o.DoluMu).Select(o => $"{o.OdaNo} ({o.Tip} - {o.GunlukFiyat} TL)"));

                var yanit = await _aiService.SohbetEtAsync(soru, ozet);
                txtSohbetGecmisi.Text += $"🤖 Otel AI Asistanı: {yanit}\r\n\r\n";
            }
            catch (Exception ex)
            {
                txtSohbetGecmisi.Text += $"⚠️ Hata: {ex.Message}\r\n\r\n";
            }
            finally
            {
                btnGonder.Enabled = true;
                txtSohbetGecmisi.SelectionStart = txtSohbetGecmisi.Text.Length;
                txtSohbetGecmisi.ScrollToCaret();
            }
        }
    }
}