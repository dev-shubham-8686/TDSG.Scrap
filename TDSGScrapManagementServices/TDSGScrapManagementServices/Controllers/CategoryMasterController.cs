using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TDSGScrapManagement.BusinessLogic.IService;
using TDSGScrapManagement.Model.Common;

namespace TDSGWarrantyClaimServices.Controllers
{
    [Authorize]
    [Route("api/categotymaster")]
    [ApiController]
    public class CategoryMasterController: ControllerBase
    {
        #region Properties
        private readonly ICategoryMasterService _categoryMasterService;
        #endregion

        #region Constructor
        public CategoryMasterController(ICategoryMasterService categoryMasterService)
        {
            _categoryMasterService = categoryMasterService;
        }
        #endregion

        [HttpGet]
        public async Task<IActionResult> GeAllAsync()
        {
            try
            {
                var result = await _categoryMasterService.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }
    }
}
