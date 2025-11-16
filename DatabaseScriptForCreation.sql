-- Database banao
CREATE DATABASE TodoDb;
GO

-- TodoDb use karo
USE TodoDb;
GO

-- TodoItems table banao
CREATE TABLE TodoItems (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(500) NOT NULL,
    Deadline DATETIME NULL,
    IsCompleted BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Sample data insert karo (optional - testing ke liye)
INSERT INTO TodoItems (Title, Deadline, IsCompleted, CreatedAt)
VALUES 
    ('Complete the ReactJS project assignment', '2025-11-17 23:59:00', 0, GETDATE()),
    ('Learn TypeScript basics for frontend development', '2025-11-20 18:00:00', 0, GETDATE()),
    ('Setup C# backend with Web API', NULL, 1, GETDATE());
GO

-- Table data check karo
SELECT * FROM TodoItems;
GO