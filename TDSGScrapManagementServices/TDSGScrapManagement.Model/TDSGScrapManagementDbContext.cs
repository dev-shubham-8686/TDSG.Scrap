using Microsoft.EntityFrameworkCore;
using TDSGScrapManagement.Model.Create;
using TDSGScrapManagement.Model.Models;
namespace TDSGScrapManagement.Model;

public partial class TDSGScrapManagementDbContext : DbContext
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


    public virtual DbSet<GeneratScrapMaster_ScrapTicketNo_Result> GeneratScrapMaster_ScrapTicketNo_Results { get; set; }

    public virtual DbSet<RoleMaster> RoleMasters { get; set; }

    public virtual DbSet<UserRoleMaster> UserRoleMasters { get; set; }

    public virtual DbSet<CategoryMaster> CategoryMasters { get; set; }  

    public virtual DbSet<SubCategoryMaster> SubCategoryMasters { get; set; }

    public virtual DbSet<MaterialTypeMaster> MaterialTypeMasters { get; set; }

    public virtual DbSet<MovementTypeMaster> MovementTypeMasters { get; set; }

    public virtual DbSet<PlantCodeMaster> PlantCodeMasters { get; set; }

    public virtual DbSet<ProductLineMaster> ProductLineMasters { get; set; }

    public virtual DbSet<SAPMaster> SAPMaster { get; set; }

    public virtual DbSet<UOMMaster> UOMMaster { get; set; }

    public virtual DbSet<ScrapMaster> ScrapMaster { get; set; }

    public virtual DbSet<ScrapMasterDetails> ScrapMasterDetails { get; set; }

    public virtual DbSet<ReUseScrapMasterDetails> ReUseScrapMasterDetails { get; set; }

    public virtual DbSet<ScrapMasterAttachment> ScrapMasterAttachments { get; set; }

    public virtual DbSet<ScrapMasterDetailsAttachment> ScrapMasterDetailsAttachments { get; set; }

    public virtual DbSet<SerialNumMaster> SerialNumMasters { get; set; }
}

