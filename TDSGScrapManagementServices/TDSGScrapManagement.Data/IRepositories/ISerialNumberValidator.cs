namespace TDSGScrapManagement.Data.IRepositories
{
    public interface ISerialNumberValidator
    {
        Task ValidateSerialNumber(int scrapId);
    }
}