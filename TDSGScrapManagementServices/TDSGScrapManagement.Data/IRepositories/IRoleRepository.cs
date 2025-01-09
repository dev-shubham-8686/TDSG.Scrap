using TDSGScrapManagement.Model.Models;
using TDSGScrapManagement.Model.View;

namespace TDSGScrapManagement.Data.IRepositories
{
    public interface IRoleRepository: IBaseRepository<RoleMaster>
    {
        Task<IList<RoleMasterModal>> GetAllRoles();
    }
}
