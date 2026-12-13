-- ============================================================================
-- Project: GovBalance Database System
-- Course:  Database 1 (ACU Software Engineering Department)
-- Team:    Yousef Mohamed, Philopateer Waheed, Kerolos Nady, Shrouk Khalaf, Noran Ahmed
-- Supervised by: Dr. Ahmed Abd ElNaser & Eng. Monica ElKess
-- Schema:  18 Fully-Normalized Tables (3NF & 4NF)
-- Compatible with: MySQL 8.0+, PostgreSQL, MS SQL Server
-- ============================================================================

DROP DATABASE IF EXISTS GovBalance;
CREATE DATABASE GovBalance;
USE GovBalance;

-- ============================================================================
-- 1. GEOGRAPHIC & ADMINISTRATIVE SUBSYSTEM
-- ============================================================================

-- Table 1: Governorate
CREATE TABLE Governorate (
    G_id INT PRIMARY KEY,
    G_Name VARCHAR(100) NOT NULL UNIQUE
);

-- Table 2: Governorate_Population (Weak Entity / Temporal Census Fact)
CREATE TABLE Governorate_Population (
    G_id INT NOT NULL,
    Population_Year INT NOT NULL,
    Population_Count INT NOT NULL CHECK (Population_Count >= 0),
    PRIMARY KEY (G_id, Population_Year),
    FOREIGN KEY (G_id) REFERENCES Governorate(G_id) ON DELETE CASCADE ON UPDATE CASCADE
);

-- Table 3: Area
CREATE TABLE Area (
    Area_ID INT PRIMARY KEY,
    A_Name VARCHAR(100) NOT NULL,
    G_id INT NOT NULL,
    FOREIGN KEY (G_id) REFERENCES Governorate(G_id) ON DELETE CASCADE ON UPDATE CASCADE
);

-- ============================================================================
-- 2. INSTITUTIONS & SERVICES REGISTRY
-- ============================================================================

-- Table 4: Institution_Type (Lookup)
CREATE TABLE Institution_Type (
    Ins_T_ID INT PRIMARY KEY,
    Ins_T_Name VARCHAR(100) NOT NULL UNIQUE
);

-- Table 5: Institution (Core Registry)
CREATE TABLE Institution (
    Ins_ID INT PRIMARY KEY,
    Ins_Name VARCHAR(150) NOT NULL,
    Address VARCHAR(255) NOT NULL,
    Establishment_Date DATE NOT NULL,
    Area_ID INT NOT NULL,
    InstitutionTypeID INT NOT NULL,
    FOREIGN KEY (Area_ID) REFERENCES Area(Area_ID) ON DELETE RESTRICT ON UPDATE CASCADE,
    FOREIGN KEY (InstitutionTypeID) REFERENCES Institution_Type(Ins_T_ID) ON DELETE RESTRICT ON UPDATE CASCADE
);

-- Table 6: Service_Type (Service Catalog)
CREATE TABLE Service_Type (
    Service_Type_ID INT PRIMARY KEY,
    Service_Name VARCHAR(100) NOT NULL,
    Service_Category VARCHAR(50) NOT NULL,
    Description TEXT
);

-- Table 7: Institution_service (Associative Table for M:N Relationship)
CREATE TABLE Institution_service (
    Ins_S_ID INT PRIMARY KEY,
    Ins_ID INT NOT NULL,
    ServiceTypeID INT NOT NULL,
    UNIQUE (Ins_ID, ServiceTypeID),
    FOREIGN KEY (Ins_ID) REFERENCES Institution(Ins_ID) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (ServiceTypeID) REFERENCES Service_Type(Service_Type_ID) ON DELETE RESTRICT ON UPDATE CASCADE
);

-- ============================================================================
-- 3. EDUCATION SUBSYSTEM
-- ============================================================================

-- Table 8: Student
CREATE TABLE Student (
    Student_ID INT PRIMARY KEY,
    Student_Code VARCHAR(50) NOT NULL UNIQUE,
    Student_Name VARCHAR(150) NOT NULL,
    Ins_ID INT NOT NULL,
    FOREIGN KEY (Ins_ID) REFERENCES Institution(Ins_ID) ON DELETE CASCADE ON UPDATE CASCADE
);

-- Table 9: Academic_Year (Calendar Period)
CREATE TABLE Academic_Year (
    A_Year_ID INT PRIMARY KEY,
    Year_Name VARCHAR(50) NOT NULL UNIQUE,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    CHECK (EndDate > StartDate)
);

