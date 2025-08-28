-- Passports table for passport data
DROP Table Passports

CREATE  TABLE Passports (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    GivenNames NVARCHAR(100),
    Surname NVARCHAR(100),
    DateOfBirth NVARCHAR(20),
    PlaceOfBirth NVARCHAR(100),
    Gender NVARCHAR(10),
    IdNumber NVARCHAR(50),
    CountryCode NVARCHAR(10),
    DateOfIssue NVARCHAR(20),
    ExpiryDate NVARCHAR(20),
    CreatedDate DATETIME2 NOT NULL,
    ModifiedDate DATETIME2 NULL
);

-- VRCs table for VRC data
DROP Table VRCs

CREATE TABLE VRCs (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    FullName NVARCHAR(100),
    ManufactureDate NVARCHAR(20),
    VIN NVARCHAR(50),
    CreatedDate DATETIME2 NOT NULL,
    ModifiedDate DATETIME2 NULL
);

-- Users table for saving user ( chat ) data
DROP Table Users

CREATE TABLE Users (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    ChatId BIGINT NOT NULL UNIQUE,
    State NVARCHAR(50) NOT NULL,
    PassportFilePath NVARCHAR(200),
    VrcFilePath NVARCHAR(200),
    PassportId UNIQUEIDENTIFIER NOT NULL,
    VRCId UNIQUEIDENTIFIER NOT NULL,
    PdfPath NVARCHAR(200),
    CreatedDate DATETIME2 NOT NULL,
    ModifiedDate DATETIME2 NULL,
);


-- Documents table for uploaded files
DROP Table Documents

CREATE TABLE Documents (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NOT NULL,
    DocumentType NVARCHAR(50) NOT NULL, -- 'Passport', 'VRC'
    FilePath NVARCHAR(500) NOT NULL,
    FileName NVARCHAR(200) NOT NULL,
    FileSize BIGINT NOT NULL,
    UploadDate DATETIME2 NOT NULL,
    CreatedDate DATETIME2 NOT NULL,
    ModifiedDate DATETIME2 NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- ExtractedFields table for OCR data
DROP Table ExtractedFields

CREATE TABLE ExtractedFields (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    DocumentId UNIQUEIDENTIFIER NOT NULL,
    FieldName NVARCHAR(100) NOT NULL,
    FieldValue NVARCHAR(500),
    Confidence DECIMAL(5,2),
    CreatedDate DATETIME2 NOT NULL,
    FOREIGN KEY (DocumentId) REFERENCES Documents(Id)
);

-- Policies table for issued policies
DROP Table Policies

CREATE TABLE Policies (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NOT NULL,
    PolicyNumber NVARCHAR(50) NOT NULL,
    Status NVARCHAR(20) NOT NULL, -- 'Issued', 'Pending', 'Failed'
    FilePath NVARCHAR(500),
    IssueDate DATETIME2 NOT NULL,
    ExpiryDate DATETIME2 NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    CreatedDate DATETIME2 NOT NULL,
    ModifiedDate DATETIME2 NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);


-- Conversations table for OpenAI logs
DROP Table Conversations

CREATE TABLE Conversations (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NOT NULL,
    Request NVARCHAR(MAX),
    Response NVARCHAR(MAX),
    Model NVARCHAR(50),
    TokensUsed INT,
    CreatedDate DATETIME2 NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);


-- Errors table for error logs
DROP Table Errors

CREATE TABLE Errors (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NULL,
    ErrorMessage NVARCHAR(MAX) NOT NULL,
    StackTrace NVARCHAR(MAX),
    ErrorType NVARCHAR(100),
    Source NVARCHAR(100),
    CreatedDate DATETIME2 NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- AuditLogs table for state changes
DROP Table AuditLogs

CREATE TABLE AuditLogs (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NULL,
    Action NVARCHAR(100) NOT NULL,
    Details NVARCHAR(MAX),
    OldState NVARCHAR(50),
    NewState NVARCHAR(50),
    CreatedDate DATETIME2 NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);


-- PolicyEvents table for domain events
DROP Table PolicyEvents

CREATE TABLE PolicyEvents (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    PolicyId UNIQUEIDENTIFIER NOT NULL,
    EventType NVARCHAR(50) NOT NULL, -- 'Issued', 'Failed', 'Pending'
    EventData NVARCHAR(MAX),
    CreatedDate DATETIME2 NOT NULL,
    FOREIGN KEY (PolicyId) REFERENCES Policies(Id)
);


-- AdminUsers table for admin functionality
DROP Table AdminUsers

CREATE TABLE AdminUsers (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    ChatId BIGINT NOT NULL UNIQUE,
    Username NVARCHAR(100),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedDate DATETIME2 NOT NULL,
    ModifiedDate DATETIME2 NULL
);

-- Insert default admin user (replace with actual admin chat ID)
INSERT INTO AdminUsers (Id, ChatId, Username, IsActive, CreatedDate)
VALUES (NEWID(), 443628094, 'admin', 1, GETUTCDATE());

-- Create indexes for better performance
CREATE INDEX IX_Users_ChatId ON Users(ChatId);
CREATE INDEX IX_Documents_UserId ON Documents(UserId);
CREATE INDEX IX_Policies_UserId ON Policies(UserId);
CREATE INDEX IX_Conversations_UserId ON Conversations(UserId);
CREATE INDEX IX_Errors_CreatedDate ON Errors(CreatedDate);
CREATE INDEX IX_AuditLogs_UserId ON AuditLogs(UserId);
CREATE INDEX IX_PolicyEvents_PolicyId ON PolicyEvents(PolicyId);





SELECT *
FROM [Users]


SELECT *
FROM AdminUsers

SELECT *
FROM Passports

SELECT *
FROM VRCs

SELECT *
FROM Documents

SELECT *
FROM ExtractedFields

SELECT *
FROM Conversations
ORDER BY CreatedDate DESC

SELECT *
FROM Errors

SELECT *
FROM AuditLogs
ORDER BY CreatedDate DESC

SELECT *
FROM PolicyEvents


SELECT *
FROM AdminUsers


SELECT *
FROM Policies



