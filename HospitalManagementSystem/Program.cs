using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using System.Linq;

public class Patient
{
    public int PatientId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? EmergencyContact { get; set; }
    public string? BloodType { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class Doctor
{
    public int DoctorId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public string? Department { get; set; }
    public int ExperienceYears { get; set; }
    public decimal ConsultationFee { get; set; }
    public bool IsAvailable { get; set; }
}

public class Appointment
{
    public int AppointmentId { get; set; }
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public TimeSpan AppointmentTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string? Notes { get; set; }
}

public class MedicalRecord
{
    public int RecordId { get; set; }
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public int? AppointmentId { get; set; }
    public string? Diagnosis { get; set; }
    public string? Symptoms { get; set; }
    public string? Treatment { get; set; }
    public string? Prescription { get; set; }
    public DateTime RecordDate { get; set; }
    public DateTime? FollowUpDate { get; set; }
}

public class DatabaseManager
{
    private readonly string connectionString;

    public DatabaseManager()
    {
        connectionString = "Server=localhost;Database=HospitalManagementSystem;Uid=root;Pwd=gurjotsingh;";
    }

    public MySqlConnection GetConnection()
    {
        return new MySqlConnection(connectionString);
    }
}

public class PatientService
{
    private readonly DatabaseManager dbManager;

    public PatientService()
    {
        dbManager = new DatabaseManager();
    }

    public int AddPatient(Patient patient)
    {
        using (var connection = dbManager.GetConnection())
        {
            connection.Open();
            string query = @"INSERT INTO Patients (FirstName, LastName, DateOfBirth, Gender, PhoneNumber, Email, Address, EmergencyContact, BloodType)
                           VALUES (@FirstName, @LastName, @DateOfBirth, @Gender, @PhoneNumber, @Email, @Address, @EmergencyContact, @BloodType);
                           SELECT LAST_INSERT_ID();";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@FirstName", patient.FirstName);
                command.Parameters.AddWithValue("@LastName", patient.LastName);
                command.Parameters.AddWithValue("@DateOfBirth", patient.DateOfBirth);
                command.Parameters.AddWithValue("@Gender", patient.Gender);
                command.Parameters.AddWithValue("@PhoneNumber", patient.PhoneNumber ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Email", patient.Email ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Address", patient.Address ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@EmergencyContact", patient.EmergencyContact ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@BloodType", patient.BloodType ?? (object)DBNull.Value);

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
    }

    public List<Patient> GetAllPatients()
    {
        var patients = new List<Patient>();
        using (var connection = dbManager.GetConnection())
        {
            connection.Open();
            string query = "SELECT * FROM Patients ORDER BY LastName, FirstName";

            using (var command = new MySqlCommand(query, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    patients.Add(new Patient
                    {
                        PatientId = reader.GetInt32(reader.GetOrdinal("PatientId")),
                        FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                        LastName = reader.GetString(reader.GetOrdinal("LastName")),
                        DateOfBirth = reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                        Gender = reader.GetString(reader.GetOrdinal("Gender")),
                        PhoneNumber = reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? null : reader.GetString(reader.GetOrdinal("PhoneNumber")),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                        Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                        EmergencyContact = reader.IsDBNull(reader.GetOrdinal("EmergencyContact")) ? null : reader.GetString(reader.GetOrdinal("EmergencyContact")),
                        BloodType = reader.IsDBNull(reader.GetOrdinal("BloodType")) ? null : reader.GetString(reader.GetOrdinal("BloodType")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                    });
                }
            }
        }
        return patients;
    }

    public Patient? GetPatientById(int patientId)
    {
        using (var connection = dbManager.GetConnection())
        {
            connection.Open();
            string query = "SELECT * FROM Patients WHERE PatientId = @PatientId";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@PatientId", patientId);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Patient
                        {
                            PatientId = reader.GetInt32(reader.GetOrdinal("PatientId")),
                            FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                            LastName = reader.GetString(reader.GetOrdinal("LastName")),
                            DateOfBirth = reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                            Gender = reader.GetString(reader.GetOrdinal("Gender")),
                            PhoneNumber = reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? null : reader.GetString(reader.GetOrdinal("PhoneNumber")),
                            Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                            Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                            EmergencyContact = reader.IsDBNull(reader.GetOrdinal("EmergencyContact")) ? null : reader.GetString(reader.GetOrdinal("EmergencyContact")),
                            BloodType = reader.IsDBNull(reader.GetOrdinal("BloodType")) ? null : reader.GetString(reader.GetOrdinal("BloodType")),
                            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                        };
                    }
                }
            }
        }
        return null;
    }

