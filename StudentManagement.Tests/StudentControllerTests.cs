using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using StudentManagement.API.Controllers;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.Tests
{
    public class StudentControllerTests
    {
        private readonly Mock<IStudentService> _service;
        private readonly StudentsController _controller;

        public StudentControllerTests()
        {
            _service = new Mock<IStudentService>();
            _controller = new StudentsController(_service.Object);
        }

        private static StudentDto CreateValidDto()
        {
            return new StudentDto
            {
                RollNumber = "TEST001",
                FullName = "Test Student",
                DateOfBirth = new DateTime(2004, 6, 15),
                Gender = "Male",
                Email = "test@example.com",
                PhoneNumber = "9876543210",
                Department = "Computer Science"
            };
        }

        // TEST 1: Get all students
        [Fact]
        public async Task GetAll_ShouldReturnOk()
        {
            var students = new List<Student>
            {
                new Student
                {
                    StudentId = 1,
                    FullName = "Test Student"
                }
            };

            _service.Setup(s => s.GetAllAsync())
                .ReturnsAsync(students);

            var result = await _controller.GetAll();

            var response = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, response.StatusCode);
            Assert.Same(students, response.Value);
        }

        // TEST 2: Get empty student list
        [Fact]
        public async Task GetAll_EmptyList_ShouldReturnOk()
        {
            _service.Setup(s => s.GetAllAsync())
                .ReturnsAsync(new List<Student>());

            var result = await _controller.GetAll();

            var response = Assert.IsType<OkObjectResult>(result);

            var students = Assert.IsType<List<Student>>(
                response.Value);

            Assert.Empty(students);
        }

        // TEST 3: Get existing student
        [Fact]
        public async Task GetById_ValidId_ShouldReturnOk()
        {
            var student = new Student
            {
                StudentId = 1,
                FullName = "Test Student"
            };

            _service.Setup(s => s.GetByIdAsync(1))
                .ReturnsAsync(student);

            var result = await _controller.GetById(1);

            var response = Assert.IsType<OkObjectResult>(result);

            Assert.Same(student, response.Value);
        }

        // TEST 4: Get nonexistent student
        [Fact]
        public async Task GetById_NotFound_ShouldReturn404()
        {
            _service.Setup(s => s.GetByIdAsync(99999))
                .ReturnsAsync((Student?)null);

            var result = await _controller.GetById(99999);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        // TEST 5: Get student using invalid ID
        [Fact]
        public async Task GetById_InvalidId_ShouldReturn400()
        {
            _service.Setup(s => s.GetByIdAsync(-1))
                .ThrowsAsync(new ArgumentException(
                    "Invalid student ID."));

            var result = await _controller.GetById(-1);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        // TEST 6: Create student successfully
        [Fact]
        public async Task Create_ValidStudent_ShouldReturn201()
        {
            var student = CreateValidDto();

            _service.Setup(s => s.CreateAsync(student))
                .ReturnsAsync(10);

            var result = await _controller.Create(student);

            var response =
                Assert.IsType<CreatedAtActionResult>(result);

            Assert.Equal(201, response.StatusCode);
            Assert.Equal(nameof(StudentsController.GetById),
                response.ActionName);

            Assert.NotNull(response.RouteValues);
            Assert.Equal(10,
                Convert.ToInt32(response.RouteValues["id"]));

            _service.Verify(
                s => s.CreateAsync(student), Times.Once);
        }

        // TEST 7: Create invalid student
        [Fact]
        public async Task Create_InvalidStudent_ShouldReturn400()
        {
            var student = CreateValidDto();

            student.FullName = "";

            _service.Setup(s => s.CreateAsync(student))
                .ThrowsAsync(new ArgumentException(
                    "Student name is required."));

            var result = await _controller.Create(student);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        // TEST 8: Update existing student
        [Fact]
        public async Task Update_ValidStudent_ShouldReturn200()
        {
            var student = CreateValidDto();

            _service.Setup(s => s.UpdateAsync(1, student))
                .ReturnsAsync(true);

            var result = await _controller.Update(1, student);

            Assert.IsType<OkObjectResult>(result);

            _service.Verify(
                s => s.UpdateAsync(1, student), Times.Once);
        }

        // TEST 9: Update nonexistent student
        [Fact]
        public async Task Update_NotFound_ShouldReturn404()
        {
            var student = CreateValidDto();

            _service.Setup(s => s.UpdateAsync(99999, student))
                .ReturnsAsync(false);

            var result = await _controller.Update(99999, student);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        // TEST 10: Update invalid student
        [Fact]
        public async Task Update_InvalidStudent_ShouldReturn400()
        {
            var student = CreateValidDto();

            _service.Setup(s => s.UpdateAsync(-1, student))
                .ThrowsAsync(new ArgumentException(
                    "Invalid student ID."));

            var result = await _controller.Update(-1, student);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        // TEST 11: Delete existing student
        [Fact]
        public async Task Delete_ValidId_ShouldReturn200()
        {
            _service.Setup(s => s.DeleteAsync(1))
                .ReturnsAsync(true);

            var result = await _controller.Delete(1);

            Assert.IsType<OkObjectResult>(result);

            _service.Verify(
                s => s.DeleteAsync(1), Times.Once);
        }

        // TEST 12: Delete nonexistent student
        [Fact]
        public async Task Delete_NotFound_ShouldReturn404()
        {
            _service.Setup(s => s.DeleteAsync(99999))
                .ReturnsAsync(false);

            var result = await _controller.Delete(99999);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        // TEST 13: Delete using invalid ID
        [Fact]
        public async Task Delete_InvalidId_ShouldReturn400()
        {
            _service.Setup(s => s.DeleteAsync(-1))
                .ThrowsAsync(new ArgumentException(
                    "Invalid student ID."));

            var result = await _controller.Delete(-1);

            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}