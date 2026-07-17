IF DB_ID(N'qhrm_product_management') IS NULL
BEGIN
    CREATE DATABASE qhrm_product_management;
END;
GO

USE qhrm_product_management;
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        Uuid UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
        Name NVARCHAR(150) NOT NULL,
        Price DECIMAL(18, 2) NOT NULL,
        Description NVARCHAR(1000) NULL,
        CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_Products_CreatedAt DEFAULT SYSUTCDATETIME()
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Products_Name' AND object_id = OBJECT_ID(N'dbo.Products'))
BEGIN
    CREATE INDEX IX_Products_Name ON dbo.Products (Name);
END;
GO
