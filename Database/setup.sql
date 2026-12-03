IF DB_ID('StudentManagementDB_ADONET') IS NULL CREATE DATABASE StudentManagementDB_ADONET;
GO
USE StudentManagementDB_ADONET;
GO
IF OBJECT_ID('dbo.Roles') IS NULL CREATE TABLE dbo.Roles(RoleId int IDENTITY PRIMARY KEY,RoleName varchar(20) NOT NULL UNIQUE);
IF NOT EXISTS(SELECT 1 FROM dbo.Roles WHERE RoleName='Student') INSERT dbo.Roles(RoleName) VALUES('Student');
IF NOT EXISTS(SELECT 1 FROM dbo.Roles WHERE RoleName='Teacher') INSERT dbo.Roles(RoleName) VALUES('Teacher');
IF OBJECT_ID('dbo.Users') IS NULL CREATE TABLE dbo.Users(UserId int IDENTITY PRIMARY KEY,FullName nvarchar(100) NOT NULL,DateOfBirth date NOT NULL,Email nvarchar(254) NOT NULL UNIQUE,PasswordHash nvarchar(512) NOT NULL,RoleId int NOT NULL REFERENCES dbo.Roles(RoleId),IsActive bit NOT NULL DEFAULT 1,CreatedAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME());
IF OBJECT_ID('dbo.Students') IS NULL CREATE TABLE dbo.Students(StudentId int IDENTITY PRIMARY KEY,UserId int NULL REFERENCES dbo.Users(UserId),RollNumber varchar(20) NOT NULL UNIQUE,FullName nvarchar(100) NOT NULL,DateOfBirth date NOT NULL,Gender varchar(10) NOT NULL,Email nvarchar(254) NOT NULL UNIQUE,PhoneNumber varchar(15) NULL,Department nvarchar(100) NOT NULL,AdmissionDate date NOT NULL DEFAULT CONVERT(date,GETDATE()),IsActive bit NOT NULL DEFAULT 1,CreatedAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME());
GO
IF OBJECT_ID('dbo.usp_GetStudents') IS NULL EXEC('CREATE PROCEDURE dbo.usp_GetStudents AS SELECT * FROM dbo.Students ORDER BY StudentId');
IF OBJECT_ID('dbo.usp_GetStudentById') IS NULL EXEC('CREATE PROCEDURE dbo.usp_GetStudentById @StudentId int AS SELECT * FROM dbo.Students WHERE StudentId=@StudentId');
IF OBJECT_ID('dbo.usp_CreateStudent') IS NULL EXEC('CREATE PROCEDURE dbo.usp_CreateStudent @RollNumber varchar(20),@FullName nvarchar(100),@DateOfBirth date,@Gender varchar(10),@Email nvarchar(254),@PhoneNumber varchar(15),@Department nvarchar(100) AS INSERT dbo.Students(RollNumber,FullName,DateOfBirth,Gender,Email,PhoneNumber,Department) VALUES(@RollNumber,@FullName,@DateOfBirth,@Gender,@Email,@PhoneNumber,@Department); SELECT CAST(SCOPE_IDENTITY() AS int)');
IF OBJECT_ID('dbo.usp_UpdateStudent') IS NULL EXEC('CREATE PROCEDURE dbo.usp_UpdateStudent @StudentId int,@RollNumber varchar(20),@FullName nvarchar(100),@DateOfBirth date,@Gender varchar(10),@Email nvarchar(254),@PhoneNumber varchar(15),@Department nvarchar(100) AS UPDATE dbo.Students SET RollNumber=@RollNumber,FullName=@FullName,DateOfBirth=@DateOfBirth,Gender=@Gender,Email=@Email,PhoneNumber=@PhoneNumber,Department=@Department WHERE StudentId=@StudentId; SELECT @@ROWCOUNT');
IF OBJECT_ID('dbo.usp_DeleteStudent') IS NULL EXEC('CREATE PROCEDURE dbo.usp_DeleteStudent @StudentId int AS DELETE dbo.Students WHERE StudentId=@StudentId; SELECT @@ROWCOUNT');
GO
