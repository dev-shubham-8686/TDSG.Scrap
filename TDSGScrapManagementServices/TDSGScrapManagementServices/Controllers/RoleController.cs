using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TDSGScrapManagement.BusinessLogic.IService;
using TDSGScrapManagement.Model.Common;

namespace TDSGWarrantyClaimServices.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController
    {
        #region Properties
        private readonly IRoleService _roleService;
        #endregion

        #region Constructor
        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }
        #endregion

        [HttpGet("GetRoles")]
        public async Task<ResponseModel> GetRoles()
        {
            return await _roleService.GetRoles();
        }
    }
}
