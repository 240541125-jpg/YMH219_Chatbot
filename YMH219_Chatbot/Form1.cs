using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        private readonly ChatServisi _chatServisi;

        private readonly Dictionary<string, string> _hazirRoller = new Dictionary<string, string>
        {
            { "Genel Asistan", "Sen yardımcı, net ve Türkçe yanıt veren bir yapay zeka asistanısın." },
            { "YMH 219 Ders Asistanı", "Sen Nesne Tabanlı Programlama (C# / .NET) dersinde öğrenciye adım adım, anlaşılır örneklerle yardımcı olan bir ders asistanısın." },
            { "Kod İnceleyici", "Sen C# kodlarını inceleyen, OOP prensipleri, hata yönetimi ve okunabilirlik konusunda yapıcı öneriler veren bir kıdemli yazılımcısın." }
        };

        public Form1()
        {
            InitializeComponent();
            _chatServisi = new ChatServisi();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbModel.Items.Clear();
            cmbModel.Items.AddRange(new object[] { "gemma2:2b", "llama3.2", "qwen2.5-coder:7b", "mistral" });
            cmbModel.SelectedIndex = 0;

            cmbRol.Items.Clear();
            foreach (var rolAdi in _hazirRoller.Keys)
            {
                cmbRol.Items.Add(rolAdi);
            }
            cmbRol.SelectedIndex = 0;

            RolUygula();
            SohbetEkraniYenile();
            DurumGuncelle("Hazır (Ollama: http://localhost:11434)", Color.DarkGreen);
        }

        private void RolUygula()
        {
            string seciliRol = cmbRol.SelectedItem?.ToString() ?? "Genel Asistan";
            if (_hazirRoller.TryGetValue(seciliRol, out string talimat))
            {
                _chatServisi.SistemRolu = talimat;
            }
        }

        private void cmbModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(cmbModel.Text))
            {
                _chatServisi.ModelAdi = cmbModel.Text.Trim();
            }
        }

        private void cmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            RolUygula();
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            await MesajGonderIslemiAsync();
        }

        private async void txtMesaj_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await MesajGonderIslemiAsync();
            }
        }

        private async Task MesajGonderIslemiAsync()
        {
            string mesaj = txtMesaj.Text.Trim();
            if (string.IsNullOrWhiteSpace(mesaj))
            {
                MessageBox.Show("Lütfen göndermek için bir mesaj yazın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMesaj.Focus();
                return;
            }

            _chatServisi.ModelAdi = cmbModel.Text.Trim();
            RolUygula();

            EtkilesimKilitle(true);
            DurumGuncelle($"Yanıt bekleniyor ({_chatServisi.ModelAdi})...", Color.DarkOrange);

            MesajSatiriEkle("Siz", mesaj, Color.FromArgb(20, 90, 160));
            txtMesaj.Clear();

            try
            {
                string yanit = await _chatServisi.MesajGonderAsync(mesaj);
                MesajSatiriEkle($"Bot ({_chatServisi.ModelAdi})", yanit, Color.FromArgb(25, 110, 55));
                DurumGuncelle("Yanıt alındı.", Color.DarkGreen);
            }
            catch (Exception ex)
            {
                MesajSatiriEkle("Sistem Uyarısı", ex.Message, Color.Crimson);
                DurumGuncelle("Hata oluştu.", Color.Crimson);
                MessageBox.Show(ex.Message, "Bağlantı / İşlem Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                EtkilesimKilitle(false);
                txtMesaj.Focus();
            }
        }

        private void btnDosyaYukle_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Tüm Dosyalar (*.*)|*.*|Belgeler ve Kod (*.pdf;*.docx;*.txt;*.md;*.cs;*.py;*.json;*.csv)|*.pdf;*.docx;*.txt;*.md;*.cs;*.py;*.json;*.csv|Görseller (*.png;*.jpg;*.jpeg;*.webp;*.bmp)|*.png;*.jpg;*.jpeg;*.webp;*.bmp",
                Title = "Sohbete Dosya Ekle (Tüm Dosyalar)",
                Multiselect = true
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                foreach (string dosyaYolu in ofd.FileNames)
                {
                    try
                    {
                        DosyaIcerikSonucu sonuc = DosyaOkuyucuServisi.DosyaOku(dosyaYolu);
                        _chatServisi.DosyaBaglamiEkle(sonuc);

                        string bilgi = sonuc.GorselMi
                            ? $"'{sonuc.DosyaAdi}' görseli eklendi (Görsel analizi için llava / gemma3 gibi vision destekli bir model seçin)."
                            : $"'{sonuc.DosyaAdi}' ({sonuc.CikarilanMetin.Length} karakter) sohbet bağlamına eklendi.";

                        MesajSatiriEkle("Dosya Yüklendi", bilgi, Color.DarkSlateBlue);
                        DurumGuncelle($"Dosya yüklendi: {sonuc.DosyaAdi}", Color.DarkGreen);
                    }
                    catch (Exception ex)
                    {
                        DurumGuncelle("Dosya okuma hatası.", Color.Crimson);
                        MessageBox.Show($"'{Path.GetFileName(dosyaYolu)}' yüklenirken hata oluştu:\n{ex.Message}", "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                txtMesaj.Focus();
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            _chatServisi.GecmisiTemizle();
            rtbSohbet.Clear();
            DurumGuncelle("Sohbet geçmişi temizlendi.", Color.DimGray);
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "JSON Sohbet Geçmişi (*.json)|*.json|Tüm Dosyalar (*.*)|*.*",
                FileName = $"sohbet_gecmisi_{DateTime.Now:yyyyMMdd_HHmm}.json",
                Title = "Sohbet Geçmişini Kaydet"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _chatServisi.GecmisiKaydet(sfd.FileName);
                    DurumGuncelle("Sohbet geçmişi kaydedildi.", Color.DarkGreen);
                    MessageBox.Show("Sohbet geçmişi başarıyla kaydedildi.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    DurumGuncelle("Kaydetme hatası.", Color.Crimson);
                    MessageBox.Show($"Geçmiş kaydedilirken hata oluştu:\n{ex.Message}", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnYukle_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "JSON Sohbet Geçmişi (*.json)|*.json|Tüm Dosyalar (*.*)|*.*",
                Title = "Kaydedilmiş Sohbet Geçmişini Yükle"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _chatServisi.GecmisiYukle(ofd.FileName);
                    SohbetEkraniYenile();
                    DurumGuncelle("Sohbet geçmişi yüklendi.", Color.DarkGreen);
                }
                catch (Exception ex)
                {
                    DurumGuncelle("Geçmiş yükleme hatası.", Color.Crimson);
                    MessageBox.Show($"Geçmiş yüklenirken hata oluştu:\n{ex.Message}", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SohbetEkraniYenile()
        {
            rtbSohbet.Clear();
            foreach (var m in _chatServisi.Gecmis)
            {
                if (m.Rol == "user")
                {
                    if (m.Icerik.StartsWith("[Kullanıcı '"))
                    {
                        int bitis = m.Icerik.IndexOf("']");
                        string ozetSatir = bitis > 0 ? m.Icerik.Substring(1, bitis - 1) : "Dosya bağlamı yüklendi.";
                        MesajSatiriEkle("Dosya Bağlamı", ozetSatir, Color.DarkSlateBlue, m.ZamanDamgasi);
                    }
                    else
                    {
                        MesajSatiriEkle("Siz", m.Icerik, Color.FromArgb(20, 90, 160), m.ZamanDamgasi);
                    }
                }
                else if (m.Rol == "assistant")
                {
                    MesajSatiriEkle($"Bot ({_chatServisi.ModelAdi})", m.Icerik, Color.FromArgb(25, 110, 55), m.ZamanDamgasi);
                }
            }
        }

        private void MesajSatiriEkle(string gonderen, string icerik, Color baslikRengi, DateTime? zaman = null)
        {
            DateTime ts = zaman ?? DateTime.Now;
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionLength = 0;
            rtbSohbet.SelectionColor = baslikRengi;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Bold);
            rtbSohbet.AppendText($"[{ts:HH:mm:ss}] {gonderen}:\n");

            rtbSohbet.SelectionColor = Color.Black;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Regular);
            rtbSohbet.AppendText($"{icerik}\n\n");

            rtbSohbet.ScrollToCaret();
        }

        private void EtkilesimKilitle(bool kilitli)
        {
            btnGonder.Enabled = !kilitli;
            btnDosyaYukle.Enabled = !kilitli;
            txtMesaj.Enabled = !kilitli;
            cmbModel.Enabled = !kilitli;
            cmbRol.Enabled = !kilitli;
            btnTemizle.Enabled = !kilitli;
            btnKaydet.Enabled = !kilitli;
            btnYukle.Enabled = !kilitli;
        }

        private void DurumGuncelle(string metin, Color renk)
        {
            lblDurum.Text = $"Durum: {metin}";
            lblDurum.ForeColor = renk;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _chatServisi.Dispose();
            base.OnFormClosed(e);
        }
    }
}