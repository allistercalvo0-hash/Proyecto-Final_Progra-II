USE master;
GO

IF DB_ID('GestionProductosVentas') IS NOT NULL
BEGIN
    ALTER DATABASE GestionProductosVentas SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE GestionProductosVentas;
END
GO

CREATE DATABASE GestionProductosVentas;
GO

USE GestionProductosVentas;
GO

CREATE TABLE Categorias (
    IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      NVARCHAR(50) NOT NULL UNIQUE
);
GO

CREATE TABLE Productos (
    IdProducto  INT IDENTITY(1,1) PRIMARY KEY,
    Codigo      NVARCHAR(20)  NOT NULL UNIQUE,
    Nombre      NVARCHAR(100) NOT NULL,
    Precio      DECIMAL(10,2) NOT NULL CHECK (Precio >= 0),
    Stock       INT           NOT NULL CHECK (Stock >= 0),
    IdCategoria INT           NOT NULL,
    CONSTRAINT FK_Productos_Categorias
        FOREIGN KEY (IdCategoria) REFERENCES Categorias(IdCategoria)
);
GO

CREATE TABLE Clientes (
    IdCliente INT IDENTITY(1,1) PRIMARY KEY,
    Cedula    NVARCHAR(20)  NOT NULL UNIQUE,
    Nombre    NVARCHAR(100) NOT NULL,
    Telefono  NVARCHAR(20)  NULL,
    Correo    NVARCHAR(100) NULL
);
GO

CREATE TABLE Ventas (
    IdVenta   INT IDENTITY(1,1) PRIMARY KEY,
    IdCliente INT           NOT NULL,
    Fecha     DATETIME      NOT NULL DEFAULT GETDATE(),
    Total     DECIMAL(10,2) NOT NULL CHECK (Total >= 0),
    CONSTRAINT FK_Ventas_Clientes
        FOREIGN KEY (IdCliente) REFERENCES Clientes(IdCliente)
);
GO

CREATE TABLE DetalleVenta (
    IdDetalle  INT IDENTITY(1,1) PRIMARY KEY,
    IdVenta    INT           NOT NULL,
    IdProducto INT           NOT NULL,
    Cantidad   INT           NOT NULL CHECK (Cantidad > 0),
    Subtotal   DECIMAL(10,2) NOT NULL CHECK (Subtotal >= 0),
    CONSTRAINT FK_Detalle_Ventas
        FOREIGN KEY (IdVenta) REFERENCES Ventas(IdVenta),
    CONSTRAINT FK_Detalle_Productos
        FOREIGN KEY (IdProducto) REFERENCES Productos(IdProducto)
);
GO

INSERT INTO Categorias (Nombre) VALUES
    ('Bebidas'),
    ('Snacks'),
    ('Limpieza'),
    ('Papelería');
GO

INSERT INTO Productos (Codigo, Nombre, Precio, Stock, IdCategoria) VALUES
    ('P001', 'Agua 500ml',        800.00, 50, 1),
    ('P002', 'Jugo de naranja',  1200.00, 40, 1),
    ('P003', 'Papas fritas',     1000.00, 30, 2),
    ('P004', 'Galletas',          900.00, 35, 2),
    ('P005', 'Jabón líquido',    2500.00, 20, 3),
    ('P006', 'Cuaderno',         1500.00, 25, 4);
GO

INSERT INTO Clientes (Cedula, Nombre, Telefono, Correo) VALUES
    ('1-1111-1111', 'Ana Mora',     '8888-0000', 'ana@correo.com'),
    ('2-2222-2222', 'Luis Vargas',  '8777-1111', 'luis@correo.com'),
    ('3-3333-3333', 'María Rojas',  '8666-2222', 'maria@correo.com');
GO

INSERT INTO Ventas (IdCliente, Fecha, Total) VALUES (1, GETDATE(), 2600.00);
GO

INSERT INTO DetalleVenta (IdVenta, IdProducto, Cantidad, Subtotal) VALUES
    (1, 1, 2, 1600.00),
    (1, 3, 1, 1000.00);
GO

SELECT * FROM Categorias;
SELECT * FROM Productos;
SELECT * FROM Clientes;
SELECT * FROM Ventas;
SELECT * FROM DetalleVenta;
GO