    public bool UpdatePatient(Patient patient)
    {
        using (var connection = dbManager.GetConnection())
        {
            connection.Open();
            string query = @"UPDATE Patients SET FirstName = @FirstName, LastName = @LastName, 
                           DateOfBirth = @DateOfBirth, Gender = @Gender, PhoneNumber = @PhoneNumber,
                           Email = @Email, Address = @Address, EmergencyContact = @EmergencyContact,
                           BloodType = @BloodType WHERE PatientId = @PatientId";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@PatientId", patient.PatientId);
                command.Parameters.AddWithValue("@FirstName", patient.FirstName);
                command.Parameters.AddWithValue("@LastName", patient.LastName);
                command.Parameters.AddWithValue("@DateOfBirth", patient.DateOfBirth);
                command.Parameters.AddWithValue("@Gender", patient.Gender);
                command.Parameters.AddWithValue("@PhoneNumber", patient.PhoneNumber ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Email", patient.Email ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Address", patient.Address ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@EmergencyContact", patient.EmergencyContact ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@BloodType", patient.BloodType ?? (object)DBNull.Value);

                return command.ExecuteNonQuery() > 0;
            }
        }
    }

    public bool DeletePatient(int patientId)
    {
        using (var connection = dbManager.GetConnection())
        {
            connection.Open();
            string query = "DELETE FROM Patients WHERE PatientId = @PatientId";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@PatientId", patientId);
                return command.ExecuteNonQuery() > 0;
            }
        }
    }
}

public class DoctorService
{
    private readonly DatabaseManager dbManager;

    public DoctorService()
    {
        dbManager = new DatabaseManager();
    }

    public int AddDoctor(Doctor doctor)
    {
        using (var connection = dbManager.GetConnection())
        {
            connection.Open();
            string query = @"INSERT INTO Doctors (FirstName, LastName, Specialization, PhoneNumber, Email, LicenseNumber, Department, ExperienceYears, ConsultationFee)
                           VALUES (@FirstName, @LastName, @Specialization, @PhoneNumber, @Email, @LicenseNumber, @Department, @ExperienceYears, @ConsultationFee);
                           SELECT LAST_INSERT_ID();";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@FirstName", doctor.FirstName);
                command.Parameters.AddWithValue("@LastName", doctor.LastName);
                command.Parameters.AddWithValue("@Specialization", doctor.Specialization);
                command.Parameters.AddWithValue("@PhoneNumber", doctor.PhoneNumber ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Email", doctor.Email ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@LicenseNumber", doctor.LicenseNumber);
                command.Parameters.AddWithValue("@Department", doctor.Department ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@ExperienceYears", doctor.ExperienceYears);
                command.Parameters.AddWithValue("@ConsultationFee", doctor.ConsultationFee);

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
    }

    public List<Doctor> GetAllDoctors()
    {
        var doctors = new List<Doctor>();
        using (var connection = dbManager.GetConnection())
        {
            connection.Open();
            string query = "SELECT * FROM Doctors ORDER BY LastName, FirstName";

            using (var command = new MySqlCommand(query, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    doctors.Add(new Doctor
                    {
                        DoctorId = reader.GetInt32(reader.GetOrdinal("DoctorId")),
                        FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                        LastName = reader.GetString(reader.GetOrdinal("LastName")),
                        Specialization = reader.GetString(reader.GetOrdinal("Specialization")),
                        PhoneNumber = reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? null : reader.GetString(reader.GetOrdinal("PhoneNumber")),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                        LicenseNumber = reader.GetString(reader.GetOrdinal("LicenseNumber")),
                        Department = reader.IsDBNull(reader.GetOrdinal("Department")) ? null : reader.GetString(reader.GetOrdinal("Department")),
                        ExperienceYears = reader.GetInt32(reader.GetOrdinal("ExperienceYears")),
                        ConsultationFee = reader.GetDecimal(reader.GetOrdinal("ConsultationFee")),
                        IsAvailable = reader.GetBoolean(reader.GetOrdinal("IsAvailable"))
                    });
                }
            }
        }
        return doctors;
    }

    public List<Doctor> GetAvailableDoctors()
    {
        var doctors = new List<Doctor>();
        using (var connection = dbManager.GetConnection())
        {
            connection.Open();
            string query = "SELECT * FROM Doctors WHERE IsAvailable = TRUE ORDER BY LastName, FirstName";

            using (var command = new MySqlCommand(query, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    doctors.Add(new Doctor
                    {
                        DoctorId = reader.GetInt32(reader.GetOrdinal("DoctorId")),
                        FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                        LastName = reader.GetString(reader.GetOrdinal("LastName")),
                        Specialization = reader.GetString(reader.GetOrdinal("Specialization")),
                        PhoneNumber = reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? null : reader.GetString(reader.GetOrdinal("PhoneNumber")),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                        LicenseNumber = reader.GetString(reader.GetOrdinal("LicenseNumber")),
                        Department = reader.IsDBNull(reader.GetOrdinal("Department")) ? null : reader.GetString(reader.GetOrdinal("Department")),
                        ExperienceYears = reader.GetInt32(reader.GetOrdinal("ExperienceYears")),
                        ConsultationFee = reader.GetDecimal(reader.GetOrdinal("ConsultationFee")),
                        IsAvailable = reader.GetBoolean(reader.GetOrdinal("IsAvailable"))
                    });
                }
            }
        }
        return doctors;
    }
}

public class AppointmentService
{
    private readonly DatabaseManager dbManager;

