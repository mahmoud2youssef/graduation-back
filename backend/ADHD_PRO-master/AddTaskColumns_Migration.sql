-- Migration Script: Add new columns to Tasks table
-- Run this SQL script on your database to add the new fields

USE [ADHD_PRO_DB]; -- Replace with your actual database name
GO

-- Add new columns to Tasks table if they don't exist
IF NOT EXISTS (SELECT * FROM sys.columns 
               WHERE object_id = OBJECT_ID(N'[dbo].[Tasks]') 
               AND name = 'Type')
BEGIN
    ALTER TABLE [dbo].[Tasks]
    ADD [Type] NVARCHAR(50) NOT NULL DEFAULT 'image';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns 
               WHERE object_id = OBJECT_ID(N'[dbo].[Tasks]') 
               AND name = 'ProofImageUrl')
BEGIN
    ALTER TABLE [dbo].[Tasks]
    ADD [ProofImageUrl] NVARCHAR(500) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns 
               WHERE object_id = OBJECT_ID(N'[dbo].[Tasks]') 
               AND name = 'AiResponse')
BEGIN
    ALTER TABLE [dbo].[Tasks]
    ADD [AiResponse] NVARCHAR(MAX) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns 
               WHERE object_id = OBJECT_ID(N'[dbo].[Tasks]') 
               AND name = 'RobotAction')
BEGIN
    ALTER TABLE [dbo].[Tasks]
    ADD [RobotAction] NVARCHAR(100) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns 
               WHERE object_id = OBJECT_ID(N'[dbo].[Tasks]') 
               AND name = 'CompletedAt')
BEGIN
    ALTER TABLE [dbo].[Tasks]
    ADD [CompletedAt] DATETIME2 NULL;
END
GO

PRINT 'Migration completed successfully!';
