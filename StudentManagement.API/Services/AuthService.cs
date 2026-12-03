using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly PasswordService _passwordService;
    private readonly JwtService _jwtService;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUserRepository userRepository,
        PasswordService passwordService,
        JwtService jwtService,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _jwtService = jwtService;
        _configuration = configuration;
    }

    public async Task<AuthResponse> RegisterAsync(
        RegisterRequest request)
    {
        if (request.DateOfBirth == default ||
            request.DateOfBirth.Date > DateTime.UtcNow.Date)
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Invalid date of birth."
            };
        }

        string email = request.Email.Trim().ToLowerInvariant();

        if (await _userRepository.EmailExistsAsync(email))
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Email already exists."
            };
        }

        var roleId = await _userRepository
            .GetRoleIdAsync("Student");

        if (roleId == null)
        {
            throw new InvalidOperationException(
                "Student role is not configured.");
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            DateOfBirth = request.DateOfBirth.Date,
            Email = email,
            RoleId = roleId.Value,
            RoleName = "Student",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = _passwordService
            .HashPassword(user, request.Password);

        user.UserId = await _userRepository.CreateAsync(user);

        return new AuthResponse
        {
            Success = true,
            Message = "Registration successful.",
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.RoleName
        };
    }

    public async Task<AuthResponse> LoginAsync(
        LoginRequest request)
    {
        string email = request.Email.Trim().ToLowerInvariant();

        var user = await _userRepository
            .GetByEmailAsync(email);

        if (user == null || !user.IsActive ||
            !_passwordService.VerifyPassword(
                user, request.Password))
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Invalid email or password."
            };
        }

        string token = _jwtService.GenerateToken(user);

        int expiryMinutes = _configuration
            .GetValue<int>("Jwt:ExpiryMinutes", 60);

        return new AuthResponse
        {
            Success = true,
            Message = "Login successful.",
            Token = token,
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.RoleName,
            ExpiresAt = DateTime.UtcNow
                .AddMinutes(expiryMinutes)
        };
    }
}