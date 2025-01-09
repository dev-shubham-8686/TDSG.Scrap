using TDSGScrapManagement.Model.Common;
using TDSGScrapManagement.Model.Create;

namespace TDSGScrapManagement.BusinessLogic.IService
{
    public interface IAuthService
    {
        Task<ResponseModel> Login(LoginModel loginModel);
    }
}
