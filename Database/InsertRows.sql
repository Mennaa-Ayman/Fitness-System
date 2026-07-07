-- ============================================
-- INSERT SAMPLE DATA (3+ rows per table)
-- ============================================

USE FitnessCenterDB;
GO

-- ============================================
-- 1. MEMBER Table (4 rows)
-- ============================================
INSERT INTO MEMBER (MemberID, FirstName, LastName, Gender, DateOfBirth, Email, JoinDate, InvitationStatus, InvitationDiscount, InvitationDate, Street, City, State, ReferredBy)
VALUES
(1, 'Ahmed', 'Ali', 'M', '1990-05-15', 'ahmed.ali@email.com', '2024-01-10', 'Accepted', 0.15, '2024-01-05', '123 Main Street', 'Cairo', 'Cairo', NULL),
(2, 'Sara', 'Hassan', 'F', '1985-08-22', 'sara.hassan@email.com', '2024-02-01', 'Pending', 0.00, NULL, '45 Nile Street', 'Giza', 'Giza', 1),
(3, 'Omar', 'Khaled', 'M', '1995-11-30', 'omar.khaled@email.com', '2024-03-15', 'Expired', 0.00, '2024-02-01', '78 Garden Street', 'Alexandria', 'Alexandria', 1),
(4, 'Laila', 'Mohamed', 'F', '2000-01-12', 'laila.mohamed@email.com', '2024-04-20', 'Accepted', 0.10, '2024-04-15', '12 Beach Road', 'Alexandria', 'Alexandria', 2),
(5, 'Youssef', 'Ibrahim', 'M', '1988-03-25', 'youssef.ibrahim@email.com', '2024-05-01', 'Pending', 0.00, NULL, '89 Palm Street', 'Cairo', 'Cairo', NULL);
GO

-- ============================================
-- 2. MEMBER_PHONE Table (5+ rows)
-- ============================================
INSERT INTO MEMBER_PHONE (MemberID, PhoneNumber)
VALUES
(1, '+201001234567'),
(1, '+201123456789'),
(2, '+201007654321'),
(3, '+201234567890'),
(4, '+201009876543'),
(5, '+201055566677');
GO

-- ============================================
-- 3. MEMBERSHIP_PLAN Table (3 rows)
-- ============================================
INSERT INTO MEMBERSHIP_PLAN (PlanID, PlanName, DurationMonths, Price, SessionLimit)
VALUES
(1, 'Basic', 1, 50.00, 4),
(2, 'Premium', 3, 140.00, 12),
(3, 'VIP', 6, 270.00, 30),
(4, 'Student', 1, 35.00, 4),
(5, 'Family', 12, 500.00, 50);
GO

-- ============================================
-- 4. MEMBERSHIP Table (5 rows)
-- ============================================
INSERT INTO MEMBERSHIP (MembershipID, MemberID, PlanID, StartDate, EndDate, PaymentStatus, Status, PaymentID, Amount, PaymentDate, Method)
VALUES
(1, 1, 2, '2024-01-10', '2024-04-10', 'Paid', 'Active', 101, 50.00, '2024-01-10', 'Card'),
(2, 2, 3, '2024-02-01', '2024-08-01', 'Paid', 'Active', 102, 140.00, '2024-02-01', 'Cash'),
(3, 3, 1, '2024-03-15', '2024-04-15', 'Pending', 'Expired', NULL, NULL, NULL, NULL),
(4, 4, 2, '2024-04-20', '2024-07-20', 'Paid', 'Active', 103, 50.00, '2024-04-20', 'Card'),
(5, 5, 4, '2024-05-01', '2024-06-01', 'Paid', 'Active', 104, 35.00, '2024-05-01', 'Card'),
(6, 2, 5, '2024-02-01', '2025-02-01', 'Paid', 'Active', 105, 500.00, '2024-02-01', 'Card');
GO

