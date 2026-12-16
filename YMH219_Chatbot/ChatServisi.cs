using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace YMH219_Chatbot
{
    public class ChatServisi : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly List<ChatMesaj> _gecmis;
        private string _sistemRolu;
        private bool _disposed;

        public string EndpointUrl { get; set; }
        public string ModelAdi { get; set; }

        public string SistemRolu
        {
            get => _sistemRolu;
            set => _sistemRolu = value ?? string.Empty;
        }

        public IReadOnlyList<ChatMesaj> Gecmis => _gecmis.AsReadOnly();

        public ChatServisi(
            string endpointUrl = "http://localhost:11434/api/chat",
            string modelAdi = "gemma2:2b",
            string sistemRolu = "Sen yardımsever ve açık anlatımlı bir yazılım geliştirme asistanısın.",
            TimeSpan? timeout = null)
        {
            EndpointUrl = endpointUrl;
            ModelAdi = modelAdi;
            _sistemRolu = sistemRolu;
            _gecmis = new List<ChatMesaj>();

            _httpClient = new HttpClient
            {
                Timeout = timeout ?? TimeSpan.FromSeconds(120)
            };
        }

        public void GecmisiTemizle()
        {
            _gecmis.Clear();
        }

        public void DosyaBaglamiEkle(DosyaIcerikSonucu dosyaSonucu)
        {
            if (dosyaSonucu == null)
                throw new ArgumentNullException(nameof(dosyaSonucu));

            if (dosyaSonucu.GorselMi)
            {
                string gorselMesaj = $"[Kullanıcı '{dosyaSonucu.DosyaAdi}' adlı görseli sohbete ekledi. Sonraki sorularda bu görseli analiz et.]";
                _gecmis.Add(new ChatMesaj("user", gorselMesaj, new List<string> { dosyaSonucu.GorselBase64 }));
                return;
            }

            if (string.IsNullOrWhiteSpace(dosyaSonucu.CikarilanMetin))
                throw new InvalidOperationException("Dosyadan okunabilir içerik çıkarılamadı.");

            const int maksKarakter = 12000;
            string islenmisIcerik = dosyaSonucu.CikarilanMetin.Length > maksKarakter
                ? dosyaSonucu.CikarilanMetin.Substring(0, maksKarakter) + "\n...[Dosya uzun olduğu için ilk 12.000 karakter alındı]..."
                : dosyaSonucu.CikarilanMetin;

            string baglamMesaji =
                $"[Kullanıcı '{dosyaSonucu.DosyaAdi}' adlı dosyayı sohbete yükledi. Sonraki sorularda bu dosya içeriğini dikkate al:]\n\n{islenmisIcerik}";

            _gecmis.Add(new ChatMesaj("user", baglamMesaji));
        }

        public async Task<string> MesajGonderAsync(string kullaniciMesaji, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(kullaniciMesaji))
                throw new ArgumentException("Boş mesaj gönderilemez.", nameof(kullaniciMesaji));

            if (string.IsNullOrWhiteSpace(ModelAdi))
                throw new InvalidOperationException("Lütfen geçerli bir model adı seçin veya girin.");

            var yeniKullaniciMesaji = new ChatMesaj("user", kullaniciMesaji.Trim());
            _gecmis.Add(yeniKullaniciMesaji);

            try
            {
                var istekMesajlari = new List<object>();

                if (!string.IsNullOrWhiteSpace(_sistemRolu))
                {
                    istekMesajlari.Add(new
                    {
                        role = "system",
                        content = _sistemRolu.Trim()
                    });
                }

                foreach (var m in _gecmis)
                {
                    if (m.GorsellerBase64 != null && m.GorsellerBase64.Count > 0)
                    {
                        istekMesajlari.Add(new
                        {
                            role = m.Rol,
                            content = m.Icerik,
                            images = m.GorsellerBase64
                        });
                    }
                    else
                    {
                        istekMesajlari.Add(new
                        {
                            role = m.Rol,
                            content = m.Icerik
                        });
                    }
                }

                var govdeObjesi = new
                {
                    model = ModelAdi.Trim(),
                    messages = istekMesajlari,
                    stream = false
                };

                string jsonGovde = JsonSerializer.Serialize(govdeObjesi);
                using var icerik = new StringContent(jsonGovde, Encoding.UTF8, "application/json");

                using HttpResponseMessage yanit = await _httpClient.PostAsync(EndpointUrl, icerik, cancellationToken);
                string yanitMetni = await yanit.Content.ReadAsStringAsync(cancellationToken);

                if (!yanit.IsSuccessStatusCode)
                {
                    throw new HttpRequestException(
                        $"Ollama servisi hata döndürdü ({(int)yanit.StatusCode} {yanit.ReasonPhrase}). Detay: {yanitMetni}");
                }

                using JsonDocument doc = JsonDocument.Parse(yanitMetni);
                JsonElement root = doc.RootElement;

                if (!root.TryGetProperty("message", out JsonElement messageElement) ||
                    !messageElement.TryGetProperty("content", out JsonElement contentElement))
                {
                    throw new JsonException("Servis yanıtında beklenen 'message.content' alanı bulunamadı.");
                }

                string botYaniti = contentElement.GetString() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(botYaniti))
                {
                    throw new InvalidOperationException("Model boş bir yanıt döndürdü.");
                }

                _gecmis.Add(new ChatMesaj("assistant", botYaniti));
                return botYaniti;
            }
            catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                _gecmis.Remove(yeniKullaniciMesaji);
                throw new TimeoutException("İstek zaman aşımına uğradı. Model yanıtı beklenenden uzun sürdü.", ex);
            }
            catch (HttpRequestException ex)
            {
                _gecmis.Remove(yeniKullaniciMesaji);
                throw new HttpRequestException(
                    "Ollama servisine bağlanılamadı. Ollama'nın çalıştığından ve seçili modelin bu dosya türünü desteklediğinden emin olun.", ex);
            }
            catch (JsonException ex)
            {
                _gecmis.Remove(yeniKullaniciMesaji);
                throw new JsonException("Servisten gelen JSON yanıtı çözümlenirken hata oluştu.", ex);
            }
            catch
            {
                _gecmis.Remove(yeniKullaniciMesaji);
                throw;
            }
        }

        public void GecmisiKaydet(string dosyaYolu)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu))
                throw new ArgumentException("Geçerli bir dosya yolu belirtilmelidir.", nameof(dosyaYolu));

            var secenekler = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(_gecmis, secenekler);
            File.WriteAllText(dosyaYolu, json, Encoding.UTF8);
        }

        public List<ChatMesaj> GecmisiYukle(string dosyaYolu)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu) || !File.Exists(dosyaYolu))
                throw new FileNotFoundException("Seçilen sohbet geçmişi dosyası bulunamadı.", dosyaYolu);

            try
            {
                string json = File.ReadAllText(dosyaYolu, Encoding.UTF8);
                var yuklenen = JsonSerializer.Deserialize<List<ChatMesaj>>(json) ?? new List<ChatMesaj>();

                _gecmis.Clear();
                foreach (var mesaj in yuklenen)
                {
                    if (!string.IsNullOrWhiteSpace(mesaj.Rol) && mesaj.Icerik != null)
                    {
                        _gecmis.Add(mesaj);
                    }
                }

                return new List<ChatMesaj>(_gecmis);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException(
                    "Seçilen dosya geçerli bir JSON sohbet geçmişi formatında değil.", ex);
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _httpClient.Dispose();
                _disposed = true;
            }
        }
    }
}