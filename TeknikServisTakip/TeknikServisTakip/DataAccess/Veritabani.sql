-- Teknik Servis veritabanı (SQLite). Uygulama ilk açılışta bu scripti kendisi çalıştırır.
CREATE TABLE IF NOT EXISTS Musteriler (
    Id       INTEGER PRIMARY KEY AUTOINCREMENT,
    AdSoyad  TEXT NOT NULL,
    Telefon  TEXT NOT NULL,
    Eposta   TEXT NOT NULL DEFAULT '',
    Adres    TEXT NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS Personeller (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    AdSoyad    TEXT NOT NULL,
    Telefon    TEXT NOT NULL,
    PersonelNo TEXT NOT NULL UNIQUE,
    Uzmanlik   TEXT NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS Cihazlar (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    MusteriId  INTEGER NOT NULL REFERENCES Musteriler(Id),
    CihazTuru  TEXT NOT NULL CHECK (CihazTuru IN ('Bilgisayar', 'Telefon')),
    Marka      TEXT NOT NULL,
    Model      TEXT NOT NULL,
    SeriNo     TEXT NOT NULL UNIQUE COLLATE NOCASE,
    EkBilgi    TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS IsEmirleri (
    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
    CihazId         INTEGER NOT NULL REFERENCES Cihazlar(Id),
    PersonelId      INTEGER NOT NULL REFERENCES Personeller(Id),
    ArizaAciklamasi TEXT NOT NULL CHECK (length(ArizaAciklamasi) >= 10),
    Durum           TEXT NOT NULL CHECK (Durum IN ('Bekliyor', 'İnceleniyor', 'Parça Bekliyor', 'Tamamlandı')),
    TeslimTarihi    TEXT NOT NULL,
    TahminiUcret    NUMERIC NOT NULL CHECK (TahminiUcret >= 0),
    YapilanIslem    TEXT NOT NULL DEFAULT ''
);

-- Örnek personeller (yalnızca yoksa eklenir)
INSERT OR IGNORE INTO Personeller (AdSoyad, Telefon, PersonelNo, Uzmanlik)
VALUES ('Ahmet Yılmaz', '05321234567', 'P001', 'Bilgisayar');
INSERT OR IGNORE INTO Personeller (AdSoyad, Telefon, PersonelNo, Uzmanlik)
VALUES ('Ayşe Demir', '05439876543', 'P002', 'Telefon');
