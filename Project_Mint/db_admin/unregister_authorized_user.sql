/* Remove login from server. */
USE [master]
GO
IF  EXISTS (SELECT * FROM sys.server_principals WHERE name = '$(USERNAME)')
DROP LOGIN [$(USERNAME)]
GO

/* Remove user linked to this login from MINT database. */
USE [MINT]
GO
IF  EXISTS (SELECT * FROM sys.database_principals WHERE name = '$(USERNAME)')
DROP USER [$(USERNAME)]
GO
