using Microsoft.AspNetCore.Mvc;
using TDSGScrapManagement.BusinessLogic.IService;
using TDSGScrapManagement.Model.Create;

namespace TDSGWarrantyClaimServices.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController
    {
        #region Properties
        private readonly IAuthService _authService;
        #endregion

        #region Constructor
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        #endregion

        [HttpPost("login")]
        public async Task<IResult> Login([FromBody] LoginModel loginModel)
        {
            var response = await _authService.Login(loginModel);
            return Results.Ok(response);
        }
    }
}
