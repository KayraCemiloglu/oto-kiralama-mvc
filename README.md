# Oto Kiralama Yönetim Sistemi

ASP.NET MVC 5 ile hazırlanmış araç kiralama sitesi. Müşteriler araçlara bakıp kiralama talebi oluşturur, admin araçları, müşterileri ve kiralamaları yönetir.

> Bu proje bir üniversite dersi kapsamında, öğrenmek amacıyla yapılmıştır. Gerçek bir işletmeye ait değildir.

## Özellikler

**Müşteri**
- Kayıt olma ve giriş yapma
- Müsait araçları marka, model ve fiyata göre filtreleme ve sıralama
- Tarih seçerek kiralama talebi oluşturma
- Kendi kiralamalarını görme

**Admin**
- Araç ekleme, düzenleme, silme ve fotoğraf yükleme
- Müşteri bilgilerini düzenleme ve silme
- Kiralama taleplerini onaylama, teslim alma ve iptal etme
- Araç, müşteri, bekleyen talep ve toplam gelir özeti

## Kullanılan teknolojiler

C# · ASP.NET MVC 5 · .NET Framework 4.8 · Entity Framework 6 · SQL Server LocalDB · Bootstrap · jQuery

## Kurulum

Gerekenler: "ASP.NET and web development" bileşeniyle kurulmuş Visual Studio ve SQL Server LocalDB.

1. Repoyu indir ve `OtoKiralama.sln` dosyasını Visual Studio ile aç.
2. Solution'a sağ tıklayıp **Restore NuGet Packages** seç.
3. **SQL Server Object Explorer**'da `(localdb)\MSSQLLocalDB` üzerinde yeni bir sorgu aç. Dosya yolunu kendi bilgisayarına göre değiştirip çalıştır:

   ```sql
   CREATE DATABASE [OtoKiralamaDB]
   ON PRIMARY (
       NAME = N'OtoKiralamaDB',
       FILENAME = N'C:\proje-yolu\OtoKiralama\App_Data\OtoKiralamaDB.mdf'
   );
   ```

4. Sırasıyla `Models/OtoKiralamaModel.edmx.sql` (tablolar) ve `Models/OrnekVeriler.sql` (örnek veriler) dosyalarını çalıştır.
5. Projeyi **F5** ile başlat.

Örnek hesaplar `Models/OrnekVeriler.sql` içindedir. Yalnızca yerel deneme içindir.

## Klasörler

| Klasör | İçeriği |
|---|---|
| `OtoKiralama/Controllers` | Sayfaların iş mantığı |
| `OtoKiralama/Guvenlik` | Şifre ve fotoğraf kontrolleri |
| `OtoKiralama/Models` | Entity Framework modeli ve SQL dosyaları |
| `OtoKiralama/Views` | Razor sayfaları |
| `OtoKiralama/Content`, `OtoKiralama/Scripts` | Stil, görsel ve JavaScript dosyaları |

## Güvenlik

- Admin ve müşteri şifreleri düz metin olarak değil, her kayıt için farklı tuzla PBKDF2-SHA256 özeti olarak saklanır.
- Araç fotoğraflarında uzantı, dosya içeriği ve boyut kontrol edilir. Yalnızca en fazla 3 MB'lık JPG, PNG ve WEBP kabul edilir, dosyaya rastgele bir ad verilir.
- Form gönderimlerinde CSRF koruması (`ValidateAntiForgeryToken`) kullanılır.

Eski sürümün veritabanı bu sürümle uyumlu değildir. Tablolar kurulum adımlarındaki SQL dosyalarıyla yeniden oluşturulmalıdır.

Örnek hesapların şifresi bilerek basit bırakılmıştır (`12345`). Proje internette yayınlanacaksa bu hesaplar kaldırılmalı, giriş denemelerine sınır konmalı ve HTTPS zorunlu tutulmalıdır.

## Proje hakkında

Üniversitedeki web tasarımı ve programlama dersi için hazırlanmış bir grup projesidir. Araç fotoğrafları ve veritabanı dosyası repoya eklenmemiştir.
