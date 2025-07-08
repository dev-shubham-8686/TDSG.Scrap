namespace TDSGScrapManagement.Data.IRepositories
{
    public interface ISerialValidationQueue
    {
        void Enqueue(int scrapId);

        Task<int> WaitForItemAsync(CancellationToken cancellationToken);
    }
}