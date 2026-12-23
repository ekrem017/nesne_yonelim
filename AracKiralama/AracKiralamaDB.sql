CREATE DATABASE AracKiralamaDB;
GO

USE AracKiralamaDB;
GO

CREATE TABLE Araclar (
    AracId INT IDENTITY(1,1) PRIMARY KEY,
    Marka NVARCHAR(50) NOT NULL,
    Model NVARCHAR(50) NOT NULL,
    Renk NVARCHAR(30) NOT NULL,
    UretimYili INT NOT NULL,
    GunlukUcret DECIMAL(10,2) NOT NULL,
    KapiSayisi INT NOT NULL,
    YakitTuru NVARCHAR(30) NOT NULL,
    VitesTuru NVARCHAR(30) NOT NULL,
    Durum NVARCHAR(20) NOT NULL DEFAULT N'Müsait'
);
GO

CREATE TABLE Kiralamalar (
    KiralamaId INT IDENTITY(1,1) PRIMARY KEY,
    AracId INT NOT NULL,
    MusteriAdSoyad NVARCHAR(100) NOT NULL,
    Telefon NVARCHAR(20) NOT NULL,
    BaslangicTarihi DATE NOT NULL,
    GunSayisi INT NOT NULL,
    ToplamUcret DECIMAL(10,2) NOT NULL,
    TeslimDurumu NVARCHAR(20) NOT NULL DEFAULT N'Kirada',
    CONSTRAINT FK_Kiralamalar_Araclar FOREIGN KEY (AracId) REFERENCES Araclar(AracId)
);
GO

INSERT INTO Araclar (Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru, Durum)
VALUES 
(N'Toyota', N'Corolla', N'Beyaz', 2024, 1250.00, 4, N'Hibrit', N'Otomatik', N'Müsait'),
(N'Tesla', N'Model Y', N'Siyah', 2025, 2400.00, 4, N'Elektrik', N'Otomatik', N'Müsait'),
(N'Renault', N'Megane', N'Gri', 2023, 1100.00, 4, N'Dizel', N'Manuel', N'Müsait');
GO
