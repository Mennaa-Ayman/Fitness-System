CREATE DATABASE FitnessCenterDB;
GO

USE FitnessCenterDB;
GO

-- 1. MEMBER Table
CREATE TABLE MEMBER (
    MemberID INT PRIMARY KEY,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    Gender CHAR(1),
    DateOfBirth DATE,
    Email VARCHAR(100) UNIQUE,
    JoinDate DATE,
    InvitationStatus VARCHAR(20) DEFAULT 'Pending',
    InvitationDiscount DECIMAL(3,2) DEFAULT 0.00,
    InvitationDate DATE,
    Street VARCHAR(100),
    City VARCHAR(50),
    State VARCHAR(50),
    ReferredBy INT,
    FOREIGN KEY (ReferredBy) REFERENCES MEMBER(MemberID)
);
GO

-- 2. MEMBER_PHONE Table (Multi-valued attribute)
CREATE TABLE MEMBER_PHONE (
    MemberID INT,
    PhoneNumber VARCHAR(20),
    PRIMARY KEY (MemberID, PhoneNumber),
    FOREIGN KEY (MemberID) REFERENCES MEMBER(MemberID) ON DELETE CASCADE
);
GO

-- 3. MEMBERSHIP_PLAN Table
CREATE TABLE MEMBERSHIP_PLAN (
    PlanID INT PRIMARY KEY,
    PlanName VARCHAR(50),
    DurationMonths INT,
    Price DECIMAL(10,2),
    SessionLimit INT
);
GO

-- 4. MEMBERSHIP Table
CREATE TABLE MEMBERSHIP (
    MembershipID INT PRIMARY KEY,
    MemberID INT,
    PlanID INT,
    StartDate DATE,
    EndDate DATE,
    PaymentStatus VARCHAR(20) DEFAULT 'Pending', 
    Status VARCHAR(20) DEFAULT 'Active',  
    PaymentID INT,
    Amount DECIMAL(10,2),
    PaymentDate DATE,
    Method VARCHAR(20),
    FOREIGN KEY (MemberID) REFERENCES MEMBER(MemberID),
    FOREIGN KEY (PlanID) REFERENCES MEMBERSHIP_PLAN(PlanID)
);
GO

-- 5. TRAINER Table
CREATE TABLE TRAINER (
    TrainerID INT PRIMARY KEY,
    FirstName VARCHAR(50),
    LastName VARCHAR(50),
    Email VARCHAR(100),
    HireDate DATE,
    StartDate DATE,
    PerformanceRating INT,
    Salary DECIMAL(8,2),
    Specialization VARCHAR(50),
    InstructorID INT,
    FOREIGN KEY (InstructorID) REFERENCES TRAINER(TrainerID)
);
GO

-- 6. TRAINER_PHONE Table
CREATE TABLE TRAINER_PHONE (
    TrainerID INT,
    PhoneNumber VARCHAR(20),
    PRIMARY KEY (TrainerID, PhoneNumber),
    FOREIGN KEY (TrainerID) REFERENCES TRAINER(TrainerID) ON DELETE CASCADE
);
GO

-- 7. CLASS Table
CREATE TABLE CLASS (
    ClassID INT PRIMARY KEY,
    ClassName VARCHAR(50),
    Category VARCHAR(20),
    Duration INT,
    MaxCapacity INT
);
GO

-- 8. SESSION Table
CREATE TABLE SESSION (
    SessionID INT PRIMARY KEY,
    ClassID INT,
    DayOfWeek VARCHAR(15),
    Time TIME,
    Room VARCHAR(50),
    FOREIGN KEY (ClassID) REFERENCES CLASS(ClassID)
);
GO

-- 9. SESSION_CONDUCTS Table (M:N relationship)
CREATE TABLE SESSION_CONDUCTS (
    SessionID INT,
    TrainerID INT,
    PRIMARY KEY (SessionID, TrainerID),
    FOREIGN KEY (SessionID) REFERENCES SESSION(SessionID) ON DELETE CASCADE,
    FOREIGN KEY (TrainerID) REFERENCES TRAINER(TrainerID) ON DELETE CASCADE
);
GO

-- 10. BOOKING Table
CREATE TABLE SESSION_BOOKING (
    MemberID INT,
    SessionID INT,
    BookingDate DATE,
    Status VARCHAR(20) DEFAULT 'Confirmed',
    PRIMARY KEY (MemberID, SessionID),
    FOREIGN KEY (MemberID) REFERENCES MEMBER(MemberID),
    FOREIGN KEY (SessionID) REFERENCES SESSION(SessionID)
);
GO

-- 11. EMERGENCY_CONTACT Table (Weak Entity)
CREATE TABLE EMERGENCY_CONTACT (
    MemberID INT,
    ContactNum INT,
    FullName VARCHAR(100),
    Relationship VARCHAR(50),
    PhoneNum VARCHAR(20),
    PRIMARY KEY (MemberID, ContactNum),
    FOREIGN KEY (MemberID) REFERENCES MEMBER(MemberID) ON DELETE CASCADE
);
GO