using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TDSGScrapManagement.BusinessLogic.IService;
using TDSGScrapManagement.Model.Common;
using TDSGScrapManagement.Model.Create;

namespace TDSGWarrantyClaimServices.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AppMasterController: ControllerBase
    {
        #region Properties
        private readonly IAppMasterService _appMasterService;
        #endregion

        #region Constructor
        public AppMasterController(IAppMasterService appMasterService)
        {
            _appMasterService = appMasterService;
        }
        #endregion

        [HttpGet("Get")]
        public async Task<IActionResult> GetList(string MasterName)
        {
            var getMasterList = await _appMasterService.GetList(MasterName);

            return Ok(getMasterList);
        }

        [HttpPost("AddOrUpdate")]
        public async Task<IActionResult> AddOrUpdate(string MasterName, MasterAddOrUpdateDto MasterDto)
        {
            var addMasterData = await _appMasterService.AddOrUpdate(MasterName, MasterDto);

            return Ok(addMasterData);
        }
    }
}
