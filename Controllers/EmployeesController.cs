using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Models.DTOs;
using EmployeeManagementSystem.Services.Interfaces;

namespace EmployeeManagementSystem.Controllers
{
    /// <summary>
    /// Controller for employee-related operations
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        /// <summary>
        /// Constructor to initialize the controller
        /// </summary>
        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        /// <summary>
        /// Get all employees
        /// </summary>
        /// <returns>List of all employees</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<EmployeeDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ApiResponse<IEnumerable<EmployeeDto>>>> GetAllEmployees()
        {
            var (success, message, data) = await _employeeService.GetAllEmployeesAsync();

            if (!success)
            {
                return BadRequest(ApiResponse<IEnumerable<EmployeeDto>>.ErrorResponse(message));
            }

            return Ok(ApiResponse<IEnumerable<EmployeeDto>>.SuccessResponse(data, message));
        }

        /// <summary>
        /// Get employee by ID
        /// </summary>
        /// <param name="id">Employee ID</param>
        /// <returns>Employee details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> GetEmployeeById(int id)
        {
            var (success, message, data) = await _employeeService.GetEmployeeByIdAsync(id);

            if (!success)
            {
                return NotFound(ApiResponse<EmployeeDto>.ErrorResponse(message));
            }

            return Ok(ApiResponse<EmployeeDto>.SuccessResponse(data, message));
        }

        /// <summary>
        /// Create a new employee (Admin only)
        /// </summary>
        /// <param name="request">Employee creation request</param>
        /// <returns>Created employee details</returns>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> CreateEmployee([FromBody] CreateEmployeeRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(ApiResponse<EmployeeDto>.ErrorResponse("Validation failed", errors));
            }

            var (success, message, data) = await _employeeService.CreateEmployeeAsync(request);

            if (!success)
            {
                return BadRequest(ApiResponse<EmployeeDto>.ErrorResponse(message));
            }

            return CreatedAtAction(nameof(GetEmployeeById), new { id = data?.Id }, ApiResponse<EmployeeDto>.SuccessResponse(data, message));
        }

        /// <summary>
        /// Update an existing employee (Admin only)
        /// </summary>
        /// <param name="id">Employee ID</param>
        /// <param name="request">Employee update request</param>
        /// <returns>Updated employee details</returns>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> UpdateEmployee(int id, [FromBody] CreateEmployeeRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(ApiResponse<EmployeeDto>.ErrorResponse("Validation failed", errors));
            }

            var (success, message, data) = await _employeeService.UpdateEmployeeAsync(id, request);

            if (!success)
            {
                return NotFound(ApiResponse<EmployeeDto>.ErrorResponse(message));
            }

            return Ok(ApiResponse<EmployeeDto>.SuccessResponse(data, message));
        }

        /// <summary>
        /// Delete an employee (Admin only)
        /// </summary>
        /// <param name="id">Employee ID</param>
        /// <returns>Deletion confirmation</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<object>>> DeleteEmployee(int id)
        {
            var (success, message) = await _employeeService.DeleteEmployeeAsync(id);

            if (!success)
            {
                return NotFound(ApiResponse<object>.ErrorResponse(message));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, message));
        }
    }
}
