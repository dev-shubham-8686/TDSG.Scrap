using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model;
using TDSGScrapManagement.Model.Models;
using TDSGScrapManagement.Model.View;

namespace TDSGScrapManagement.Data.Repositories
{
    public class AuthRepository : IAuthRepository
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

                if (getRole == null)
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

                if (chkUserEntry == null)
                {
                    _context.UserRoleMasters.Add(new UserRoleMaster { EmployeeId = employee.EmployeeID, RoleId = roleId });
                    _context.SaveChanges();
                }

                var role = _context.UserRoleMasters
                    .Join(
                        _context.RoleMasters,
                        userRole => userRole.RoleId,
                        role => role.RoleId,
                        (userRole, role) => new { userRole, role }
                    )
                    .Where(x => x.userRole.EmployeeId == employee.EmployeeID)
                    .Select(x => new
                    {
                        RoleId = x.role.RoleId,
                        RoleName = x.role.RoleName,
                        RoleCode = x.role.RoleCode
                    })
                    .FirstOrDefault();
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
                    IsAdmin = role.RoleCode == "admin",
                    IsFromIGTeam = (memberOfIG != null && memberOfIG.Id > 0)
                };

            }
            catch (Exception ex)
            {
                _exceptionRepository.CallException(ex, "Login", userId);
                return null;
            }
        }
        #endregion
    }
}
