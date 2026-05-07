using AnyWareSoftware.Application.Common;
using AnyWareSoftware.Domain.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AnyWareSoftware.Infrastructure.BackgroundServices
{
    public class TaskProcessingWorker : BackgroundService
    {
        private readonly ITaskQueue _queue;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<TaskProcessingWorker> _logger;

        public TaskProcessingWorker(ITaskQueue queue, IServiceScopeFactory scopeFactory, ILogger<TaskProcessingWorker> logger)
        {
            _queue = queue;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Task processing worker started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                if (_queue.TryDequeue(out var taskId))
                {
                    await ProcessTaskAsync(taskId, stoppingToken);
                }
                else
                {
                    await Task.Delay(500, stoppingToken);
                }
            }
        }

        private async Task ProcessTaskAsync(Guid taskId, CancellationToken ct)
        {
            try
            {
                _logger.LogInformation("Processing task {TaskId}...", taskId);

                // Simulate some processing time
                await Task.Delay(1000, ct);

                using var scope = _scopeFactory.CreateScope();
                var taskRepo = scope.ServiceProvider.GetRequiredService<ITaskRepository>();

                var task = await taskRepo.GetByIdAsync(taskId, ct);
                if (task != null && task.Status == Domain.Tasks.TaskStatus.Pending)
                {
                    task.MarkInProgress();
                    await taskRepo.SaveChangesAsync(ct);
                    _logger.LogInformation("Task {TaskId} moved to InProgress by background worker.", taskId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing task {TaskId}.", taskId);
            }
        }
    }
}
