using AnyWareSoftware.Application.Common;
using System.Collections.Concurrent;

namespace AnyWareSoftware.Infrastructure.BackgroundServices
{
    public class InMemoryTaskQueue : ITaskQueue
    {
        private readonly ConcurrentQueue<Guid> _queue = new();
        public void Enqueue(Guid taskId) => _queue.Enqueue(taskId);
        public bool TryDequeue(out Guid taskId) => _queue.TryDequeue(out taskId);
    }
}
