using System.Collections.Concurrent;
using TDSGScrapManagement.Data.IRepositories;

namespace TDSGScrapManagement.Data.Repositories
{
    public class SerialValidationQueue : ISerialValidationQueue
    {
        private readonly ConcurrentQueue<int> _queue = new();
        private readonly SemaphoreSlim _signal = new(0);

        public void Enqueue(int scrapId)
        {
            _queue.Enqueue(scrapId);
            _signal.Release();
        }

        public async Task<int> WaitForItemAsync(CancellationToken cancellationToken)
        {
            await _signal.WaitAsync(cancellationToken);
            _queue.TryDequeue(out var scrapId);
            return scrapId;
        }
    }
}