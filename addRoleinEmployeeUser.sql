BEGIN TRANSACTION;
GO

ALTER TABLE [tblEmployeeUser] ADD [Role] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240806085140_addRoleinEmployeeUser', N'7.0.11');
GO

COMMIT;
GO

