BEGIN TRANSACTION;
GO

ALTER TABLE [tblEmployeeSalaryHistories] ADD [TempAppraisalDate] nvarchar(max) NULL;
GO

ALTER TABLE [tblEmployeeSalary] ADD [TempAppraisalDate] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240807114529_addTempAppraisalDateinEmployeeSalary', N'7.0.11');
GO

COMMIT;
GO

