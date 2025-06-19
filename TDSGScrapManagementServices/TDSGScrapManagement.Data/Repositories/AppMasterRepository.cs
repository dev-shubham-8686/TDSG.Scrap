using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model;
using TDSGScrapManagement.Model.Create;
using TDSGScrapManagement.Model.Models;
using TDSGScrapManagement.Model.View;

namespace TDSGScrapManagement.Data.Repositories
{
    public class AppMasterRepository : IAppMasterRepository
    {
        private readonly TDSGScrapManagementDbContext _context;
        private readonly string _connectionString;

        public AppMasterRepository(TDSGScrapManagementDbContext context, IConfiguration configuration)
        {
            _context = context;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<MasterViewModel> GetList(string MasterName)
        {
            var res = new MasterViewModel();

            if (MasterName == EMasterName.CategoryMaster.ToString())
            {
                res.CategoryMasterView = await _context.CategoryMasters.Select(c => new CategoryMasterViewDto
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    IsDeleted = c.IsDeleted

                }).ToListAsync();
            }
            else if (MasterName == EMasterName.SubCategoryMaster.ToString())
            {
                res.SubCategoryMasterView = await _context.SubCategoryMasters.Join(_context.CategoryMasters,
                    x => x.CategoryId, y => y.CategoryId, (x, y) => new { x, y }).Select(c => new SubCategoryMasterViewDto
                    {
                        SubCategoryId = c.x.SubCategoryId,
                        SubCategoryName = c.x.SubCategoryName,
                        CategoryId = c.x.CategoryId,
                        IsDeleted = c.x.IsDeleted,
                        CategoryName = c.y.CategoryName

                    }).ToListAsync();
            }
            else if (MasterName == EMasterName.MaterialTypeMaster.ToString())
            {
                res.MaterialTypeMasterView = await _context.MaterialTypeMasters.Select(c => new MaterialTypeMasterViewDto
                {
                    MaterialTypeId = c.MaterialTypeId,
                    MaterialTypeName = c.MaterialTypeName,
                    IsDeleted = c.IsDeleted
                }).ToListAsync();
            }
            else if (MasterName == EMasterName.PlantCodeMaster.ToString())
            {
                res.PlantCodeMasterView = await _context.PlantCodeMasters.Select(c => new PlantCodeMasterViewDto
                {
                    PlantCode = c.PlantCode,
                    PlantCodeId = c.PlantCodeId,
                    PlantCodeName = c.PlantCodeName,
                    IsDeleted = c.IsDeleted

                }).ToListAsync();

            }
            else if (MasterName == EMasterName.MovementType.ToString())
            {
                res.MovementTypeMasterView = await _context.MovementTypeMasters.Select(c => new MovementTypeMasterViewDto
                {
                    MovementTypeId = c.MovementTypeId,
                    MovementTypeName = c.MovementTypeName,
                    IsDeleted = c.IsDeleted

                }).ToListAsync();

            }
            else if (MasterName == EMasterName.ProductLineMaster.ToString())
            {
                res.ProductLineMasteView = await _context.ProductLineMasters.Select(c => new ProductLineMasteViewDto
                {
                    ProductLineCode = c.ProductLineCode,
                    ProductLineId = c.ProductLineId,
                    ProductLineName = c.ProductLineName,
                    IsDeleted = c.IsDeleted
                }).ToListAsync();

            }
            else if (MasterName == EMasterName.SAPMaster.ToString())
            {
                res.SAPMasterView = await _context.SAPMaster.Select(c => new SAPMasterViewDto
                {
                    SAPId = c.SAPId,
                    SAPName = c.SAPName,
                    IsDeleted = c.IsDeleted

                }).ToListAsync();

            }
            else if (MasterName == EMasterName.UOMMaster.ToString())
            {
                res.UOMMasterView = await _context.UOMMaster.Select(c => new UOMMasterViewDto
                {
                    UOMId = c.UOMId,
                    UOMName = c.UOMName,
                    IsDeleted = c.IsDeleted

                }).ToListAsync();
            }

            return res;
        }

