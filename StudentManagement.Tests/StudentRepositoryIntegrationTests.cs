using Microsoft.Extensions.Configuration;
using StudentManagement.API.Data;
using StudentManagement.API.DTOs;
using StudentManagement.API.Repositories;
using Xunit;

namespace StudentManagement.Tests
{
    public class StudentRepositoryIntegrationTests
    {
        private readonly StudentRepository _repository;
        private readonly DbConnectionFactory _factory;

        public StudentRepositoryIntegrationTests()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            _factory = new DbConnectionFactory(configuration);
            _repository = new StudentRepository(_factory);
        }

        // Generate unique test student
        private static StudentDto CreateTestStudent()
        {
            string uniqueId = Guid.NewGuid()
                .ToString("N").Substring(0, 12);

            return new StudentDto
            {
                RollNumber = "TST" + uniqueId,
                FullName = "Integration Test Student",
                DateOfBirth = new DateTime(2004, 6, 15),
                Gender = "Male",
                Email = $"test{uniqueId}@example.com",
                PhoneNumber = "9876543210",
                Department = "Computer Science"
            };
        }

        // Remove only the record created by the test
        private async Task CleanupAsync(string rollNumber)
        {
            using var connection = _factory.CreateConnection();

            await connection.OpenAsync();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                DELETE FROM dbo.Students
                WHERE RollNumber = @RollNumber";

            command.Parameters.Add(
                "@RollNumber",
                System.Data.SqlDbType.VarChar, 20
            ).Value = rollNumber;

            await command.ExecuteNonQueryAsync();
        }

        // TEST 1: Create student
        [Fact]
        public async Task CreateAsync_ShouldInsertStudent()
        {
            var student = CreateTestStudent();

            try
            {
                int id = await _repository.CreateAsync(student);

                Assert.True(id > 0);

                var result = await _repository.GetByIdAsync(id);

                Assert.NotNull(result);
                Assert.Equal(student.RollNumber, result.RollNumber);
            }
            finally
            {
                await CleanupAsync(student.RollNumber);
            }
        }

        // TEST 2: Get student by ID
        [Fact]
        public async Task GetByIdAsync_ShouldReturnStudent()
        {
            var student = CreateTestStudent();

            try
            {
                int id = await _repository.CreateAsync(student);

                var result = await _repository.GetByIdAsync(id);

                Assert.NotNull(result);
                Assert.Equal(id, result.StudentId);
                Assert.Equal(student.FullName, result.FullName);
                Assert.Equal(student.Email, result.Email);
            }
            finally
            {
                await CleanupAsync(student.RollNumber);
            }
        }

        // TEST 3: Get all students
        [Fact]
        public async Task GetAllAsync_ShouldReturnCreatedStudent()
        {
            var student = CreateTestStudent();

            try
            {
                int id = await _repository.CreateAsync(student);

                var students = await _repository.GetAllAsync();

                Assert.NotNull(students);

                Assert.Contains(students,
                    s => s.StudentId == id);
            }
            finally
            {
                await CleanupAsync(student.RollNumber);
            }
        }

        // TEST 4: Update student
        [Fact]
        public async Task UpdateAsync_ShouldModifyStudent()
        {
            var student = CreateTestStudent();

            try
            {
                int id = await _repository.CreateAsync(student);

                student.FullName = "Updated Test Student";
                student.Department = "Information Technology";

                bool updated = await _repository.UpdateAsync(
                    id, student);

                Assert.True(updated);

                var result = await _repository.GetByIdAsync(id);

                Assert.NotNull(result);
                Assert.Equal("Updated Test Student",
                    result.FullName);

                Assert.Equal("Information Technology",
                    result.Department);
            }
            finally
            {
                await CleanupAsync(student.RollNumber);
            }
        }

        // TEST 5: Delete student
        [Fact]
        public async Task DeleteAsync_ShouldRemoveStudent()
        {
            var student = CreateTestStudent();

            try
            {
                int id = await _repository.CreateAsync(student);

                bool deleted = await _repository.DeleteAsync(id);

                Assert.True(deleted);

                var result = await _repository.GetByIdAsync(id);

                Assert.Null(result);
            }
            finally
            {
                await CleanupAsync(student.RollNumber);
            }
        }

        // TEST 6: Invalid student ID
        [Fact]
        public async Task GetByIdAsync_InvalidId_ShouldReturnNull()
        {
            var result = await _repository.GetByIdAsync(-1);

            Assert.Null(result);
        }

        // TEST 7: Update nonexistent student
        [Fact]
        public async Task UpdateAsync_InvalidId_ShouldReturnFalse()
        {
            var student = CreateTestStudent();

            bool result = await _repository.UpdateAsync(
                -1, student);

            Assert.False(result);
        }

        // TEST 8: Delete nonexistent student
        [Fact]
        public async Task DeleteAsync_InvalidId_ShouldReturnFalse()
        {
            bool result = await _repository.DeleteAsync(-1);

            Assert.False(result);
        }
    }
}