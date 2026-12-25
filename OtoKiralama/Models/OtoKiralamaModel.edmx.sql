







SET QUOTED_IDENTIFIER OFF;
GO
USE [OtoKiralamaDB];
GO
IF SCHEMA_ID(N'dbo') IS NULL EXECUTE(N'CREATE SCHEMA [dbo]');
GO





IF OBJECT_ID(N'[dbo].[FK_MusteriKiralama]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[Kiralamalar] DROP CONSTRAINT [FK_MusteriKiralama];
GO
IF OBJECT_ID(N'[dbo].[FK_AracKiralama]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[Kiralamalar] DROP CONSTRAINT [FK_AracKiralama];
GO





IF OBJECT_ID(N'[dbo].[Adminler]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Adminler];
GO
IF OBJECT_ID(N'[dbo].[Musteriler]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Musteriler];
GO
IF OBJECT_ID(N'[dbo].[Araclar]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Araclar];
GO
IF OBJECT_ID(N'[dbo].[Kiralamalar]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Kiralamalar];
GO






CREATE TABLE [dbo].[Adminler] (
    [AdminID] int IDENTITY(1,1) NOT NULL,
    [KullaniciAdi] nvarchar(40)  NOT NULL,
    [SifreHash] nvarchar(255)  NOT NULL
);
GO


CREATE TABLE [dbo].[Musteriler] (
    [MusteriID] int IDENTITY(1,1) NOT NULL,
    [AdSoyad] nvarchar(60)  NOT NULL,
    [Telefon] nvarchar(15)  NOT NULL,
    [Eposta] nvarchar(120)  NOT NULL,
    [SifreHash] nvarchar(255)  NOT NULL
);
GO


CREATE TABLE [dbo].[Araclar] (
    [AracID] int IDENTITY(1,1) NOT NULL,
    [Marka] nvarchar(40)  NOT NULL,
    [Model] nvarchar(40)  NOT NULL,
    [Plaka] nvarchar(15)  NOT NULL,
    [Yil] int  NOT NULL,
    [GunlukUcret] int  NOT NULL,
    [ResimYolu] nvarchar(260)  NULL,
    [Musait] bit  NOT NULL
);
GO


CREATE TABLE [dbo].[Kiralamalar] (
    [KiralamaID] int IDENTITY(1,1) NOT NULL,
    [AlisTarihi] datetime  NOT NULL,
    [TeslimTarihi] datetime  NOT NULL,
    [ToplamUcret] int  NOT NULL,
    [Durum] nvarchar(20)  NOT NULL,
    [MusteriID] int  NOT NULL,
    [AracID] int  NOT NULL
);
GO






ALTER TABLE [dbo].[Adminler]
ADD CONSTRAINT [PK_Adminler]
    PRIMARY KEY CLUSTERED ([AdminID] ASC);
GO


ALTER TABLE [dbo].[Musteriler]
ADD CONSTRAINT [PK_Musteriler]
    PRIMARY KEY CLUSTERED ([MusteriID] ASC);
GO


ALTER TABLE [dbo].[Araclar]
ADD CONSTRAINT [PK_Araclar]
    PRIMARY KEY CLUSTERED ([AracID] ASC);
GO


ALTER TABLE [dbo].[Kiralamalar]
ADD CONSTRAINT [PK_Kiralamalar]
    PRIMARY KEY CLUSTERED ([KiralamaID] ASC);
GO






ALTER TABLE [dbo].[Kiralamalar]
ADD CONSTRAINT [FK_MusteriKiralama]
    FOREIGN KEY ([MusteriID])
    REFERENCES [dbo].[Musteriler]
        ([MusteriID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO


CREATE INDEX [IX_FK_MusteriKiralama]
ON [dbo].[Kiralamalar]
    ([MusteriID]);
GO


ALTER TABLE [dbo].[Kiralamalar]
ADD CONSTRAINT [FK_AracKiralama]
    FOREIGN KEY ([AracID])
    REFERENCES [dbo].[Araclar]
        ([AracID])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO


CREATE INDEX [IX_FK_AracKiralama]
ON [dbo].[Kiralamalar]
    ([AracID]);
GO




