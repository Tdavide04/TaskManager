using TaskManager.Models;

namespace TaskManager.Repositories
{
    public interface ITaskRepository : IRepository<TaskItem>
    {
        Task<IEnumerable<TaskItem>> GetByUserIdAsync(int userId);
        Task<IEnumerable<TaskItem>> GetByCategoryIdAsync(int categoryId);
        Task<IEnumerable<TaskItem>> GetByStatusAsync(int userId, TaskItemStatus status);
        Task<IEnumerable<TaskItem>> GetByPriorityAsync(int userId, TaskItemPriority priority);
    }
}
