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

}

