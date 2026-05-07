namespace AnyWareSoftware.Application.Common
{
    public interface ITaskQueue
    {
        void Enqueue(Guid taskId);
        bool TryDequeue(out Guid taskId);
    }
}
