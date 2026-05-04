using EmployeeManagementSystem.Models.DTOs;
using EmployeeManagementSystem.Models.Entities;
using EmployeeManagementSystem.Repositories.Interfaces;
using EmployeeManagementSystem.Services.Interfaces;

namespace EmployeeManagementSystem.Services
{
    /// <summary>
    /// Service for authentication operations
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;

        /// <summary>
        /// Constructor to initialize the auth service
        /// </summary>
        public AuthService(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        /// <summary>
        /// Register a new user
        /// </summary>
        public async Task<(bool Success, string Message, object? Data)> RegisterAsync(RegisterRequest request)
        {
            // Validate role
            if (request.Role != "Admin" && request.Role != "User")
            {
                return (false, "Invalid role. Role must be either 'Admin' or 'User'.", null);
            }

            // Check if email already exists
            if (await _userRepository.EmailExistsAsync(request.Email))
            {
                return (false, "Email already registered.", null);
            }

            // Check if username already exists
            if (await _userRepository.UsernameExistsAsync(request.Username))
            {
                return (false, "Username already taken.", null);
            }

            try
            {
                // Hash password
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

                // Create user
                var user = new User
                {
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = passwordHash,
                    Role = request.Role,
                    CreatedAt = DateTime.UtcNow
                };

                await _userRepository.AddAsync(user);
                await _userRepository.SaveChangesAsync();

                var userData = new
                {
                    user.Id,
                    user.Username,
                    user.Email,
                    user.Role
                };

                return (true, "User registered successfully", userData);
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred: {ex.Message}", null);
            }
        }

        /// <summary>
        /// Login a user and return JWT token
        /// </summary>
        public async Task<(bool Success, string Message, AuthResponse? Data)> LoginAsync(LoginRequest request)
        {
            try
            {
                // Find user by email
                var user = await _userRepository.GetByEmailAsync(request.Email);
                if (user == null)
                {
                    return (false, "Invalid email or password", null);
                }

                // Verify password
                var passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
                if (!passwordValid)
                {
                    return (false, "Invalid email or password", null);
                }

                // Generate token
                var token = _tokenService.GenerateToken(user.Id, user.Username, user.Email, user.Role);
                var expiresIn = _tokenService.GetTokenExpirationSeconds();

                var response = new AuthResponse
                {
                    Token = token,
                    ExpiresIn = expiresIn,
                    Username = user.Username,
                    Role = user.Role
                };

                return (true, "Login successful", response);
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred: {ex.Message}", null);
            }
        }
    }
}
