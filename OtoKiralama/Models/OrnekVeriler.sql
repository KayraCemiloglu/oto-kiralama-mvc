


USE [OtoKiralamaDB];
GO


INSERT INTO dbo.Adminler (KullaniciAdi, Sifre)
VALUES (N'admin', N'12345');


INSERT INTO dbo.Musteriler (AdSoyad, Telefon, Eposta, SifreHash)
VALUES (N'Ayşe Yılmaz', N'05321234567', N'ayse@mail.com', LOWER(CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', '12345'), 2))),
       (N'Mehmet Demir', N'05339876543', N'mehmet@mail.com', LOWER(CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', '12345'), 2)));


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