-- ============================================
-- 5. TRAINER Table (4 rows)
-- ============================================
INSERT INTO TRAINER (TrainerID, FirstName, LastName, Email, HireDate, StartDate, PerformanceRating, Salary, Specialization, InstructorID)
VALUES
(1, 'Mohamed', 'Ibrahim', 'mohamed.ibrahim@fitness.com', '2022-01-15', '2022-01-15', 5, 5000.00, 'Yoga', NULL),
(2, 'Nadia', 'Samy', 'nadia.samy@fitness.com', '2022-06-20', '2022-06-20', 4, 4500.00, 'Zumba', 1),
(3, 'Khaled', 'Ahmed', 'khaled.ahmed@fitness.com', '2023-03-10', '2023-03-10', 4, 4200.00, 'Pilates', 1),
(4, 'Mona', 'Tarek', 'mona.tarek@fitness.com', '2023-08-01', '2023-09-01', 3, 3800.00, 'HIIT', NULL),
(5, 'Ahmed', 'Mahmoud', 'ahmed.mahmoud@fitness.com', '2024-01-10', '2024-01-10', 4, 4000.00, 'Strength Training', 2);
GO

-- ============================================
-- 6. TRAINER_PHONE Table (5 rows)
-- ============================================
INSERT INTO TRAINER_PHONE (TrainerID, PhoneNumber)
VALUES
(1, '+201011223344'),
(1, '+201588899900'),
(2, '+201015556677'),
(3, '+201019998800'),
(4, '+201033344455'),
(5, '+201044455566');
GO

-- ============================================
-- 7. CLASS Table (4 rows)
-- ============================================
INSERT INTO CLASS (ClassID, ClassName, Category, Duration, MaxCapacity)
VALUES
(1, 'Yoga', 'Flexibility', 60, 15),
(2, 'Zumba', 'Cardio', 45, 20),
(3, 'Pilates', 'Strength', 50, 12),
(4, 'HIIT', 'Cardio', 30, 10),
(5, 'Strength Training', 'Strength', 60, 8);
GO

-- ============================================
-- 8. SESSION Table (6 rows)
-- ============================================
INSERT INTO SESSION (SessionID, ClassID, DayOfWeek, Time, Room)
VALUES
(1, 1, 'Monday', '09:00:00', 'Studio A'),
(2, 1, 'Wednesday', '18:00:00', 'Studio A'),
(3, 2, 'Tuesday', '10:00:00', 'Studio B'),
(4, 2, 'Thursday', '17:30:00', 'Studio B'),
(5, 3, 'Saturday', '11:00:00', 'Studio A'),
(6, 4, 'Monday', '18:30:00', 'Studio C'),
(7, 5, 'Friday', '16:00:00', 'Fitness Floor');
GO

-- ============================================
-- 9. SESSION_CONDUCTS Table (7 rows - M:N relationship)
-- ============================================
INSERT INTO SESSION_CONDUCTS (SessionID, TrainerID)
VALUES
(1, 1),  -- Monday Yoga taught by Mohamed
(2, 1),  -- Wednesday Yoga taught by Mohamed
(3, 2),  -- Tuesday Zumba taught by Nadia
(4, 2),  -- Thursday Zumba taught by Nadia
(5, 3),  -- Saturday Pilates taught by Khaled
(6, 4),  -- Monday HIIT taught by Mona
(7, 5);  -- Friday Strength Training taught by Ahmed
GO

-- ============================================
-- 10. SESSION_BOOKING Table (7 rows)
-- ============================================
INSERT INTO SESSION_BOOKING (MemberID, SessionID, BookingDate, Status)
VALUES
(1, 1, '2024-01-15', 'Confirmed'),
(1, 3, '2024-01-20', 'Attended'),
(2, 1, '2024-02-05', 'Confirmed'),
(2, 5, '2024-02-10', 'Confirmed'),
(3, 2, '2024-03-20', 'Cancelled'),
(4, 3, '2024-04-21', 'Confirmed'),
(5, 6, '2024-05-02', 'Confirmed'),
(1, 7, '2024-05-03', 'Confirmed'),
(2, 7, '2024-05-03', 'Confirmed');
GO

-- ============================================
-- 11. EMERGENCY_CONTACT Table (5 rows)
-- ============================================
INSERT INTO EMERGENCY_CONTACT (MemberID, ContactNum, FullName, Relationship, PhoneNum)
VALUES
(1, 1, 'Mona Ali', 'Spouse', '+201005556677'),
(1, 2, 'Hassan Ali', 'Brother', '+201058889900'),
(2, 1, 'Ahmed Hassan', 'Spouse', '+201003334455'),
(3, 1, 'Nadia Khaled', 'Mother', '+201007778899'),
(4, 1, 'Tamer Mohamed', 'Father', '+201006667788'),
(5, 1, 'Sara Ibrahim', 'Sister', '+201099988877');
GO
