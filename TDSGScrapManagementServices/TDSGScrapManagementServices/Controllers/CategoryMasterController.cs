using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TDSGScrapManagement.BusinessLogic.IService;
using TDSGScrapManagement.Model.Common;

namespace TDSGWarrantyClaimServices.Controllers
{
    [Authorize]
    [Route("api/categotymaster")]
    [ApiController]
    public class CategoryMasterController: Controller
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
        public async Task<IResult> GeAllAsync()
        {
            try
            {
                var result = await _categoryMasterService.GetAllAsync();
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }
    }
}
