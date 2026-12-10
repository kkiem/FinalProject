IF EXISTS (SELECT name FROM sys.databases WHERE name = 'PremierLeagueFinalDB')
BEGIN
    ALTER DATABASE PremierLeagueFinalDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE PremierLeagueFinalDB;
END
GO

CREATE DATABASE PremierLeagueFinalDB;
GO

USE PremierLeagueFinalDB;
GO

-- 1. Lookup Table (Read-Only)
CREATE TABLE Region (
    RegionID INT IDENTITY(1,1) PRIMARY KEY,
    RegionName NVARCHAR(50) NOT NULL
);

-- 2. Configuration Table (Read-Only)
CREATE TABLE AppConfig (
    ConfigID INT IDENTITY(1,1) PRIMARY KEY,
    ConfigKey NVARCHAR(100) NOT NULL UNIQUE,
    ConfigValue NVARCHAR(255) NOT NULL,
    Description NVARCHAR(255) NULL
);

-- 3. Base Table 1: Club
CREATE TABLE Club (
    ClubID INT IDENTITY(1,1) PRIMARY KEY,
    ClubName NVARCHAR(100) NOT NULL,
    City NVARCHAR(100) NOT NULL,
    Stadium NVARCHAR(100) NOT NULL,
    RegionID INT NULL FOREIGN KEY REFERENCES Region(RegionID)
);

-- 4. Base Table 2: Competition
CREATE TABLE Competition (
    CompetitionID INT IDENTITY(1,1) PRIMARY KEY,
    CompetitionName NVARCHAR(100) NOT NULL,
    Season NVARCHAR(20) NOT NULL,
    Tier NVARCHAR(50) NOT NULL
);

-- 5. Crossover Table (Many-to-Many: Club <-> Competition)
CREATE TABLE ClubCompetition (
    ClubID INT NOT NULL FOREIGN KEY REFERENCES Club(ClubID) ON DELETE CASCADE,
    CompetitionID INT NOT NULL FOREIGN KEY REFERENCES Competition(CompetitionID) ON DELETE CASCADE,
    PRIMARY KEY (ClubID, CompetitionID)
);
GO

-- Seed Lookup Table
INSERT INTO Region (RegionName) VALUES
('London'),
('North West'),
('Midlands'),
('North East'),
('South Coast');

-- Seed Configuration Table
INSERT INTO AppConfig (ConfigKey, ConfigValue, Description) VALUES
('ServiceBaseUrl', 'http://localhost:5000', 'Base URL for the local Web API service layer'),
('DefaultTheme', 'Light', 'Default application theme mode'),
('RetryCount', '3', 'Number of times to retry failed service calls'),
('AppTitle', 'Premier League Manager', 'Display title shown across client apps');

-- Seed Clubs
INSERT INTO Club (ClubName, City, Stadium, RegionID) VALUES
('Arsenal', 'London', 'Emirates Stadium', 1),
('Manchester City', 'Manchester', 'Etihad Stadium', 2),
('Liverpool', 'Liverpool', 'Anfield', 2),
('Chelsea', 'London', 'Stamford Bridge', 1),
('Manchester United', 'Manchester', 'Old Trafford', 2),
('Aston Villa', 'Birmingham', 'Villa Park', 3);

-- Seed Competitions
INSERT INTO Competition (CompetitionName, Season, Tier) VALUES
('Premier League', '2026/27', 'Domestic League'),
('UEFA Champions League', '2026/27', 'European'),
('FA Cup', '2026/27', 'Domestic Cup'),
('EFL Carabao Cup', '2026/27', 'Domestic Cup'),
('UEFA Europa League', '2026/27', 'European');

-- Seed Many-to-Many Enrollments
INSERT INTO ClubCompetition (ClubID, CompetitionID) VALUES
(1, 1), (1, 2), (1, 3),
(2, 1), (2, 2), (2, 3), (2, 4),
(3, 1), (3, 2), (3, 3),
(4, 1), (4, 3), (4, 4), (4, 5),
(5, 1), (5, 3), (5, 5),
(6, 1), (6, 2), (6, 3);
GO