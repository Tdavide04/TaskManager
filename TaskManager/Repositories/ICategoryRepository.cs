using TaskManager.Models;

namespace TaskManager.Repositories
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<IEnumerable<Category>> GetByUserIdAsync(int userId);
        Task<bool> ExistsAsync(int categoryId, int userId);
    }
}
