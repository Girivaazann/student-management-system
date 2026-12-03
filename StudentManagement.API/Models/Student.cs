namespace StudentManagement.API.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        public int? UserId { get; set; }

        public string RollNumber { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public string Department { get; set; } = string.Empty;

        public DateTime AdmissionDate { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}