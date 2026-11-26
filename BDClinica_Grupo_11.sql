-- ============================================
-- TPI PROGRAMACION III - GRUPO 11
-- BASE DE DATOS: BDClinica
-- ============================================

CREATE DATABASE BDClinica;
GO

USE BDClinica;
GO

CREATE TABLE Provincias (
    ID_Provincia INT IDENTITY(1,1) NOT NULL,
    nombre_provincia VARCHAR(100) NOT NULL,

    CONSTRAINT PK_Provincias PRIMARY KEY (ID_Provincia),

    CONSTRAINT UQ_Provincias_Nombre UNIQUE (nombre_provincia)
);
GO


CREATE TABLE Localidades (
    ID_Localidad INT IDENTITY(1,1) NOT NULL,
    nombre_localidad VARCHAR(100) NOT NULL,
    ID_Provincia INT NOT NULL,

    CONSTRAINT PK_Localidades PRIMARY KEY (ID_Localidad),

    CONSTRAINT FK_Localidades_Provincias FOREIGN KEY (ID_Provincia) REFERENCES Provincias(ID_Provincia),

    CONSTRAINT UQ_Localidades_NombreProvincia UNIQUE (nombre_localidad, ID_Provincia)
);
GO


CREATE TABLE Especialidades (
    ID_Especialidad INT IDENTITY(1,1) NOT NULL,
    nombre_especialidad VARCHAR(100) NOT NULL,

    CONSTRAINT PK_Especialidades PRIMARY KEY (ID_Especialidad),

    CONSTRAINT UQ_Especialidades_Nombre UNIQUE (nombre_especialidad)
);
GO
