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
        private readonly TDSGScrapManagementDbContext _sprocRepository;
        private readonly IConfiguration _configuration;
        #endregion

        #region Constructor
        public AuthRepository(TDSGScrapManagementDbContext context, IConfiguration configuration)
        {
            _sprocRepository = context;
            _configuration = configuration;
        }
        #endregion

        #region public method
        public async Task<UserModel> Login(string email)
        {
            try
            {
                var employee = _sprocRepository.EmployeeViews.Where(x => x.Email == email).FirstOrDefault();
                if (employee == null)
                {
                    return null;
                }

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
                    new Claim("DepartmentId", employee.DepartmentID.ToString() ?? "")
                    }),
                    Expires = DateTime.UtcNow.AddMinutes(30),
                    SigningCredentials = new SigningCredentials(
                                          new SymmetricSecurityKey(keyBytes),
                                          SecurityAlgorithms.HmacSha256Signature),
                };
                var token = tokenHandler.CreateToken(tokenDescriptor);

                return new UserModel()
                {
                    EmployeeId = employee.EmployeeID,
                    EmployeeName = employee.EmployeeName,
                    RoleCode = role.RoleCode,
                    Email = employee.Email,
                    Token = tokenHandler.WriteToken(token),
                    EmployeeDepartment = employee.Department,
                    EmployeeDivision = employee.Division,
                    DepartmentId = employee.DepartmentID,
                    DivisionId = employee.DivisionID,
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
