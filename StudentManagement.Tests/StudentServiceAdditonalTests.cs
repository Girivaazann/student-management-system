using Moq;
using Xunit;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;
using StudentManagement.API.Services;

namespace StudentManagement.Tests
{
    public class StudentServiceAdditionalTests
    {
        private readonly Mock<IStudentRepository> _repository;
        private readonly StudentService _service;

        public StudentServiceAdditionalTests()
        {
            _repository = new Mock<IStudentRepository>();
            _service = new StudentService(_repository.Object);
        }

        private static StudentDto ValidStudent()
        {
            return new StudentDto
            {
                RollNumber = "STU1001",
                FullName = "Test Student",
                DateOfBirth = new DateTime(2004, 6, 15),
                Gender = "Male",
                Email = "student@example.com",
                PhoneNumber = "9876543210",
                Department = "Computer Science"
            };
        }

        // TEST 1: Null student
        [Fact]
        public async Task CreateAsync_NullStudent_ShouldThrow()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => _service.CreateAsync(null!));
        }

        // TEST 2: Empty student name
        [Fact]
        public async Task CreateAsync_EmptyName_ShouldThrow()
        {
            var student = ValidStudent();
            student.FullName = " ";

            var ex = await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateAsync(student));

            Assert.Equal("Student name is required.", ex.Message);
        }

        // TEST 3: Empty roll number
        [Fact]
        public async Task CreateAsync_EmptyRollNumber_ShouldThrow()
        {
            var student = ValidStudent();
            student.RollNumber = "";

            var ex = await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateAsync(student));

            Assert.Equal("Roll number is required.", ex.Message);
        }

        // TEST 4: Missing date of birth
        [Fact]
        public async Task CreateAsync_MissingDateOfBirth_ShouldThrow()
        {
            var student = ValidStudent();
            student.DateOfBirth = null;

            var ex = await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateAsync(student));

            Assert.Equal("Date of birth is required.", ex.Message);
        }

        // TEST 5: Future date of birth
        [Fact]
        public async Task CreateAsync_FutureDateOfBirth_ShouldThrow()
        {
            var student = ValidStudent();
            student.DateOfBirth = DateTime.Today.AddDays(1);

            var ex = await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateAsync(student));

            Assert.Equal(
                "Date of birth cannot be in the future.",
                ex.Message);
        }

        // TEST 6: Empty department
        [Fact]
        public async Task CreateAsync_EmptyDepartment_ShouldThrow()
        {
            var student = ValidStudent();
            student.Department = "";

            var ex = await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateAsync(student));

            Assert.Equal("Department is required.", ex.Message);
        }

        // TEST 7: Empty email
        [Fact]
        public async Task CreateAsync_EmptyEmail_ShouldThrow()
        {
            var student = ValidStudent();
            student.Email = "";

            var ex = await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateAsync(student));

            Assert.Equal("Email is required.", ex.Message);
        }

        // TEST 8: Empty gender
        [Fact]
        public async Task CreateAsync_EmptyGender_ShouldThrow()
        {
            var student = ValidStudent();
            student.Gender = "";

            var ex = await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateAsync(student));

            Assert.Equal("Gender is required.", ex.Message);
        }

        // TEST 9: Remove unnecessary whitespace
        [Fact]
        public async Task CreateAsync_ShouldTrimStudentDetails()
        {
            var student = ValidStudent();

            student.FullName = "  Test Student  ";
            student.RollNumber = "  STU1001  ";
            student.Email = "  student@example.com  ";
            student.Department = "  Computer Science  ";
            student.Gender = "  Male  ";
            student.PhoneNumber = "  9876543210  ";

            _repository
                .Setup(r => r.CreateAsync(It.IsAny<StudentDto>()))
                .ReturnsAsync(1);

            int result = await _service.CreateAsync(student);

            Assert.Equal(1, result);
            Assert.Equal("Test Student", student.FullName);
            Assert.Equal("STU1001", student.RollNumber);
            Assert.Equal("student@example.com", student.Email);
            Assert.Equal("Computer Science", student.Department);
            Assert.Equal("Male", student.Gender);
            Assert.Equal("9876543210", student.PhoneNumber);

            _repository.Verify(
                r => r.CreateAsync(student), Times.Once);
        }

        // TEST 10: Optional phone number
        [Fact]
        public async Task CreateAsync_NullPhoneNumber_ShouldSucceed()
        {
            var student = ValidStudent();
            student.PhoneNumber = null;

            _repository
                .Setup(r => r.CreateAsync(student))
                .ReturnsAsync(10);

            int result = await _service.CreateAsync(student);

            Assert.Equal(10, result);
            Assert.Null(student.PhoneNumber);
        }

        // TEST 11: Invalid ID for GET
        [Fact]
        public async Task GetByIdAsync_ZeroId_ShouldThrow()
        {
            var ex = await Assert.ThrowsAsync<ArgumentException>(
                () => _service.GetByIdAsync(0));

            Assert.Equal(
                "Student ID must be greater than zero.",
                ex.Message);

            _repository.Verify(
                r => r.GetByIdAsync(It.IsAny<int>()),
                Times.Never);
        }

        // TEST 12: Invalid ID for UPDATE
        [Fact]
        public async Task UpdateAsync_InvalidId_ShouldThrow()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.UpdateAsync(-1, ValidStudent()));

            _repository.Verify(
                r => r.UpdateAsync(
                    It.IsAny<int>(), It.IsAny<StudentDto>()),
                Times.Never);
        }

        // TEST 13: Invalid ID for DELETE
        [Fact]
        public async Task DeleteAsync_InvalidId_ShouldThrow()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.DeleteAsync(-1));

            _repository.Verify(
                r => r.DeleteAsync(It.IsAny<int>()),
                Times.Never);
        }

        // TEST 14: Successful update
        [Fact]
        public async Task UpdateAsync_ValidStudent_ShouldReturnTrue()
        {
            var student = ValidStudent();

            _repository
                .Setup(r => r.UpdateAsync(1, student))
                .ReturnsAsync(true);

            bool result = await _service.UpdateAsync(1, student);

            Assert.True(result);

            _repository.Verify(
                r => r.UpdateAsync(1, student), Times.Once);
        }

        // TEST 15: Update nonexistent student
        [Fact]
        public async Task UpdateAsync_NonexistentStudent_ShouldReturnFalse()
        {
            var student = ValidStudent();

            _repository
                .Setup(r => r.UpdateAsync(99999, student))
                .ReturnsAsync(false);

            bool result =
                await _service.UpdateAsync(99999, student);

            Assert.False(result);
        }

        // TEST 16: Successful delete
        [Fact]
        public async Task DeleteAsync_ValidId_ShouldReturnTrue()
        {
            _repository
                .Setup(r => r.DeleteAsync(1))
                .ReturnsAsync(true);

            bool result = await _service.DeleteAsync(1);

            Assert.True(result);

            _repository.Verify(
                r => r.DeleteAsync(1), Times.Once);
        }

        // TEST 17: Delete nonexistent student
        [Fact]
        public async Task DeleteAsync_NonexistentStudent_ShouldReturnFalse()
        {
            _repository
                .Setup(r => r.DeleteAsync(99999))
                .ReturnsAsync(false);

            bool result = await _service.DeleteAsync(99999);

            Assert.False(result);
        }

        // TEST 18: Get nonexistent student
        [Fact]
        public async Task GetByIdAsync_NonexistentStudent_ShouldReturnNull()
        {
            _repository
                .Setup(r => r.GetByIdAsync(99999))
                .ReturnsAsync((Student?)null);

            var result = await _service.GetByIdAsync(99999);

            Assert.Null(result);
        }

        // TEST 19: Empty student list
        [Fact]
        public async Task GetAllAsync_EmptyDatabase_ShouldReturnEmptyList()
        {
            _repository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<Student>());

            var result = await _service.GetAllAsync();

            Assert.Empty(result);
        }

        // TEST 20: Invalid student details during update
        [Fact]
        public async Task UpdateAsync_InvalidStudent_ShouldThrow()
        {
            var student = ValidStudent();
            student.FullName = "";

            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.UpdateAsync(1, student));

            _repository.Verify(
                r => r.UpdateAsync(
                    It.IsAny<int>(), It.IsAny<StudentDto>()),
                Times.Never);
        }
    }
}