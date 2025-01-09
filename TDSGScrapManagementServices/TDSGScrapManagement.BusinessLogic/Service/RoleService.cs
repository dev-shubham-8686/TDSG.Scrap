using TDSGScrapManagement.BusinessLogic.IService;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model.Common;
using TDSGScrapManagement.Model.Models;

namespace TDSGScrapManagement.BusinessLogic.Service
{
    public class RoleService: BaseService<RoleMaster>, IRoleService
    {
        #region Properties
        private readonly IRoleRepository _roleRepository;
        #endregion

        #region Constructors
        public RoleService(IRoleRepository roleRepository)
          : base(roleRepository)
        {
            this._roleRepository = roleRepository;
        }
        #endregion

        #region public method
        public async Task<ResponseModel> GetRoles()
        {
            var roles = await _roleRepository.GetAllRoles();

            return new ResponseModel
            {
                Data = roles
            };
        }
        #endregion
    }
}
