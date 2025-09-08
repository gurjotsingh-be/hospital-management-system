CREATE DATABASE IF NOT EXISTS HospitalManagementSystem;
USE HospitalManagementSystem;

CREATE TABLE Patients (
    PatientId INT PRIMARY KEY AUTO_INCREMENT,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Gender ENUM('Male', 'Female', 'Other') NOT NULL,
    PhoneNumber VARCHAR(15),
    Email VARCHAR(100),
    Address TEXT,
    EmergencyContact VARCHAR(100),
    BloodType VARCHAR(5),
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

CREATE TABLE Doctors (
    DoctorId INT PRIMARY KEY AUTO_INCREMENT,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    Specialization VARCHAR(100) NOT NULL,
    PhoneNumber VARCHAR(15),
    Email VARCHAR(100),
    LicenseNumber VARCHAR(50) UNIQUE NOT NULL,
    Department VARCHAR(100),
    ExperienceYears INT,
    ConsultationFee DECIMAL(10,2),
    IsAvailable BOOLEAN DEFAULT TRUE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

CREATE TABLE Appointments (
    AppointmentId INT PRIMARY KEY AUTO_INCREMENT,
    PatientId INT NOT NULL,
    DoctorId INT NOT NULL,
    AppointmentDate DATE NOT NULL,
    AppointmentTime TIME NOT NULL,
    Status ENUM('Scheduled', 'Completed', 'Cancelled', 'No-Show') DEFAULT 'Scheduled',
    Reason TEXT,
    Notes TEXT,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (PatientId) REFERENCES Patients(PatientId) ON DELETE CASCADE,
    FOREIGN KEY (DoctorId) REFERENCES Doctors(DoctorId) ON DELETE CASCADE
);

CREATE TABLE MedicalRecords (
    RecordId INT PRIMARY KEY AUTO_INCREMENT,
    PatientId INT NOT NULL,
    DoctorId INT NOT NULL,
    AppointmentId INT,
    Diagnosis TEXT,
    Symptoms TEXT,
    Treatment TEXT,
    Prescription TEXT,
    RecordDate DATE NOT NULL,
    FollowUpDate DATE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (PatientId) REFERENCES Patients(PatientId) ON DELETE CASCADE,
    FOREIGN KEY (DoctorId) REFERENCES Doctors(DoctorId) ON DELETE CASCADE,
    FOREIGN KEY (AppointmentId) REFERENCES Appointments(AppointmentId) ON DELETE SET NULL
);

CREATE TABLE Staff (
    StaffId INT PRIMARY KEY AUTO_INCREMENT,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    Position VARCHAR(100) NOT NULL,
    Department VARCHAR(100),
    PhoneNumber VARCHAR(15),
    Email VARCHAR(100),
    Salary DECIMAL(10,2),
    HireDate DATE,
    IsActive BOOLEAN DEFAULT TRUE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

CREATE TABLE Rooms (
    RoomId INT PRIMARY KEY AUTO_INCREMENT,
    RoomNumber VARCHAR(10) UNIQUE NOT NULL,
    RoomType ENUM('General', 'Private', 'ICU', 'Emergency', 'Operating') NOT NULL,
    Capacity INT DEFAULT 1,
    IsOccupied BOOLEAN DEFAULT FALSE,
    DailyRate DECIMAL(10,2),
    Equipment TEXT,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

CREATE TABLE Admissions (
    AdmissionId INT PRIMARY KEY AUTO_INCREMENT,
    PatientId INT NOT NULL,
    RoomId INT NOT NULL,
    DoctorId INT NOT NULL,
    AdmissionDate DATETIME NOT NULL,
    DischargeDate DATETIME,
    Reason TEXT,
    Status ENUM('Admitted', 'Discharged', 'Transferred') DEFAULT 'Admitted',
    TotalCost DECIMAL(10,2),
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (PatientId) REFERENCES Patients(PatientId) ON DELETE CASCADE,
    FOREIGN KEY (RoomId) REFERENCES Rooms(RoomId) ON DELETE RESTRICT,
    FOREIGN KEY (DoctorId) REFERENCES Doctors(DoctorId) ON DELETE RESTRICT
);

CREATE TABLE Bills (
    BillId INT PRIMARY KEY AUTO_INCREMENT,
    PatientId INT NOT NULL,
    AdmissionId INT,
    AppointmentId INT,
    TotalAmount DECIMAL(10,2) NOT NULL,
    PaidAmount DECIMAL(10,2) DEFAULT 0,
    PaymentStatus ENUM('Pending', 'Partial', 'Paid', 'Overdue') DEFAULT 'Pending',
    BillDate DATE NOT NULL,
    DueDate DATE NOT NULL,
    Description TEXT,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (PatientId) REFERENCES Patients(PatientId) ON DELETE CASCADE,
    FOREIGN KEY (AdmissionId) REFERENCES Admissions(AdmissionId) ON DELETE SET NULL,
    FOREIGN KEY (AppointmentId) REFERENCES Appointments(AppointmentId) ON DELETE SET NULL
);

INSERT INTO Doctors (FirstName, LastName, Specialization, PhoneNumber, Email, LicenseNumber, Department, ExperienceYears, ConsultationFee) VALUES
('Dr. John', 'Smith', 'Cardiology', '123-456-7890', 'john.smith@hospital.com', 'LIC001', 'Cardiology', 15, 200.00),
('Dr. Sarah', 'Johnson', 'Neurology', '123-456-7891', 'sarah.johnson@hospital.com', 'LIC002', 'Neurology', 12, 250.00),
('Dr. Michael', 'Brown', 'Orthopedics', '123-456-7892', 'michael.brown@hospital.com', 'LIC003', 'Orthopedics', 10, 180.00);

INSERT INTO Rooms (RoomNumber, RoomType, Capacity, DailyRate) VALUES
('101', 'General', 2, 150.00),
('102', 'Private', 1, 300.00),
('201', 'ICU', 1, 500.00),
('301', 'Operating', 1, 1000.00);

INSERT INTO Staff (FirstName, LastName, Position, Department, PhoneNumber, Email, Salary, HireDate) VALUES
('Alice', 'Wilson', 'Nurse', 'General Ward', '123-456-7893', 'alice.wilson@hospital.com', 45000.00, '2023-01-15'),
('Bob', 'Davis', 'Technician', 'Radiology', '123-456-7894', 'bob.davis@hospital.com', 35000.00, '2023-02-20');
