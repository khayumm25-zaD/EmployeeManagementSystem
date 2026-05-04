using Microsoft.EntityFrameworkCore;
using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models.Entities;
using EmployeeManagementSystem.Repositories.Interfaces;

namespace EmployeeManagementSystem.Repositories
{
    /// <summary>
    /// Repository implementation for Employee entity operations
    /// </summary>
    public class EmployeeRepository : RepositoryBase<Employee>, IEmployeeRepository
    {
        /// <summary>
        /// Constructor to initialize the repository
        /// </summary>
        public EmployeeRepository(ApplicationDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Check if employee email exists
        /// </summary>
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Employees.AnyAsync(e => e.Email == email);
        }

        /// <summary>
        /// Get employee by email
        /// </summary>
        public async Task<Employee?> GetByEmailAsync(string email)
        {
            return await _context.Employees.FirstOrDefaultAsync(e => e.Email == email);
        }
    }
}
