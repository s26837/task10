#!/bin/bash
DB_NAME="YourDatabaseName"
SERVER="localhost,1433"
USER="sa"
PASS="VeryStrong!Passw0rd"

echo "Wiping and recreating Database: $DB_NAME..."

# Drop and Recreate DB (The -C flag handles the certificate trust)
sqlcmd -S $SERVER -U $USER -P "$PASS" -C -Q "
    IF EXISTS (SELECT name FROM sys.databases WHERE name = '$DB_NAME') 
    BEGIN
        ALTER DATABASE [$DB_NAME] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
        DROP DATABASE [$DB_NAME];
    END
    CREATE DATABASE [$DB_NAME];
"

echo "Creating Schema and Seeding Data..."
#creating stuff here
sqlcmd -S $SERVER -U $USER -P "$PASS" -C -d $DB_NAME -Q "
CREATE TABLE Patient (IdPatient INT PRIMARY KEY IDENTITY, FirstName NVARCHAR(100), LastName NVARCHAR(100), Birthdate DATE);
CREATE TABLE Doctor (IdDoctor INT PRIMARY KEY IDENTITY, Name NVARCHAR(100), Specialization NVARCHAR(100));
CREATE TABLE Medicament (IdMedicament INT PRIMARY KEY IDENTITY, Name NVARCHAR(100), Description NVARCHAR(200), Type NVARCHAR(50), Stock INT);
CREATE TABLE Prescription (IdPrescription INT PRIMARY KEY IDENTITY, Date DATETIME, DueDate DATETIME, IdPatient INT FOREIGN KEY REFERENCES Patient(IdPatient), IdDoctor INT FOREIGN KEY REFERENCES Doctor(IdDoctor), Status NVARCHAR(20));
CREATE TABLE Prescription_Medicament (IdMedicament INT FOREIGN KEY REFERENCES Medicament(IdMedicament), IdPrescription INT FOREIGN KEY REFERENCES Prescription(IdPrescription), Dose INT, Details NVARCHAR(200), PRIMARY KEY (IdMedicament, IdPrescription));

INSERT INTO Patient VALUES ('Robert', 'Anderson', '1984-05-20');
INSERT INTO Doctor VALUES ('John Smith', 'Cardiology');
INSERT INTO Medicament VALUES ('Lisinopril', 'Blood pressure', 'Antihypertensives', 300);
INSERT INTO Prescription VALUES ('2026-01-10', '2026-12-10', 1, 1, 'Active');
INSERT INTO Prescription_Medicament VALUES (1, 1, 30, 'Take with food');
"

echo "Ready! Run: dotnet run"   