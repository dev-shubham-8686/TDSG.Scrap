using Microsoft.EntityFrameworkCore;
using TDSGScrapManagement.Model.Create;
using TDSGScrapManagement.Model.Models;
namespace TDSGScrapManagement.Model;

public partial class TDSGMasterDbContext : DbContext
{
    public TDSGMasterDbContext(string connectionString)
    : this(new DbContextOptionsBuilder<TDSGMasterDbContext>()
            .UseSqlServer(connectionString, options => options.CommandTimeout(600))
            .Options)
    {
    }

    public TDSGMasterDbContext()
        : base()
    {
    }

    public TDSGMasterDbContext(DbContextOptions<TDSGMasterDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<EmployeeMaster> EmployeeMasters { get; set; }

    public virtual DbSet<DepartmentMaster> DepartmentMasters { get; set; }

    public virtual DbSet<DivisionMaster> DivisionMasters { get; set; }

    public virtual DbSet<RingiMaster> RingiMasters { get; set; }

    //public async Task<List<SPP_GenerateRingiNumber_Result>> SPP_GenerateRingiNumber(int ringiId, int departmentId)
    //{
    //    var ringiIdParam = new Microsoft.Data.SqlClient.SqlParameter("@RingiNo", ringiId);

    //    var departmentIdParam = new Microsoft.Data.SqlClient.SqlParameter("@DepartmentId", departmentId);

    //    var result = await this.Set<SPP_GenerateRingiNumber_Result>()
    //    .FromSqlRaw("EXEC SPP_GenerateRingiNumber @RingiNo, @DepartmentId", ringiIdParam, departmentIdParam)
    //    .ToListAsync();
    //    return result;
    //}

}

