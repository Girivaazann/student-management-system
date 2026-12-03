using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        // READ: Get all students
        public async Task<List<Student>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        // READ: Get student by ID
        public async Task<Student?> GetByIdAsync(int studentId)
        {
            ValidateStudentId(studentId);

            return await _repository.GetByIdAsync(studentId);
        }

        // CREATE: Add a new student
        public async Task<int> CreateAsync(StudentDto student)
        {
            ValidateStudent(student);

            return await _repository.CreateAsync(student);
        }

        // UPDATE: Modify student details
        public async Task<bool> UpdateAsync(
            int studentId, StudentDto student)
        {
            ValidateStudentId(studentId);

            ValidateStudent(student);

            return await _repository.UpdateAsync(
                studentId, student);
        }

        // DELETE: Remove a student
        public async Task<bool> DeleteAsync(int studentId)
        {
            ValidateStudentId(studentId);

            return await _repository.DeleteAsync(studentId);
        }

        // Validate student ID
        private static void ValidateStudentId(int studentId)
        {
            if (studentId <= 0)
            {
                throw new ArgumentException(
                    "Student ID must be greater than zero.");
            }
        }

        // Business validation
        private static void ValidateStudent(StudentDto student)
        {
            ArgumentNullException.ThrowIfNull(student);

            if (string.IsNullOrWhiteSpace(student.FullName))
            {
                throw new ArgumentException(
                    "Student name is required.");
            }

            if (string.IsNullOrWhiteSpace(student.RollNumber))
            {
                throw new ArgumentException(
                    "Roll number is required.");
            }

            if (!student.DateOfBirth.HasValue)
            {
                throw new ArgumentException(
                    "Date of birth is required.");
            }

            if (student.DateOfBirth.Value.Date > DateTime.Today)
            {
                throw new ArgumentException(
                    "Date of birth cannot be in the future.");
            }

            if (string.IsNullOrWhiteSpace(student.Department))
            {
                throw new ArgumentException(
                    "Department is required.");
            }

            if (string.IsNullOrWhiteSpace(student.Email))
            {
                throw new ArgumentException(
                    "Email is required.");
            }

            if (string.IsNullOrWhiteSpace(student.Gender))
            {
                throw new ArgumentException(
                    "Gender is required.");
            }

            student.FullName = student.FullName.Trim();
            student.RollNumber = student.RollNumber.Trim();
            student.Email = student.Email.Trim();
            student.Department = student.Department.Trim();
            student.Gender = student.Gender.Trim();
            student.PhoneNumber = student.PhoneNumber?.Trim();
        }
    }
}