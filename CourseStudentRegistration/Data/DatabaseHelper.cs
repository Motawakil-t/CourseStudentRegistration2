using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data.SqlClient;
using CourseStudentRegistration.Models;

namespace CourseStudentRegistration.Data
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;
        private readonly string _masterConnectionString;

        public bool IsSqlConnected { get; private set; }
        public string LastStatusMessage { get; private set; }

        public DatabaseHelper()
        {
            var cfg = ConfigurationManager.ConnectionStrings["CourseAcademyDBConnection"];
            _connectionString = cfg != null
                ? cfg.ConnectionString
                : "Data Source=.;Initial Catalog=CourseAcademyDB;Integrated Security=True;";

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(_connectionString);
            builder.InitialCatalog = "master";
            _masterConnectionString = builder.ConnectionString;
        }

        public bool EnsureDatabaseAndTable(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (SqlConnection masterConn = new SqlConnection(_masterConnectionString))
                {
                    masterConn.Open();
                    string createDbQuery = @"
                        IF DB_ID('CourseAcademyDB') IS NULL
                        BEGIN
                            CREATE DATABASE CourseAcademyDB;
                        END";
                    using (SqlCommand cmd = new SqlCommand(createDbQuery, masterConn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string createTableQuery = @"
                        IF OBJECT_ID('dbo.StudentEnrollments', 'U') IS NULL
                        BEGIN
                            CREATE TABLE dbo.StudentEnrollments (
                                EnrollmentID INT IDENTITY(1,1) PRIMARY KEY,
                                StudentName NVARCHAR(100) NOT NULL,
                                Phone NVARCHAR(30) NULL,
                                CourseName NVARCHAR(80) NOT NULL,
                                ScheduleShift NVARCHAR(40) NOT NULL,
                                InstructorName NVARCHAR(100) NULL,
                                CourseFee DECIMAL(12,2) NOT NULL DEFAULT 0,
                                PaidAmount DECIMAL(12,2) NOT NULL DEFAULT 0,
                                BalanceDue DECIMAL(12,2) NOT NULL DEFAULT 0,
                                Status NVARCHAR(30) NOT NULL DEFAULT 'Active',
                                EnrollDate DATETIME NOT NULL DEFAULT GETDATE()
                            );
                        END";
                    using (SqlCommand cmd = new SqlCommand(createTableQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                IsSqlConnected = true;
                LastStatusMessage = "CONNECTED: CourseAcademyDB";
                return true;
            }
            catch (Exception ex)
            {
                IsSqlConnected = false;
                errorMessage = ex.Message;
                LastStatusMessage = "LOCAL MODE (SQL Offline)";
                return false;
            }
        }

        public List<StudentEnrollment> LoadEnrollmentsFromSql()
        {
            List<StudentEnrollment> list = new List<StudentEnrollment>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT EnrollmentID, StudentName, Phone, CourseName, ScheduleShift, 
                                        InstructorName, CourseFee, PaidAmount, Status, EnrollDate 
                                 FROM dbo.StudentEnrollments ORDER BY EnrollmentID DESC";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new StudentEnrollment
                        {
                            EnrollmentID = Convert.ToInt32(reader["EnrollmentID"]),
                            StudentName = reader["StudentName"].ToString(),
                            Phone = reader["Phone"].ToString(),
                            CourseName = reader["CourseName"].ToString(),
                            ScheduleShift = reader["ScheduleShift"].ToString(),
                            InstructorName = reader["InstructorName"].ToString(),
                            CourseFee = Convert.ToDecimal(reader["CourseFee"]),
                            PaidAmount = Convert.ToDecimal(reader["PaidAmount"]),
                            Status = reader["Status"].ToString(),
                            EnrollDate = Convert.ToDateTime(reader["EnrollDate"])
                        });
                    }
                }
            }
            return list;
        }

        public void SyncAllEnrollmentsToSql(BindingList<StudentEnrollment> enrollments)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand clearCmd = new SqlCommand("DELETE FROM dbo.StudentEnrollments", conn))
                {
                    clearCmd.ExecuteNonQuery();
                }

                foreach (StudentEnrollment s in enrollments)
                {
                    string insertQuery = @"
                        INSERT INTO dbo.StudentEnrollments 
                        (StudentName, Phone, CourseName, ScheduleShift, InstructorName, CourseFee, PaidAmount, BalanceDue, Status, EnrollDate)
                        VALUES 
                        (@StudentName, @Phone, @CourseName, @ScheduleShift, @InstructorName, @CourseFee, @PaidAmount, @BalanceDue, @Status, @EnrollDate)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@StudentName", s.StudentName ?? "");
                        cmd.Parameters.AddWithValue("@Phone", s.Phone ?? "");
                        cmd.Parameters.AddWithValue("@CourseName", s.CourseName ?? "C# & SQL Server");
                        cmd.Parameters.AddWithValue("@ScheduleShift", s.ScheduleShift ?? "Morning (08:00-10:00)");
                        cmd.Parameters.AddWithValue("@InstructorName", s.InstructorName ?? "");
                        cmd.Parameters.AddWithValue("@CourseFee", s.CourseFee);
                        cmd.Parameters.AddWithValue("@PaidAmount", s.PaidAmount);
                        cmd.Parameters.AddWithValue("@BalanceDue", s.BalanceDue);
                        cmd.Parameters.AddWithValue("@Status", s.Status ?? "Active");
                        cmd.Parameters.AddWithValue("@EnrollDate", s.EnrollDate == DateTime.MinValue ? DateTime.Now : s.EnrollDate);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
