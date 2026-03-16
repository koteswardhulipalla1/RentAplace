-- RentAPlace Database Schema

-- Create Database (Optional in EF Core, but good for manual setup)
-- CREATE DATABASE RentAPlaceDB;
-- USE RentAPlaceDB;

-- 1. Users Table (Serves both Renters and Owners based on Role)
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    Role NVARCHAR(50) NOT NULL, -- e.g., 'Renter', 'Owner'
    PhoneNumber NVARCHAR(20),
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL
);

-- 2. Properties Table
CREATE TABLE Properties (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OwnerId INT NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    Location NVARCHAR(255) NOT NULL,
    PropertyType NVARCHAR(100) NOT NULL, -- flat, villa, apartment, etc.
    PricePerNight DECIMAL(18,2) NOT NULL,
    MaxGuests INT NOT NULL,
    Bedrooms INT NOT NULL,
    Bathrooms INT NOT NULL,
    -- Amenities
    HasPool BIT DEFAULT 0,
    IsBeachFacing BIT DEFAULT 0,
    HasGarden BIT DEFAULT 0,
    HasWiFi BIT DEFAULT 0,
    HasKitchen BIT DEFAULT 0,
    HasParking BIT DEFAULT 0,
    HasAirConditioning BIT DEFAULT 0,
    
    Category NVARCHAR(100), -- Top-rated categories etc.
    Rating DECIMAL(3,2) DEFAULT 0.0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    
    CONSTRAINT FK_Properties_Users FOREIGN KEY (OwnerId) REFERENCES Users(Id) ON DELETE CASCADE
);

-- 3. PropertyImages Table (Handles 4 to 5 pictures or more)
CREATE TABLE PropertyImages (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PropertyId INT NOT NULL,
    ImageUrl NVARCHAR(MAX) NOT NULL, -- Path to designated folder on server
    IsPrimary BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    
    CONSTRAINT FK_PropertyImages_Properties FOREIGN KEY (PropertyId) REFERENCES Properties(Id) ON DELETE CASCADE
);

-- 4. Reservations Table
CREATE TABLE Reservations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PropertyId INT NOT NULL,
    UserId INT NOT NULL, -- The Renter
    CheckInDate DATE NOT NULL,
    CheckOutDate DATE NOT NULL,
    TotalPrice DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(50) DEFAULT 'Pending', -- Pending, Confirmed, Rejected, Cancelled
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    
    CONSTRAINT FK_Reservations_Properties FOREIGN KEY (PropertyId) REFERENCES Properties(Id),
    CONSTRAINT FK_Reservations_Users FOREIGN KEY (UserId) REFERENCES Users(Id)
    -- Note: Removed ON DELETE CASCADE on UserId to avoid multiple cascade paths, typical in SQL Server.
);

-- 5. Messages Table
CREATE TABLE Messages (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    SenderId INT NOT NULL,
    ReceiverId INT NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    IsRead BIT DEFAULT 0,
    PropertyId INT NULL, -- Context of the message (Optional)
    CreatedAt DATETIME DEFAULT GETDATE(),
    
    CONSTRAINT FK_Messages_Sender FOREIGN KEY (SenderId) REFERENCES Users(Id),
    CONSTRAINT FK_Messages_Receiver FOREIGN KEY (ReceiverId) REFERENCES Users(Id)
    -- Removed cascade delete on messages to avoid circular dependencies.
);

-- Indexes for performance
CREATE INDEX IX_Properties_Location ON Properties(Location);
CREATE INDEX IX_Properties_PropertyType ON Properties(PropertyType);
CREATE INDEX IX_Reservations_UserId ON Reservations(UserId);
CREATE INDEX IX_Reservations_PropertyId ON Reservations(PropertyId);
CREATE INDEX IX_Messages_SenderReceiver ON Messages(SenderId, ReceiverId);
