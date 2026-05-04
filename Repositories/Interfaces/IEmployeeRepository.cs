using EmployeeManagementSystem.Models.Entities;

namespace EmployeeManagementSystem.Repositories.Interfaces
{
    /// <summary>
    /// Repository interface for Employee entity operations
    /// </summary>
    public interface IEmployeeRepository : IRepositoryBase<Employee>
    {
        /// <summary>
        /// Check if employee email exists
        /// </summary>
        Task<bool> EmailExistsAsync(string email);

        /// <summary>
        /// Get employee by email
        /// </summary>
        Task<Employee?> GetByEmailAsync(string email);
    }
}
