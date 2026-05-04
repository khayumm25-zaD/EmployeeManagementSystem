namespace EmployeeManagementSystem.Repositories.Interfaces
{
    /// <summary>
    /// Generic repository interface for base database operations
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    public interface IRepositoryBase<T> where T : class
    {
        /// <summary>
        /// Get entity by ID
        /// </summary>
        Task<T?> GetByIdAsync(int id);

        /// <summary>
        /// Get all entities
        /// </summary>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// Add a new entity
        /// </summary>
        Task AddAsync(T entity);

        /// <summary>
        /// Update an existing entity
        /// </summary>
        void Update(T entity);

        /// <summary>
        /// Delete an entity
        /// </summary>
        void Delete(T entity);

        /// <summary>
        /// Save changes to the database
        /// </summary>
        Task SaveChangesAsync();
    }
}
