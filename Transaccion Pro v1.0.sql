CREATE DATABASE IF NOT EXISTS inventario;
USE inventario;

CREATE TABLE productos (
    codigo_barras VARCHAR(50) PRIMARY KEY NOT NULL,
    nombre VARCHAR(100) NOT NULL,
    descripcion TEXT,
    precio_compra DECIMAL(10, 2) NOT NULL,
    precio_venta DECIMAL(10, 2) NOT NULL,
    stock INT UNSIGNED NOT NULL,
    id_categoria INT,
    proveedor VARCHAR(100),
    descontinuado BOOLEAN NOT NULL DEFAULT FALSE,
    fecha_registro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

INSERT INTO productos (codigo_barras, nombre, descripcion, precio_compra, precio_venta, stock, id_categoria, proveedor, descontinuado) VALUES
('7501001', 'Laptop HP Pavilion', 'Laptop 15 pulg, 8GB RAM, 256GB SSD', 8500.00, 11500.00, 10, 1, 'HP Mexico', 0),
('7501002', 'Mouse Inalámbrico Logitech', 'Mouse óptico color negro', 150.00, 280.00, 50, 1, 'Logitech', 0),
('7501003', 'Teclado Mecánico RGB', 'Teclado gamer luces LED', 600.00, 1200.00, 25, 1, 'HyperX', 0),
('7501004', 'Monitor Samsung 24"', 'Monitor Curvo Full HD', 2800.00, 3500.00, 8, 1, 'Samsung', 0),
('7501005', 'Coca Cola 600ml', 'Refresco de cola botella plástico', 12.00, 18.00, 100, 2, 'Femsa', 0),
('7501006', 'Papas Sabritas Sal', 'Bolsa de papas fritas 45g', 14.00, 19.00, 80, 2, 'Sabritas', 0),
('7501007', 'Agua Bonafont 1L', 'Agua natural purificada', 8.50, 12.00, 120, 2, 'Danone', 0),
('7501008', 'Cuaderno Profesional', 'Cuaderno raya 100 hojas', 25.00, 45.00, 200, 3, 'Scribe', 0),
('7501009', 'Bolígrafo BIC Azul', 'Pluma punto medio azul', 3.50, 7.00, 500, 3, 'BIC', 0),
('7501010', 'Paquete Hojas Blancas', '500 hojas bond tamaño carta', 85.00, 130.00, 40, 3, 'Office Depot', 0),
('7501011', 'Jabón Zest', 'Barra de jabón neutro', 10.00, 16.50, 60, 4, 'Unilever', 0),
('7501012', 'Shampoo Head&Shoulders', 'Shampoo control caspa 400ml', 45.00, 78.00, 30, 4, 'P&G', 0),
('7501013', 'Café Soluble Nescafé', 'Frasco vidrio 200g', 65.00, 95.00, 45, 2, 'Nestlé', 0),
('7501014', 'Azúcar Estándar 1kg', 'Bolsa de azúcar de caña', 22.00, 34.00, 90, 2, 'Zulka', 0),
('7501015', 'Leche Alpura Clásica', 'Tetrapack 1 litro entera', 18.50, 26.00, 75, 2, 'Alpura', 0);