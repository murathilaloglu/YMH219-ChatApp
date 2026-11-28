# YMH219 - İstemci-Sunucu Chat Uygulaması

Bu proje, **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında geliştirilmiş çok kullanıcılı, asenkron ve TCP/IP tabanlı bir masaüstü sohbet (Chat) uygulamasıdır. Uygulama; `TcpListener` ve `TcpClient` sınıfları, asenkron soket iletişimi (`async/await`), JSON tabanlı mesaj serileştirme ve çok katmanlı nesne tabanlı mimari prensiplerini içerir.

Kolay test edilebilirlik ve değerlendirme amacıyla tek bir Windows Forms çözümü içinde hem **Sunucu (Server)** hem de **İstemci (Client)** kontrol panelleri sekmeli (`TabControl`) olarak sunulmuştur. Aynı bilgisayarda veya yerel ağdaki farklı bilgisayarlarda birden fazla örnek çalıştırılabilir.

---

## 👤 Öğrenci Bilgileri

* **Adı Soyadı:** Mustafa Murat Hilaloğlu
* **Öğrenci Numarası:** 240541025
* **Ders:** Nesne Tabanlı Programlama (YMH 219)

---

## 🛠️ Kullanılan Teknolojiler

* **Programlama Dili:** C# 12 / .NET 10.0 (Windows Forms)
* **Ağ Protokolü:** TCP/IP (`System.Net.Sockets.TcpListener`, `System.Net.Sockets.TcpClient`, `NetworkStream`)
* **Asenkron Programlama:** `Task`, `async/await`, `CancellationTokenSource`
* **Mesaj Serileştirme:** `System.Text.Json`
* **Dosya İşlemleri:** `System.IO` (`StreamWriter`, `File`)

---

## 🌟 Uygulamanın Temel Özellikleri

1. **Nesne Tabanlı ve Modüler Mimari (OOP):**
   * `ChatMessage`: Mesaj tipi (`Chat`, `Private`, `Join`, `Leave`, `UserList`, `System`), gönderici, alıcı, içerik ve zaman damgasını barındıran JSON uyumlu veri modeli.
   * `ClientSession`: Sunucu üzerinde bağlı her bir istemcinin soket, akış okuyucu/yazıcı ve oturum bilgilerini kapsülleyen sınıf.
   * `ChatServer`: Belirtilen portu dinleyen, gelen bağlantıları kabul eden, aktif kullanıcı listesini senkronize eden ve genel/özel mesaj dağıtımını (broadcast) yöneten sunucu motoru.
   * `ChatClient`: Sunucuya bağlanan, arka planda asenkron dinleme döngüsü yürüten ve kullanıcı arayüzünü güvenli şekilde güncelleyen istemci motoru.
   * `ChatHistoryLogger`: Sohbet akışını zaman damgalı formatta `.txt` dosyasına aktaran servis.

2. **Asenkron ve Güvenilir Ağ İletişimi:**
   * Arayüz donmalarını engelleyen `async/await` soket akışı.
   * Bağlantı kopmaları, sunucu kapanması veya ağ gecikmelerinde uygulamanın çökmesini engelleyen `try-catch` ve `SocketException` hata yönetimi.

3. **Özel Mesajlaşma (Whisper / Private Message):**
   * Kullanıcılar `/msg <kullanıcı_adı> <mesaj>` komutunu kullanarak veya sağdaki listeden bir kullanıcıya çift tıklayarak yalnızca o kişiye özel şifreli/özel mesaj gönderebilir.

4. **Kullanıcı Listesi ve Durum Takibi:**
   * Katılan veya ayrılan kullanıcılar tüm istemcilerde anlık olarak güncellenir.
   * Sunucu panelinde bağlı tüm istemcilerin IP, Port ve bağlantı saatleri canlı tabloda listelenir.

5. **Sohbet Geçmişini Dışa Aktarma (.txt):**
   * "Kaydet" butonu ile görüşme dökümü öğrenci bilgileri ve zaman damgalarıyla birlikte yerel metin dosyası olarak saklanabilir.

---

## 📸 Ekran Görüntüleri

### 1. İstemci (Client) Sohbet Odası
![İstemci Sohbet Odası](screenshots/screenshot1_client_chat.png)

### 2. Sunucu (Server) Kontrol Paneli ve İstemci Listesi
![Sunucu Kontrol Paneli](screenshots/screenshot2_server_panel.png)

---

## 🚀 Kurulum ve Çalıştırma Adımları

### Gereksinimler:
* Windows 10/11
* .NET SDK (8.0, 9.0 veya 10.0) ya da Visual Studio 2022+

### Terminalden Çalıştırma:
```bash
# Proje dizinine gidin
cd YMH219-ChatApp

# Projeyi başlatın
dotnet run
```

### Çoklu İstemci Test Senaryosu:
1. İlk uygulamayı açın, **Sunucu Kontrol Paneli** sekmesine geçip **"Sunucuyu Başlat"** butonuna basın (Varsayılan Port: `5000`).
2. Aynı uygulamada **İstemci** sekmesine geçip kullanıcı adınızı girip **"Bağlan"** butonuna tıklayın.
3. İkinci bir terminal açıp `dotnet run` ile ikinci bir uygulama başlatın ve farklı bir kullanıcı adıyla (Örn: `Ahmet`) bağlanın.
4. Karşılıklı mesajlaşabilir, özel mesaj gönderebilir ve sunucu sekmesinden anlık bağlantı loglarını izleyebilirsiniz.

---

## 📝 Bilinen Sınırlamalar

* Standart TCP soket kullanıldığı için yerel ağ dışındaki (farklı internet hatlarındaki) bağlantılarda port yönlendirme (Port Forwarding) veya VPN gereklidir.
