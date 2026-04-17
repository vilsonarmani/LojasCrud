IF OBJECT_ID(N'dbo.Lojas', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Lojas
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Lojas PRIMARY KEY,
        CodigoLoja NVARCHAR(20) NOT NULL,
        NomeFantasia NVARCHAR(150) NOT NULL,
        RazaoSocial NVARCHAR(150) NULL,
        Cnpj NVARCHAR(18) NULL,
        InscricaoEstadual NVARCHAR(30) NULL,
        Telefone NVARCHAR(20) NULL,
        Email NVARCHAR(150) NULL,
        Responsavel NVARCHAR(100) NULL,
        Endereco NVARCHAR(150) NULL,
        Numero NVARCHAR(20) NULL,
        Complemento NVARCHAR(100) NULL,
        Bairro NVARCHAR(80) NULL,
        Cidade NVARCHAR(80) NULL,
        Estado NVARCHAR(20) NULL,
        Cep NVARCHAR(12) NULL,
        Ativo BIT NOT NULL CONSTRAINT DF_Lojas_Ativo DEFAULT (1),
        DataCadastro DATETIME2 NOT NULL CONSTRAINT DF_Lojas_DataCadastro DEFAULT (SYSDATETIME()),
        DataAtualizacao DATETIME2 NOT NULL CONSTRAINT DF_Lojas_DataAtualizacao DEFAULT (SYSDATETIME())
    );
END;

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'UX_Lojas_CodigoLoja'
      AND object_id = OBJECT_ID(N'dbo.Lojas')
)
BEGIN
    CREATE UNIQUE INDEX UX_Lojas_CodigoLoja
        ON dbo.Lojas (CodigoLoja);
END;