-- Table 10: Student_Result (Academic Performance Fact Table)
CREATE TABLE Student_Result (
    S_R_ID INT PRIMARY KEY,
    Total_Score DECIMAL(5,2) NOT NULL CHECK (Total_Score BETWEEN 0 AND 100),
    ResultStatus VARCHAR(20) NOT NULL CHECK (ResultStatus IN ('Pass', 'Fail')),
    Student_ID INT NOT NULL,
    Academic_Year_ID INT NOT NULL,
    UNIQUE (Student_ID, Academic_Year_ID),
    FOREIGN KEY (Student_ID) REFERENCES Student(Student_ID) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (Academic_Year_ID) REFERENCES Academic_Year(A_Year_ID) ON DELETE RESTRICT ON UPDATE CASCADE
);

-- ============================================================================
-- 4. HEALTHCARE & CLINICAL OPERATIONS SUBSYSTEM
-- ============================================================================

-- Table 11: Surgery_Type (Lookup)
CREATE TABLE Surgery_Type (
    SurgeryTypeID INT PRIMARY KEY,
    SurgeryTypeName VARCHAR(100) NOT NULL UNIQUE
);

-- Table 12: Surgery_Outcome (Lookup)
CREATE TABLE Surgery_Outcome (
    OutcomeID INT PRIMARY KEY,
    OutcomeName VARCHAR(50) NOT NULL UNIQUE,
    Description VARCHAR(255)
);

-- Table 13: Surgery (Clinical Log Table)
CREATE TABLE Surgery (
    SurgeryID INT PRIMARY KEY,
    SurgeryDate DATE NOT NULL,
    Ins_S_ID INT NOT NULL,
    SurgeryTypeID INT NOT NULL,
    OutcomeID INT NOT NULL,
    FOREIGN KEY (Ins_S_ID) REFERENCES Institution_service(Ins_S_ID) ON DELETE RESTRICT ON UPDATE CASCADE,
    FOREIGN KEY (SurgeryTypeID) REFERENCES Surgery_Type(SurgeryTypeID) ON DELETE RESTRICT ON UPDATE CASCADE,
    FOREIGN KEY (OutcomeID) REFERENCES Surgery_Outcome(OutcomeID) ON DELETE RESTRICT ON UPDATE CASCADE
);

-- ============================================================================
-- 5. PUBLIC SAFETY & EMERGENCY OPERATIONS SUBSYSTEM
-- ============================================================================

-- Table 14: Police_Report (Incident Log)
CREATE TABLE Police_Report (
    PoliceReport_ID INT PRIMARY KEY,
    ReportDate DATE NOT NULL,
    ReportCategory VARCHAR(100) NOT NULL,
    ReportStatus VARCHAR(50) NOT NULL CHECK (ReportStatus IN ('Resolved', 'Under Investigation', 'Closed')),
    Ins_S_ID INT NOT NULL,
    FOREIGN KEY (Ins_S_ID) REFERENCES Institution_service(Ins_S_ID) ON DELETE RESTRICT ON UPDATE CASCADE
);

-- Table 15: Ambulance_Incident (Emergency Dispatch Log)
CREATE TABLE Ambulance_Incident (
    Incident_ID INT PRIMARY KEY,
    IncidentDate DATE NOT NULL,
    IncidentType VARCHAR(100) NOT NULL,
    ResponseTime_Minutes DECIMAL(5,2) NOT NULL CHECK (ResponseTime_Minutes >= 0),
    IncidentStatus VARCHAR(50) NOT NULL CHECK (IncidentStatus IN ('Completed', 'Transferred', 'Cancelled')),
    Ins_S_ID INT NOT NULL,
    FOREIGN KEY (Ins_S_ID) REFERENCES Institution_service(Ins_S_ID) ON DELETE RESTRICT ON UPDATE CASCADE
);

-- ============================================================================
-- 6. PERFORMANCE METRICS & STATISTICAL ANALYTICS
-- ============================================================================

-- Table 16: Performance_Metric (KPI Catalog)
CREATE TABLE Performance_Metric (
    Metric_ID INT PRIMARY KEY,
    Metric_Name VARCHAR(100) NOT NULL UNIQUE,
    Performance VARCHAR(100),
    UnitOfMeasure VARCHAR(50) NOT NULL
);

