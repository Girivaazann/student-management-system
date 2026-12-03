using StudentManagement.API.Models;
using StudentManagement.API.DTOs;

namespace StudentManagement.API.Interfaces
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllAsync();

        Task<Student?> GetByIdAsync(int studentId);

        Task<int> CreateAsync(StudentDto student);

        Task<bool> UpdateAsync(
            int studentId, StudentDto student);

        Task<bool> DeleteAsync(int studentId);
    }
}