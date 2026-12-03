using System.Data;
using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public UserRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string query = @"
            SELECT u.UserId,
                   u.FullName,
                   u.DateOfBirth,
                   u.Email,
                   u.PasswordHash,
                   u.RoleId,
                   r.RoleName,
                   u.IsActive,
                   u.CreatedAt
            FROM dbo.Users u
            INNER JOIN dbo.Roles r
                ON u.RoleId = r.RoleId
            WHERE u.Email = @Email;";

        using var command = new SqlCommand(query, connection);

        command.Parameters.Add(
            "@Email", SqlDbType.NVarChar, 254
        ).Value = email;

        await connection.OpenAsync();

        using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new User
        {
            UserId = reader.GetInt32(0),
            FullName = reader.GetString(1),
            DateOfBirth = reader.GetDateTime(2),
            Email = reader.GetString(3),
            PasswordHash = reader.GetString(4),
            RoleId = reader.GetInt32(5),
            RoleName = reader.GetString(6),
            IsActive = reader.GetBoolean(7),
            CreatedAt = reader.GetDateTime(8)
        };
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string query = @"
            SELECT COUNT(1)
            FROM dbo.Users
            WHERE Email = @Email;";

        using var command = new SqlCommand(query, connection);

        command.Parameters.Add(
            "@Email", SqlDbType.NVarChar, 254
        ).Value = email;

        await connection.OpenAsync();

        var result = await command.ExecuteScalarAsync();

        return Convert.ToInt32(result) > 0;
    }

    public async Task<int> CreateAsync(User user)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string query = @"
            INSERT INTO dbo.Users
            (
                FullName,
                DateOfBirth,
                Email,
                PasswordHash,
                RoleId,
                IsActive,
                CreatedAt
            )
            OUTPUT INSERTED.UserId
            VALUES
            (
                @FullName,
                @DateOfBirth,
                @Email,
                @PasswordHash,
                @RoleId,
                @IsActive,
                SYSUTCDATETIME()
            );";

        using var command = new SqlCommand(query, connection);

        command.Parameters.Add(
            "@FullName", SqlDbType.NVarChar, 100
        ).Value = user.FullName;

        command.Parameters.Add(
            "@DateOfBirth", SqlDbType.Date
        ).Value = user.DateOfBirth.Date;

        command.Parameters.Add(
            "@Email", SqlDbType.NVarChar, 254
        ).Value = user.Email;

        command.Parameters.Add(
            "@PasswordHash", SqlDbType.NVarChar, 512
        ).Value = user.PasswordHash;

        command.Parameters.Add(
            "@RoleId", SqlDbType.Int
        ).Value = user.RoleId;

        command.Parameters.Add(
            "@IsActive", SqlDbType.Bit
        ).Value = user.IsActive;

        await connection.OpenAsync();

        var result = await command.ExecuteScalarAsync();

        return Convert.ToInt32(result);
    }

    public async Task<int?> GetRoleIdAsync(string roleName)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string query = @"
            SELECT RoleId
            FROM dbo.Roles
            WHERE RoleName = @RoleName;";

        using var command = new SqlCommand(query, connection);

        command.Parameters.Add(
            "@RoleName", SqlDbType.VarChar, 20
        ).Value = roleName;

        await connection.OpenAsync();

        var result = await command.ExecuteScalarAsync();

        if (result == null || result == DBNull.Value)
            return null;

        return Convert.ToInt32(result);
    }
}