using System;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using OtelRezervasyonSistemi.Forms;

namespace OtelRezervasyonSistemi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Modern DevExpress Teması
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI, SkinSvgPalette.WXI.Darkness);
            SkinManager.EnableFormSkins();

            // Eski form yerine yeni Ribbon + Sekmeli Ana Ekranı başlat
            Application.Run(new ModernAnaForm());
        }
    }
}