using AnyWareSoftware.Domain.Common;

namespace AnyWareSoftware.Domain.Tasks
{
    public class TaskItem : BaseEntity
    {
        public string Title { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public TaskStatus Status { get; private set; }
        public TaskPriority Priority { get; private set; }
        public Guid UserId { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        private TaskItem() { } // EF Core

        public static TaskItem Create(string title, string description, TaskPriority priority, Guid userId)
        {
            return new TaskItem
            {
                Title = title,
                Description = description,
                Status = TaskStatus.Pending,
                Priority = priority,
                UserId = userId
            };
        }

        public void UpdateStatus(TaskStatus newStatus)
        {
            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkInProgress()
        {
            Status = TaskStatus.InProgress;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public enum TaskStatus
    {
        Pending,
        InProgress,
        Done
    }

    public enum TaskPriority
    {
        Low = 1,
        Medium = 2,
        High = 3
    }
}
