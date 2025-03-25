using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Substitute.Scheduler.Models
{
    public class TDSGScrapManagementDbContext: DbContext
    {
        public TDSGScrapManagementDbContext(string connectionString)
      : this(new DbContextOptionsBuilder<TDSGScrapManagementDbContext>()
             .UseSqlServer(connectionString, options => options.CommandTimeout(600))
             .Options)
        {

        }

        public TDSGScrapManagementDbContext()
            : base()
        {
        }

        public TDSGScrapManagementDbContext(DbContextOptions<TDSGScrapManagementDbContext> options)
            : base(options)
        {
        }

        public void ExceptionLog(string exceptionMessage, string exceptionType, string exceptionStackTrack, string webMethodName, int employeeId = 0)
        {
            var exMessage = new Microsoft.Data.SqlClient.SqlParameter("@ExceptionMessage", exceptionMessage);
            var exType = new Microsoft.Data.SqlClient.SqlParameter("@ExceptionType", exceptionType);
            var exStackTrace = new Microsoft.Data.SqlClient.SqlParameter("@ExceptionStackTrack", exceptionStackTrack);
            var webMethod = new Microsoft.Data.SqlClient.SqlParameter("@WebMethodName", webMethodName);
            var empId = new Microsoft.Data.SqlClient.SqlParameter("@EmployeeId", employeeId);

            Database.ExecuteSqlRaw("EXECUTE dbo.SPP_TraceExceptionLog @ExceptionMessage, @ExceptionType , @ExceptionStackTrack ,@WebMethodName,@EmployeeId", exMessage, exType, exStackTrace, webMethod, empId);
        }

        public virtual DbSet<AllEmployeeView> AllEmployeeViews { get; set; }

        public virtual DbSet<SubstituteView> SubstituteViews { get; set; }

        public virtual DbSet<WorkflowMaster> WorkflowMasters { get; set; }  

        public virtual DbSet<EmailLogMaster> EmailLogMasters { get; set; }

        public virtual DbSet<ScrapMaster> ScrapMasters { get; set; }
    }
}
