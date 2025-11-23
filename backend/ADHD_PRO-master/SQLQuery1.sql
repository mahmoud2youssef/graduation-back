IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'ADHDSupportDB')
BEGIN
    CREATE DATABASE ADHDSupportDB;
END
GO

USE ADHDSupportDB;
GO


IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL,
        Email NVARCHAR(100) NOT NULL,
        PasswordHash NVARCHAR(255) NOT NULL,
        FullName NVARCHAR(100) NULL,
        PhoneNumber NVARCHAR(20) NULL,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),

        CONSTRAINT UQ_Users_Username UNIQUE (Username),
        CONSTRAINT UQ_Users_Email UNIQUE (Email)
    );

    CREATE INDEX IX_Users_Username ON dbo.Users(Username);
    CREATE INDEX IX_Users_Email ON dbo.Users(Email);
END
GO

IF OBJECT_ID('dbo.Children', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Children (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        Name NVARCHAR(100) NOT NULL,
        Age INT NOT NULL,
        Gender NVARCHAR(20) DEFAULT 'other',
        AdhdSeverity NVARCHAR(20) DEFAULT 'moderate',
        ProfilePicture NVARCHAR(255) NULL,
        CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),

        CONSTRAINT FK_Children_Users FOREIGN KEY (UserId) 
            REFERENCES dbo.Users(Id) ON DELETE CASCADE,

        CONSTRAINT CHK_Children_Age CHECK (Age > 0 AND Age < 18),
        CONSTRAINT CHK_Children_Gender CHECK (Gender IN ('male', 'female', 'other')),
        CONSTRAINT CHK_Children_AdhdSeverity CHECK (AdhdSeverity IN ('mild', 'moderate', 'severe'))
    );

    CREATE INDEX IX_Children_UserId ON dbo.Children(UserId);
END
GO

IF OBJECT_ID('dbo.Tasks', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tasks (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ChildId INT NOT NULL,
        Title NVARCHAR(255) NOT NULL,
        Description NVARCHAR(MAX) NULL,
        DueDate DATE NOT NULL,
        Priority NVARCHAR(20) DEFAULT 'medium',
        Status NVARCHAR(20) DEFAULT 'pending',
        CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),

        CONSTRAINT FK_Tasks_Children FOREIGN KEY (ChildId) 
            REFERENCES dbo.Children(Id) ON DELETE CASCADE,

        CONSTRAINT CHK_Tasks_Priority CHECK (Priority IN ('low', 'medium', 'high')),
        CONSTRAINT CHK_Tasks_Status CHECK (Status IN ('pending', 'in_progress', 'completed', 'failed'))
    );

    CREATE INDEX IX_Tasks_ChildId ON dbo.Tasks(ChildId);
END
GO

IF OBJECT_ID('dbo.TaskSteps', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaskSteps (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        TaskId INT NOT NULL,
        StepNumber INT NOT NULL,
        Description NVARCHAR(MAX) NOT NULL,
        Status NVARCHAR(20) DEFAULT 'pending',
        DurationSeconds INT DEFAULT 0,
        CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),

        CONSTRAINT FK_TaskSteps_Tasks FOREIGN KEY (TaskId) 
            REFERENCES dbo.Tasks(Id) ON DELETE CASCADE,

        CONSTRAINT CHK_TaskSteps_StepNumber CHECK (StepNumber > 0),
        CONSTRAINT CHK_TaskSteps_Status CHECK (Status IN ('pending', 'in_progress', 'completed', 'skipped'))
    );

    CREATE INDEX IX_TaskSteps_TaskId ON dbo.TaskSteps(TaskId);
END
GO


