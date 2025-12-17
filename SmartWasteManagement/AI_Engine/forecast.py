import mysql.connector
import pandas as pd
from sklearn.linear_model import LinearRegression
from datetime import datetime
import warnings

# Gereksiz uyarıları gizle
warnings.filterwarnings('ignore')

print("🚀 Yapay Zeka Motoru Başlatılıyor (MySQL)...")

# 1. MYSQL VERİTABANI BAĞLANTISI
try:
    conn = mysql.connector.connect(
        host="localhost",
        user="root",
        password="8283abs", # Senin MySQL şifren
        database="SmartWasteDB"
    )
    print("✅ MySQL Veritabanına bağlanıldı.")
except Exception as e:
    print("❌ Bağlantı Hatası! Lütfen MySQL servisinin açık olduğundan emin ol.")
    print("Hata:", e)
    exit()

# 2. VERİLERİ ÇEKME
# Pandas read_sql fonksiyonu MySQL bağlantısını da destekler
query = "SELECT ProductID, Quantity, SaleDate FROM Sales"
df = pd.read_sql(query, conn)

if df.empty:
    print("⚠️ Veri bulunamadı! Lütfen C# projesindeki DataSeeder sayfasından verileri yükle.")
    exit()

print(f"📊 {len(df)} adet satış verisi analiz ediliyor...")

# 3. MODEL EĞİTİMİ VE TAHMİN
df['SaleDate'] = pd.to_datetime(df['SaleDate'])
df['DayOfYear'] = df['SaleDate'].dt.dayofyear
df['Month'] = df['SaleDate'].dt.month

tahminler = []
urun_idleri = df['ProductID'].unique()

print("🧠 Model eğitiliyor ve tahminler yapılıyor...")

for pid in urun_idleri:
    product_data = df[df['ProductID'] == pid]
    
    # En az 5 veri yoksa tahmin yapma
    if len(product_data) < 5: continue

    X = product_data[['DayOfYear', 'Month']]
    y = product_data['Quantity']

    model = LinearRegression()
    model.fit(X, y)

    # Gelecek ay tahmini
    gelecek_tarih = datetime.now()
    gelecek_gun = gelecek_tarih.timetuple().tm_yday + 30
    gelecek_ay = (gelecek_tarih.month % 12) + 1
    
    tahmin_adet = model.predict([[gelecek_gun, gelecek_ay]])[0]
    tahmin_adet = max(0, round(tahmin_adet)) # Eksi çıkarsa 0 yap
    
    # Basit Risk Skoru (0-100 arası)
    risk_skoru = min(100, tahmin_adet * 2) 

    tahminler.append((pid, tahmin_adet, risk_skoru))

# 4. TAHMİNLERİ VERİTABANINA KAYDETME
cursor = conn.cursor()

# Önce eski tahminleri temizle
cursor.execute("DELETE FROM Predictions")
conn.commit()

print("💾 Tahminler veritabanına kaydediliyor...")

# MySQL'de NOW() kullanılır (GETDATE() yerine)
query_insert = "INSERT INTO Predictions (ProductID, PredictedDemand, RiskScore, PredictionDate) VALUES (%s, %s, %s, NOW())"

for pid, demand, risk in tahminler:
    # MySQL parametreleri %s ile alır
    cursor.execute(query_insert, (int(pid), int(demand), float(risk)))

conn.commit()
conn.close()

print(f"✅ İŞLEM TAMAMLANDI! {len(tahminler)} ürün için tahmin oluşturuldu.")