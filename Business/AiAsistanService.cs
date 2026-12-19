using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace OtelRezervasyonSistemi.Business
{
    public class OdaOzet
    {
        public int Id { get; set; }
        public string OdaNo { get; set; } = "";
        public string Tip { get; set; } = "";
        public decimal GunlukFiyat { get; set; }
    }

    public class OdaOneriSonuc
    {
        public int OdaId { get; set; }
        public string Oda { get; set; } = "";
        public string Gerekce { get; set; } = "";
        public decimal TahminiToplam { get; set; }
    }

    public class AiAsistanService
    {
        private static readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        private readonly string _apiKey;

        public AiAsistanService()
        {
            _apiKey = ApiAnahtariniOku();
        }

        private string ApiAnahtariniOku()
        {
            try
            {
                var yol = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
                if (!File.Exists(yol)) return "";
                using var doc = JsonDocument.Parse(File.ReadAllText(yol));
                if (doc.RootElement.TryGetProperty("GeminiApiKey", out var prop))
                    return prop.GetString()?.Trim() ?? "";
            }
            catch { }
            return "";
        }

        // 1) ODA ÖNERİ ASİSTANI (Gemini API + Kural Tabanlı Yedek)
        public async Task<(List<OdaOneriSonuc> Oneriler, string MotorBilgisi)> OdaOnerAsync(
            string ihtiyac, int gunSayisi, List<OdaOzet> musaitOdalar)
        {
            if (musaitOdalar == null || musaitOdalar.Count == 0)
                return (new List<OdaOneriSonuc>(), "Müsait oda bulunamadı.");

            if (gunSayisi < 1) gunSayisi = 1;

            if (!string.IsNullOrWhiteSpace(_apiKey) && !_apiKey.Contains("BURAYA_"))
            {
                try
                {
                    var odaListesiMetni = string.Join("\n", musaitOdalar.Select(o =>
                        $"- Id:{o.Id} | Oda:{o.OdaNo} ({o.Tip}) | Günlük:{o.GunlukFiyat} TL | {gunSayisi} Gün:{o.GunlukFiyat * gunSayisi} TL"));

                    var prompt = $@"Sen bir otel resepsiyon yapay zeka asistanısın.
Müşteri ihtiyacı: ""{ihtiyac}""
Konaklama süresi: {gunSayisi} gün.
Müsait odalar:
{odaListesiMetni}

En uygun en fazla 3 odayı seç ve SADECE şu formatta satır satır yaz (başka açıklama ekleme):
Id|Kısa Türkçe gerekçe";

                    var yanit = await GeminiyeSorAsync(prompt);
                    var oneriler = new List<OdaOneriSonuc>();

                    foreach (var satir in yanit.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                    {
                        var parca = satir.Split('|');
                        if (parca.Length >= 2 && int.TryParse(new string(parca[0].Where(char.IsDigit).ToArray()), out int id))
                        {
                            var oda = musaitOdalar.FirstOrDefault(o => o.Id == id);
                            if (oda != null && !oneriler.Any(x => x.OdaId == id))
                            {
                                oneriler.Add(new OdaOneriSonuc
                                {
                                    OdaId = oda.Id,
                                    Oda = $"{oda.OdaNo} - {oda.Tip}",
                                    Gerekce = parca[1].Trim(),
                                    TahminiToplam = oda.GunlukFiyat * gunSayisi
                                });
                            }
                        }
                    }

                    if (oneriler.Count > 0)
                        return (oneriler, "Motor: Google Gemini AI");
                }
                catch (Exception ex)
                {
                    return (KuralTabanliOner(ihtiyac, gunSayisi, musaitOdalar),
                        $"Motor: Kural tabanlı (Gemini API yanıt vermedi: {ex.Message})");
                }
            }

            return (KuralTabanliOner(ihtiyac, gunSayisi, musaitOdalar),
                "Motor: Kural tabanlı (API anahtarı tanımlı değil)");
        }

        private List<OdaOneriSonuc> KuralTabanliOner(string ihtiyac, int gunSayisi, List<OdaOzet> musaitOdalar)
        {
            var metin = (ihtiyac ?? "").ToLowerInvariant();
            IEnumerable<OdaOzet> sirali = musaitOdalar;

            if (metin.Contains("ucuz") || metin.Contains("ekonomik") || metin.Contains("bütçe"))
                sirali = musaitOdalar.OrderBy(o => o.GunlukFiyat);
            else if (metin.Contains("lüks") || metin.Contains("suit") || metin.Contains("vip"))
                sirali = musaitOdalar.OrderByDescending(o => o.GunlukFiyat);
            else if (metin.Contains("aile") || metin.Contains("geniş"))
                sirali = musaitOdalar.OrderByDescending(o => o.Tip.ToLowerInvariant().Contains("aile")).ThenBy(o => o.GunlukFiyat);
            else
                sirali = musaitOdalar.OrderBy(o => o.GunlukFiyat);

            return sirali.Take(3).Select(o => new OdaOneriSonuc
            {
                OdaId = o.Id,
                Oda = $"{o.OdaNo} - {o.Tip}",
                Gerekce = "Müsait ve talebinize uygun fiyat/performans seçeneği.",
                TahminiToplam = o.GunlukFiyat * gunSayisi
            }).ToList();
        }

        // 2) YAPAY ZEKA SOHBET BOTU
        public async Task<string> SohbetEtAsync(string soru, string otelOzeti)
        {
            if (string.IsNullOrWhiteSpace(_apiKey) || _apiKey.Contains("BURAYA_"))
                return "Gemini API anahtarı bulunamadı. Lütfen appsettings.json dosyasını kontrol edin.";

            try
            {
                var prompt = $@"Sen bir Otel Rezervasyon Sistemi yapay zeka asistanısın. Kısa, net ve profesyonel Türkçe yanıt ver.
Güncel Otel Durumu:
{otelOzeti}

Kullanıcı Sorusu: {soru}";

                return await GeminiyeSorAsync(prompt);
            }
            catch (Exception ex)
            {
                return $"Şu an yapay zeka servisine ulaşılamıyor ({ex.Message}). Güncel özet:\n{otelOzeti}";
            }
        }

        private async Task<string> GeminiyeSorAsync(string prompt)
        {
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";
            var body = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = prompt } } }
                }
            };

            var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
            var response = await _http.PostAsync(url, content);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"HTTP {(int)response.StatusCode}");

            using var doc = JsonDocument.Parse(json);
            return doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? "";
        }
    }
}