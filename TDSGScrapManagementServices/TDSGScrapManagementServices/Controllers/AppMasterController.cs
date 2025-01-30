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

        //[HttpGet("CategoryService")]
        //public async Task<IActionResult> GeAllAsync()
        //{
        //    try
        //    {
        //        var result = await _categoryMasterService.GetAllAsync();
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ResponseModel.ErrorResponse(ex.Message));
        //    }
        //}

        [HttpGet("Get")]
        public async Task<IActionResult> GetList(string MasterName)
        {
            return Ok(await _appMasterService.GetList(MasterName));
        }

        [HttpPost("AddOrUpdate")]
        public async Task<IActionResult> AddOrUpdate(string MasterName, MasterAddOrUpdateDto MasterDto)
        {
            return Ok(await _appMasterService.AddOrUpdate(MasterName, MasterDto));
        }
    }
}