-- Table 17: Reporting_Period (Temporal Dimension)
CREATE TABLE Reporting_Period (
    Period_ID INT PRIMARY KEY,
    Period_Name VARCHAR(100) NOT NULL,
    Start_Date DATE NOT NULL,
    End_Date DATE NOT NULL,
    CHECK (End_Date >= Start_Date)
);

-- Table 18: Statistical_Record (Macro Analytical Fact Table)
CREATE TABLE Statistical_Record (
    Record_ID INT PRIMARY KEY,
    Metric_Value DECIMAL(12,2) NOT NULL,
    Ins_S_ID INT NOT NULL,
    Metric_ID INT NOT NULL,
    Period_id INT NOT NULL,
    UNIQUE (Ins_S_ID, Metric_ID, Period_id),
    FOREIGN KEY (Ins_S_ID) REFERENCES Institution_service(Ins_S_ID) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (Metric_ID) REFERENCES Performance_Metric(Metric_ID) ON DELETE RESTRICT ON UPDATE CASCADE,
    FOREIGN KEY (Period_id) REFERENCES Reporting_Period(Period_ID) ON DELETE RESTRICT ON UPDATE CASCADE
);

-- ============================================================================
-- SAMPLE DATA INSERTION (FOR TESTING & DEMO)
-- ============================================================================

-- Governorates
INSERT INTO Governorate (G_id, G_Name) VALUES
(1, 'Cairo'),
(2, 'Giza'),
(3, 'Alexandria');

-- Governorate Population
INSERT INTO Governorate_Population (G_id, Population_Year, Population_Count) VALUES
(1, 2024, 10200000),
(1, 2025, 10450000),
(2, 2024, 9100000),
(2, 2025, 9300000),
(3, 2024, 5300000),
(3, 2025, 5450000);

-- Areas
INSERT INTO Area (Area_ID, A_Name, G_id) VALUES
(101, 'Nasr City', 1),
(102, 'Maadi', 1),
(103, 'Dokki', 2),
(104, '6th of October', 2),
(105, 'Sidi Gaber', 3);

-- Institution Types
INSERT INTO Institution_Type (Ins_T_ID, Ins_T_Name) VALUES
(1, 'Public General Hospital'),
(2, 'Secondary School'),
(3, 'Police Station'),
(4, 'Ambulance Central Dispatch');

-- Institutions
INSERT INTO Institution (Ins_ID, Ins_Name, Address, Establishment_Date, Area_ID, InstitutionTypeID) VALUES
(1001, 'Cairo Central General Hospital', 'Abbasseya Sq, Nasr City', '1985-05-12', 101, 1),
(1002, 'October Specialized Hospital', 'Central Axis, 6th of October', '2005-11-20', 104, 1),
(1003, 'Nasr City Secondary School', 'Makram Ebeid, Nasr City', '1992-09-15', 101, 2),
(1004, 'Giza Advanced High School', 'Tahrir St, Dokki', '1988-08-01', 103, 2),
(1005, 'Maadi Police Station', 'Street 9, Maadi', '1975-03-10', 102, 3),
(1006, 'Dokki Ambulance Central Unit', 'Dokki Sq, Giza', '2010-06-18', 103, 4);

-- Service Types
INSERT INTO Service_Type (Service_Type_ID, Service_Name, Service_Category, Description) VALUES
(10, 'General & Emergency Surgery', 'Health', 'Inpatient and acute surgical procedures'),
(20, 'STEM Secondary Education', 'Education', 'Secondary stage high school curriculum'),
(30, 'Public Safety & Patrol Dispatch', 'Emergency', 'Civilian reports, crime investigation'),
(40, 'Rapid Ambulance Dispatch', 'Emergency', 'Critical trauma and emergency patient transit');

-- Institution_service (M:N Link)
INSERT INTO Institution_service (Ins_S_ID, Ins_ID, ServiceTypeID) VALUES
(501, 1001, 10),
(502, 1002, 10),
(503, 1003, 20),
(504, 1004, 20),
(505, 1005, 30),
(506, 1006, 40);

-- Students
INSERT INTO Student (Student_ID, Student_Code, Student_Name, Ins_ID) VALUES
(1, 'STU-CAI-001', 'Omar Khaled Mostafa', 1003),
(2, 'STU-CAI-002', 'Nourhan Tarek Ali', 1003),
(3, 'STU-GIZ-001', 'Youssef Ahmed Ibrahim', 1004),
(4, 'STU-GIZ-002', 'Salma Mohamed Hassan', 1004);

