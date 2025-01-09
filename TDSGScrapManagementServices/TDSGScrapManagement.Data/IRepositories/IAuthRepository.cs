using TDSGScrapManagement.Model.View;

namespace TDSGScrapManagement.Data.IRepositories
{
    public interface IAuthRepository
    {
        Task<UserModel> Login(string email);
    }
}
