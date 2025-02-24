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
using TDSGScrapManagement.Model.Models;

namespace TDSGScrapManagement.Data.Repositories
{
    public class AuthRepository: IAuthRepository
    {
        #region Properties
        private readonly TDSGMasterDbContext _masterContext;
        private readonly TDSGScrapManagementDbContext _sprocRepository;
        private readonly IConfiguration _configuration;
        #endregion

        #region Constructor
        public AuthRepository(TDSGMasterDbContext masterContext, TDSGScrapManagementDbContext context, IConfiguration configuration)
        {
            _masterContext = masterContext;
            _sprocRepository = context;
            _configuration = configuration;
        }
        #endregion

        #region public method
        public async Task<UserModel> Login(string email)
        {
            try
            {
                var employee = _masterContext.EmployeeMasters.Where(x => x.Email == email && x.IsActive).FirstOrDefault();
                if (employee == null)
                {
                    return null;
                }

                #region No Use
                //var command = _sprocRepository
                //    .GetStoredProcedure(StoreProcedureNamesEnum.SPP_GetUserRole.ToString())
                //    .WithSqlParams(("@employeeId", employee.EmployeeID));

                //var userRole = await command.ExecuteStoredProcedureAsync<RoleMasterModal>();
                //var role = userRole[0];
                #endregion

                // Retrieve the role using LINQ to join tables
                var role = (from userRoleMaster in _sprocRepository.UserRoleMasters
                            join roleMaster in _sprocRepository.RoleMasters on userRoleMaster.RoleId equals roleMaster.RoleId
                            where userRoleMaster.EmployeeId == employee.EmployeeID
                            select new
                            {
                                RoleId = roleMaster.RoleId,
                                RoleName = roleMaster.RoleName,
                                RoleCode = roleMaster.RoleCode,
                            }).FirstOrDefault();

                if (role == null)
                {
                    return null;
                }

                var empDeptData = (from dept in _masterContext.DepartmentMasters
                                   join division in _masterContext.DivisionMasters on dept.DivisionID equals division.DivisionID
                                   where dept.DepartmentID == employee.DepartmentID
                                   select new
                                   {
                                       DepartmentName = dept.Name,
                                       DivisionName = division.Name,
                                       DepartmentId = dept.DepartmentID,
                                       DivisionId = dept.DivisionID
                                   }).FirstOrDefault();

                if(empDeptData == null)
                {
                    return null;
                }

                var memberOfIG = _sprocRepository.IgMemberMasters.Where(c => c.UserId == employee.EmployeeID && c.IsActive == true).FirstOrDefault();

                var key = _configuration.GetValue<string>("JwtConfig:Key");
                var keyBytes = Encoding.UTF8.GetBytes(key);
                var tokenHandler = new JwtSecurityTokenHandler();
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                    new Claim(ClaimTypes.Name, employee.EmployeeID.ToString()),
                    new Claim(ClaimTypes.Email, employee.Email),
                    new Claim(ClaimTypes.Role, role.RoleCode),
                    new Claim("DepartmentId", empDeptData.DepartmentId.ToString() ?? "")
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
                    EmployeeId = employee.EmployeeID,
                    EmployeeName = employee.EmployeeName,
                    RoleCode = role.RoleCode,
                    Email = employee.Email,
                    Token = tokenHandler.WriteToken(token),
                    EmployeeDepartment = empDeptData.DepartmentName,
                    EmployeeDivision = empDeptData.DivisionName,
                    DepartmentId = empDeptData.DepartmentId,
                    DivisionId = empDeptData.DivisionId,
                    IsAdmin = role.RoleCode == "admin" ? true : false,
                    IsFromIGTeam = (memberOfIG != null && memberOfIG.Id > 0) ? true : false
                };

            }
            catch(Exception ex)
            {
                return null;
            }
        }
        #endregion
    }
}
