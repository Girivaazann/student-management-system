using Moq;
using Xunit;
using StudentManagement.API.Models;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Services;

namespace StudentManagement.Tests
{
    public class StudentServiceTests
    {
        private readonly Mock<IStudentRepository> _repository;
        private readonly StudentService _service;

        public StudentServiceTests()
        {
            _repository = new Mock<IStudentRepository>();
            _service = new StudentService(_repository.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsStudents()
        {
            var students = new List<Student>
            {
                new Student
                {
                    StudentId = 1,
                    FullName = "Arun Kumar"
                },
                new Student
                {
                    StudentId = 2,
                    FullName = "Priya Sharma"
                }
            };

            _repository.Setup(r => r.GetAllAsync())
                       .ReturnsAsync(students);

            var result = await _service.GetAllAsync();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsStudent()
        {
            var student = new Student
            {
                StudentId = 1,
                FullName = "Arun Kumar"
            };

            _repository.Setup(r => r.GetByIdAsync(1))
                       .ReturnsAsync(student);

            var result = await _service.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("Arun Kumar", result.FullName);
        }

        [Fact]
        public async Task GetByIdAsync_MissingId_ReturnsNull()
        {
            _repository.Setup(r => r.GetByIdAsync(99999))
                       .ReturnsAsync((Student?)null);

            var result = await _service.GetByIdAsync(99999);

            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_ValidStudent_ReturnsId()
        {
            var student = CreateSampleStudent();

            _repository.Setup(r =>
                r.CreateAsync(It.IsAny<StudentDto>()))
                .ReturnsAsync(7);

            var result = await _service.CreateAsync(student);

            Assert.Equal(7, result);

            _repository.Verify(r =>
                r.CreateAsync(It.IsAny<StudentDto>()),
                Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ExistingStudent_ReturnsTrue()
        {
            var student = CreateSampleStudent();

            _repository.Setup(r =>
                r.UpdateAsync(1, It.IsAny<StudentDto>()))
                .ReturnsAsync(true);

            var result = await _service.UpdateAsync(1, student);

            Assert.True(result);
        }

        [Fact]
        public async Task UpdateAsync_MissingStudent_ReturnsFalse()
        {
            var student = CreateSampleStudent();

            _repository.Setup(r =>
                r.UpdateAsync(99999, It.IsAny<StudentDto>()))
                .ReturnsAsync(false);

            var result = await _service.UpdateAsync(99999, student);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_ExistingStudent_ReturnsTrue()
        {
            _repository.Setup(r => r.DeleteAsync(1))
                       .ReturnsAsync(true);

            var result = await _service.DeleteAsync(1);

            Assert.True(result);
        }

        [Fact]
        public async Task DeleteAsync_MissingStudent_ReturnsFalse()
        {
            _repository.Setup(r => r.DeleteAsync(99999))
                       .ReturnsAsync(false);

            var result = await _service.DeleteAsync(99999);

            Assert.False(result);
        }

        private static StudentDto CreateSampleStudent()
        {
            return new StudentDto
            {
                RollNumber = "STU007",
                FullName = "Test Student",
                DateOfBirth = new DateTime(2004, 6, 15),
                Gender = "Male",
                Email = "test@example.com",
                PhoneNumber = "9876543210",
                Department = "Computer Science"
            };
        }
    }
}