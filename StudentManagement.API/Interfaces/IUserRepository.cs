using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);

    Task<bool> EmailExistsAsync(string email);

    Task<int> CreateAsync(User user);

    Task<int?> GetRoleIdAsync(string roleName);
}