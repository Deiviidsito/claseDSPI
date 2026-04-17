-- Creamos la base de datos
CREATE DATABASE ARRIENDOS3;

USE ARRIENDOS3;

-- Creamos las tablas
CREATE TABLE clientes (
    id INT PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(100) NOT NULL,
    apellido VARCHAR(100) NOT NULL
);

CREATE TABLE vehiculo (
    id INT PRIMARY KEY AUTO_INCREMENT,
    marca VARCHAR(100),
    modelo VARCHAR(100),
    patente VARCHAR(100) NOT NULL,
    estado VARCHAR(100)
);

CREATE TABLE arriendos (
    id INT PRIMARY KEY AUTO_INCREMENT,
    id_cliente INT NOT NULL,
    id_vehiculo INT NOT NULL,
    fecha_inicio DATE NOT NULL,
    fecha_fin DATE,
    estado_arriendo VARCHAR(100) NOT NULL,
    CONSTRAINT fk_cliente
        FOREIGN KEY (id_cliente) REFERENCES clientes(id),
    CONSTRAINT fk_vehiculo
        FOREIGN KEY (id_vehiculo) REFERENCES vehiculo(id)
);

-- Agregamos clientes
INSERT INTO clientes (nombre, apellido) VALUES ('David', 'Alvarez');
INSERT INTO clientes (nombre, apellido) VALUES ('Camila', 'Rojas');

-- Agregamos vehiculos
INSERT INTO vehiculo (marca, modelo, patente, estado) VALUES ('Toyota', 'Yaris', 'ABCD12', 'disponible');
INSERT INTO vehiculo (marca, modelo, patente, estado) VALUES ('Chevrolet', 'Spark', 'EFGH34', 'disponible');

-- Agregamos un arriendo
INSERT INTO arriendos (id_cliente, id_vehiculo, fecha_inicio, fecha_fin, estado_arriendo)
VALUES (1, 1, '2026-04-14', '2026-04-20', 'activo');