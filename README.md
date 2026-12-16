# YMH219-Chatbot — LLM ile Sohbet Botu

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi kapsamında geliştirilen, yerel büyük dil modeli (Ollama) destekli C# Windows Forms sohbet uygulamasıdır.

## Kullanılan Teknoloji / NuGet Paketleri
- **Dil ve Çatı:** C#, .NET Windows Forms
- **Ağ ve JSON:** `System.Net.Http` (`HttpClient`), `System.Text.Json`
- **Dosya Okuma:** `UglyToad.PdfPig` (NuGet paketi — PDF metin çıkarma), `System.IO.Compression` ve `System.Xml.Linq` (`.docx` okuma)
- **Yerel LLM Çalıştırma Ortamı:** Ollama (`http://localhost:11434/api/chat`, ücretsiz yerel model kullanımı; model: `gemma2:2b`)

## Kurulum ve Çalıştırma Adımları
1. Bilgisayarınızda **Ollama** kurulu ve çalışır durumda olmalıdır (`ollama serve`).
2. Terminalde örnek bir model indirin (örneğin `ollama pull gemma2:2b`) ve `ollama list` ile yüklendiğini doğrulayın.
3. Depoyu klonlayın ve çözüm dosyasını (`.sln` / `.slnx`) Visual Studio ile açın.
4. `UglyToad.PdfPig` NuGet paketinin geri yüklendiğinden emin olup projeyi derleyin (`Ctrl+Shift+B`) ve çalıştırın.

## Uygulamanın Temel Özellikleri
- `ChatMesaj`, `ChatServisi` ve `DosyaOkuyucuServisi` sınıfları ile nesne tabanlı kapsülleme
- `HttpClient` ve `async/await` ile asenkron `POST` istekleri, arayüz kilitleme ve durum geri bildirimi
- Konuşma geçmişini koleksiyonda tutarak önceki mesajların bağlamını koruma
- Servis kapalıyken, zaman aşımında veya geçersiz JSON durumunda uygulama çökmeden anlaşılır hata mesajı gösterimi
- Sistem rolü seçimi (*Genel Asistan*, *YMH 219 Ders Asistanı*, *Kod İnceleyici*), model seçimi, geçmişi temizleme, sohbet geçmişini JSON olarak kaydetme/yükleme ve dosya bağlamı ekleme

## Ekran Görüntüleri
![Sohbet ve Bağlam](<img width="816" height="732" alt="Ekran görüntüsü 2026-12-16 141623" src="https://github.com/user-attachments/assets/4fb0b71a-2330-4edb-9940-ff0c84882221" />
)
![Dosya Yükleme ve Rol Seçimi](<img width="816" height="732" alt="Ekran görüntüsü 2026-12-16 142130" src="https://github.com/user-attachments/assets/fe4c81af-b27d-48cb-8a22-c58af10777f2" />
)

## Bilinen Sınırlamalar / Geliştirme Notları
- Yanıtlar `stream: false` ile tek seferde alınmaktadır; ilk istekte veya büyük dosyalarda yanıt süresi donanıma bağlı olarak uzayabilir.
- Görsel dosyaların analiz edilebilmesi için Ollama'da görsel destekli (vision) bir model yüklü ve seçili olmalıdır.

## Öğrenci Bilgileri
- **Ad - Soyad:** Şevval Bulut
- **Öğrenci Numarası:** 240541125
