Projenin geldiği son noktayı, eklediğimiz **gRPC**, **Node.js Mikroservisi**, **SOAP/XML entegrasyonu** ve **6 Katmanlı SOA** yapısını kapsayacak şekilde güncellenmiş `README.md` dosyan aşağıdadır.

Bu dosya, projenin teknik derinliğini ve kurulum karmaşıklığını (birden fazla servisin çalışması) hocana veya inceleyen kişiye en profesyonel şekilde sunar.

---

# ♻️ SmartWaste ERP - SOA & Yapay Zeka Destekli Atık Yönetimi

**SmartWaste ERP**, modern yazılım mimarilerini (SOA) temel alan; stok yönetimi, atık analizi ve **Yapay Zeka** destekli kararlar üreten kapsamlı bir kurumsal yönetim sistemidir. Proje, farklı teknolojilerin (C#, Python, Node.js) yüksek hızlı iletişim protokolleri ile konuşturulduğu **Mikroservis benzeri** bir mimariyle geliştirilmiştir.

---

## 🏗️ Servis Odaklı Mimari (SOA) Yapısı

Bu proje, akademik isterleri %100 karşılayan **6 Katmanlı SOA** prensiplerine göre inşa edilmiştir:

1. **gRPC Protokolü:** C# ana uygulaması ile Python AI motoru arasındaki iletişim, Google'ın yüksek hızlı **gRPC** protokolü üzerinden sağlanır.
2. **Node.js Mikroservisi:** Sistem duyuruları, ana projeden bağımsız bir **Node.js/Express API** üzerinden servis edilir.
3. **SOAP/XML Entegrasyonu:** T.C. Merkez Bankası (TCMB) verileri, XML tabanlı servisler üzerinden anlık çekilerek finansal takip sağlanır.
4. **Hazır API Kullanımı:** Binlerce ürün verisi, **Open Food Facts** dış REST API'si üzerinden sisteme entegre edilir.
5. **6 Katmanlı Tasarım:** Uygulama; Sunum, İş Mantığı, Servis, Veri Erişim, Varlık ve İstemci katmanlarına bölünmüştür.

---

## 🚀 Özellikler

### 🧠 Gelişmiş Yapay Zeka Motoru (Python Server)

* **Çoklu Model Eğitimi:** Linear Regression ve Random Forest modelleri eş zamanlı eğitilir.
* **Model Selection:** En yüksek R² skoruna sahip model sistem tarafından otomatik seçilir.
* **EDA (Keşifsel Veri Analizi):** Geçmiş verilerin istatistiksel analizi yapılır ve otomatik grafik raporları (`AI_Reports`) oluşturulur.
* **gRPC Server:** C# tarafından gelen istekleri 50051 portunda karşılar.

### 📢 Sistem Duyuru Servisi (Node.js API)

* Bağımsız Node.js sunucusu üzerinden anlık duyuru yönetimi.
* C# tarafında `HttpClient` ile asenkron veri tüketimi.

### 💰 Finansal Modül (TCMB)

* Anlık Dolar, Euro ve Sterlin kurlarının XML üzerinden çekilmesi ve dashboard entegrasyonu.

---

## 📂 Proje Yapısı

```text
SmartWasteERP/
├── AI_Engine/              # Python gRPC Sunucusu (AI Modülü)
│   ├── ai_server.py        # gRPC Server & ML Algoritmaları
│   ├── forecast_pb2.py     # Proto tarafından üretilen dosyalar
│   └── AI_Reports/         # Otomatik oluşturulan analiz grafikleri
├── NodeService/            # Node.js Mikroservisi (Duyuru Modülü)
│   ├── server.js           # REST API Sunucusu
│   └── package.json
├── SmartWasteManagement/   # Ana ASP.NET Core MVC Uygulaması
│   ├── Controllers/        # gRPC, REST ve SOAP istemci kodları
│   ├── Models/             # Veritabanı varlıkları
│   ├── Protos/             # gRPC iletişim şeması (forecast.proto)
│   └── Views/              # Dinamik Razor arayüzleri
└── ...

```

---

## ⚙️ Kurulum ve Çalıştırma

Proje 3 ana servisin aynı anda çalışmasını gerektirir:

### 1. Veritabanı ve Ana Proje (C#)

* `appsettings.json` dosyasında MySQL bağlantı bilgilerinizi güncelleyin.
* Package Manager Console üzerinden `Update-Database` komutunu çalıştırın.
* Visual Studio üzerinden projeyi başlatın.

### 2. Yapay Zeka gRPC Sunucusunu Başlatma (Python)

Gerekli kütüphaneleri yükleyin:

```bash
pip install pandas scikit-learn mysql-connector-python grpcio grpcio-tools protobuf

```

Sunucuyu çalıştırın (50051 portunda dinler):

```bash
cd AI_Engine
python ai_server.py

```

### 3. Duyuru Servisini Başlatma (Node.js)

Gerekli paketleri yükleyin:

```bash
cd NodeService
npm install

```

Sunucuyu çalıştırın (3000 portunda dinler):

```bash
node server.js

```

---

## 📊 Kullanım Sıralaması

1. Sisteme giriş yaptıktan sonra **"Veri Yönetimi"** sayfasına giderek Open Food Facts üzerinden ürünleri çekin.
2. **"Akıllı Veri Üret"** butonu ile geçmiş 1 yıllık satış simülasyonunu oluşturun.
3. **"AI Motorunu Başlat"** butonuna basın. Bu işlem C# üzerinden gRPC ile Python'u tetikleyecek, en iyi model seçilecek ve gelecek ayın tahminleri veritabanına işlenecektir.
4. **"Döviz Kurları"** ve **"Duyurular"** sekmelerinden dış servislerden gelen verileri inceleyebilirsiniz.

---

**Geliştirici:** Can CONGER
**Mimari:** Servis Odaklı Mimari (SOA) & Mikroservis Yaklaşımı
