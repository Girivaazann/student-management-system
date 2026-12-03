using System.Data;
using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly DbConnectionFactory _factory;

        public StudentRepository(DbConnectionFactory factory)
        {
            _factory = factory;
        }

        // READ: Get all students
        public async Task<List<Student>> GetAllAsync()
        {
            var students = new List<Student>();

            using var connection = _factory.CreateConnection();

            using var command = new SqlCommand(
                "dbo.usp_GetStudents", connection);

            command.CommandType = CommandType.StoredProcedure;

            await connection.OpenAsync();

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                students.Add(MapStudent(reader));
            }

            return students;
        }

        // READ: Get student by ID
        public async Task<Student?> GetByIdAsync(int studentId)
        {
            using var connection = _factory.CreateConnection();

            using var command = new SqlCommand(
                "dbo.usp_GetStudentById", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(
                "@StudentId", SqlDbType.Int).Value = studentId;

            await connection.OpenAsync();

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapStudent(reader);
            }

            return null;
        }

        // CREATE: Insert a student
        public async Task<int> CreateAsync(StudentDto student)
        {
            using var connection = _factory.CreateConnection();

            using var command = new SqlCommand(
                "dbo.usp_CreateStudent", connection);

            command.CommandType = CommandType.StoredProcedure;

            AddStudentParameters(command, student);

            await connection.OpenAsync();

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        // UPDATE: Modify a student
        public async Task<bool> UpdateAsync(
            int studentId, StudentDto student)
        {
            using var connection = _factory.CreateConnection();

            using var command = new SqlCommand(
                "dbo.usp_UpdateStudent", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(
                "@StudentId", SqlDbType.Int).Value = studentId;

            AddStudentParameters(command, student);

            await connection.OpenAsync();

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result) > 0;
        }

        // DELETE: Remove a student
        public async Task<bool> DeleteAsync(int studentId)
        {
            using var connection = _factory.CreateConnection();

            using var command = new SqlCommand(
                "dbo.usp_DeleteStudent", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(
                "@StudentId", SqlDbType.Int).Value = studentId;

            await connection.OpenAsync();

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result) > 0;
        }

        // Common method for adding SQL parameters
        private static void AddStudentParameters(
            SqlCommand command, StudentDto student)
        {
            command.Parameters.Add(
                "@RollNumber", SqlDbType.VarChar, 20)
                .Value = student.RollNumber;

            command.Parameters.Add(
                "@FullName", SqlDbType.NVarChar, 100)
                .Value = student.FullName;

            command.Parameters.Add(
                "@DateOfBirth", SqlDbType.Date)
                .Value = student.DateOfBirth
                    ?? throw new ArgumentException(
                        "Date of birth is required.");

            command.Parameters.Add(
                "@Gender", SqlDbType.VarChar, 10)
                .Value = student.Gender;

            command.Parameters.Add(
                "@Email", SqlDbType.NVarChar, 254)
                .Value = student.Email;

            command.Parameters.Add(
                "@PhoneNumber", SqlDbType.VarChar, 15)
                .Value = (object?)student.PhoneNumber
                    ?? DBNull.Value;

            command.Parameters.Add(
                "@Department", SqlDbType.NVarChar, 100)
                .Value = student.Department;
        }

        // Convert SQL records into Student objects
        private static Student MapStudent(SqlDataReader reader)
        {
            return new Student
            {
                StudentId = Convert.ToInt32(reader["StudentId"]),

                UserId = reader["UserId"] == DBNull.Value
                    ? null
                    : Convert.ToInt32(reader["UserId"]),

                RollNumber = Convert.ToString(
                    reader["RollNumber"]) ?? string.Empty,

                FullName = Convert.ToString(
                    reader["FullName"]) ?? string.Empty,

                DateOfBirth = Convert.ToDateTime(
                    reader["DateOfBirth"]),

                Gender = Convert.ToString(
                    reader["Gender"]) ?? string.Empty,

                Email = Convert.ToString(
                    reader["Email"]) ?? string.Empty,

                PhoneNumber = reader["PhoneNumber"] == DBNull.Value
                    ? null
                    : Convert.ToString(reader["PhoneNumber"]),

                Department = Convert.ToString(
                    reader["Department"]) ?? string.Empty,

                AdmissionDate = Convert.ToDateTime(
                    reader["AdmissionDate"]),

                IsActive = Convert.ToBoolean(reader["IsActive"]),

                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
            };
        }
    }
}