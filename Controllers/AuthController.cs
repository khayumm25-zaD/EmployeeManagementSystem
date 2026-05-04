using Microsoft.AspNetCore.Mvc;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Models.DTOs;
using EmployeeManagementSystem.Services.Interfaces;

namespace EmployeeManagementSystem.Controllers
{
    /// <summary>
    /// Controller for authentication-related operations
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        /// <summary>
        /// Constructor to initialize the controller
        /// </summary>
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Register a new user
        /// </summary>
        /// <param name="request">Registration request</param>
        /// <returns>Registered user details</returns>
        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<object>>> Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(ApiResponse<object>.ErrorResponse("Validation failed", errors));
            }

            var (success, message, data) = await _authService.RegisterAsync(request);

            if (!success)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse(message));
            }

            return CreatedAtAction(nameof(Register), ApiResponse<object>.SuccessResponse(data, message));
        }

        /// <summary>
        /// Login a user and get JWT token
        /// </summary>
        /// <param name="request">Login request</param>
        /// <returns>JWT token and user details</returns>
        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ApiResponse<AuthResponse>>> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(ApiResponse<AuthResponse>.ErrorResponse("Validation failed", errors));
            }

            var (success, message, data) = await _authService.LoginAsync(request);

            if (!success)
            {
                return Unauthorized(ApiResponse<AuthResponse>.ErrorResponse(message));
            }

            return Ok(ApiResponse<AuthResponse>.SuccessResponse(data, message));
        }
    }
}
