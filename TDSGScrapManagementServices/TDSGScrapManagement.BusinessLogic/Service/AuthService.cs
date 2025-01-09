using Newtonsoft.Json;
using System.Net;
using TDSGScrapManagement.BusinessLogic.IService;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model.Common;
using TDSGScrapManagement.Model.Create;

namespace TDSGScrapManagement.BusinessLogic.Service
{
    public class AuthService: IAuthService
    {
        #region Properties
        private readonly IAuthRepository _authRepository;
        #endregion

        #region Constructors
        public AuthService(IAuthRepository authRepository)
        {
            this._authRepository = authRepository;
        }
        #endregion

        #region public method
        public async Task<ResponseModel> Login(LoginModel loginModel)
        {
            var response = new ResponseModel();
            var email = "";

            try
            {
                string decrypted = Crypto.AESDecrypt(loginModel.AuthData);
                email = JsonConvert.DeserializeObject<AuthModel>(decrypted)?.email;
                if (string.IsNullOrEmpty(email))
                {
                    return ResponseModel.ErrorResponse("Invalid credentials", HttpStatusCode.Unauthorized);
                }

                response.Data = await _authRepository.Login(email);
            }
            catch (Exception ex)
            {
                return ResponseModel.ErrorResponse("Invalid credentials", HttpStatusCode.Unauthorized);
            }

            return response;
        }
        #endregion
    }
}
