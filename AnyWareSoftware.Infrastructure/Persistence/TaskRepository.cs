using AnyWareSoftware.Domain.Tasks;
using Microsoft.EntityFrameworkCore;

namespace AnyWareSoftware.Infrastructure.Persistence
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context) => _context = context;

        public Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            _context.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);
        public async Task<IEnumerable<TaskItem>> GetByUserIdAsync(Guid userId, CancellationToken ct = default) =>
            await _context.Tasks.Where(t => t.UserId == userId).ToListAsync(ct);
        public Task<bool> ExistsDuplicateAsync(Guid userId, string title, DateTime date, CancellationToken ct = default) =>
            _context.Tasks.AnyAsync(t =>
                t.UserId == userId &&
                t.Title.ToLower() == title.ToLower() &&
                t.CreatedAt.Date == date.Date, ct);
        public async Task AddAsync(TaskItem task, CancellationToken ct = default) =>
            await _context.Tasks.AddAsync(task, ct);
        public Task SaveChangesAsync(CancellationToken ct = default) =>
            _context.SaveChangesAsync(ct);
    }
}
