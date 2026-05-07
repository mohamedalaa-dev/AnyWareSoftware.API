namespace AnyWareSoftware.Domain.Tasks
{
    public interface ITaskRepository
    {
        Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<IEnumerable<TaskItem>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
        Task<bool> ExistsDuplicateAsync(Guid userId, string title, DateTime date, CancellationToken ct = default);
        Task AddAsync(TaskItem task, CancellationToken ct = default);
        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
