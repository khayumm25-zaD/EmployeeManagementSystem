using EmployeeManagementSystem.Models.DTOs;
using EmployeeManagementSystem.Models.Entities;
using EmployeeManagementSystem.Repositories.Interfaces;
using EmployeeManagementSystem.Services.Interfaces;

namespace EmployeeManagementSystem.Services
{
    /// <summary>
    /// Service for employee operations
    /// </summary>
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        /// <summary>
        /// Constructor to initialize the employee service
        /// </summary>
        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        /// <summary>
        /// Get all employees
        /// </summary>
        public async Task<(bool Success, string Message, IEnumerable<EmployeeDto>? Data)> GetAllEmployeesAsync()
        {
            try
            {
                var employees = await _employeeRepository.GetAllAsync();
                var employeeDtos = employees.Select(MapToDto).ToList();
                return (true, "Employees retrieved successfully", employeeDtos);
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred: {ex.Message}", null);
            }
        }

        /// <summary>
        /// Get employee by ID
        /// </summary>
        public async Task<(bool Success, string Message, EmployeeDto? Data)> GetEmployeeByIdAsync(int id)
        {
            try
            {
                var employee = await _employeeRepository.GetByIdAsync(id);
                if (employee == null)
                {
                    return (false, "Employee not found", null);
                }

                var employeeDto = MapToDto(employee);
                return (true, "Employee retrieved successfully", employeeDto);
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred: {ex.Message}", null);
            }
        }

        /// <summary>
        /// Create a new employee
        /// </summary>
        public async Task<(bool Success, string Message, EmployeeDto? Data)> CreateEmployeeAsync(CreateEmployeeRequest request)
        {
            try
            {
                // Check if email already exists
                if (await _employeeRepository.EmailExistsAsync(request.Email))
                {
                    return (false, "An employee with this email already exists", null);
                }

                var employee = new Employee
                {
                    Name = request.Name,
                    Email = request.Email,
                    Department = request.Department,
                    Salary = request.Salary,
                    CreatedAt = DateTime.UtcNow
                };

                await _employeeRepository.AddAsync(employee);
                await _employeeRepository.SaveChangesAsync();

                var employeeDto = MapToDto(employee);
                return (true, "Employee created successfully", employeeDto);
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred: {ex.Message}", null);
            }
        }

        /// <summary>
        /// Update an existing employee
        /// </summary>
        public async Task<(bool Success, string Message, EmployeeDto? Data)> UpdateEmployeeAsync(int id, CreateEmployeeRequest request)
        {
            try
            {
                var employee = await _employeeRepository.GetByIdAsync(id);
                if (employee == null)
                {
                    return (false, "Employee not found", null);
                }

                // Check if new email already exists (if email is being changed)
                if (employee.Email != request.Email && await _employeeRepository.EmailExistsAsync(request.Email))
                {
                    return (false, "An employee with this email already exists", null);
                }

                employee.Name = request.Name;
                employee.Email = request.Email;
                employee.Department = request.Department;
                employee.Salary = request.Salary;
                employee.UpdatedAt = DateTime.UtcNow;

                _employeeRepository.Update(employee);
                await _employeeRepository.SaveChangesAsync();

                var employeeDto = MapToDto(employee);
                return (true, "Employee updated successfully", employeeDto);
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred: {ex.Message}", null);
            }
        }

        /// <summary>
        /// Delete an employee
        /// </summary>
        public async Task<(bool Success, string Message)> DeleteEmployeeAsync(int id)
        {
            try
            {
                var employee = await _employeeRepository.GetByIdAsync(id);
                if (employee == null)
                {
                    return (false, "Employee not found");
                }

                _employeeRepository.Delete(employee);
                await _employeeRepository.SaveChangesAsync();

                return (true, "Employee deleted successfully");
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred: {ex.Message}");
            }
        }

        /// <summary>
        /// Map Employee entity to EmployeeDto
        /// </summary>
        private static EmployeeDto MapToDto(Employee employee)
        {
            return new EmployeeDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Department = employee.Department,
                Salary = employee.Salary
            };
        }
    }
}
