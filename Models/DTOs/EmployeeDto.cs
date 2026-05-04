namespace EmployeeManagementSystem.Models.DTOs
{
    /// <summary>
    /// Data Transfer Object for Employee entity
    /// </summary>
    public class EmployeeDto
    {
        /// <summary>
        /// Unique identifier for the employee
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Employee's full name
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Employee's email address
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Employee's department
        /// </summary>
        public string Department { get; set; } = string.Empty;

        /// <summary>
        /// Employee's annual salary
        /// </summary>
        public decimal Salary { get; set; }
    }
}
