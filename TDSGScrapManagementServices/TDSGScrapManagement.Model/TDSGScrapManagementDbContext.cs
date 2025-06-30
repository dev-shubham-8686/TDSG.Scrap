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

        modelBuilder.Entity<ExportExcelSingleViewModel>().HasNoKey();

        modelBuilder.Entity<ExportExcelMultipleViewModel>().HasNoKey();

        modelBuilder.Entity<ExportExcelDateRangeViewModel>().HasNoKey();

        modelBuilder.Entity<SPP_ExportToScrapPdfViewModel>().HasNoKey();

        modelBuilder.Entity<SPP_ExportScrapDetailsSerialPdfDataViewModel>().HasNoKey();

        modelBuilder.Entity<SPP_ExportMaterialDocumentPdfDataDataViewModel>().HasNoKey();

        modelBuilder.Entity<SPP_ExportScrapDetailsPdfDataViewModel>().HasNoKey();

        modelBuilder.Entity<SPP_ExportReUseScrapDetailsPdfDataViewModel>().HasNoKey();

        modelBuilder.Entity<SPP_Autocomplete_Material>().HasNoKey();

    }

    public virtual DbSet<GeneratScrapMaster_ScrapTicketNo_Result> GeneratScrapMaster_ScrapTicketNo_Results { get; set; }

    public virtual DbSet<SPP_GenerateRingiNumber_Result> SPP_GenerateRingiNumber_Results { get; set; }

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

    public virtual DbSet<PlantCodeMasterView> PlantCodeMasterViews { get; set; }

    public virtual DbSet<MREF_RingiCategoryMasterView> MREF_RingiCategoryMasterViews { get; set; }

    public virtual DbSet<RingiScrapTableQtyView> RingiScrapTableQtyViews { get; set; }

    public virtual DbSet<MREF_RingiAprovalItemMasterView> MREF_RingiAprovalItemMasterViews { get; set; }

    public virtual DbSet<EmployeeView> EmployeeViews { get; set; }

    public virtual DbSet<EmailLogMaster> EmailLogMasters { get; set; }

    public virtual DbSet<AllEmployeeView> AllEmployeeViews { get; set; }

    public virtual DbSet<IgMemberMasterView> IgMemberMasterViews { get; set; }

    public virtual DbSet<DepartmentMaster> MREF_DepartmentMasterViews { get; set; }

    public virtual DbSet<DivisionMaster> MREF_DivisionMasterViews { get; set; }

    public virtual DbSet<ScrapMasterDetailsDbView> ScrapMasterDetailsDbViews { get; set; }

    public virtual DbSet<ReUseScrapMasterDetailsDbView> ReUseScrapMasterDetailsDbViews { get; set; }

    public virtual DbSet<MaterialMaster> MaterialMasters { get; set; }

    public virtual DbSet<JobRunLog> JobRunLogs { get; set; }

    public virtual DbSet<ScrapErrorView> ScrapErrorViews { get; set; }

    public virtual DbSet<GetRingiIdView> GetRingiIdViews { get; set; }

    public virtual DbSet<ScrapFlagMaster> ScrapFlagMasters { get; set; }

    public virtual DbSet<ScrapFlagMasterLog> ScrapFlagMasterLogs { get; set; }

    public async Task CallScrapApproverMatrix(int userId, int scrapId, int? selectedUserId, bool? IsNa)
    {
        var userIdParam = new Microsoft.Data.SqlClient.SqlParameter("@UserId", userId);
        var scrapIdParam = new Microsoft.Data.SqlClient.SqlParameter("@ScrapId", scrapId);
        var selectedUserIdParam = new Microsoft.Data.SqlClient.SqlParameter("@SelectedUserId", selectedUserId ?? (object)DBNull.Value);
        await Database.ExecuteSqlRawAsync("EXECUTE dbo.SPP_ScrapApproverMatrix @UserId, @ScrapId, @SelectedUserId", userIdParam, scrapIdParam, selectedUserIdParam);
    }

    public async Task SPP_UpdateScrapMaster_Remove_On_IsReUseMaterial(int scrapId, bool isReUseMaterial, int updatedBy)
    {
        var scrapIdParam = new Microsoft.Data.SqlClient.SqlParameter("@ScrapId", scrapId);
        var isReUseMaterialParam = new Microsoft.Data.SqlClient.SqlParameter("@IsReUseMaterial", isReUseMaterial);
        var updatedByParam = new Microsoft.Data.SqlClient.SqlParameter("@UpdatedBy", updatedBy);

        await Database.ExecuteSqlRawAsync("EXECUTE dbo.SPP_UpdateScrapMaster_Remove_On_IsReUseMaterial @ScrapId, @IsReUseMaterial, @UpdatedBy", scrapIdParam, isReUseMaterialParam, updatedByParam);
    }

    public async Task SPP_SerialNumMaster_Remove_On_ScrapMasterDetails(int scrapDetailsId, int updatedBy)
    {
        var scrapDetailsIdParam = new Microsoft.Data.SqlClient.SqlParameter("@ScrapDetailsId", scrapDetailsId);
        var updatedByParam = new Microsoft.Data.SqlClient.SqlParameter("@UpdatedBy", updatedBy);

        await Database.ExecuteSqlRawAsync("EXECUTE dbo.SPP_SerialNumMaster_Remove_On_ScrapMasterDetails @ScrapDetailsId, @UpdatedBy", scrapDetailsIdParam, updatedByParam);
    }

    public async Task<List<ScrapWorkFlowDetailsViewModel>> GetScrapWorkFlowData(int scrapId)
    {
        var scrapIdParam = new Microsoft.Data.SqlClient.SqlParameter("@ScrapId", scrapId);
        return await this.Set<ScrapWorkFlowDetailsViewModel>()
            .FromSqlRaw("EXEC SPP_GetScrapWorkFlowDetails @ScrapId", scrapIdParam)
            .ToListAsync();
    }

    public async Task<List<ExportExcelDateRangeViewModel>> ExportToScrapExcelDateRange(DateTime fromDate, DateTime toDate, int employeeId, int type)
    {
        var fromDateParam = new Microsoft.Data.SqlClient.SqlParameter("@FromDate", fromDate.ToString("yyyy-MM-dd"));
        var toDateParam = new Microsoft.Data.SqlClient.SqlParameter("@ToDate", toDate.ToString("yyyy-MM-dd"));
        var employeeIdParam = new Microsoft.Data.SqlClient.SqlParameter("@EmployeeId", employeeId);
        var typeIdParam = new Microsoft.Data.SqlClient.SqlParameter("@Type", type);
        var result = await this.Set<ExportExcelDateRangeViewModel>()
        .FromSqlRaw("EXEC SPP_ExportToScrapExcelDateRange @FromDate, @ToDate , @EmployeeId, @Type", fromDateParam, toDateParam, employeeIdParam, typeIdParam)
        .ToListAsync();
        return result;
    }

    public async Task<List<ExportExcelSingleViewModel>> ExportToScrapExcel(int scrapId)
    {

        var scrapIdParam = new Microsoft.Data.SqlClient.SqlParameter("@ScrapId", scrapId);

        var result = await this.Set<ExportExcelSingleViewModel>()
        .FromSqlRaw("EXEC SPP_ExportToScrapExcel @ScrapId", scrapIdParam)
        .ToListAsync();
        return result;
    }

    public async Task<List<ExportExcelMultipleViewModel>> ExportToScrapExcelMultiple(string scrapIds)
    {

        var scrapIdsParam = new Microsoft.Data.SqlClient.SqlParameter("@ScrapIds", scrapIds);

        var result = await this.Set<ExportExcelMultipleViewModel>()
        .FromSqlRaw("EXEC SPP_ExportToScrapExcel_Multiple @ScrapIds", scrapIdsParam)
        .ToListAsync();
        return result;
    }

    public async Task<List<SPP_ExportToScrapPdfViewModel>> ExportToScrapPdf(int scrapId)
    {
        var scrapIdParam = new Microsoft.Data.SqlClient.SqlParameter("@ScrapId", scrapId);

        var result = await this.Set<SPP_ExportToScrapPdfViewModel>()
        .FromSqlRaw("EXEC SPP_ExportToScrapPdf @ScrapId", scrapIdParam)
        .ToListAsync();
        return result;
    }

    public async Task<List<SPP_ExportScrapDetailsPdfDataViewModel>> ExportScrapDetailsPdfData(int scrapId)
    {
        var scrapIdParam = new Microsoft.Data.SqlClient.SqlParameter("@ScrapId", scrapId);

        var result = await this.Set<SPP_ExportScrapDetailsPdfDataViewModel>()
        .FromSqlRaw("EXEC SPP_ExportScrapDetailsPdfData @ScrapId", scrapIdParam)
        .ToListAsync();
        return result;
    }

    public async Task<List<SPP_ExportScrapDetailsSerialPdfDataViewModel>> ExportScrapDetailsSerialPdfData(int scrapId)
    {
        var scrapIdParam = new Microsoft.Data.SqlClient.SqlParameter("@ScrapId", scrapId);

        var result = await this.Set<SPP_ExportScrapDetailsSerialPdfDataViewModel>()
        .FromSqlRaw("EXEC SPP_ExportScrapDetailsSerialPdfData @ScrapId", scrapIdParam)
        .ToListAsync();
        return result;
    }

    public async Task<List<SPP_ExportMaterialDocumentPdfDataDataViewModel>> ExportMaterialDocumentPdfData(int scrapId)
    {
        var scrapIdParam = new Microsoft.Data.SqlClient.SqlParameter("@ScrapId", scrapId);

        var result = await this.Set<SPP_ExportMaterialDocumentPdfDataDataViewModel>()
        .FromSqlRaw("EXEC SPP_ExportMaterialDocumentPdfData @ScrapId", scrapIdParam)
        .ToListAsync();
        return result;
    }

    public async Task<List<SPP_ExportReUseScrapDetailsPdfDataViewModel>> ExportReUseScrapDetailsPdfData(int scrapId)
    {
        var scrapIdParam = new Microsoft.Data.SqlClient.SqlParameter("@ScrapId", scrapId);

        var result = await this.Set<SPP_ExportReUseScrapDetailsPdfDataViewModel>()
        .FromSqlRaw("EXEC SPP_ExportReUseScrapDetailsPdfData @ScrapId", scrapIdParam)
        .ToListAsync();
        return result;
    }

    public async Task<int> InsertRingiApprovalItemAsync(RingiApprovalItem item)
    {
        var result = await Database.ExecuteSqlRawAsync(
            "EXEC SPP_InsertRingiApprovalItemMaster @p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8",
            item.SPID,
            item.DepartmentId,
            item.RingiCategoryType,
            item.ItemName,
            item.IsPORRequired,
            item.IsFirstLevelRequired,
            item.IsSecondLevelRequired,
            item.ValidateAmount,
            item.IsActive
        );

        return result;
    }

    public async Task<List<SPP_Autocomplete_Material>> SPP_Autocomplete_Material(string? materialCode, string? materialDescription, int? plantCodeId)
    {
        var materialCodeParam = new Microsoft.Data.SqlClient.SqlParameter("@MaterialCode", materialCode ?? (object)DBNull.Value);

        var materialDescriptionParam = new Microsoft.Data.SqlClient.SqlParameter("@MaterialDescription", materialDescription ?? (object)DBNull.Value);

        var plantCodeIdParam = new Microsoft.Data.SqlClient.SqlParameter("@PlantCodeId", plantCodeId ?? (object)DBNull.Value);

        var result = await this.Set<SPP_Autocomplete_Material>()
        .FromSqlRaw("EXEC SPP_Autocomplete_Material @MaterialCode, @MaterialDescription, @PlantCodeId", materialCodeParam, materialDescriptionParam, plantCodeIdParam)
        .ToListAsync();
        return result;
    }
}
