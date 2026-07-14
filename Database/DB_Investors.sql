-------------------------------------------------------------
-- Create Database (Optional)
-------------------------------------------------------------
IF DB_ID('InvestorRegistrationDB') IS NULL
BEGIN
    CREATE DATABASE InvestorRegistrationDB;
END
GO

USE InvestorRegistrationDB;
GO


CREATE TABLE [dbo].[Investors](
	[InvestorId] [uniqueidentifier] PRIMARY KEY,
	[FirstName] [nvarchar](max) NOT NULL,
	[MiddleName] [nvarchar](max) NULL,
	[LastName] [nvarchar](max) NOT NULL,
	[Gender] [nvarchar](max) NOT NULL,
	[Email] [nvarchar](max) NOT NULL,
	[CountryName] [nvarchar](max) NOT NULL,
	[Mobile] [nvarchar](max) NOT NULL,
	[IdentityProofType] [nvarchar](max) NOT NULL,
	[IdentityProofNumber] [nvarchar](max) NOT NULL,
	[DateOfBirth] [datetime2](7) NOT NULL,
	[IsActive] [bit] NULL,
	[CreatedBy] [nvarchar](max) NULL,
	[CreatedOn] [datetime2](7) NULL,
	[ModifiedBy] [nvarchar](max) NULL,
	[ModifiedDate] [datetime2](7) NULL,
	[DeactivationBy] [nvarchar](max) NULL,
	[DeactivationDate] [datetime2](7) NULL
)