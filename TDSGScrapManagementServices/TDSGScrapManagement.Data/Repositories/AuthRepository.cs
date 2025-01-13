using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TDSGScrapManagement.Data.Extensions;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model.View;
using static TDSGScrapManagement.Model.Common.Enums;
using TDSGScrapManagement.Model;

namespace TDSGScrapManagement.Data.Repositories
{
    public class AuthRepository: IAuthRepository
    {
        #region Properties
        private readonly TDSGMasterDbContext _masterContext;
        private readonly ISprocRepository _sprocRepository;
        private readonly IConfiguration _configuration;
        #endregion

        #region Constructor
        public AuthRepository(TDSGMasterDbContext masterContext, TDSGScrapManagementDbContext context, IConfiguration configuration)
        {
            _masterContext = masterContext;
            _sprocRepository = new SprocRepository(context);
            _configuration = configuration;
        }
        #endregion

        #region public method
        public async Task<UserModel> Login(string email)
        {
            var employee = _masterContext.EmployeeMasters.Where(x => x.Email == email && x.IsActive).FirstOrDefault();
            if (employee == null)
            {
                return null;
            }

            var command = _sprocRepository
                .GetStoredProcedure(StoreProcedureNamesEnum.SPP_GetUserRole.ToString())
                .WithSqlParams(("@employeeId", employee.EmployeeID));

            var userRole = await command.ExecuteStoredProcedureAsync<RoleMasterModal>();
            var role = userRole[0];

            var key = _configuration.GetValue<string>("JwtConfig:Key");
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, employee.EmployeeID.ToString()),
                    new Claim(ClaimTypes.Email, employee.Email),
                    new Claim(ClaimTypes.Role, role.RoleCode)
                }),
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = new SigningCredentials(
                                      new SymmetricSecurityKey(keyBytes),
                                      SecurityAlgorithms.HmacSha256Signature),
                // Audience = _configuration.GetValue<string>("JwtConfig:Audience"),
                // Issuer = _configuration.GetValue<string>("JwtConfig:Issuer"),
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return new UserModel()
            {
                UserId = employee.EmployeeID,
                UserName = employee.EmployeeName,
                RoleCode = role.RoleCode,
                Email = employee.Email,
                Token = tokenHandler.WriteToken(token)
            };
        }
        #endregion
    }
}
