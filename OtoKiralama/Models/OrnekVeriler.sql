


USE [OtoKiralamaDB];
GO


INSERT INTO dbo.Adminler (KullaniciAdi, SifreHash)
VALUES (N'admin', N'pbkdf2-sha256$600000$wLaq6vP08F5yjWCr+XgG+A==$LJH1OXZC6AcrO8+ehrzRn3mgsjzG0fYocEI7/dpAvGY=');


INSERT INTO dbo.Musteriler (AdSoyad, Telefon, Eposta, SifreHash)
VALUES (N'Ayşe Yılmaz', N'05321234567', N'ayse@mail.com', N'pbkdf2-sha256$600000$Wjnt1GawaTE6NB5ecZ0WEQ==$lQB4Vw7Ajns/+89GV1QMgplDRLiIHUpfcT+3/sN07fg='),
       (N'Mehmet Demir', N'05339876543', N'mehmet@mail.com', N'pbkdf2-sha256$600000$MCGdYEicjhbRqsp55D3WgA==$2H8mSk4h7IaKZUOIbyGNdgk2tLotoGgYod3kcxb3FTQ=');


INSERT INTO dbo.Araclar (Marka, Model, Plaka, Yil, GunlukUcret, ResimYolu, Musait)
VALUES (N'Renault', N'Clio', N'01 ABC 123', 2021, 1200, NULL, 0),
       (N'Fiat', N'Egea', N'01 DEF 456', 2022, 1350, NULL, 1),
       (N'Toyota', N'Corolla', N'01 GHI 789', 2023, 1900, NULL, 1),
       (N'Volkswagen', N'Passat', N'01 JKL 321', 2020, 2200, NULL, 1),
       (N'Hyundai', N'i20', N'01 MNO 654', 2019, 1000, NULL, 1);


INSERT INTO dbo.Kiralamalar (AlisTarihi, TeslimTarihi, ToplamUcret, Durum, MusteriID, AracID)
VALUES (CAST(GETDATE() - 2 AS DATE), CAST(GETDATE() + 3 AS DATE), 6000, N'Kirada', 2, 1),
       (CAST(GETDATE() - 20 AS DATE), CAST(GETDATE() - 17 AS DATE), 5700, N'Teslim Edildi', 1, 3),
       (CAST(GETDATE() + 2 AS DATE), CAST(GETDATE() + 4 AS DATE), 2700, N'Beklemede', 1, 2);
GO
