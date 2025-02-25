using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model;

namespace TDSGScrapManagement.Data.Repositories
{
    public class ExceptionRepository: IExceptionRepository
    {
        #region Properties
        private readonly TDSGScrapManagementDbContext _context;
        private readonly TDSGMasterDbContext _masterContext;
        private readonly string _connectionString;
        #endregion

        #region Constructor
        public ExceptionRepository(TDSGScrapManagementDbContext context, TDSGMasterDbContext masterContext, IConfiguration configuration)
        {
            _context = context;
            _masterContext = masterContext;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        #endregion

        public void CallException(Exception ex, string methodName, int userId = 0)
        {
            _context.ExceptionLog(ex.Message, "", ex?.StackTrace + ex?.InnerException, methodName ?? "", userId);
        }
    }
}
