using Microsoft.EntityFrameworkCore;
using TDSGScrapManagement.Model.Create;
using TDSGScrapManagement.Model.Models;
using TDSGScrapManagement.Model.View;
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ScrapWorkFlowDetailsViewModel>().HasNoKey();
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

    public virtual DbSet<WorkflowHistroyMaster> WorkflowHistroyMasters { get; set; }

    public virtual DbSet<WorkflowMaster> WorkflowMasters { get; set; }

    public virtual DbSet<IgMemberMaster> IgMemberMasters { get; set; }

    public virtual DbSet<DelegateMaster> DelegateMasters { get; set; }

    public virtual DbSet<QcMemberMaster> QcMemberMasters { get; set; }

    public virtual DbSet<QcMemberMasterView> QcMemberMasterViews { get; set; }

    public async Task CallScrapApproverMatrix(int userId, int scrapId, int? selectedUserId, bool? IsNa)
    {
        var userIdParam = new Microsoft.Data.SqlClient.SqlParameter("@UserId", userId);
        var scrapIdParam = new Microsoft.Data.SqlClient.SqlParameter("@ScrapId", scrapId);
        var selectedUserIdParam = new Microsoft.Data.SqlClient.SqlParameter("@SelectedUserId", selectedUserId ?? (object)DBNull.Value);
        //var IsNaParam = new Microsoft.Data.SqlClient.SqlParameter("@IsNa", IsNa ?? (object)DBNull.Value);
        
        await Database.ExecuteSqlRawAsync("EXECUTE dbo.SPP_ScrapApproverMatrix @UserId, @ScrapId, @SelectedUserId", userIdParam, scrapIdParam, selectedUserIdParam);

    }

    public async Task<List<ScrapWorkFlowDetailsViewModel>> GetScrapWorkFlowData(int scrapId)
    {
        var scrapIdParam = new Microsoft.Data.SqlClient.SqlParameter("@ScrapId", scrapId);
        return await this.Set<ScrapWorkFlowDetailsViewModel>()
            .FromSqlRaw("EXEC SPP_GetScrapWorkFlowDetails @ScrapId", scrapIdParam)
            .ToListAsync();
    }
}

