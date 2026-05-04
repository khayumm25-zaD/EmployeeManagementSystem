namespace EmployeeManagementSystem.Models.DTOs
{
    /// <summary>
    /// Data Transfer Object for authentication response
    /// </summary>
    public class AuthResponse
    {
        /// <summary>
        /// JWT token for API authentication
        /// </summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// Token expiration time in seconds
        /// </summary>
        public int ExpiresIn { get; set; }

        /// <summary>
        /// Authenticated user's username
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// User's role (Admin or User)
        /// </summary>
        public string Role { get; set; } = string.Empty;
    }
}
