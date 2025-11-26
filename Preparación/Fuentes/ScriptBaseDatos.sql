-- Script de Creación para Entrevista Técnica
-- Autor: Candidato
-- Fecha: 25/11/2025

-- 1. Crear la base de datos si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'GestionInventarioDB')
BEGIN
    CREATE DATABASE GestionInventarioDB;
END
GO

USE GestionInventarioDB;
GO

-- 2. Tabla de Productos
-- Requisito: ID, nombre, descripción, categoría, imagen, precio y stock [cite: 24]
CREATE TABLE Productos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(255),
    Categoria NVARCHAR(50),
    ImagenUrl NVARCHAR(MAX),
    Precio DECIMAL(18, 2) NOT NULL CHECK (Precio >= 0),
    Stock INT NOT NULL CHECK (Stock >= 0) -- Validación simple para evitar stock negativo en BD
);
GO

-- 3. Tabla de Transacciones
-- Requisito: ID, fecha, tipo, id producto, cantidad, precio unitario, total y detalle [cite: 28]
CREATE TABLE Transacciones (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Fecha DATETIME DEFAULT GETDATE(),
    Tipo NVARCHAR(20) NOT NULL CHECK (Tipo IN ('COMPRA', 'VENTA')), -- Validación de tipo
    ProductoId INT NOT NULL,
    Cantidad INT NOT NULL CHECK (Cantidad > 0),
    PrecioUnitario DECIMAL(18, 2) NOT NULL,
    PrecioTotal DECIMAL(18, 2) NOT NULL,
    Detalle NVARCHAR(255),
    CONSTRAINT FK_Transacciones_Productos FOREIGN KEY (ProductoId) REFERENCES Productos(Id)
);
GO

-- 4. Índices para mejorar rendimiento (Punto extra de Arquitectura)
-- Ayuda a buscar transacciones por fecha o producto rápidamente [cite: 30]
CREATE INDEX IX_Transacciones_ProductoId ON Transacciones(ProductoId);
CREATE INDEX IX_Transacciones_Fecha ON Transacciones(Fecha);
GO

-- 5. Datos Semilla (Seed Data) para pruebas rápidas
INSERT INTO Productos (Nombre, Descripcion, Categoria, ImagenUrl, Precio, Stock)
VALUES 
('Laptop Dell', 'Inspirion 15', 'Computacion', 'https://via.placeholder.com/150', 800.00, 10),
('Teclado Mecanico', 'RGB Red Switches', 'Accesorios', 'https://via.placeholder.com/150', 50.00, 25);
GO