    public AppointmentService()
    {
        dbManager = new DatabaseManager();
    }

    public int ScheduleAppointment(Appointment appointment)
    {
        using (var connection = dbManager.GetConnection())
        {
            connection.Open();
            string query = @"INSERT INTO Appointments (PatientId, DoctorId, AppointmentDate, AppointmentTime, Status, Reason, Notes)
                           VALUES (@PatientId, @DoctorId, @AppointmentDate, @AppointmentTime, @Status, @Reason, @Notes);
                           SELECT LAST_INSERT_ID();";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@PatientId", appointment.PatientId);
                command.Parameters.AddWithValue("@DoctorId", appointment.DoctorId);
                command.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate.Date);
                command.Parameters.AddWithValue("@AppointmentTime", appointment.AppointmentTime);
                command.Parameters.AddWithValue("@Status", appointment.Status ?? "Scheduled");
                command.Parameters.AddWithValue("@Reason", appointment.Reason ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Notes", appointment.Notes ?? (object)DBNull.Value);

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
    }

    public List<Appointment> GetAppointmentsByDate(DateTime date)
    {
        var appointments = new List<Appointment>();
        using (var connection = dbManager.GetConnection())
        {
            connection.Open();
            string query = @"SELECT * FROM Appointments a WHERE DATE(a.AppointmentDate) = @Date ORDER BY a.AppointmentTime";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Date", date.Date);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        appointments.Add(new Appointment
                        {
                            AppointmentId = reader.GetInt32(reader.GetOrdinal("AppointmentId")),
                            PatientId = reader.GetInt32(reader.GetOrdinal("PatientId")),
                            DoctorId = reader.GetInt32(reader.GetOrdinal("DoctorId")),
                            AppointmentDate = reader.GetDateTime(reader.GetOrdinal("AppointmentDate")),
                            AppointmentTime = reader.GetTimeSpan(reader.GetOrdinal("AppointmentTime")),
                            Status = reader.GetString(reader.GetOrdinal("Status")),
                            Reason = reader.IsDBNull(reader.GetOrdinal("Reason")) ? null : reader.GetString(reader.GetOrdinal("Reason")),
                            Notes = reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes"))
                        });
                    }
                }
            }
        }
        return appointments;
    }

    public bool UpdateAppointmentStatus(int appointmentId, string status)
    {
        using (var connection = dbManager.GetConnection())
        {
            connection.Open();
            string query = "UPDATE Appointments SET Status = @Status WHERE AppointmentId = @AppointmentId";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@AppointmentId", appointmentId);
                command.Parameters.AddWithValue("@Status", status);

                return command.ExecuteNonQuery() > 0;
            }
        }
    }
}

public class MedicalRecordService
{
    private readonly DatabaseManager dbManager;

    public MedicalRecordService()
    {
        dbManager = new DatabaseManager();
    }

    public int AddMedicalRecord(MedicalRecord record)
    {
        using (var connection = dbManager.GetConnection())
        {
            connection.Open();
            string query = @"INSERT INTO MedicalRecords (PatientId, DoctorId, AppointmentId, Diagnosis, Symptoms, Treatment, Prescription, RecordDate, FollowUpDate)
                           VALUES (@PatientId, @DoctorId, @AppointmentId, @Diagnosis, @Symptoms, @Treatment, @Prescription, @RecordDate, @FollowUpDate);
                           SELECT LAST_INSERT_ID();";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@PatientId", record.PatientId);
                command.Parameters.AddWithValue("@DoctorId", record.DoctorId);
                command.Parameters.AddWithValue("@AppointmentId", record.AppointmentId ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Diagnosis", record.Diagnosis ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Symptoms", record.Symptoms ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Treatment", record.Treatment ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Prescription", record.Prescription ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@RecordDate", record.RecordDate);
                command.Parameters.AddWithValue("@FollowUpDate", record.FollowUpDate ?? (object)DBNull.Value);

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
    }

    public List<MedicalRecord> GetPatientMedicalRecords(int patientId)
    {
        var records = new List<MedicalRecord>();
        using (var connection = dbManager.GetConnection())
        {
            connection.Open();
            string query = "SELECT * FROM MedicalRecords WHERE PatientId = @PatientId ORDER BY RecordDate DESC";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@PatientId", patientId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add(new MedicalRecord
                        {
                            RecordId = reader.GetInt32(reader.GetOrdinal("RecordId")),
                            PatientId = reader.GetInt32(reader.GetOrdinal("PatientId")),
                            DoctorId = reader.GetInt32(reader.GetOrdinal("DoctorId")),
                            AppointmentId = reader.IsDBNull(reader.GetOrdinal("AppointmentId")) ? null : (int?)reader.GetInt32(reader.GetOrdinal("AppointmentId")),
                            Diagnosis = reader.IsDBNull(reader.GetOrdinal("Diagnosis")) ? null : reader.GetString(reader.GetOrdinal("Diagnosis")),
                            Symptoms = reader.IsDBNull(reader.GetOrdinal("Symptoms")) ? null : reader.GetString(reader.GetOrdinal("Symptoms")),
                            Treatment = reader.IsDBNull(reader.GetOrdinal("Treatment")) ? null : reader.GetString(reader.GetOrdinal("Treatment")),
                            Prescription = reader.IsDBNull(reader.GetOrdinal("Prescription")) ? null : reader.GetString(reader.GetOrdinal("Prescription")),
                            RecordDate = reader.GetDateTime(reader.GetOrdinal("RecordDate")),
                            FollowUpDate = reader.IsDBNull(reader.GetOrdinal("FollowUpDate")) ? null : (DateTime?)reader.GetDateTime(reader.GetOrdinal("FollowUpDate"))
                        });
                    }
                }
            }
        }
        return records;
    }
}

