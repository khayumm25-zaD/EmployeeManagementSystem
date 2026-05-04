using EmployeeManagementSystem.Models.DTOs;

namespace EmployeeManagementSystem.Services.Interfaces
{
    /// <summary>
    /// Interface for employee services
    /// </summary>
    public interface IEmployeeService
    {
        /// <summary>
        /// Get all employees
        /// </summary>
        Task<(bool Success, string Message, IEnumerable<EmployeeDto>? Data)> GetAllEmployeesAsync();

        /// <summary>
        /// Get employee by ID
        /// </summary>
        Task<(bool Success, string Message, EmployeeDto? Data)> GetEmployeeByIdAsync(int id);

        /// <summary>
        /// Create a new employee
        /// </summary>
        Task<(bool Success, string Message, EmployeeDto? Data)> CreateEmployeeAsync(CreateEmployeeRequest request);

        /// <summary>
        /// Update an existing employee
        /// </summary>
        Task<(bool Success, string Message, EmployeeDto? Data)> UpdateEmployeeAsync(int id, CreateEmployeeRequest request);

        /// <summary>
        /// Delete an employee
        /// </summary>
        Task<(bool Success, string Message)> DeleteEmployeeAsync(int id);
    }
}
