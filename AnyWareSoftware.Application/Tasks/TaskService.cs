using AnyWareSoftware.Application.Common;
using AnyWareSoftware.Application.Tasks.DTOs;
using AnyWareSoftware.Domain.Tasks;

namespace AnyWareSoftware.Application.Tasks;

public class TaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly ICacheService _cacheService;
    private readonly ITaskQueue _taskQueue;

    private static string CacheKey(Guid id) => $"task:{id}";

    public TaskService(ITaskRepository taskRepository, ICacheService cacheService, ITaskQueue taskQueue)
    {
        _taskRepository = taskRepository;
        _cacheService = cacheService;
        _taskQueue = taskQueue;
    }

    public async Task<Result<TaskResponse>> CreateAsync(CreateTaskRequest request, Guid userId, CancellationToken ct = default)
    {
        if (!Enum.TryParse<TaskPriority>(request.Priority, true, out var priority))
            return Result<TaskResponse>.Failure("Invalid priority. Use Low, Medium, or High.");

        // Business logic: prevent duplicate title same day same user
        var isDuplicate = await _taskRepository.ExistsDuplicateAsync(userId, request.Title, DateTime.UtcNow.Date, ct);
        if (isDuplicate)
            return Result<TaskResponse>.Failure("A task with the same title already exists for today.");

        var task = TaskItem.Create(request.Title, request.Description, priority, userId);
        await _taskRepository.AddAsync(task, ct);
        await _taskRepository.SaveChangesAsync(ct);

        // Enqueue for background processing
        _taskQueue.Enqueue(task.Id);

        return Result<TaskResponse>.Success(MapToResponse(task));
    }

    public async Task<Result<TaskResponse>> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        // Try cache first
        var cached = await _cacheService.GetAsync<TaskResponse>(CacheKey(id), ct);
        if (cached != null)
        {
            if (cached.UserId != userId)
                return Result<TaskResponse>.Failure("Access denied.");
            return Result<TaskResponse>.Success(cached);
        }

        var task = await _taskRepository.GetByIdAsync(id, ct);
        if (task == null)
            return Result<TaskResponse>.Failure("Task not found.");

        if (task.UserId != userId)
            return Result<TaskResponse>.Failure("Access denied.");

        var response = MapToResponse(task);
        await _cacheService.SetAsync(CacheKey(id), response, TimeSpan.FromMinutes(10), ct);

        return Result<TaskResponse>.Success(response);
    }

    public async Task<Result<IEnumerable<TaskResponse>>> GetAllByUserAsync(Guid userId, CancellationToken ct = default)
    {
        var tasks = await _taskRepository.GetByUserIdAsync(userId, ct);

        // Business logic: sort by priority desc, then by createdAt asc
        var sorted = tasks
            .OrderByDescending(t => (int)t.Priority)
            .ThenBy(t => t.CreatedAt)
            .Select(MapToResponse);

        return Result<IEnumerable<TaskResponse>>.Success(sorted);
    }

    public async Task<Result<TaskResponse>> UpdateStatusAsync(Guid id, UpdateTaskStatusRequest request, Guid userId, CancellationToken ct = default)
    {
        if (!Enum.TryParse<Domain.Tasks.TaskStatus>(request.Status, true, out var status))
            return Result<TaskResponse>.Failure("Invalid status. Use Pending, InProgress, or Done.");

        var task = await _taskRepository.GetByIdAsync(id, ct);
        if (task == null)
            return Result<TaskResponse>.Failure("Task not found.");

        if (task.UserId != userId)
            return Result<TaskResponse>.Failure("Access denied.");

        task.UpdateStatus(status);
        await _taskRepository.SaveChangesAsync(ct);

        // Invalidate cache
        await _cacheService.RemoveAsync(CacheKey(id), ct);

        return Result<TaskResponse>.Success(MapToResponse(task));
    }

    private static TaskResponse MapToResponse(TaskItem t) =>
        new(t.Id, t.Title, t.Description, t.Status.ToString(), t.Priority.ToString(), t.UserId, t.CreatedAt, t.UpdatedAt);
}
