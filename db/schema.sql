-- Schema for barber shop app
-- Run on SQL Server

IF OBJECT_ID('dbo.DetalleVentaDeServicio', 'U') IS NOT NULL DROP TABLE dbo.DetalleVentaDeServicio;
IF OBJECT_ID('dbo.VentaDeServicios', 'U') IS NOT NULL DROP TABLE dbo.VentaDeServicios;
IF OBJECT_ID('dbo.TipoDeCorte', 'U') IS NOT NULL DROP TABLE dbo.TipoDeCorte;
IF OBJECT_ID('dbo.Clientes', 'U') IS NOT NULL DROP TABLE dbo.Clientes;
IF OBJECT_ID('dbo.Localidad', 'U') IS NOT NULL DROP TABLE dbo.Localidad;
GO

CREATE TABLE dbo.Localidad (
    IdLocalidad INT IDENTITY(1,1) PRIMARY KEY,
    Localidad VARCHAR(80) NOT NULL
);
GO

CREATE TABLE dbo.Clientes (
    IdCliente INT IDENTITY(1,1) PRIMARY KEY,
    TipoDoc VARCHAR(3) NOT NULL,
    Documento VARCHAR(11) NOT NULL,
    Apellido VARCHAR(40) NOT NULL,
    Nombre VARCHAR(40) NOT NULL,
    Domicilio VARCHAR(80) NULL,
    IdLocalidad INT NOT NULL,
    TelefonoFijo VARCHAR(50) NULL,
    TelefonoCelular VARCHAR(50) NULL,
    Facebook VARCHAR(50) NULL,
    Twitter VARCHAR(50) NULL,
    CONSTRAINT FK_Clientes_Localidad FOREIGN KEY (IdLocalidad) REFERENCES dbo.Localidad(IdLocalidad)
);
GO

CREATE TABLE dbo.TipoDeCorte (
    IdTipoDeCorte INT IDENTITY(1,1) PRIMARY KEY,
    TipoDeCorte VARCHAR(80) NOT NULL,
    PrecioServicio MONEY NOT NULL
);
GO

CREATE TABLE dbo.VentaDeServicios (
    IdVenta INT IDENTITY(1,1) PRIMARY KEY,
    FechaVenta DATETIME NOT NULL,
    IdCliente INT NOT NULL,
    CONSTRAINT FK_Venta_Cliente FOREIGN KEY (IdCliente) REFERENCES dbo.Clientes(IdCliente)
);
GO

CREATE TABLE dbo.DetalleVentaDeServicio (
    IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
    IdVenta INT NOT NULL,
    IdTipoDeCorte INT NOT NULL,
    Cantidad INT NOT NULL,
    Precio MONEY NOT NULL,
    CONSTRAINT FK_Detalle_Venta FOREIGN KEY (IdVenta) REFERENCES dbo.VentaDeServicios(IdVenta),
    CONSTRAINT FK_Detalle_TipoDeCorte FOREIGN KEY (IdTipoDeCorte) REFERENCES dbo.TipoDeCorte(IdTipoDeCorte)
);
GO

-- Sample seed data
INSERT INTO dbo.Localidad (Localidad) VALUES ('Capital'), ('Interior');
INSERT INTO dbo.TipoDeCorte (TipoDeCorte, PrecioServicio) VALUES ('Corte clasico', 1500), ('Corte moderno', 2500);
