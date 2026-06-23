-- ============================================================
-- HandSafe - Script de criação e população do banco de dados
-- ============================================================

-- Tabela: Pessoa
CREATE TABLE Pessoa (
    Codigo INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(100) NOT NULL,
    Idade INT NULL
);

INSERT INTO Pessoa (Nome, Idade)
VALUES
    (N'Lana Martins Morii', 18),
    (N'Larissa SantAna de Souza', 17),
    (N'Júlia Araújo Bernardes', 17),
    (N'Letícia Marques Padilha', 17);

SELECT * FROM Pessoa;

-- ============================================================
-- Tabela: Empresa
IF OBJECT_ID(N'dbo.Empresa', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Empresa (
        IdEmpresa INT IDENTITY(1,1) PRIMARY KEY,
        RazaoSocial NVARCHAR(150) NOT NULL,
        NomeFantasia NVARCHAR(100) NOT NULL,
        Cnpj NVARCHAR(18) NOT NULL UNIQUE,
        RamoAtividade NVARCHAR(100) NOT NULL,
        Endereco NVARCHAR(200) NOT NULL,
        Cidade NVARCHAR(80) NOT NULL,
        Estado NCHAR(2) NOT NULL,
        Telefone NVARCHAR(15) NOT NULL,
        EmailCorporativo NVARCHAR(150) NOT NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Empresa)
BEGIN
    INSERT INTO dbo.Empresa (
        RazaoSocial,
        NomeFantasia,
        CNPJ,
        RamoAtividade,
        Endereco,
        Cidade,
        Estado,
        Telefone,
        EmailCorporativo
    )
    VALUES (
        N'HandSafe Tecnologia e Segurança Ltda.',
        N'HandSafe',
        N'12.345.678/0001-90',
        N'Segurança do Trabalho',
        N'Avenida Itavuvu, 1000',
        N'Sorocaba',
        N'SP',
        N'(15) 99999-0000',
        N'contato@handsafe.com.br'
    );
END;

SELECT * FROM dbo.Empresa;

-- ============================================================
-- Ajuste de coluna 
IF COL_LENGTH('dbo.Empresa', 'Endereco') IS NULL
BEGIN
    ALTER TABLE dbo.Empresa
    ADD Endereco NVARCHAR(200) NULL;

    UPDATE dbo.Empresa
    SET Endereco = N'Não informado'
    WHERE Endereco IS NULL;

    ALTER TABLE dbo.Empresa
    ALTER COLUMN Endereco NVARCHAR(200) NOT NULL;
END;