        public async Task<MasterAddOrUpdateDto> AddOrUpdate(string MasterName, MasterAddOrUpdateDto dto)
        {
            var res = dto;

            if (MasterName == EMasterName.CategoryMaster.ToString())
            {
                var chkDup = await _context.CategoryMasters.
                    Where(c => c.CategoryName == dto.CategoryMasterAddDto.CategoryName
                    && c.CategoryId != dto.CategoryMasterAddDto.CategoryId)
                    .FirstOrDefaultAsync();

                if (chkDup != null)
                {
                    res.CategoryMasterAddDto.CategoryId = -1;
                    return res;
                }

                if (dto.CategoryMasterAddDto.CategoryId > 0)
                {
                    var getRecord = await _context.CategoryMasters.FindAsync(dto.CategoryMasterAddDto.CategoryId);
                    getRecord.CategoryName = dto.CategoryMasterAddDto.CategoryName;
                    getRecord.IsDeleted = DeleteHelperFromIsActive(dto.IsActive);
                    getRecord.UpdatedBy = dto.UserId;
                    getRecord.UpdatedAt = DateTime.Now;

                    await _context.SaveChangesAsync();

                    return res;
                }
                else
                {
                    var newRecord = new CategoryMaster()
                    {
                        CategoryName = dto.CategoryMasterAddDto.CategoryName,
                        IsDeleted = DeleteHelperFromIsActive(dto.IsActive),
                        CreatedAt = DateTime.Now,
                        CreatedBy = dto.UserId
                    };

                    await _context.AddAsync(newRecord);
                    await _context.SaveChangesAsync();

                    res.CategoryMasterAddDto.CategoryId = newRecord.CategoryId;

                    return res;
                }
            }
            else if (MasterName == EMasterName.SubCategoryMaster.ToString())
            {
                var chkDup = await _context.SubCategoryMasters.
                     Where(c => c.SubCategoryName == dto.SubCategoryMasterAddDto.SubCategoryName
                     && c.CategoryId == dto.SubCategoryMasterAddDto.CategoryId
                     && c.SubCategoryId != dto.SubCategoryMasterAddDto.SubCategoryId)
                     .FirstOrDefaultAsync();

                if (chkDup != null)
                {
                    res.SubCategoryMasterAddDto.SubCategoryId = -1;
                    return res;
                }

                if (dto.SubCategoryMasterAddDto.SubCategoryId > 0)
                {
                    var getRecord = await _context.SubCategoryMasters.FindAsync(dto.SubCategoryMasterAddDto.SubCategoryId);
                    getRecord.SubCategoryName = dto.SubCategoryMasterAddDto.SubCategoryName;
                    getRecord.CategoryId = dto.SubCategoryMasterAddDto.CategoryId;
                    getRecord.IsDeleted = DeleteHelperFromIsActive(dto.IsActive);
                    getRecord.UpdatedBy = dto.UserId;
                    getRecord.UpdatedAt = DateTime.Now;

                    await _context.SaveChangesAsync();

                    return res;
                }
                else
                {
                    var newRecord = new SubCategoryMaster()
                    {
                        SubCategoryName = dto.SubCategoryMasterAddDto.SubCategoryName,
                        CategoryId = dto.SubCategoryMasterAddDto.CategoryId,
                        IsDeleted = DeleteHelperFromIsActive(dto.IsActive),
                        CreatedAt = DateTime.Now,
                        CreatedBy = dto.UserId
                    };

                    await _context.AddAsync(newRecord);
                    await _context.SaveChangesAsync();

                    res.SubCategoryMasterAddDto.SubCategoryId = newRecord.SubCategoryId;

                    return res;
                }
            }
            else if (MasterName == EMasterName.MaterialTypeMaster.ToString())
            {
                var chkDup = await _context.MaterialTypeMasters.
                    Where(c => c.MaterialTypeName == dto.MaterialTypeMasterAddDto.MaterialTypeName
                    && c.MaterialTypeId != dto.MaterialTypeMasterAddDto.MaterialTypeId)
                    .FirstOrDefaultAsync();

                if (chkDup != null)
                {
                    res.MaterialTypeMasterAddDto.MaterialTypeId = -1;
                    return res;
                }

                if (dto.MaterialTypeMasterAddDto.MaterialTypeId > 0)
                {
                    var getRecord = await _context.MaterialTypeMasters.FindAsync(dto.MaterialTypeMasterAddDto.MaterialTypeId);
                    getRecord.MaterialTypeName = dto.MaterialTypeMasterAddDto.MaterialTypeName;
                    getRecord.IsDeleted = DeleteHelperFromIsActive(dto.IsActive);
                    getRecord.UpdatedBy = dto.UserId;
                    getRecord.UpdatedAt = DateTime.Now;

                    await _context.SaveChangesAsync();

                    return res;
                }
                else
                {
                    var newRecord = new MaterialTypeMaster()
                    {
                        MaterialTypeName = dto.MaterialTypeMasterAddDto.MaterialTypeName,
                        IsDeleted = DeleteHelperFromIsActive(dto.IsActive),
                        CreatedAt = DateTime.Now,
                        CreatedBy = dto.UserId
                    };

                    await _context.AddAsync(newRecord);
                    await _context.SaveChangesAsync();

                    res.MaterialTypeMasterAddDto.MaterialTypeId = newRecord.MaterialTypeId;

                    return res;
                }
            }
            else if (MasterName == EMasterName.PlantCodeMaster.ToString())
            {
                var chkDup = await _context.PlantCodeMasters.
                     Where(c => c.PlantCodeName == dto.PlantCodeMasterAddDto.PlantCodeName
                     && c.PlantCode == dto.PlantCodeMasterAddDto.PlantCode
                     && c.PlantCodeId != dto.PlantCodeMasterAddDto.PlantCodeId)
                     .FirstOrDefaultAsync();

                if (chkDup != null)
                {
                    res.PlantCodeMasterAddDto.PlantCodeId = -1;
                    return res;
                }

                if (dto.PlantCodeMasterAddDto.PlantCodeId > 0)
                {
                    var getRecord = await _context.PlantCodeMasters.FindAsync(dto.PlantCodeMasterAddDto.PlantCodeId);
                    getRecord.PlantCodeName = dto.PlantCodeMasterAddDto.PlantCodeName;
                    getRecord.PlantCode = dto.PlantCodeMasterAddDto.PlantCode;
                    getRecord.IsDeleted = DeleteHelperFromIsActive(dto.IsActive);
                    getRecord.UpdatedBy = dto.UserId;
                    getRecord.UpdatedAt = DateTime.Now;

                    await _context.SaveChangesAsync();

                    return res;
                }
                else
                {
                    var newRecord = new PlantCodeMaster()
                    {
                        PlantCodeName = dto.PlantCodeMasterAddDto.PlantCodeName,
                        PlantCode = dto.PlantCodeMasterAddDto.PlantCode,
                        IsDeleted = DeleteHelperFromIsActive(dto.IsActive),
                        CreatedAt = DateTime.Now,
                        CreatedBy = dto.UserId
                    };

                    await _context.AddAsync(newRecord);
                    await _context.SaveChangesAsync();

                    res.PlantCodeMasterAddDto.PlantCodeId = newRecord.PlantCodeId;

                    return res;
                }

            }
            else if (MasterName == EMasterName.MovementType.ToString())
            {

                var chkDup = await _context.MovementTypeMasters.
                    Where(c => c.MovementTypeName == dto.MovementTypeMasterAddDto.MovementTypeName
                    && c.MovementTypeId != dto.MovementTypeMasterAddDto.MovementTypeId)
                    .FirstOrDefaultAsync();

                if (chkDup != null)
                {
                    res.MovementTypeMasterAddDto.MovementTypeId = -1;
                    return res;
                }

                if (dto.MovementTypeMasterAddDto.MovementTypeId > 0)
                {
                    var getRecord = await _context.MovementTypeMasters.FindAsync(dto.MovementTypeMasterAddDto.MovementTypeId);
                    getRecord.MovementTypeName = dto.MovementTypeMasterAddDto.MovementTypeName;
                    getRecord.IsDeleted = DeleteHelperFromIsActive(dto.IsActive);
                    getRecord.UpdatedBy = dto.UserId;
                    getRecord.UpdatedAt = DateTime.Now;

                    await _context.SaveChangesAsync();

                    return res;
                }
                else
                {
                    var newRecord = new MovementTypeMaster()
                    {
                        MovementTypeName = dto.MovementTypeMasterAddDto.MovementTypeName,
                        IsDeleted = DeleteHelperFromIsActive(dto.IsActive),
                        CreatedAt = DateTime.Now,
                        CreatedBy = dto.UserId
                    };

                    await _context.AddAsync(newRecord);
                    await _context.SaveChangesAsync();

                    res.MovementTypeMasterAddDto.MovementTypeId = newRecord.MovementTypeId;

                    return res;
                }
            }
            else if (MasterName == EMasterName.ProductLineMaster.ToString())
            {
                var chkDup = await _context.ProductLineMasters.
                    Where(c => c.ProductLineName == dto.ProductLineMasterAddDto.ProductLineName && c.PlantCodeId == dto.ProductLineMasterAddDto.PlantCodeId
                    && c.ProductLineId != dto.ProductLineMasterAddDto.ProductLineId)
                    .FirstOrDefaultAsync();

                if (chkDup != null)
                {
                    res.ProductLineMasterAddDto.ProductLineId = -1;
                    return res;
                }

                if (dto.ProductLineMasterAddDto.ProductLineId > 0)
                {
                    var getRecord = await _context.ProductLineMasters.FindAsync(dto.ProductLineMasterAddDto.ProductLineId);
                    getRecord.ProductLineName = dto.ProductLineMasterAddDto.ProductLineName;
                    getRecord.ProductLineCode = dto.ProductLineMasterAddDto.ProductLineCode;
                    getRecord.PlantCodeId = dto.ProductLineMasterAddDto.PlantCodeId;
                    getRecord.IsDeleted = DeleteHelperFromIsActive(dto.IsActive);
                    getRecord.UpdatedBy = dto.UserId;
                    getRecord.UpdatedAt = DateTime.Now;

                    await _context.SaveChangesAsync();

                    return res;
                }
                else
                {
                    var newRecord = new ProductLineMaster()
                    {
                        ProductLineName = dto.ProductLineMasterAddDto.ProductLineName,
                        ProductLineCode = dto.ProductLineMasterAddDto.ProductLineCode,
                        PlantCodeId = dto.ProductLineMasterAddDto.PlantCodeId,
                        IsDeleted = DeleteHelperFromIsActive(dto.IsActive),
                        CreatedAt = DateTime.Now,
                        CreatedBy = dto.UserId
                    };

                    await _context.AddAsync(newRecord);
                    await _context.SaveChangesAsync();

                    res.ProductLineMasterAddDto.ProductLineId = newRecord.ProductLineId;

                    return res;
                }

            }
            else if (MasterName == EMasterName.SAPMaster.ToString())
            {

                var chkDup = await _context.SAPMaster.
                    Where(c => c.SAPName == dto.SAPMasterAddDto.SAPName && c.PlantCodeId == dto.SAPMasterAddDto.PlantCodeId
                    && c.SAPId != dto.SAPMasterAddDto.SAPId)
                    .FirstOrDefaultAsync();

                if (chkDup != null)
                {
                    res.SAPMasterAddDto.SAPId = -1;
                    return res;
                }

                if (dto.SAPMasterAddDto.SAPId > 0)
                {
                    var getRecord = await _context.SAPMaster.FindAsync(dto.SAPMasterAddDto.SAPId);
                    getRecord.SAPName = dto.SAPMasterAddDto.SAPName;
                    getRecord.PlantCodeId = dto.SAPMasterAddDto.PlantCodeId;
                    getRecord.IsDeleted = DeleteHelperFromIsActive(dto.IsActive);
                    getRecord.UpdatedBy = dto.UserId;
                    getRecord.UpdatedAt = DateTime.Now;

                    await _context.SaveChangesAsync();

                    return res;
                }
                else
                {
                    var newRecord = new SAPMaster()
                    {
                        SAPName = dto.SAPMasterAddDto.SAPName,
                        PlantCodeId = dto.SAPMasterAddDto.PlantCodeId,
                        IsDeleted = DeleteHelperFromIsActive(dto.IsActive),
                        CreatedAt = DateTime.Now,
                        CreatedBy = dto.UserId
                    };

                    await _context.AddAsync(newRecord);
                    await _context.SaveChangesAsync();

                    res.SAPMasterAddDto.SAPId = newRecord.SAPId;

                    return res;
                }
            }
            else if (MasterName == EMasterName.UOMMaster.ToString())
            {
                var chkDup = await _context.UOMMaster.
                      Where(c => c.UOMName == dto.UOMMasterAddDto.UOMName
                      && c.UOMId != dto.UOMMasterAddDto.UOMId)
                      .FirstOrDefaultAsync();

                if (chkDup != null)
                {
                    res.UOMMasterAddDto.UOMId = -1;
                    return res;
                }

                if (dto.UOMMasterAddDto.UOMId > 0)
                {
                    var getRecord = await _context.UOMMaster.FindAsync(dto.UOMMasterAddDto.UOMId);
                    getRecord.UOMName = dto.UOMMasterAddDto.UOMName;
                    getRecord.IsDeleted = DeleteHelperFromIsActive(dto.IsActive);
                    getRecord.UpdatedBy = dto.UserId;
                    getRecord.UpdatedAt = DateTime.Now;

                    await _context.SaveChangesAsync();

                    return res;
                }
                else
                {
                    var newRecord = new UOMMaster()
                    {
                        UOMName = dto.UOMMasterAddDto.UOMName,
                        IsDeleted = DeleteHelperFromIsActive(dto.IsActive),
                        CreatedAt = DateTime.Now,
                        CreatedBy = dto.UserId
                    };

                    await _context.AddAsync(newRecord);
                    await _context.SaveChangesAsync();

                    res.UOMMasterAddDto.UOMId = newRecord.UOMId;

                    return res;
                }
            }
            else if (MasterName == EMasterName.IgMemberMaster.ToString())
            {
                var chkDup = await _context.IgMemberMasters.
                      Where(c => c.UserId == dto.IgMemberMasterAddDto.UserId && c.Id != dto.IgMemberMasterAddDto.Id)
                      .FirstOrDefaultAsync();

                if (chkDup != null)
                {
                    res.IgMemberMasterAddDto.Id = -1;
                    return res;
                }

                if (dto.IgMemberMasterAddDto.Id > 0)
                {
                    var getRecord = await _context.IgMemberMasters.FindAsync(dto.IgMemberMasterAddDto.Id);
                    getRecord.UserId = dto.IgMemberMasterAddDto.UserId;
                    getRecord.IsActive = dto.IsActive;

                    await _context.SaveChangesAsync();

                    return res;
                }
                else
                {
                    var newRecord = new IgMemberMaster()
                    {
                        UserId = dto.IgMemberMasterAddDto.UserId,
                        IsActive = dto.IsActive,
                    };

                    await _context.AddAsync(newRecord);
                    await _context.SaveChangesAsync();

                    res.IgMemberMasterAddDto.Id = newRecord.Id;

                    return res;
                }
            }
            else if (MasterName == EMasterName.QcMemberMaster.ToString())
            {
                var chkDup = await _context.QcMemberMasters.
                      Where(c => c.UserId == dto.QcMemberMasterAddDto.UserId &&
                      c.PlantCodeId == dto.QcMemberMasterAddDto.PlantCodeId &&
                      c.Id != dto.QcMemberMasterAddDto.Id)
                      .FirstOrDefaultAsync();

                if (chkDup != null)
                {
                    res.QcMemberMasterAddDto.Id = -1;
                    return res;
                }

                if (dto.QcMemberMasterAddDto.Id > 0)
                {
                    var getRecord = await _context.QcMemberMasters.FindAsync(dto.QcMemberMasterAddDto.Id);
                    getRecord.UserId = dto.QcMemberMasterAddDto.UserId;
                    getRecord.PlantCodeId = dto.QcMemberMasterAddDto.PlantCodeId;
                    getRecord.IsActive = dto.IsActive;

                    await _context.SaveChangesAsync();

                    return res;
                }
                else
                {
                    var newRecord = new QcMemberMaster()
                    {
                        UserId = dto.QcMemberMasterAddDto.UserId,
                        PlantCodeId = dto.QcMemberMasterAddDto.PlantCodeId,
                        IsActive = dto.IsActive,
                    };

                    await _context.AddAsync(newRecord);
                    await _context.SaveChangesAsync();

                    res.QcMemberMasterAddDto.Id = newRecord.Id;

                    return res;
                }
            }

            return res;
        }

        public async Task<string> GetJsonList(string MasterName)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand("SPP_GetAppMasters", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@TableName", MasterName);

                await connection.OpenAsync();
                var jsonResult = await command.ExecuteScalarAsync();

                return Convert.ToString(jsonResult);
            }
        }

        public bool? DeleteHelperFromIsActive(bool? isActive)
        {
            bool? IsDelete = true;

            if (isActive == true)
            {
                IsDelete = false;

                return IsDelete;
            }
            else
            {
                return IsDelete;
            }
        }
    }
}