IF OBJECT_ID('dbo.Interactions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Interactions (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ChildId INT NOT NULL,
        TaskId INT NULL,
        StepId INT NULL,
        InteractionType NVARCHAR(20) NOT NULL,
        EngagementLevel DECIMAL(3,2) NULL,
        DurationSeconds INT DEFAULT 0,
        Outcome NVARCHAR(20) DEFAULT 'partial',
        Notes NVARCHAR(MAX) NULL,
        Timestamp DATETIME2 DEFAULT GETUTCDATE(),

        CONSTRAINT FK_Interactions_Children FOREIGN KEY (ChildId) 
            REFERENCES dbo.Children(Id) ON DELETE NO ACTION,

        CONSTRAINT FK_Interactions_Tasks FOREIGN KEY (TaskId) 
            REFERENCES dbo.Tasks(Id) ON DELETE NO ACTION,

        CONSTRAINT FK_Interactions_TaskSteps FOREIGN KEY (StepId) 
            REFERENCES dbo.TaskSteps(Id) ON DELETE NO ACTION,

        CONSTRAINT CHK_Interactions_Type CHECK (InteractionType IN ('voice', 'motion', 'game', 'other')),
        CONSTRAINT CHK_Interactions_Engagement CHECK (EngagementLevel BETWEEN 0 AND 1),
        CONSTRAINT CHK_Interactions_Outcome CHECK (Outcome IN ('success', 'partial', 'failure'))
    );

    CREATE INDEX IX_Interactions_ChildId ON dbo.Interactions(ChildId);
    CREATE INDEX IX_Interactions_TaskId ON dbo.Interactions(TaskId);
    CREATE INDEX IX_Interactions_StepId ON dbo.Interactions(StepId);
    CREATE INDEX IX_Interactions_Timestamp ON dbo.Interactions(Timestamp);
END
GO


IF OBJECT_ID('dbo.Reports', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Reports (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ChildId INT NOT NULL,
        ReportType NVARCHAR(20) NOT NULL,
        StartDate DATE NOT NULL,
        EndDate DATE NOT NULL,
        Summary NVARCHAR(MAX) NOT NULL,
        StatsJson NVARCHAR(MAX) NULL,
        CreatedAt DATETIME2 DEFAULT GETUTCDATE(),

        CONSTRAINT FK_Reports_Children FOREIGN KEY (ChildId) 
            REFERENCES dbo.Children(Id) ON DELETE CASCADE,

        CONSTRAINT CHK_Reports_Type CHECK (ReportType IN ('daily', 'weekly', 'monthly', 'custom'))
    );

    CREATE INDEX IX_Reports_ChildId ON dbo.Reports(ChildId);
END
GO


IF OBJECT_ID('dbo.EducationalContents', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.EducationalContents (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Title NVARCHAR(255) NOT NULL,
        Description NVARCHAR(MAX) NOT NULL,
        Category NVARCHAR(20) DEFAULT 'tips',
        Source NVARCHAR(255) NULL,
        MediaUrl NVARCHAR(255) NULL,
        CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),

        CONSTRAINT CHK_EducationalContents_Category CHECK (Category IN ('tips', 'articles', 'videos', 'exercises'))
    );
END
GO


IF OBJECT_ID('dbo.Recommendations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Recommendations (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ChildId INT NOT NULL,
        Type NVARCHAR(20) NOT NULL,
        Description NVARCHAR(MAX) NOT NULL,
        Priority NVARCHAR(20) DEFAULT 'medium',
        Status NVARCHAR(20) DEFAULT 'pending',
        CreatedAt DATETIME2 DEFAULT GETUTCDATE(),

        CONSTRAINT FK_Recommendations_Children FOREIGN KEY (ChildId) 
            REFERENCES dbo.Children(Id) ON DELETE CASCADE,

        CONSTRAINT CHK_Recommendations_Type CHECK (Type IN ('task', 'tip', 'adjustment')),
        CONSTRAINT CHK_Recommendations_Priority CHECK (Priority IN ('low', 'medium', 'high')),
        CONSTRAINT CHK_Recommendations_Status CHECK (Status IN ('pending', 'applied', 'dismissed'))
    );

    CREATE INDEX IX_Recommendations_ChildId ON dbo.Recommendations(ChildId);
END
GO