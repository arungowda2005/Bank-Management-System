CREATE DATABASE BankDB;
GO

USE BankDB;
GO

CREATE TABLE dbo.Users
(
	UserID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	Username NVARCHAR(255) NOT NULL UNIQUE,
	Email NVARCHAR(254) NOT NULL UNIQUE,
	EmailVerified BIT NOT NULL CONSTRAINT DF_Users_EmailVerified DEFAULT (0),
	Password NVARCHAR(255) NOT NULL,
	CreatedAt DATETIME NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (GETDATE()),
	IsActive BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
	CanAddClient BIT NOT NULL CONSTRAINT DF_Users_Add DEFAULT (0),
	CanManageUser BIT NOT NULL CONSTRAINT DF_Users_Manage DEFAULT (0),
	CanShowClient BIT NOT NULL CONSTRAINT DF_Users_Show DEFAULT (0),
	CanUpdateClient BIT NOT NULL CONSTRAINT DF_Users_Update DEFAULT (0),
	CanTransaction BIT NOT NULL CONSTRAINT DF_Users_Transaction DEFAULT (0),
	CanFindDeleteClient BIT NOT NULL CONSTRAINT DF_Users_FindDelete DEFAULT (0)
);

CREATE TABLE dbo.PasswordResetOTPs
(
	OTPID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	UserID INT NOT NULL,
	OTPHash NVARCHAR(256) NULL,
	CreatedAt DATETIME NOT NULL,
	ExpiresAt DATETIME NOT NULL,
	ResetTokenHash NVARCHAR(256) NULL,
	ResetTokenExpiresAt DATETIME NULL,
	Attempts INT NOT NULL CONSTRAINT DF_OTPs_Attempts DEFAULT (0),
	IsUsed BIT NOT NULL CONSTRAINT DF_OTPs_IsUsed DEFAULT (0),
	IsVerified BIT NOT NULL CONSTRAINT DF_OTPs_IsVerified DEFAULT (0),
	CONSTRAINT FK_PasswordResetOTPs_Users FOREIGN KEY (UserID)
		REFERENCES dbo.Users(UserID)
);

CREATE TABLE dbo.Customer
(
	CustomerID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	AccountNumber VARCHAR(20) NOT NULL UNIQUE,
	PinCode VARCHAR(20) NOT NULL,
	FirstName VARCHAR(50) NOT NULL,
	LastName VARCHAR(50) NOT NULL,
	Phone VARCHAR(20) NOT NULL,
	DateOfBirth DATETIME NOT NULL,
	AccountBalance DECIMAL(18,2) NOT NULL CONSTRAINT DF_Customer_Balance DEFAULT (0),
	AccountStatus VARCHAR(20) NOT NULL,
	CreatedAt DATETIME NOT NULL CONSTRAINT DF_Customer_CreatedAt DEFAULT (GETDATE()),
	UserID INT NOT NULL,
	CONSTRAINT FK_Customer_Users FOREIGN KEY (UserID)
		REFERENCES dbo.Users(UserID)
);

CREATE TABLE dbo.TransactionType
(
	TransactionTypeID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	TypeName VARCHAR(100) NOT NULL UNIQUE,
	Description VARCHAR(255) NULL
);

CREATE TABLE dbo.BankTransaction
(
	TransactionID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	TransactionTypeID INT NOT NULL,
	Amount DECIMAL(18,2) NOT NULL,
	BalanceAfter DECIMAL(18,2) NOT NULL,
	TransactionDate DATETIME NOT NULL,
	Description VARCHAR(50) NULL,
	FromAccount VARCHAR(50) NULL,
	ToAccount VARCHAR(50) NULL,
	UserID INT NOT NULL,
	CONSTRAINT FK_BankTransaction_Type FOREIGN KEY (TransactionTypeID)
		REFERENCES dbo.TransactionType(TransactionTypeID),
	CONSTRAINT FK_BankTransaction_User FOREIGN KEY (UserID)
		REFERENCES dbo.Users(UserID)
);

INSERT INTO dbo.TransactionType (TypeName, Description)
VALUES
	('Deposit', 'Cash or account deposit'),
	('Withdrawal', 'Cash or account withdrawal'),
	('Transfer', 'Transfer between accounts');
GO
