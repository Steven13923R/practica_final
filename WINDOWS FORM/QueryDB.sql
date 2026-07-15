-- CREAR BASE DE DATOS
CREATE DATABASE SistemaBecas_DB;
GO

USE SistemaBecas_DB;
GO

--TABLA: TIPOS_BECA 
CREATE TABLE Tipos_Beca (
id_tipo INT IDENTITY(1,1) PRIMARY KEY,
nombre VARCHAR(60) NOT NULL,
monto_mensual DECIMAL(8,2) NOT NULL,
cupo_anual INT NOT NULL,
activo BIT NOT NULL DEFAULT 1 
);

--TABLA ASPIRANTES
CREATE TABLE Aspirantes (
    id_aspirante INT IDENTITY(1,1) PRIMARY KEY,
    dui VARCHAR(10) NOT NULL UNIQUE,
    nombres VARCHAR(60) NOT NULL,
    apellidos VARCHAR(60) NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    sexo CHAR(1) NOT NULL CHECK (sexo IN ('M', 'F')),
    telefono VARCHAR(9) NOT NULL,
    correo VARCHAR(80) NULL,
    institucion_estudio VARCHAR(100) NOT NULL,
    promedio DECIMAL(4,2) NOT NULL,
    ingreso_familiar DECIMAL(8,2) NOT NULL,
    id_tipo INT NOT NULL,
    fecha_registro DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Aspirantes_Tipos_beca FOREIGN KEY (id_tipo) 
        REFERENCES Tipos_beca(id_tipo)
);

-- INSERTAR LOS 4 TIPOS DE BECA
INSERT INTO Tipos_beca (nombre, monto_mensual, cupo_anual, activo)
VALUES 
    ('Técnica', 50.00, 100, 1),
    ('Universitaria', 100.00, 200, 1),
    ('Complementaria', 30.00, 300, 1),
    ('Excelencia', 150.00, 400, 1);


SELECT * FROM Tipos_beca;
SELECT * FROM Aspirantes;
GO