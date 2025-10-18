/* Create an account to SQL Server for given Windows user.
   @ server level */
USE [master]
GO
IF  EXISTS (SELECT * FROM sys.server_principals WHERE name = '$(USERNAME)')
DROP LOGIN [$(USERNAME)]
GO
CREATE LOGIN [$(USERNAME)] FROM WINDOWS WITH DEFAULT_DATABASE=[MINT], DEFAULT_LANGUAGE=[us_english]
GO

/* Create a user in MINT database linked to this login.
   @ database level */
USE [MINT]
GO
IF  EXISTS (SELECT * FROM sys.database_principals WHERE name = '$(USERNAME)')
DROP USER [$(USERNAME)]
GO
CREATE USER [$(USERNAME)] FOR LOGIN [$(USERNAME)] WITH DEFAULT_SCHEMA=[dbo]
GO

/* Provide autorisation to this user. */
EXEC sp_addrolemember N'db_owner', '$(USERNAME)'
GO
