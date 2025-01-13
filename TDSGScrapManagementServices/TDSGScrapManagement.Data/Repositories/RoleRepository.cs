using TDSGScrapManagement.Model.Models;
using TDSGScrapManagement.Data.Extensions;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model.View;
using static TDSGScrapManagement.Model.Common.Enums;
using TDSGScrapManagement.Model;

namespace TDSGScrapManagement.Data.Repositories
{
    public class RoleRepository: BaseRepository<RoleMaster>, IRoleRepository
    {
        #region Properties
        private readonly ISprocRepository _sprocRepository;
        #endregion

        #region Constructor
        public RoleRepository(TDSGScrapManagementDbContext context)
            : base(context)
        {
            _sprocRepository = new SprocRepository(context);
        }
        #endregion

        #region public method
        public async Task<IList<RoleMasterModal>> GetAllRoles()
        {
            return await _sprocRepository.GetStoredProcedure(StoreProcedureNamesEnum.SPP_GetRoles.ToString())
                .ExecuteStoredProcedureAsync<RoleMasterModal>();
        }
        #endregion
    }
}