-- Academic Years
INSERT INTO Academic_Year (A_Year_ID, Year_Name, StartDate, EndDate) VALUES
(1, '2023/2024', '2023-09-15', '2024-06-30'),
(2, '2024/2025', '2024-09-15', '2025-06-30');

-- Student Results
INSERT INTO Student_Result (S_R_ID, Total_Score, ResultStatus, Student_ID, Academic_Year_ID) VALUES
(101, 92.50, 'Pass', 1, 1),
(102, 88.00, 'Pass', 2, 1),
(103, 91.20, 'Pass', 3, 1),
(104, 48.00, 'Fail', 4, 1);

-- Surgery Types
INSERT INTO Surgery_Type (SurgeryTypeID, SurgeryTypeName) VALUES
(1, 'Cardiovascular Bypass'),
(2, 'Orthopedic Joint Replacement'),
(3, 'Emergency Appendectomy');

-- Surgery Outcomes
INSERT INTO Surgery_Outcome (OutcomeID, OutcomeName, Description) VALUES
(1, 'Successful', 'Patient recovered without complications'),
(2, 'Unsuccessful', 'Post-operative severe complication or failure'),
(3, 'Under Follow-up', 'Patient currently in ICU recovery');

-- Surgeries Log
INSERT INTO Surgery (SurgeryID, SurgeryDate, Ins_S_ID, SurgeryTypeID, OutcomeID) VALUES
(201, '2024-01-15', 501, 1, 1),
(202, '2024-01-18', 501, 2, 1),
(203, '2024-02-05', 502, 3, 1),
(204, '2024-02-12', 502, 1, 2);

-- Police Reports
INSERT INTO Police_Report (PoliceReport_ID, ReportDate, ReportCategory, ReportStatus, Ins_S_ID) VALUES
(301, '2024-03-01', 'Commercial Theft', 'Resolved', 505),
(302, '2024-03-05', 'Traffic Violation Dispute', 'Closed', 505),
(303, '2024-03-10', 'Public Property Damage', 'Under Investigation', 505);

-- Ambulance Incidents
INSERT INTO Ambulance_Incident (Incident_ID, IncidentDate, IncidentType, ResponseTime_Minutes, IncidentStatus, Ins_S_ID) VALUES
(401, '2024-03-02', 'Severe Cardiac Emergency', 8.50, 'Completed', 506),
(402, '2024-03-04', 'Multi-Vehicle Highway Collision', 11.20, 'Completed', 506),
(403, '2024-03-08', 'Domestic Respiratory Distress', 14.00, 'Completed', 506);

-- Performance Metrics
INSERT INTO Performance_Metric (Metric_ID, Metric_Name, Performance, UnitOfMeasure) VALUES
(1, 'Surgical Success Rate', 'Healthcare Clinical Quality', '%'),
(2, 'Student Pass Rate', 'Educational Attainment', '%'),
(3, 'Police Resolution Rate', 'Public Safety Effectiveness', '%'),
(4, 'Average Ambulance Response Time', 'Emergency Speed', 'mins');

-- Reporting Periods
INSERT INTO Reporting_Period (Period_ID, Period_Name, Start_Date, End_Date) VALUES
(1, 'Q1 2024', '2024-01-01', '2024-03-31'),
(2, 'Annual 2024', '2024-01-01', '2024-12-31');

-- Statistical Records (Fact Table)
INSERT INTO Statistical_Record (Record_ID, Metric_Value, Ins_S_ID, Metric_ID, Period_id) VALUES
(1001, 92.00, 501, 1, 1),
(1002, 88.00, 503, 2, 1),
(1003, 74.00, 505, 3, 1),
(1004, 9.20,  506, 4, 1);

-- ============================================================================
-- ADVANCED ANALYTICAL QUERIES (AS PRESENTED IN SLIDE 8)
-- ============================================================================

-- Query 1: Surgical Success Rate per Hospital & Governorate
SELECT 
    g.G_Name AS Governorate,
    inst.Ins_Name AS Hospital_Name,
    COUNT(s.SurgeryID) AS Total_Surgeries,
    SUM(CASE WHEN so.OutcomeName = 'Successful' THEN 1 ELSE 0 END) AS Successful_Count,
    ROUND(100.0 * SUM(CASE WHEN so.OutcomeName = 'Successful' THEN 1 ELSE 0 END) / COUNT(s.SurgeryID), 2) AS Success_Rate_Percentage
