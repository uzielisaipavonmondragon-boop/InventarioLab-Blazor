-- ============================================================
-- Base de datos: InventarioLab (SQL Server)
-- Sistema de Inventario de Laboratorio de Computación
-- ============================================================
IF DB_ID('InventarioLab') IS NULL CREATE DATABASE InventarioLab;
GO
USE InventarioLab;
GO

IF OBJECT_ID('dbo.Mantenimientos','U') IS NOT NULL DROP TABLE dbo.Mantenimientos;
IF OBJECT_ID('dbo.Prestamos','U') IS NOT NULL DROP TABLE dbo.Prestamos;
IF OBJECT_ID('dbo.Perifericos','U') IS NOT NULL DROP TABLE dbo.Perifericos;
IF OBJECT_ID('dbo.Software','U') IS NOT NULL DROP TABLE dbo.Software;
IF OBJECT_ID('dbo.Equipos','U') IS NOT NULL DROP TABLE dbo.Equipos;
IF OBJECT_ID('dbo.Laboratorios','U') IS NOT NULL DROP TABLE dbo.Laboratorios;
GO

CREATE TABLE Laboratorios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(120) NOT NULL,
    Ubicacion NVARCHAR(200) NULL,
    Area NVARCHAR(100) NULL,
    Responsable NVARCHAR(120) NULL,
    Capacidad INT NULL
);

CREATE TABLE Equipos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Tipo NVARCHAR(50) NOT NULL,
    Marca NVARCHAR(80) NOT NULL,
    Modelo NVARCHAR(80) NOT NULL,
    NumeroSerie NVARCHAR(80) NOT NULL UNIQUE,
    Estado NVARCHAR(30) NOT NULL DEFAULT 'operativo',
    Cpu NVARCHAR(80) NULL,
    Ram NVARCHAR(40) NULL,
    Almacenamiento NVARCHAR(80) NULL,
    SistemaOperativo NVARCHAR(80) NULL,
    FechaAdquisicion DATE NULL,
    LaboratorioId INT NULL FOREIGN KEY REFERENCES Laboratorios(Id)
);

CREATE TABLE Perifericos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Tipo NVARCHAR(50) NOT NULL,
    Marca NVARCHAR(80) NULL,
    Modelo NVARCHAR(80) NULL,
    NumeroSerie NVARCHAR(80) NULL,
    Cantidad INT NOT NULL DEFAULT 1,
    Estado NVARCHAR(30) NOT NULL DEFAULT 'operativo',
    LaboratorioId INT NULL FOREIGN KEY REFERENCES Laboratorios(Id)
);

CREATE TABLE Software (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(120) NOT NULL,
    Version NVARCHAR(40) NULL,
    Licencia NVARCHAR(40) NULL,
    Vencimiento DATE NULL
);

CREATE TABLE Prestamos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EquipoId INT NOT NULL FOREIGN KEY REFERENCES Equipos(Id),
    PersonaNombre NVARCHAR(120) NOT NULL,
    PersonaIdentificacion NVARCHAR(40) NULL,
    PersonaContacto NVARCHAR(80) NULL,
    Motivo NVARCHAR(200) NULL,
    FechaSalida DATE NOT NULL,
    FechaDevolucionEstimada DATE NULL,
    FechaDevolucionReal DATE NULL,
    Estado NVARCHAR(20) NOT NULL DEFAULT 'activo',
    Observaciones NVARCHAR(300) NULL
);

CREATE TABLE Mantenimientos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EquipoId INT NOT NULL FOREIGN KEY REFERENCES Equipos(Id),
    Tipo NVARCHAR(20) NOT NULL DEFAULT 'preventivo',
    Fecha DATE NOT NULL,
    Tecnico NVARCHAR(120) NULL,
    Descripcion NVARCHAR(400) NULL,
    Costo DECIMAL(10,2) NULL,
    Estado NVARCHAR(20) NOT NULL DEFAULT 'realizado',
    ProximoMantenimiento DATE NULL
);
GO

-- ===============  DATOS DE EJEMPLO  ===============
INSERT INTO Laboratorios (Nombre, Ubicacion, Area, Responsable, Capacidad) VALUES
('Laboratorio A', 'Edificio 1 - Piso 2', 'Computación', 'Prof. García', 30),
('Laboratorio B', 'Edificio 1 - Piso 3', 'Sistemas', 'Prof. Martínez', 25),
('Lab. de Redes', 'Edificio 2 - Piso 1', 'Redes', 'Prof. López', 20);

INSERT INTO Equipos (Tipo, Marca, Modelo, NumeroSerie, Estado, Cpu, Ram, Almacenamiento, SistemaOperativo, LaboratorioId) VALUES
('PC','Dell','OptiPlex 7090','DLL001','operativo','i5-11500','16GB','512GB SSD','Windows 11',1),
('PC','HP','EliteDesk 800','HP002','operativo','i7-10700','16GB','1TB HDD','Windows 10',1),
('Laptop','Lenovo','ThinkPad E14','LNV003','prestado','i5-1135G7','8GB','256GB SSD','Windows 11',2),
('PC','Dell','OptiPlex 5090','DLL004','mantenimiento','i5-11400','8GB','500GB','Ubuntu 22.04',2),
('Impresora','HP','LaserJet Pro','HP005','operativo',NULL,NULL,NULL,NULL,1),
('Proyector','Epson','PowerLite X49','EPS006','operativo',NULL,NULL,NULL,NULL,3),
('PC','Asus','M3402','ASUS007','operativo','Ryzen 5','16GB','512GB SSD','Windows 11',3);

INSERT INTO Perifericos (Tipo, Marca, Modelo, Cantidad, Estado, LaboratorioId) VALUES
('Teclado','Logitech','K120',30,'operativo',1),
('Mouse','Logitech','M90',30,'operativo',1),
('Monitor','Samsung','24"',25,'operativo',2),
('Audífonos','Genius','HS-200',15,'operativo',2);

INSERT INTO Software (Nombre, Version, Licencia) VALUES
('Visual Studio Code','1.85','libre'),
('WinRAR','6.24','propietaria'),
('Microsoft Office','2021','propietaria'),
('Google Chrome','120','libre');

INSERT INTO Prestamos (EquipoId, PersonaNombre, PersonaIdentificacion, Motivo, FechaSalida, FechaDevolucionEstimada, Estado) VALUES
(3,'Juan Pérez','001-1234567','Clase fuera del lab', GETDATE(), DATEADD(day,3,GETDATE()),'activo');

INSERT INTO Mantenimientos (EquipoId, Tipo, Fecha, Tecnico, Descripcion, Costo, Estado) VALUES
(4,'correctivo', GETDATE(), 'Técnico Ramírez', 'Cambio de fuente de poder', 45.00, 'realizado'),
(1,'preventivo', DATEADD(day,7,GETDATE()), 'Técnico Ramírez', 'Limpieza general', NULL, 'programado');

GO
PRINT 'Base de datos InventarioLab creada con datos de ejemplo';
