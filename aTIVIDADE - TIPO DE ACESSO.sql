CREATE DATABASE Acesso_perfil;

CREATE TABLE Usuarios (
    IDUsuario INT PRIMARY KEY IDENTITY(1,1),
    NomeUsuario VARCHAR(50) UNIQUE NOT NULL,
    Senha VARCHAR(50) NOT NULL,
    NivelAcesso VARCHAR(20) NOT NULL CHECK (NivelAcesso IN ('Admin', 'Comum'))
);


INSERT INTO Usuarios (NomeUsuario, Senha, NivelAcesso) VALUES 
('admin', '123', 'Admin'), 
('user', '123', 'Comum');

CREATE TABLE Clientes (
    IDCliente INT PRIMARY KEY IDENTITY(1,1),
    Nome VARCHAR(100) NOT NULL,
    Telefone VARCHAR(20),
    Endereco VARCHAR(150)
);

SELECT * FROM Clientes

USE Acesso_perfil; 

UPDATE Usuarios 
SET Senha = '1234' 
WHERE NomeUsuario = 'admin';

SELECT NomeUsuario, Senha, NivelAcesso FROM Usuarios;