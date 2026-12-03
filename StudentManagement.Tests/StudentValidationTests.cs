using System.ComponentModel.DataAnnotations;
using StudentManagement.API.DTOs;
using Xunit;

namespace StudentManagement.Tests
{
    public class StudentValidationTests
    {
        private StudentDto CreateValidStudent()
        {
            return new StudentDto
            {
                RollNumber = "STU010",
                FullName = "Test Student",
                DateOfBirth = new DateTime(2004, 6, 15),
                Gender = "Male",
                Email = "student@example.com",
                PhoneNumber = "9876543210",
                Department = "Computer Science"
            };
        }

        private List<ValidationResult> Validate(StudentDto student)
        {
            var results = new List<ValidationResult>();

            Validator.TryValidateObject(
                student,
                new ValidationContext(student),
                results,
                true
            );

            return results;
        }

        [Fact]
        public void ValidStudent_ShouldPass()
        {
            var student = CreateValidStudent();

            var errors = Validate(student);

            Assert.Empty(errors);
        }

        [Fact]
        public void InvalidEmail_ShouldFail()
        {
            var student = CreateValidStudent();
            student.Email = "invalidemail";

            var errors = Validate(student);

            Assert.Contains(errors,
                e => e.MemberNames.Contains("Email"));
        }

        [Fact]
        public void EmptyFullName_ShouldFail()
        {
            var student = CreateValidStudent();
            student.FullName = "";

            var errors = Validate(student);

            Assert.Contains(errors,
                e => e.MemberNames.Contains("FullName"));
        }

        [Fact]
        public void EmptyRollNumber_ShouldFail()
        {
            var student = CreateValidStudent();
            student.RollNumber = "";

            var errors = Validate(student);

            Assert.Contains(errors,
                e => e.MemberNames.Contains("RollNumber"));
        }

        [Fact]
        public void EmptyDepartment_ShouldFail()
        {
            var student = CreateValidStudent();
            student.Department = "";

            var errors = Validate(student);

            Assert.Contains(errors,
                e => e.MemberNames.Contains("Department"));
        }
    }
}