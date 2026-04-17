IF DB_ID(N'{{DatabaseNameLiteral}}') IS NULL
BEGIN
    DECLARE @CreateDatabaseSql NVARCHAR(MAX);
    SET @CreateDatabaseSql = N'CREATE DATABASE {{DatabaseNameIdentifier}};';
    EXEC(@CreateDatabaseSql);
END;
