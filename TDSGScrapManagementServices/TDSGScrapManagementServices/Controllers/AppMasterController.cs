using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TDSGScrapManagement.BusinessLogic.IService;
using TDSGScrapManagement.BusinessLogic.Service;
using TDSGScrapManagement.Model.Common;
using TDSGScrapManagement.Model.Create;

namespace TDSGWarrantyClaimServices.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AppMasterController: ControllerBase
    {
        #region Properties
        private readonly IAppMasterService _appMasterService;
        private readonly IExceptionService _exceptionService;
        #endregion

        #region Constructor
        public AppMasterController(IAppMasterService appMasterService, IExceptionService exceptionService)
        {
            _appMasterService = appMasterService;
            _exceptionService = exceptionService;
        }
        #endregion

        [HttpGet("Get")]
        public async Task<IActionResult> GetList(string MasterName)
        {
            try
            {
                var getMasterList = await _appMasterService.GetJsonList(MasterName);

                return Ok(getMasterList);
            }
            catch (Exception ex) {

                SaveException(ex, "GetList");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }

           
        }

        [HttpPost("AddOrUpdate")]
        public async Task<IActionResult> AddOrUpdate(string MasterName, MasterAddOrUpdateDto MasterDto)
        {
            try
            {
                var addMasterData = await _appMasterService.AddOrUpdate(MasterName, MasterDto);

                return Ok(addMasterData);
            }
            catch(Exception ex)
            {
                SaveException(ex, "GetList");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }

            
        }

        private int GetUserId()
        {
            return int.Parse(User.Identity.Name);
        }

        private int GetDepartmentId()
        {
            return int.Parse(User.FindFirst("DepartmentId")?.Value);
        }

        private void SaveException(Exception ex, string methodName)
        {
            int userId = GetUserId();

            _exceptionService.CallException(ex, methodName, userId);
        }
    }
}
