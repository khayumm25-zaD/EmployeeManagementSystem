using EmployeeManagementSystem.Models.DTOs;

namespace EmployeeManagementSystem.Services.Interfaces
{
    /// <summary>
    /// Interface for authentication services
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Register a new user
        /// </summary>
        Task<(bool Success, string Message, object? Data)> RegisterAsync(RegisterRequest request);

        /// <summary>
        /// Login a user and return JWT token
        /// </summary>
        Task<(bool Success, string Message, AuthResponse? Data)> LoginAsync(LoginRequest request);
    }
}
