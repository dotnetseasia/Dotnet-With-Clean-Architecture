BEGIN TRANSACTION;
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[tblEmployeeUser]') AND [c].[name] = N'DateOfConfirmation');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [tblEmployeeUser] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [tblEmployeeUser] ALTER COLUMN [DateOfConfirmation] datetime2 NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240802093802_addNullableinEmployeeUser', N'7.0.11');
GO

COMMIT;
GO

