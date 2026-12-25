# Oto Kiralama Yönetim Sistemi

ASP.NET MVC 5 ile hazırlanmış araç kiralama sitesi. Müşteriler araçlara bakıp kiralama talebi oluşturur, admin araçları, müşterileri ve kiralamaları yönetir.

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
| `OtoKiralama/Models` | Entity Framework modeli ve SQL dosyaları |
| `OtoKiralama/Views` | Razor sayfaları |
| `OtoKiralama/Content`, `OtoKiralama/Scripts` | Stil, görsel ve JavaScript dosyaları |

## Bilinen eksikler

- Admin şifresi veritabanında düz metin olarak tutuluyor.
- Müşteri şifreleri tuzsuz SHA-256 ile saklanıyor, parola için tasarlanmış bir yöntem kullanılmalı.
- Yüklenen araç fotoğraflarında dosya uzantısı kontrol edilmiyor.

Bu eksikler giderilmeden internette yayınlanmamalıdır.

## Proje hakkında

Üniversitedeki web tasarımı ve programlama dersi için hazırlanmış bir grup projesidir. Araç fotoğrafları ve veritabanı dosyası repoya eklenmemiştir.
