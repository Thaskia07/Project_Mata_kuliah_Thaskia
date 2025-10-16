CREATE DATABASE DB_MataKuliah;
GO
USE DB_Kampus;
GO

-- Table: MataKuliah
CREATE TABLE MataKuliah (
    KodeMataKuliah NVARCHAR(10) PRIMARY KEY,
    NamaMataKuliah NVARCHAR(100)
);

-- Table: Dosen
CREATE TABLE Dosen (
    KodeDosen NVARCHAR(10) PRIMARY KEY,
    NamaDosen NVARCHAR(100),
    TahunPensiun INT
);

-- Table relasi Dosen & MataKuliah
CREATE TABLE DosenMataKuliah (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    KodeDosen NVARCHAR(10),
    KodeMataKuliah NVARCHAR(10),
    FOREIGN KEY (KodeDosen) REFERENCES Dosen(KodeDosen),
    FOREIGN KEY (KodeMataKuliah) REFERENCES MataKuliah(KodeMataKuliah)
);
