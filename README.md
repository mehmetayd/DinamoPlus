# Üretim ve Duruş Hesaplama Uygulaması

Bu proje, verilen üretim kayıtları ile standart duruş saatlerini karşılaştırarak, üretim sürelerini doğru şekilde parçalayan ve sonuçları tablo halinde gösteren bir ASP.NET Core MVC uygulamasıdır.

## 🚀 Kullanılan Teknolojiler

- .NET 8
- ASP.NET Core MVC
- C#
- Bootstrap

## 📌 Proje Amacı

Amaç, operatör tarafından girilen üretim kayıtlarını alıp, bu kayıtları standart duruş saatleri ile karşılaştırarak daha doğru ve anlamlı bir çıktı üretmektir.

Üretim süresi içerisinde yer alan molalar otomatik olarak tespit edilir ve üretim süresi bu molalara göre parçalara ayrılır.

---

## ⚙️ Çalışma Mantığı

Uygulama 3 temel veri yapısı üzerinden çalışır:

### 1. Üretim Kayıtları (Tablo 1)
Operatör tarafından girilen üretim ve duruş verilerini temsil eder.

### 2. Standart Duruşlar (Tablo 2)
Sabit olarak tanımlanan molaları içerir (çay molası, yemek molası vb.).

### 3. Sonuç Listesi (Tablo 3)
İşlenmiş ve parçalanmış nihai veriyi içerir.

---

## 🔍 Algoritma Yaklaşımı

Her üretim kaydı için şu adımlar uygulanır:

- Eğer kayıt duruş ise doğrudan sonuç listesine eklenir  
- Eğer kayıt üretim ise:
  - İlgili zaman aralığında kalan standart duruşlar tespit edilir  
  - Üretim süresi, bu duruşlara göre parçalara ayrılır  
  - Duruşlar ayrı kayıt olarak eklenir  
  - Kalan üretim süreleri tekrar oluşturulur  

Bu sayede üretim ve duruş süreleri çakışmadan, doğru bir şekilde ayrıştırılmış olur.

---

## 🧠 Model Yapısı

Projede iki temel model bulunmaktadır:

- **Kayit**
  - Üretim ve duruş verilerini tutar  
  - Süre hesaplaması dinamik olarak yapılır  

- **StandartDurus**
  - Sistem içerisinde sabit olan mola saatlerini temsil eder  

Toplam süre aşağıdaki şekilde otomatik hesaplanır:
**ToplamSure = Bitis - Baslangic**

---

## 🖥️ Arayüz

Uygulama tek sayfa üzerinden çalışır:

- Kullanıcı butona tıklayarak hesaplama işlemini başlatır  
- Sonuçlar tablo halinde ekranda gösterilir 
