# YMH219 - Chat Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# ve Windows Forms ile geliştirilmiş, TCP/IP tabanlı istemci-sunucu sohbet uygulamasıdır. Bir sunucuya birden fazla istemci benzersiz kullanıcı adıyla bağlanabilir. Gönderilen her mesaj, bağlı tüm istemcilere saat bilgisiyle birlikte iletilir.

- **Öğrenci Adı Soyadı:** Büşra Yeşilbulut
- **Öğrenci Numarası:** 240541094

## Kullanılan Teknolojiler

- C# / .NET 10, Windows Forms
- `System.Net.Sockets`: `TcpListener`, `TcpClient`
- `StreamReader` / `StreamWriter` (UTF-8, satır tabanlı iletişim)
- Asenkron programlama (`async` / `await`)
- Harici NuGet paketi kullanılmamıştır.

## Proje Yapısı

| Dosya | Açıklama |
|---|---|
| `ChatServer.cs` | Sunucuyu başlatır/durdurur, gelen bağlantıları kabul eder, mesajları tüm istemcilere iletir (broadcast). |
| `ChatClient.cs` | Sunucuya bağlanır, mesaj gönderir ve gelen mesajları arka planda dinler. |
| `ChatConnection.cs` | Tek bir TCP bağlantısını (okuyucu, yazıcı, kullanıcı adı, bağlanma zamanı) temsil eder. |
| `StartForm.cs` | Başlangıç ekranı: port seçimi, "Sunucu Başlat" ve "İstemci Aç" butonları. |
| `ServerForm.cs` | Sunucu durumu, bağlı istemciler listesi ve mesaj akışı. |
| `ClientForm.cs` | Bağlantı bilgileri, mesaj listesi ve mesaj gönderme alanı. |

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows işletim sistemi ve .NET 10 SDK veya .NET 10'u destekleyen Visual Studio (ör. Visual Studio 2022/2026, ".NET masaüstü geliştirme" iş yükü ile).

### Visual Studio ile

1. Depoyu klonlayın: