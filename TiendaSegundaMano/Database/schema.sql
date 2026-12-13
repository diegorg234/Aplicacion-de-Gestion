

DROP TABLE IF EXISTS productos;
DROP TABLE IF EXISTS estados_producto;
DROP TABLE IF EXISTS categorias;

CREATE TABLE categorias (
                            id SERIAL PRIMARY KEY,
                            nombre VARCHAR(100) NOT NULL UNIQUE,
                            descripcion TEXT
);

CREATE TABLE estados_producto (
                                  id SERIAL PRIMARY KEY,
                                  nombre VARCHAR(80) NOT NULL UNIQUE
);

CREATE TABLE productos (
                           id SERIAL PRIMARY KEY,
                           titulo VARCHAR(150) NOT NULL,
                           descripcion TEXT NOT NULL,
                           precio NUMERIC(10, 2) NOT NULL CHECK (precio > 0),
                           fecha_publicacion TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                           admite_envio BOOLEAN NOT NULL DEFAULT FALSE,
                           coste_envio NUMERIC(10, 2) NOT NULL DEFAULT 0 CHECK (coste_envio >= 0),
                           categoria_id INT NOT NULL REFERENCES categorias(id),
                           estado_producto_id INT NOT NULL REFERENCES estados_producto(id)
);


-- Datos de ejemplo


INSERT INTO categorias (nombre, descripcion) VALUES
                                                 ('Tecnología', 'Móviles, ordenadores, componentes y accesorios electrónicos'),
                                                 ('Gaming', 'Consolas, videojuegos y periféricos'),
                                                 ('Hogar', 'Muebles, decoración y pequeños electrodomésticos'),
                                                 ('Moda', 'Ropa, calzado y complementos'),
                                                 ('Deporte', 'Equipamiento deportivo y bicicletas'),
                                                 ('Motor', 'Accesorios y recambios para coche o moto');

INSERT INTO estados_producto (nombre) VALUES
                                          ('Nuevo'),
                                          ('Como nuevo'),
                                          ('Buen estado'),
                                          ('Aceptable'),
                                          ('Para piezas');

INSERT INTO productos (titulo, descripcion, precio, admite_envio, coste_envio, categoria_id, estado_producto_id) VALUES
                                                                                                                     ('Mando DualSense PS5', 'Mando original blanco en perfecto funcionamiento, sin drift.', 45.00, TRUE, 4.50, 2, 2),
                                                                                                                     ('Monitor 24" Full HD IPS', 'Monitor 75Hz con cable HDMI incluido, sin píxeles muertos.', 79.99, FALSE, 0.00, 1, 3),
                                                                                                                     ('Lámpara de escritorio LED', 'Lámpara regulable en intensidad con carga USB.', 18.50, TRUE, 3.00, 3, 2),
                                                                                                                     ('Bicicleta de montaña 27.5"', 'Frenos de disco mecánicos, recién revisada.', 165.00, FALSE, 0.00, 5, 3);