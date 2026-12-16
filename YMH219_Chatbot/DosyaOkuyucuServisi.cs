using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using UglyToad.PdfPig;

namespace YMH219_Chatbot
{
    public class DosyaIcerikSonucu
    {
        public string DosyaAdi { get; set; }
        public string Uzanti { get; set; }
        public string CikarilanMetin { get; set; }
        public string GorselBase64 { get; set; }
        public bool GorselMi => !string.IsNullOrEmpty(GorselBase64);
    }

    public static class DosyaOkuyucuServisi
    {
        private static readonly HashSet<string> GorselUzantilari = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".png", ".jpg", ".jpeg", ".webp", ".bmp"
        };

        public static DosyaIcerikSonucu DosyaOku(string dosyaYolu)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu) || !File.Exists(dosyaYolu))
                throw new FileNotFoundException("Seçilen dosya bulunamadı.", dosyaYolu);

            string dosyaAdi = Path.GetFileName(dosyaYolu);
            string uzanti = Path.GetExtension(dosyaYolu).ToLowerInvariant();

            if (GorselUzantilari.Contains(uzanti))
            {
                byte[] bytes = File.ReadAllBytes(dosyaYolu);
                return new DosyaIcerikSonucu
                {
                    DosyaAdi = dosyaAdi,
                    Uzanti = uzanti,
                    GorselBase64 = Convert.ToBase64String(bytes),
                    CikarilanMetin = $"[Görsel dosya eklendi: {dosyaAdi}]"
                };
            }

            if (uzanti == ".pdf")
            {
                string pdfMetni = PdfOku(dosyaYolu);
                return new DosyaIcerikSonucu
                {
                    DosyaAdi = dosyaAdi,
                    Uzanti = uzanti,
                    CikarilanMetin = pdfMetni
                };
            }

            if (uzanti == ".docx")
            {
                string docxMetni = DocxOku(dosyaYolu);
                return new DosyaIcerikSonucu
                {
                    DosyaAdi = dosyaAdi,
                    Uzanti = uzanti,
                    CikarilanMetin = docxMetni
                };
            }

            // Diğer tüm dosya uzantıları (.txt, .cs, .py, .json, .csv, .md, .xml, .sql vb.)
            string metin = GenelMetinOku(dosyaYolu);
            return new DosyaIcerikSonucu
            {
                DosyaAdi = dosyaAdi,
                Uzanti = uzanti,
                CikarilanMetin = metin
            };
        }

        private static string PdfOku(string dosyaYolu)
        {
            var sb = new StringBuilder();
            using (PdfDocument document = PdfDocument.Open(dosyaYolu))
            {
                foreach (var page in document.GetPages())
                {
                    sb.AppendLine($"--- Sayfa {page.Number} ---");
                    sb.AppendLine(page.Text);
                }
            }

            string sonuc = sb.ToString().Trim();
            if (string.IsNullOrWhiteSpace(sonuc))
                throw new InvalidOperationException("PDF dosyasından okunabilir metin çıkarılamadı (taranmış görüntü PDF olabilir).");

            return sonuc;
        }

        private static string DocxOku(string dosyaYolu)
        {
            using ZipArchive archive = ZipFile.OpenRead(dosyaYolu);
            ZipArchiveEntry entry = archive.GetEntry("word/document.xml");
            if (entry == null)
                throw new InvalidDataException("Geçerli bir .docx içeriği bulunamadı.");

            using Stream stream = entry.Open();
            XDocument xdoc = XDocument.Load(stream);
            XNamespace w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

            var paragraflar = xdoc.Descendants(w + "p")
                .Select(p => string.Concat(p.Descendants(w + "t").Select(t => t.Value)))
                .Where(satir => !string.IsNullOrWhiteSpace(satir));

            string sonuc = string.Join(Environment.NewLine, paragraflar);
            if (string.IsNullOrWhiteSpace(sonuc))
                throw new InvalidOperationException("Word belgesinde okunabilir metin bulunamadı.");

            return sonuc;
        }

        private static string GenelMetinOku(string dosyaYolu)
        {
            byte[] hamVeri = File.ReadAllBytes(dosyaYolu);
            if (hamVeri.Length == 0)
                throw new InvalidOperationException("Seçilen dosya boş.");

            // İkili (binary) dosya kontrolü (ilk 4 KB içinde null byte varsa metin değildir)
            int kontrolUzunlugu = Math.Min(hamVeri.Length, 4096);
            for (int i = 0; i < kontrolUzunlugu; i++)
            {
                if (hamVeri[i] == 0)
                {
                    throw new NotSupportedException(
                        $"'{Path.GetFileName(dosyaYolu)}' ikili (binary) bir dosya. Metin tabanlı dosyalar, PDF, DOCX ve görseller doğrudan okunabilir.");
                }
            }

            return File.ReadAllText(dosyaYolu, Encoding.UTF8);
        }
    }
}