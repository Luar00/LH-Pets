IF DB_ID(N'vendas') IS NULL
    CREATE DATABASE vendas;
GO

USE vendas;
GO

IF OBJECT_ID(N'dbo.tblclientes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblclientes (
        cpf_cnpj      VARCHAR(20)    NOT NULL PRIMARY KEY,
        nome          NVARCHAR(100)  NOT NULL,
        endereco      NVARCHAR(150)  NOT NULL,
        rg_ie         VARCHAR(20)    NOT NULL,
        tipo          CHAR(1)        NOT NULL CHECK (tipo IN ('f', 'j')),
        valor         DECIMAL(12, 2) NOT NULL CHECK (valor >= 0),
        valor_imposto DECIMAL(12, 2) NOT NULL CHECK (valor_imposto >= 0),
        total         DECIMAL(12, 2) NOT NULL CHECK (total >= 0)
    );
END;
GO

-- Dados de exemplo: a chave CPF/CNPJ evita duplicar registros ao executar novamente.
IF NOT EXISTS (SELECT 1 FROM dbo.tblclientes WHERE cpf_cnpj = '123.456.789-00')
    INSERT INTO dbo.tblclientes VALUES ('123.456.789-00', N'Pedro da Silva', N'Rua Vergueiro 1234', '4.567.890', 'f', 2500.00, 250.00, 2750.00);
IF NOT EXISTS (SELECT 1 FROM dbo.tblclientes WHERE cpf_cnpj = '234.567.890-11')
    INSERT INTO dbo.tblclientes VALUES ('234.567.890-11', N'Maria Pereira', N'Rua São Bento 345', '5.678.901', 'f', 3000.00, 300.00, 3300.00);
IF NOT EXISTS (SELECT 1 FROM dbo.tblclientes WHERE cpf_cnpj = '345.678.901-22')
    INSERT INTO dbo.tblclientes VALUES ('345.678.901-22', N'Leonora Alves', N'Rua Parati 654', '6.789.012', 'f', 1500.00, 150.00, 1650.00);
IF NOT EXISTS (SELECT 1 FROM dbo.tblclientes WHERE cpf_cnpj = '56.789.123/0001-00')
    INSERT INTO dbo.tblclientes VALUES ('56.789.123/0001-00', N'Virtual Tecnologia S/A', N'Av. Brasil 3456', '567.890.123', 'j', 35000.00, 7000.00, 42000.00);
IF NOT EXISTS (SELECT 1 FROM dbo.tblclientes WHERE cpf_cnpj = '67.890.234/0001-11')
    INSERT INTO dbo.tblclientes VALUES ('67.890.234/0001-11', N'J&M Associados Ltda.', N'Rua Paraná 765', '678.901.234', 'j', 15000.00, 3000.00, 18000.00);
IF NOT EXISTS (SELECT 1 FROM dbo.tblclientes WHERE cpf_cnpj = '89.012.345/0001-22')
    INSERT INTO dbo.tblclientes VALUES ('89.012.345/0001-22', N'Alvorada Empreendimentos S/A', N'Av. Constantino Alves 876', '890.123.456', 'j', 50000.00, 10000.00, 60000.00);
GO

SELECT * FROM dbo.tblclientes ORDER BY nome;
