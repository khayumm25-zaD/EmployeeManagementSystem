namespace EmployeeManagementSystem.Services.Interfaces
{
    /// <summary>
    /// Interface for JWT token generation and validation
    /// </summary>
    public interface ITokenService
    {
        /// <summary>
        /// Generate JWT token for a user
        /// </summary>
        string GenerateToken(int userId, string username, string email, string role);

        /// <summary>
        /// Get token expiration time in seconds
        /// </summary>
        int GetTokenExpirationSeconds();
    }
}
