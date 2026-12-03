using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface IStudentService
    {
        Task<List<Student>> GetAllAsync();

        Task<Student?> GetByIdAsync(int studentId);

        Task<int> CreateAsync(StudentDto student);

        Task<bool> UpdateAsync(
            int studentId, StudentDto student);

        Task<bool> DeleteAsync(int studentId);
    }
}