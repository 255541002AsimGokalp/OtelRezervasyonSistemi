using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraTabbedMdi;

namespace OtelRezervasyonSistemi.Forms
{
    public class ModernAnaForm : XtraForm
    {
        private XtraTabbedMdiManager mdiManager = null!;

        public ModernAnaForm()
        {
            Text = "Otel Rezervasyon ve Yönetim Sistemi";
            WindowState = FormWindowState.Maximized;
            IsMdiContainer = true;

            SidebarArayuzuKur();
            Load += (s, e) => FormAc<AiAsistanForm>();
        }

        private void SidebarArayuzuKur()
        {
            mdiManager = new XtraTabbedMdiManager { MdiParent = this };

            // Sol Yan Menü Paneli
            var sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = Color.FromArgb(24, 30, 54),
                Padding = new Padding(12)
            };

            // Logo / Başlık
            var lblLogo = new Label
            {
                Text = "OTEL YÖNETİM\nSİSTEMİ",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 75,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Menü Butonları
            var btnOdalar = MenuButonuOlustur("🛏️  Oda Yönetimi", () => FormAc<OdaForm>());
            var btnMusteriler = MenuButonuOlustur("👥  Müşteri Yönetimi", () => FormAc<MusteriForm>());
            var btnRezervasyon = MenuButonuOlustur("📅  Rezervasyonlar", () => FormAc<RezervasyonForm>());
            var btnAi = MenuButonuOlustur("🤖  AI Asistan & Sohbet", () => FormAc<AiAsistanForm>(), vurgu: true);

            // Alt Bilgi
            var lblAlt = new Label
            {
                Text = "DevExpress + Gemini AI\nv2.0",
                ForeColor = Color.FromArgb(140, 155, 190),
                Font = new Font("Segoe UI", 8.5f),
                Dock = DockStyle.Bottom,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Dock = Top olduğu için ters sırada eklenir
            sidebar.Controls.Add(lblAlt);
            sidebar.Controls.Add(btnAi);
            sidebar.Controls.Add(btnRezervasyon);
            sidebar.Controls.Add(btnMusteriler);
            sidebar.Controls.Add(btnOdalar);
            sidebar.Controls.Add(lblLogo);

            Controls.Add(sidebar);
        }

        private SimpleButton MenuButonuOlustur(string baslik, Action tiklama, bool vurgu = false)
        {
            var btn = new SimpleButton
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 48,
                Cursor = Cursors.Hand
            };
            btn.Appearance.BackColor = vurgu ? Color.FromArgb(0, 122, 204) : Color.FromArgb(35, 44, 75);
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;
            btn.Appearance.Options.UseTextOptions = true;
            btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Flat;
            btn.Padding = new Padding(8, 0, 0, 0);
            btn.Click += (s, e) => tiklama();

            // Butonlar arası boşluk için sarmalayıcı yerine margin benzeri alt boşluk
            btn.AppearanceHovered.BackColor = Color.FromArgb(52, 65, 110);
            btn.AppearanceHovered.Options.UseBackColor = true;
            return btn;
        }

        private void FormAc<T>() where T : Form, new()
        {
            var acikForm = MdiChildren.FirstOrDefault(f => f is T);
            if (acikForm != null)
            {
                acikForm.Activate();
                return;
            }

            var yeniForm = new T { MdiParent = this };
            yeniForm.Show();
        }
    }
}