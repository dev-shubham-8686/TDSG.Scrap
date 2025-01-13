using System.Data.Common;
using TDSGScrapManagement.Data.Extensions;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model;
using TDSGScrapManagement.Model.Models;

namespace TDSGScrapManagement.Data.Repositories
{
    public class SprocRepository : ISprocRepository
    {
        private readonly TDSGScrapManagementDbContext _dbContext;

        public SprocRepository(TDSGScrapManagementDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public DbCommand GetStoredProcedure(string name, params (string, object)[] nameValueParams)
        {
            return _dbContext
                .LoadStoredProcedure(name)
                .WithSqlParams(nameValueParams);
        }

        public DbCommand GetStoredProcedure(string? name)
        {
            return _dbContext.LoadStoredProcedure(name);
        }

        public void LogException(Exception ex, string webmethod, int employeeId = 0, string data = "")
        {
            string? StackTrace = "";
            string message = "";

            message = ex.Message + " Inner Exception: = " + ex.InnerException?.Message;
            StackTrace = ex.StackTrace + " Inner Exception Trace: = " + ex.InnerException?.StackTrace ?? null;
            StackTrace += " || Exception object: ";
            if (!string.IsNullOrEmpty(data))
            {
                StackTrace = StackTrace + " || Data:=  " + data;
            }

            _dbContext.ExceptionLog(message, "", StackTrace, webmethod, employeeId);
        }
    }
}