FROM Surgery s
JOIN Institution_service ins_s ON s.Ins_S_ID = ins_s.Ins_S_ID
JOIN Institution inst ON ins_s.Ins_ID = inst.Ins_ID
JOIN Area a ON inst.Area_ID = a.Area_ID
JOIN Governorate g ON a.G_id = g.G_id
JOIN Surgery_Outcome so ON s.OutcomeID = so.OutcomeID
GROUP BY g.G_Name, inst.Ins_Name;

-- Query 2: Academic Performance (Student Pass Rate per School)
SELECT 
    g.G_Name AS Governorate,
    inst.Ins_Name AS School_Name,
    ay.Year_Name AS Academic_Year,
    COUNT(sr.S_R_ID) AS Total_Students,
    ROUND(AVG(sr.Total_Score), 2) AS Average_Score,
    ROUND(100.0 * SUM(CASE WHEN sr.ResultStatus = 'Pass' THEN 1 ELSE 0 END) / COUNT(sr.S_R_ID), 2) AS Pass_Rate_Percentage
FROM Student_Result sr
JOIN Student stu ON sr.Student_ID = stu.Student_ID
JOIN Institution inst ON stu.Ins_ID = inst.Ins_ID
JOIN Area a ON inst.Area_ID = a.Area_ID
JOIN Governorate g ON a.G_id = g.G_id
JOIN Academic_Year ay ON sr.Academic_Year_ID = ay.A_Year_ID
GROUP BY g.G_Name, inst.Ins_Name, ay.Year_Name;

-- Query 3: Emergency Dispatch Response Times by Unit & Governorate
SELECT 
    g.G_Name AS Governorate,
    inst.Ins_Name AS Dispatch_Center,
    COUNT(amb.Incident_ID) AS Total_Emergency_Calls,
    ROUND(AVG(amb.ResponseTime_Minutes), 2) AS Avg_Response_Time_Mins,
    MIN(amb.ResponseTime_Minutes) AS Fastest_Response_Mins,
    MAX(amb.ResponseTime_Minutes) AS Slowest_Response_Mins
FROM Ambulance_Incident amb
JOIN Institution_service ins_s ON amb.Ins_S_ID = ins_s.Ins_S_ID
JOIN Institution inst ON ins_s.Ins_ID = inst.Ins_ID
JOIN Area a ON inst.Area_ID = a.Area_ID
JOIN Governorate g ON a.G_id = g.G_id
GROUP BY g.G_Name, inst.Ins_Name;

-- Query 4: Public Safety Resolution Rate by Police Station
SELECT 
    g.G_Name AS Governorate,
    inst.Ins_Name AS Police_Station,
    COUNT(pr.PoliceReport_ID) AS Total_Reports,
    SUM(CASE WHEN pr.ReportStatus = 'Resolved' THEN 1 ELSE 0 END) AS Resolved_Cases,
    ROUND(100.0 * SUM(CASE WHEN pr.ReportStatus = 'Resolved' THEN 1 ELSE 0 END) / COUNT(pr.PoliceReport_ID), 2) AS Resolution_Rate_Percentage
FROM Police_Report pr
JOIN Institution_service ins_s ON pr.Ins_S_ID = ins_s.Ins_S_ID
JOIN Institution inst ON ins_s.Ins_ID = inst.Ins_ID
JOIN Area a ON inst.Area_ID = a.Area_ID
JOIN Governorate g ON a.G_id = g.G_id
GROUP BY g.G_Name, inst.Ins_Name;

-- Query 5: Institutional Density per 100,000 Residents (Spatial Disparity KPI)
SELECT 
    g.G_Name AS Governorate,
    gp.Population_Count AS Latest_Population,
    COUNT(DISTINCT inst.Ins_ID) AS Total_Institutions,
    ROUND((COUNT(DISTINCT inst.Ins_ID) * 100000.0) / gp.Population_Count, 2) AS Institutions_Per_100k
FROM Governorate g
JOIN Governorate_Population gp ON g.G_id = gp.G_id AND gp.Population_Year = 2025
LEFT JOIN Area a ON g.G_id = a.G_id
LEFT JOIN Institution inst ON a.Area_ID = inst.Area_ID
GROUP BY g.G_Name, gp.Population_Count;
