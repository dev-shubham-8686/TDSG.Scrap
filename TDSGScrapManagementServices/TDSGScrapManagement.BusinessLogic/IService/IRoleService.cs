using TDSGScrapManagement.Model.Common;
using TDSGScrapManagement.Model.Models;


namespace TDSGScrapManagement.BusinessLogic.IService
{
    public interface IRoleService: IBaseService<RoleMaster>
    {
        Task<ResponseModel> GetRoles();
    }
}
