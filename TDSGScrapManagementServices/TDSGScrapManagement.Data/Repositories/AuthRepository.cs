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
        private readonly TDSGScrapManagementDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IExceptionRepository _exceptionRepository;
        #endregion

        #region Constructor
        public AuthRepository(TDSGScrapManagementDbContext context, IConfiguration configuration, IExceptionRepository exceptionRepository)
        {
            _context = context;
            _configuration = configuration;
            _exceptionRepository = exceptionRepository;
        }
        #endregion

        #region public method
        public async Task<UserModel> Login(string email)
        {
            int userId = 0;

            try
            {
                var employee = _context.EmployeeViews.Where(x => x.Email == email).FirstOrDefault();
                if (employee == null)
                {
                    throw new Exception("User dose not exist or active.");
                }

                userId = employee.EmployeeID;

                // User is exist so pass other wise add
                int roleId = 0;

                var chkUserEntry = _context.UserRoleMasters.Where(c => c.EmployeeId == employee.EmployeeID).FirstOrDefault();

                var getRole = _context.RoleMasters.Where(c => c.RoleCode == "user").FirstOrDefault();

                if(getRole == null)
                {
                    var addRole = new RoleMaster { RoleCode = "user", RoleName = "User" };

                    _context.RoleMasters.Add(addRole);
                    _context.SaveChanges();

                    roleId = addRole.RoleId;
                }
                else
                {
                    roleId = getRole.RoleId;
                }

                if(chkUserEntry == null)
                {
                    _context.UserRoleMasters.Add(new UserRoleMaster { EmployeeId = employee.EmployeeID, RoleId = roleId });
                    _context.SaveChanges();
                }

                // Retrieve the role using LINQ to join tables
                var role = (from userRoleMaster in _context.UserRoleMasters
                            join roleMaster in _context.RoleMasters on userRoleMaster.RoleId equals roleMaster.RoleId
                            where userRoleMaster.EmployeeId == employee.EmployeeID
                            select new
                            {
                                RoleId = roleMaster.RoleId,
                                RoleName = roleMaster.RoleName,
                                RoleCode = roleMaster.RoleCode,
                            }).FirstOrDefault();

                if (role == null)
                {
                    throw new Exception("User does not assign any role.");
                }

                var memberOfIG = _context.IgMemberMasters.Where(c => c.UserId == employee.EmployeeID && c.IsActive == true).FirstOrDefault();

                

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
                _exceptionRepository.CallException(ex, "Login", userId);
                return null;
            }
        }
        #endregion
    }
}
