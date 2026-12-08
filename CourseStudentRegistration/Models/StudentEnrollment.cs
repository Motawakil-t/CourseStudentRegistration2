using System;

namespace CourseStudentRegistration.Models
{
    public class StudentEnrollment
    {
        public int EnrollmentID { get; set; }
        public string StudentName { get; set; }
        public string Phone { get; set; }
        public string CourseName { get; set; }
        public string ScheduleShift { get; set; }
        public string InstructorName { get; set; }
        public decimal CourseFee { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceDue
        {
            get
            {
                decimal due = CourseFee - PaidAmount;
                return due < 0 ? 0 : due;
            }
        }
        public string Status { get; set; }
        public DateTime EnrollDate { get; set; }
    }
}
