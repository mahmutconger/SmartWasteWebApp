# ♻️ SmartWaste ERP - Yapay Zeka Destekli Atık Yönetimi

![Status](https://img.shields.io/badge/Status-Tamamland%C4%B1-success?style=for-the-badge)
![Stack](https://img.shields.io/badge/Tech%20Stack-.NET%20Core%20%7C%20MySQL%20%7C%20Python-blue?style=for-the-badge)
![AI](https://img.shields.io/badge/AI-Scikit%20Learn-orange?style=for-the-badge)

**SmartWaste ERP**, perakende sektörü için geliştirilmiş; stok takibi, satış yönetimi, atık minimizasyonu ve **Yapay Zeka destekli talep tahmini** yapan modern bir Kurumsal Kaynak Planlama (ERP) sistemidir.

---

## 🚀 Özellikler

### 🖥️ Backend & Frontend (.NET Core MVC)
* **Ürün & Stok Yönetimi:** Gerçek zamanlı stok takibi, kritik stok uyarı sistemi.
* **Gerçek Veri Entegrasyonu:** Open Food Facts API ile binlerce gerçek ürün verisinin canlı çekilmesi.
* **Satış Yönetimi:** Kullanıcı ve ürün bazlı satış işlemleri, otomatik stok düşümü.
* **Atık Takibi (Waste Management):** Bozulan/kaybolan ürünlerin kaydı ve finansal kayıp analizi.
* **Modern UI/UX:** CatchSoft tasarım diline uygun, responsive ve kullanıcı dostu arayüz.
* **Raporlama:** Dinamik Dashboard üzerinden anlık ciro, stok ve atık grafikleri.

### 🧠 Yapay Zeka Motoru (Python)
* **Talep Tahmini (Demand Forecasting):** Geçmiş satış verilerini analiz ederek gelecek ayın satışlarını tahmin eder (Linear Regression).
* **Risk Analizi:** Ürün bazlı stok riski ve talep yoğunluğu hesaplar (%0 - %100 arası skor).
* **Akıllı Veri Simülasyonu:** Mevsimsellik ve hafta sonu etkilerini içeren sentetik veri üretimi.

---

## 🛠️ Kullanılan Teknolojiler

### Backend & Database
* **ASP.NET Core 8.0 MVC:** Ana uygulama çatısı.
* **Entity Framework Core (Code-First):** ORM aracı.
* **MySQL:** İlişkisel veritabanı yönetim sistemi.
* **Stored Procedures & Views:** Gelişmiş veritabanı işlemleri için SQL prosedürleri.

### Yapay Zeka (AI Engine)
* **Python 3.10+**
* **Scikit-learn:** Makine öğrenmesi modellemesi.
* **Pandas:** Veri analizi ve manipülasyonu.
* **MySQL Connector:** Python ile veritabanı iletişimi.

### Frontend
* **Bootstrap 5:** Responsive tasarım.
* **Razor Views (.cshtml):** Dinamik sayfa yapısı.
* **Bootstrap Icons:** Modern ikon seti.

---

## 📂 Proje Yapısı

```text
SmartWasteManagement/
├── AI_Engine/                  # Python Yapay Zeka Modülü
│   ├── forecast.py             # Satış tahminleme algoritması
│   └── market_verisi.csv       # Eğitim verisi (Opsiyonel)
├── Controllers/                # MVC Controller Dosyaları
│   ├── DashboardController.cs  # Yönetim paneli ve grafikler
│   ├── DataSeederController.cs # API ve simülasyon işlemleri
│   ├── SalesController.cs      # Satış işlemleri
│   └── ...
├── Models/                     # Veritabanı Tablo Modelleri
│   ├── Product.cs
│   ├── Prediction.cs           # AI Sonuçları tablosu
│   └── ...
├── Views/                      # Arayüz Tasarımları
│   ├── Dashboard/              # Dashboard ekranı
│   ├── Shared/_Layout.cshtml   # Ana şablon (Sidebar & Header)
│   └── ...
├── wwwroot/                    # CSS, JS ve Resimler
└── appsettings.json            # Veritabanı bağlantı ayarları


⚙️ Kurulum ve Çalıştırma
Projeyi kendi bilgisayarınızda çalıştırmak için aşağıdaki adımları izleyin:

1. Veritabanı Ayarları
appsettings.json dosyasını açın ve MySQL şifrenizi güncelleyin:

JSON

"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=SmartWasteDB;User=root;Password=SENIN_SIFREN;"
}
2. Veritabanı Oluşturma (Migration)
Visual Studio'da Package Manager Console'u açın ve şu komutu çalıştırın:

Bash

Update-Database
3. Yapay Zeka Kurulumu
AI_Engine klasörüne gidin ve gerekli Python kütüphanelerini yükleyin:

Bash

pip install pandas scikit-learn mysql-connector-python
4. Uygulamayı Başlatma
Visual Studio üzerinden projeyi Run (▶) tuşuyla başlatın.

Tarayıcıda /DataSeeder adresine giderek "Verileri Yükle" butonuna basın (Veritabanını doldurur).

Terminalden python forecast.py komutunu çalıştırarak yapay zeka tahminlerini üretin.

Dashboard sayfasına giderek sonuçları inceleyin.