public class HospitalManagementSystem
{
    private readonly PatientService patientService;
    private readonly DoctorService doctorService;
    private readonly AppointmentService appointmentService;
    private readonly MedicalRecordService medicalRecordService;

    public HospitalManagementSystem()
    {
        patientService = new PatientService();
        doctorService = new DoctorService();
        appointmentService = new AppointmentService();
        medicalRecordService = new MedicalRecordService();
    }

    public void Run()
    {
        Console.WriteLine("=== Hospital Management System ===");
        Console.WriteLine("Welcome to the Hospital Management System!");

        while (true)
        {
            DisplayMainMenu();
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    PatientManagement();
                    break;
                case "2":
                    DoctorManagement();
                    break;
                case "3":
                    AppointmentManagement();
                    break;
                case "4":
                    MedicalRecordManagement();
                    break;
                case "5":
                    Console.WriteLine("Thank you for using Hospital Management System!");
                    return;
                default:
                    Console.WriteLine("Invalid choice! Please try again.");
                    break;
            }
        }
    }

    private void DisplayMainMenu()
    {
        Console.WriteLine("\n=== MAIN MENU ===");
        Console.WriteLine("1. Patient Management");
        Console.WriteLine("2. Doctor Management");
        Console.WriteLine("3. Appointment Management");
        Console.WriteLine("4. Medical Record Management");
        Console.WriteLine("5. Exit");
        Console.Write("Enter your choice (1-5): ");
    }

    private void PatientManagement()
    {
        while (true)
        {
            Console.WriteLine("\n=== PATIENT MANAGEMENT ===");
            Console.WriteLine("1. Add New Patient");
            Console.WriteLine("2. View All Patients");
            Console.WriteLine("3. Search Patient by ID");
            Console.WriteLine("4. Update Patient");
            Console.WriteLine("5. Delete Patient");
            Console.WriteLine("6. Back to Main Menu");
            Console.Write("Enter your choice (1-6): ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddNewPatient();
                    break;
                case "2":
                    ViewAllPatients();
                    break;
                case "3":
                    SearchPatientById();
                    break;
                case "4":
                    UpdatePatient();
                    break;
                case "5":
                    DeletePatient();
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Invalid choice! Please try again.");
                    break;
            }
        }
    }

    private void AddNewPatient()
    {
        Console.WriteLine("\n=== ADD NEW PATIENT ===");
        var patient = new Patient();

        Console.Write("Enter First Name: ");
        patient.FirstName = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Last Name: ");
        patient.LastName = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Date of Birth (yyyy-mm-dd): ");
        if (DateTime.TryParse(Console.ReadLine(), out DateTime dob))
            patient.DateOfBirth = dob;
        else
        {
            Console.WriteLine("Invalid date format!");
            return;
        }

        Console.Write("Enter Gender (Male/Female/Other): ");
        patient.Gender = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Phone Number: ");
        patient.PhoneNumber = Console.ReadLine();

        Console.Write("Enter Email: ");
        patient.Email = Console.ReadLine();

        Console.Write("Enter Address: ");
        patient.Address = Console.ReadLine();

        Console.Write("Enter Emergency Contact: ");
        patient.EmergencyContact = Console.ReadLine();

        Console.Write("Enter Blood Type: ");
        patient.BloodType = Console.ReadLine();

        try
        {
            int patientId = patientService.AddPatient(patient);
            Console.WriteLine($"Patient added successfully with ID: {patientId}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error adding patient: {ex.Message}");
        }
    }

    private void ViewAllPatients()
    {
        Console.WriteLine("\n=== ALL PATIENTS ===");
        try
        {
            var patients = patientService.GetAllPatients();
            if (patients.Count == 0)
            {
                Console.WriteLine("No patients found.");
                return;
            }

            Console.WriteLine($"{"ID",-5} {"Name",-25} {"DOB",-12} {"Gender",-8} {"Phone",-15} {"Blood Type",-10}");
            Console.WriteLine(new string('-', 80));

            foreach (var patient in patients)
            {
                Console.WriteLine($"{patient.PatientId,-5} {patient.FirstName + " " + patient.LastName,-25} " +
                                $"{patient.DateOfBirth:yyyy-MM-dd},-12 {patient.Gender,-8} {patient.PhoneNumber ?? "N/A",-15} " +
                                $"{patient.BloodType ?? "N/A",-10}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving patients: {ex.Message}");
        }
    }

    private void SearchPatientById()
    {
        Console.WriteLine("\n=== SEARCH PATIENT ===");
        Console.Write("Enter Patient ID: ");
        if (int.TryParse(Console.ReadLine(), out int patientId))
        {
            try
            {
                var patient = patientService.GetPatientById(patientId);
                if (patient != null)
                {
                    DisplayPatientDetails(patient);
                }
                else
                {
                    Console.WriteLine("Patient not found!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching patient: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("Invalid Patient ID!");
        }
    }

    private void UpdatePatient()
    {
        Console.WriteLine("\n=== UPDATE PATIENT ===");
        Console.Write("Enter Patient ID to update: ");
        if (int.TryParse(Console.ReadLine(), out int patientId))
        {
            try
            {
                var patient = patientService.GetPatientById(patientId);
                if (patient == null)
                {
                    Console.WriteLine("Patient not found!");
                    return;
                }

                Console.WriteLine("Current Patient Details:");
                DisplayPatientDetails(patient);

                Console.WriteLine("\nEnter new details (press Enter to keep current value):");

                Console.Write($"First Name ({patient.FirstName}): ");
                var input = Console.ReadLine();
                if (!string.IsNullOrEmpty(input)) patient.FirstName = input;

                Console.Write($"Last Name ({patient.LastName}): ");
                input = Console.ReadLine();
                if (!string.IsNullOrEmpty(input)) patient.LastName = input;

                Console.Write($"Phone Number ({patient.PhoneNumber}): ");
                input = Console.ReadLine();
                if (!string.IsNullOrEmpty(input)) patient.PhoneNumber = input;

                Console.Write($"Email ({patient.Email}): ");
                input = Console.ReadLine();
                if (!string.IsNullOrEmpty(input)) patient.Email = input;

                Console.Write($"Address ({patient.Address}): ");
                input = Console.ReadLine();
                if (!string.IsNullOrEmpty(input)) patient.Address = input;

                if (patientService.UpdatePatient(patient))
                {
                    Console.WriteLine("Patient updated successfully!");
                }
                else
                {
                    Console.WriteLine("Failed to update patient!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating patient: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("Invalid Patient ID!");
        }
    }

    private void DeletePatient()
    {
        Console.WriteLine("\n=== DELETE PATIENT ===");
        Console.Write("Enter Patient ID to delete: ");
        if (int.TryParse(Console.ReadLine(), out int patientId))
        {
            try
            {
                var patient = patientService.GetPatientById(patientId);
                if (patient == null)
                {
                    Console.WriteLine("Patient not found!");
                    return;
                }

                Console.WriteLine("Patient to be deleted:");
                DisplayPatientDetails(patient);

                Console.Write("Are you sure you want to delete this patient? (y/N): ");
                var confirmation = Console.ReadLine();
                if (confirmation?.ToLower() == "y")
                {
                    if (patientService.DeletePatient(patientId))
                    {
                        Console.WriteLine("Patient deleted successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Failed to delete patient!");
                    }
                }
                else
                {
                    Console.WriteLine("Deletion cancelled.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting patient: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("Invalid Patient ID!");
        }
    }

    private void DisplayPatientDetails(Patient patient)
    {
        Console.WriteLine($"\nPatient ID: {patient.PatientId}");
        Console.WriteLine($"Name: {patient.FirstName} {patient.LastName}");
        Console.WriteLine($"Date of Birth: {patient.DateOfBirth:yyyy-MM-dd}");
        Console.WriteLine($"Gender: {patient.Gender}");
        Console.WriteLine($"Phone: {patient.PhoneNumber ?? "N/A"}");
        Console.WriteLine($"Email: {patient.Email ?? "N/A"}");
        Console.WriteLine($"Address: {patient.Address ?? "N/A"}");
        Console.WriteLine($"Emergency Contact: {patient.EmergencyContact ?? "N/A"}");
        Console.WriteLine($"Blood Type: {patient.BloodType ?? "N/A"}");
        Console.WriteLine($"Created: {patient.CreatedAt:yyyy-MM-dd HH:mm}");
    }

    private void DoctorManagement()
    {
        while (true)
        {
            Console.WriteLine("\n=== DOCTOR MANAGEMENT ===");
            Console.WriteLine("1. Add New Doctor");
            Console.WriteLine("2. View All Doctors");
            Console.WriteLine("3. View Available Doctors");
            Console.WriteLine("4. Back to Main Menu");
            Console.Write("Enter your choice (1-4): ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddNewDoctor();
                    break;
                case "2":
                    ViewAllDoctors();
                    break;
                case "3":
                    ViewAvailableDoctors();
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Invalid choice! Please try again.");
                    break;
            }
        }
    }

    private void AddNewDoctor()
    {
        Console.WriteLine("\n=== ADD NEW DOCTOR ===");
        var doctor = new Doctor();

        Console.Write("Enter First Name: ");
        doctor.FirstName = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Last Name: ");
        doctor.LastName = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Specialization: ");
        doctor.Specialization = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter License Number: ");
        doctor.LicenseNumber = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Experience Years: ");
        if (int.TryParse(Console.ReadLine(), out int experience))
            doctor.ExperienceYears = experience;
        else
        {
            Console.WriteLine("Invalid experience years!");
            return;
        }

        Console.Write("Enter Consultation Fee: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal fee))
            doctor.ConsultationFee = fee;
        else
        {
            Console.WriteLine("Invalid consultation fee!");
            return;
        }
        
        Console.Write("Enter Phone Number: ");
        doctor.PhoneNumber = Console.ReadLine();

        Console.Write("Enter Email: ");
        doctor.Email = Console.ReadLine();

        Console.Write("Enter Department: ");
        doctor.Department = Console.ReadLine();


        try
        {
            int doctorId = doctorService.AddDoctor(doctor);
            Console.WriteLine($"Doctor added successfully with ID: {doctorId}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error adding doctor: {ex.Message}");
        }
    }

    private void ViewAllDoctors()
    {
        Console.WriteLine("\n=== ALL DOCTORS ===");
        try
        {
            var doctors = doctorService.GetAllDoctors();
            if (doctors.Count == 0)
            {
                Console.WriteLine("No doctors found.");
                return;
            }

            Console.WriteLine($"{"ID",-5} {"Name",-25} {"Specialization",-20} {"Department",-15} {"Fee",-10} {"Available",-10}");
            Console.WriteLine(new string('-', 90));

            foreach (var doctor in doctors)
            {
                Console.WriteLine($"{doctor.DoctorId,-5} {doctor.FirstName + " " + doctor.LastName,-25} " +
                                $"{doctor.Specialization,-20} {doctor.Department ?? "N/A",-15} " +
                                $"${doctor.ConsultationFee,-9} {(doctor.IsAvailable ? "Yes" : "No"),-10}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving doctors: {ex.Message}");
        }
    }

    private void ViewAvailableDoctors()
    {
        Console.WriteLine("\n=== AVAILABLE DOCTORS ===");
        try
        {
            var doctors = doctorService.GetAvailableDoctors();
            if (doctors.Count == 0)
            {
                Console.WriteLine("No available doctors found.");
                return;
            }

            Console.WriteLine($"{"ID",-5} {"Name",-25} {"Specialization",-20} {"Department",-15} {"Fee",-10}");
            Console.WriteLine(new string('-', 80));

            foreach (var doctor in doctors)
            {
                Console.WriteLine($"{doctor.DoctorId,-5} {doctor.FirstName + " " + doctor.LastName,-25} " +
                                $"{doctor.Specialization,-20} {doctor.Department ?? "N/A",-15} ${doctor.ConsultationFee,-9}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving available doctors: {ex.Message}");
        }
    }

    private void AppointmentManagement()
    {
        while (true)
        {
            Console.WriteLine("\n=== APPOINTMENT MANAGEMENT ===");
            Console.WriteLine("1. Schedule New Appointment");
            Console.WriteLine("2. View Today's Appointments");
            Console.WriteLine("3. View Appointments by Date");
            Console.WriteLine("4. Update Appointment Status");
            Console.WriteLine("5. Back to Main Menu");
            Console.Write("Enter your choice (1-5): ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ScheduleNewAppointment();
                    break;
                case "2":
                    ViewTodaysAppointments();
                    break;
                case "3":
                    ViewAppointmentsByDate();
                    break;
                case "4":
                    UpdateAppointmentStatus();
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Invalid choice! Please try again.");
                    break;
            }
        }
    }

    private void ScheduleNewAppointment()
    {
        Console.WriteLine("\n=== SCHEDULE NEW APPOINTMENT ===");
        var appointment = new Appointment();

        Console.Write("Enter Patient ID: ");
        if (!int.TryParse(Console.ReadLine(), out int patientId))
        {
            Console.WriteLine("Invalid Patient ID!");
            return;
        }

        var patient = patientService.GetPatientById(patientId);
        if (patient == null)
        {
            Console.WriteLine("Patient not found!");
            return;
        }

        appointment.PatientId = patientId;

        ViewAvailableDoctors();

        Console.Write("Enter Doctor ID: ");
        if (!int.TryParse(Console.ReadLine(), out int doctorId))
        {
            Console.WriteLine("Invalid Doctor ID!");
            return;
        }

        appointment.DoctorId = doctorId;

        Console.Write("Enter Appointment Date (yyyy-mm-dd): ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime appointmentDate))
        {
            Console.WriteLine("Invalid date format!");
            return;
        }

        if (appointmentDate.Date < DateTime.Now.Date)
        {
            Console.WriteLine("Cannot schedule appointment in the past!");
            return;
        }

        appointment.AppointmentDate = appointmentDate;

        Console.Write("Enter Appointment Time (HH:mm): ");
        if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan appointmentTime))
        {
            Console.WriteLine("Invalid time format!");
            return;
        }

        appointment.AppointmentTime = appointmentTime;
        
        appointment.Status = "Scheduled";

        Console.Write("Enter Reason for Visit: ");
        appointment.Reason = Console.ReadLine();

        Console.Write("Enter Notes (optional): ");
        appointment.Notes = Console.ReadLine();

        try
        {
            int appointmentId = appointmentService.ScheduleAppointment(appointment);
            Console.WriteLine($"Appointment scheduled successfully with ID: {appointmentId}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error scheduling appointment: {ex.Message}");
        }
    }

    private void ViewTodaysAppointments()
    {
        Console.WriteLine("\n=== TODAY'S APPOINTMENTS ===");
        ViewAppointmentsBySpecificDate(DateTime.Now);
    }

    private void ViewAppointmentsByDate()
    {
        Console.WriteLine("\n=== APPOINTMENTS BY DATE ===");
        Console.Write("Enter Date (yyyy-mm-dd): ");
        if (DateTime.TryParse(Console.ReadLine(), out DateTime date))
        {
            ViewAppointmentsBySpecificDate(date);
        }
        else
        {
            Console.WriteLine("Invalid date format!");
        }
    }

    private void ViewAppointmentsBySpecificDate(DateTime date)
    {
        try
        {
            var appointments = appointmentService.GetAppointmentsByDate(date);
            if (appointments.Count == 0)
            {
                Console.WriteLine($"No appointments found for {date:yyyy-MM-dd}.");
                return;
            }

            var patients = patientService.GetAllPatients().ToDictionary(p => p.PatientId);
            var doctors = doctorService.GetAllDoctors().ToDictionary(d => d.DoctorId);

            Console.WriteLine($"\nAppointments for {date:yyyy-MM-dd}:");
            Console.WriteLine($"{"ID",-5} {"Time",-8} {"Patient",-15} {"Doctor",-15} {"Status",-12} {"Reason",-20}");
            Console.WriteLine(new string('-', 80));

            foreach (var appointment in appointments)
            {
                patients.TryGetValue(appointment.PatientId, out Patient? patient);
                doctors.TryGetValue(appointment.DoctorId, out Doctor? doctor);

                var patientName = patient != null ? $"{patient.FirstName} {patient.LastName}" : "Unknown";
                var doctorName = doctor != null ? $"{doctor.FirstName} {doctor.LastName}" : "Unknown";

                Console.WriteLine($"{appointment.AppointmentId,-5} {appointment.AppointmentTime,-8} " +
                                $"{patientName,-15} {doctorName,-15} {appointment.Status,-12} " +
                                $"{appointment.Reason ?? "N/A",-20}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving appointments: {ex.Message}");
        }
    }

    private void UpdateAppointmentStatus()
    {
        Console.WriteLine("\n=== UPDATE APPOINTMENT STATUS ===");
        Console.Write("Enter Appointment ID: ");
        if (!int.TryParse(Console.ReadLine(), out int appointmentId))
        {
            Console.WriteLine("Invalid Appointment ID!");
            return;
        }

        Console.WriteLine("Available Status Options:");
        Console.WriteLine("1. Scheduled");
        Console.WriteLine("2. Completed");
        Console.WriteLine("3. Cancelled");
        Console.WriteLine("4. No-Show");
        Console.Write("Select new status (1-4): ");

        var statusChoice = Console.ReadLine();
        string? status = statusChoice switch
        {
            "1" => "Scheduled",
            "2" => "Completed",
            "3" => "Cancelled",
            "4" => "No-Show",
            _ => null
        };

        if (status == null)
        {
            Console.WriteLine("Invalid status choice!");
            return;
        }

        try
        {
            if (appointmentService.UpdateAppointmentStatus(appointmentId, status))
            {
                Console.WriteLine("Appointment status updated successfully!");
            }
            else
            {
                Console.WriteLine("Failed to update appointment status. Appointment may not exist.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating appointment status: {ex.Message}");
        }
    }

    private void MedicalRecordManagement()
    {
        while (true)
        {
            Console.WriteLine("\n=== MEDICAL RECORD MANAGEMENT ===");
            Console.WriteLine("1. Add Medical Record");
            Console.WriteLine("2. View Patient Medical History");
            Console.WriteLine("3. Back to Main Menu");
            Console.Write("Enter your choice (1-3): ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddMedicalRecord();
                    break;
                case "2":
                    ViewPatientMedicalHistory();
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Invalid choice! Please try again.");
                    break;
            }
        }
    }

    private void AddMedicalRecord()
    {
        Console.WriteLine("\n=== ADD MEDICAL RECORD ===");
        var record = new MedicalRecord();

        Console.Write("Enter Patient ID: ");
        if (!int.TryParse(Console.ReadLine(), out int patientId))
        {
            Console.WriteLine("Invalid Patient ID!");
            return;
        }

        var patient = patientService.GetPatientById(patientId);
        if (patient == null)
        {
            Console.WriteLine("Patient not found!");
            return;
        }

        record.PatientId = patientId;

        ViewAvailableDoctors();

        Console.Write("Enter Doctor ID: ");
        if (!int.TryParse(Console.ReadLine(), out int doctorId))
        {
            Console.WriteLine("Invalid Doctor ID!");
            return;
        }

        record.DoctorId = doctorId;

        Console.Write("Enter Appointment ID (optional, press Enter to skip): ");
        var appointmentInput = Console.ReadLine();
        if (!string.IsNullOrEmpty(appointmentInput) && int.TryParse(appointmentInput, out int appointmentId))
        {
            record.AppointmentId = appointmentId;
        }

        Console.Write("Enter Diagnosis: ");
        record.Diagnosis = Console.ReadLine();

        Console.Write("Enter Symptoms: ");
        record.Symptoms = Console.ReadLine();

        Console.Write("Enter Treatment: ");
        record.Treatment = Console.ReadLine();

        Console.Write("Enter Prescription: ");
        record.Prescription = Console.ReadLine();

        Console.Write("Enter Record Date (yyyy-mm-dd) or press Enter for today: ");
        var dateInput = Console.ReadLine();
        if (string.IsNullOrEmpty(dateInput))
        {
            record.RecordDate = DateTime.Now.Date;
        }
        else if (!DateTime.TryParse(dateInput, out DateTime recordDate))
        {
            Console.WriteLine("Invalid date format!");
            return;
        }
        else
        {
            record.RecordDate = recordDate;
        }

        Console.Write("Enter Follow-up Date (yyyy-mm-dd) or press Enter to skip: ");
        var followUpInput = Console.ReadLine();
        if (!string.IsNullOrEmpty(followUpInput) && DateTime.TryParse(followUpInput, out DateTime followUpDate))
        {
            record.FollowUpDate = followUpDate;
        }

        try
        {
            int recordId = medicalRecordService.AddMedicalRecord(record);
            Console.WriteLine($"Medical record added successfully with ID: {recordId}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error adding medical record: {ex.Message}");
        }
    }

    private void ViewPatientMedicalHistory()
    {
        Console.WriteLine("\n=== PATIENT MEDICAL HISTORY ===");
        Console.Write("Enter Patient ID: ");
        if (!int.TryParse(Console.ReadLine(), out int patientId))
        {
            Console.WriteLine("Invalid Patient ID!");
            return;
        }

        try
        {
            var patient = patientService.GetPatientById(patientId);
            if (patient == null)
            {
                Console.WriteLine("Patient not found!");
                return;
            }

            var records = medicalRecordService.GetPatientMedicalRecords(patientId);
            if (records.Count == 0)
            {
                Console.WriteLine($"No medical records found for {patient.FirstName} {patient.LastName}.");
                return;
            }

            Console.WriteLine($"\nMedical History for: {patient.FirstName} {patient.LastName}");
            Console.WriteLine($"Patient ID: {patient.PatientId}");
            Console.WriteLine($"Date of Birth: {patient.DateOfBirth:yyyy-MM-dd}");
            Console.WriteLine($"Blood Type: {patient.BloodType ?? "N/A"}");
            Console.WriteLine("\n" + new string('=', 80));

            foreach (var record in records)
            {
                Console.WriteLine($"\nRecord Date: {record.RecordDate:yyyy-MM-dd}");
                Console.WriteLine($"Record ID: {record.RecordId}");
                Console.WriteLine($"Doctor ID: {record.DoctorId}");
                if (record.AppointmentId.HasValue)
                    Console.WriteLine($"Appointment ID: {record.AppointmentId}");
                
                Console.WriteLine($"Diagnosis: {record.Diagnosis ?? "N/A"}");
                Console.WriteLine($"Symptoms: {record.Symptoms ?? "N/A"}");
                Console.WriteLine($"Treatment: {record.Treatment ?? "N/A"}");
                Console.WriteLine($"Prescription: {record.Prescription ?? "N/A"}");
                
                if (record.FollowUpDate.HasValue)
                    Console.WriteLine($"Follow-up Date: {record.FollowUpDate:yyyy-MM-dd}");
                
                Console.WriteLine(new string('-', 40));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving medical records: {ex.Message}");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            var hospitalSystem = new HospitalManagementSystem();
            hospitalSystem.Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Application Error: {ex.Message}");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
