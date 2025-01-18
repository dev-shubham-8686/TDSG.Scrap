using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model;
using TDSGScrapManagement.Model.Create;
using TDSGScrapManagement.Model.Models;
using TDSGScrapManagement.Model.View;

namespace TDSGScrapManagement.Data.Repositories
{
    public class ScrapMasterRepository: IScrapMasterRepository
    {
        #region Properties
        private readonly TDSGScrapManagementDbContext _context;
        private readonly TDSGMasterDbContext _masterContext;
        private readonly string _connectionString;
        #endregion

        #region Constructor
        public ScrapMasterRepository(TDSGScrapManagementDbContext context, TDSGMasterDbContext masterContext, IConfiguration configuration)
        {
            _context = context;
            _masterContext = masterContext;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        #endregion

        #region CRUD

        public async Task<string> GetScrapMasterListByUser(int createdBy, int skip, int take, string order, string orderBy, string searchColumn, string searchValue)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand("SPP_GetScrapMasterListByUser", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.AddWithValue("@createdOne", createdBy);
                command.Parameters.AddWithValue("@skip", skip);
                command.Parameters.AddWithValue("@take", take);
                command.Parameters.AddWithValue("@order", order);
                command.Parameters.AddWithValue("@orderBy", orderBy);
                command.Parameters.AddWithValue("@searchColumn", searchColumn);
                command.Parameters.AddWithValue("@searchValue", searchValue);

                await connection.OpenAsync();
                var jsonResult = await command.ExecuteScalarAsync();

                return Convert.ToString(jsonResult);
            }
        }

        public async Task<ScrapMasterViewModel> GetScrapMasterById(int ScrapId)
        {
            var vWScrapmaster = new ScrapMasterViewModel();

            var findScrapMaster = await _context.ScrapMaster.FindAsync(ScrapId);

            if (findScrapMaster != null) {

                vWScrapmaster.ScrapId = findScrapMaster.ScrapId;
                vWScrapmaster.Comments = findScrapMaster.Comments;
                vWScrapmaster.IsReadAttachedDoc = findScrapMaster.IsReadAttachedDoc;
                vWScrapmaster.IsReUseMaterial = findScrapMaster.IsReUseMaterial;
                vWScrapmaster.CategoryId = findScrapMaster.CategoryId;
                vWScrapmaster.SubCategoryId = findScrapMaster.SubCategoryId;
                vWScrapmaster.CostCenter = findScrapMaster.CostCenter;
                vWScrapmaster.GlCode = findScrapMaster.GlCode;
                vWScrapmaster.MaterialTypeId = findScrapMaster.MaterialTypeId;
                vWScrapmaster.ProductionLineId = findScrapMaster.ProductionLineId;
                vWScrapmaster.PlantNameId = findScrapMaster.PlantNameId;
                vWScrapmaster.PlantCodeId = findScrapMaster.PlantCodeId;
                vWScrapmaster.MovementTypeId = findScrapMaster.MovementTypeId;
                vWScrapmaster.DepartmentId = findScrapMaster.DepartmentId;
                vWScrapmaster.DivisionId = findScrapMaster.DivisionId;
                vWScrapmaster.RequestBy = findScrapMaster.RequestBy;
                vWScrapmaster.IsSubmit = findScrapMaster.IsSubmit;
                vWScrapmaster.ScrapTicketNo = findScrapMaster.ScrapTicketNo;
                vWScrapmaster.UserId = findScrapMaster.CreatedBy;
                vWScrapmaster.Status = findScrapMaster.Status;

                var findEmp = await _masterContext.EmployeeMasters.Where(x => x.EmployeeID == findScrapMaster.CreatedBy).Select(c => new { c.EmployeeName, c.DepartmentID }).SingleOrDefaultAsync();

                var findDept = await _masterContext.DepartmentMasters.Where(x => x.DepartmentID == findEmp.DepartmentID).Select(c => new { c.Name, c.DivisionID }).SingleOrDefaultAsync();

                var findDevision = await _masterContext.DivisionMasters.Where(x => x.DivisionID == findDept.DivisionID).Select(c => new { c.Name }).SingleOrDefaultAsync();

                vWScrapmaster.RequestBy = findEmp?.EmployeeName;
                vWScrapmaster.DepartmentName = findDept?.Name;
                vWScrapmaster.DepartmentId = findEmp?.DepartmentID;
                vWScrapmaster.DivisionName = findDevision?.Name;
                vWScrapmaster.DivisionId = findDept?.DivisionID;

                var getScrapMasterAttchments = await _context.ScrapMasterAttachments.Where(c => c.ScrapId == ScrapId && c.IsDeleted == false)
                    .Select(c => new ScrapMasterAttachmentView
                    {
                        ScrapAttachmentId = c.ScrapAttachmentId,
                        ScrapId = c.ScrapId,
                        DocumentName = c.DocumentName,
                        DocumentFilePath = c.DocumentFilePath
                    }).ToListAsync();

                vWScrapmaster.ScrapMasterAttachmentView = getScrapMasterAttchments.Any() ? getScrapMasterAttchments : new List<ScrapMasterAttachmentView>();

                var getScrapMasterDetails = await _context.ScrapMasterDetails.Where(c => c.ScrapId == ScrapId && c.IsDeleted == false)
                    .Select(c => new ScrapMasterDetailsView
                    {
                        ScrapDetailsId = c.ScrapDetailsId,
                        ScrapId = c.ScrapId,
                        Description = c.Description,
                        MaterialCode = c.MaterialCode,
                        Quantity = c.Quantity,
                        UOMId = c.UOMId,
                        SAPAreaId = c.SAPAreaId,
                        GlCode = c.GlCode,
                        Memo = c.Memo 
                    })
                    .ToListAsync();

                vWScrapmaster.ScrapMasterDetailsView = getScrapMasterDetails.Any() ? getScrapMasterDetails : new List<ScrapMasterDetailsView>();

                var getReUseScrapMaster = await _context.ReUseScrapMasterDetails.Where(c => c.ScrapId == ScrapId && c.IsDeleted == false)
                    .Select(c => new ReUseScrapMasterDetailsView
                    {
                        ReUseScrapDetailsId = c.ReUseScrapDetailsId,
                        ScrapId = c.ScrapId,
                        Description = c.Description,
                        MaterialCode = c.MaterialCode,
                        Quantity = c.Quantity,
                        UOMId = c.UOMId,
                        SAPAreaId = c.SAPAreaId,
                        GlCode = c.GlCode,
                        Memo = c.Memo
                    })
                    .ToListAsync();

                vWScrapmaster.ReUseScrapMasterDetailsView = getReUseScrapMaster.Any() ? getReUseScrapMaster : new List<ReUseScrapMasterDetailsView>();
            }

            return vWScrapmaster;
        }

        public async Task<ScrapMasterAddOrUpdateDto> ScrapMasterAddOrUpdate(ScrapMasterAddOrUpdateDto scrapMasterAddOrUpdateDto)
        {

            var chkScrapMaster = await _context.ScrapMaster.FindAsync(scrapMasterAddOrUpdateDto.ScrapId);
            int ScrapId = 0;
            if (chkScrapMaster == null) {

                var newScrapMaster = new ScrapMaster();
                newScrapMaster.CreatedAt = DateTime.Now;
                newScrapMaster.CreatedBy = scrapMasterAddOrUpdateDto.UserId;
                newScrapMaster.Comments = scrapMasterAddOrUpdateDto.Comments;
                newScrapMaster.IsReadAttachedDoc = scrapMasterAddOrUpdateDto.IsReadAttachedDoc;
                newScrapMaster.IsReUseMaterial = scrapMasterAddOrUpdateDto.IsReUseMaterial;
                newScrapMaster.CategoryId = scrapMasterAddOrUpdateDto.CategoryId;
                newScrapMaster.SubCategoryId = scrapMasterAddOrUpdateDto.SubCategoryId;
                newScrapMaster.CostCenter = scrapMasterAddOrUpdateDto.CostCenter;
                newScrapMaster.GlCode = scrapMasterAddOrUpdateDto.GlCode;
                newScrapMaster.MaterialTypeId = scrapMasterAddOrUpdateDto.MaterialTypeId;
                newScrapMaster.ProductionLineId = scrapMasterAddOrUpdateDto.ProductionLineId;
                newScrapMaster.PlantNameId = scrapMasterAddOrUpdateDto.PlantNameId;
                newScrapMaster.PlantCodeId = scrapMasterAddOrUpdateDto.PlantCodeId;
                newScrapMaster.MovementTypeId = scrapMasterAddOrUpdateDto.MovementTypeId;
                newScrapMaster.DepartmentId = scrapMasterAddOrUpdateDto.DepartmentId;
                newScrapMaster.DivisionId = scrapMasterAddOrUpdateDto.DivisionId;
                newScrapMaster.RequestBy = scrapMasterAddOrUpdateDto.RequestBy;
                newScrapMaster.IsSubmit = scrapMasterAddOrUpdateDto.IsSubmit ?? false;
                newScrapMaster.IsDeleted = false;

                await _context.AddAsync(newScrapMaster);

                await _context.SaveChangesAsync();

                ScrapId = newScrapMaster.ScrapId;

                var getProductLine = await _context.ProductLineMasters.SingleOrDefaultAsync(c => c.ProductLineId == scrapMasterAddOrUpdateDto.ProductionLineId);

                var getDivision = await _masterContext.DivisionMasters.SingleOrDefaultAsync(c => c.DivisionID == scrapMasterAddOrUpdateDto.DivisionId);


                var scrapIdParam = new Microsoft.Data.SqlClient.SqlParameter("@ScrapId", ScrapId);
                var divisionCodeParam = new Microsoft.Data.SqlClient.SqlParameter("@DivisionCode", getDivision?.ShortCode);
                var productionLineParam = new Microsoft.Data.SqlClient.SqlParameter("@ProductionLine", getProductLine?.ProductLineCode);

               var ScrapTicketNo = _context.Set<GeneratScrapMaster_ScrapTicketNo_Result>()
                           .FromSqlRaw("EXEC [dbo].[SPP_GenerateScrapMaster_ScrapTicketNo] @ScrapId, @DivisionCode, @ProductionLine", scrapIdParam, divisionCodeParam, productionLineParam)
                           .ToList();

                var getScrapMaster = await _context.ScrapMaster.Where(c => c.ScrapId == ScrapId && c.IsDeleted == false).SingleOrDefaultAsync();

                scrapMasterAddOrUpdateDto.ScrapTicketNo = ScrapTicketNo.SingleOrDefault()?.ScrapTicketNo;
                scrapMasterAddOrUpdateDto.ScrapId = ScrapId;

                if (scrapMasterAddOrUpdateDto.ScrapMasterAttachmentAdds != null && scrapMasterAddOrUpdateDto.ScrapMasterAttachmentAdds.Count > 0)
                {
                    var objs = scrapMasterAddOrUpdateDto.ScrapMasterAttachmentAdds.Select(c => new ScrapMasterAttachment
                    {
                        DocumentName = c.DocumentName,
                        DocumentFilePath = $"/ScrapDocs/scrap_dir_{ScrapId}/MasterAttachments/{c.DocumentName}",
                        ScrapId = ScrapId,
                        IsDeleted = false,
                        CreatedAt = DateTime.Now,
                        CreatedBy = scrapMasterAddOrUpdateDto.UserId
                    }).ToList();

                    _context.ScrapMasterAttachments.AddRange(objs);
                    //await _context.SaveChangesAsync();
                }

                if (scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds != null && scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds.Count > 0)
                {
                    var objs = scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds.Select(c => new ScrapMasterDetails
                    {
                        Description = c.Description,
                        MaterialCode = c.MaterialCode,
                        Quantity = c.Quantity,
                        UOMId = c.UOMId,
                        SAPAreaId = c.SAPAreaId,
                        GlCode = c.GlCode,
                        Memo = c.Memo,
                        ScrapId = ScrapId,
                        IsDeleted = false,
                        CreatedAt = DateTime.Now,
                        CreatedBy = scrapMasterAddOrUpdateDto.UserId
                    }).ToList();

                    _context.ScrapMasterDetails.AddRange(objs);
                    //await _context.SaveChangesAsync();
                }

                if (scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds != null && scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds.Count > 0)
                {
                    var objs = scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds.Select(c => new ReUseScrapMasterDetails
                    {
                        Description = c.Description,
                        MaterialCode = c.MaterialCode,
                        Quantity = c.Quantity,
                        UOMId = c.UOMId,
                        SAPAreaId = c.SAPAreaId,
                        GlCode = c.GlCode,
                        Memo = c.Memo,
                        ScrapId = ScrapId,
                        IsDeleted = false,
                        CreatedAt = DateTime.Now,
                        CreatedBy = scrapMasterAddOrUpdateDto.UserId
                    }).ToList();

                    _context.ReUseScrapMasterDetails.AddRange(objs);
                    //await _context.SaveChangesAsync();
                }

                await _context.SaveChangesAsync();

                return scrapMasterAddOrUpdateDto;

            }
            else if(chkScrapMaster != null){

                chkScrapMaster.UpdatedAt = DateTime.Now;
                chkScrapMaster.UpdatedBy = scrapMasterAddOrUpdateDto.UserId;
                chkScrapMaster.Comments = scrapMasterAddOrUpdateDto.Comments;
                chkScrapMaster.IsReadAttachedDoc = scrapMasterAddOrUpdateDto.IsReadAttachedDoc;
                chkScrapMaster.IsReUseMaterial = scrapMasterAddOrUpdateDto.IsReUseMaterial;
                chkScrapMaster.CategoryId = scrapMasterAddOrUpdateDto.CategoryId;
                chkScrapMaster.SubCategoryId = scrapMasterAddOrUpdateDto.SubCategoryId;
                chkScrapMaster.CostCenter = scrapMasterAddOrUpdateDto.CostCenter;
                chkScrapMaster.GlCode = scrapMasterAddOrUpdateDto.GlCode;
                chkScrapMaster.MaterialTypeId = scrapMasterAddOrUpdateDto.MaterialTypeId;
                chkScrapMaster.ProductionLineId = scrapMasterAddOrUpdateDto.ProductionLineId;
                chkScrapMaster.PlantNameId = scrapMasterAddOrUpdateDto.PlantNameId;
                chkScrapMaster.PlantCodeId = scrapMasterAddOrUpdateDto.PlantCodeId;
                chkScrapMaster.MovementTypeId = scrapMasterAddOrUpdateDto.MovementTypeId;
                chkScrapMaster.DepartmentId = scrapMasterAddOrUpdateDto.DepartmentId;
                chkScrapMaster.DivisionId = scrapMasterAddOrUpdateDto.DivisionId;
                chkScrapMaster.RequestBy = scrapMasterAddOrUpdateDto.RequestBy;
                chkScrapMaster.IsSubmit = scrapMasterAddOrUpdateDto.IsSubmit ?? false;

                ScrapId = chkScrapMaster.ScrapId;
                await _context.SaveChangesAsync();
            }

            if (scrapMasterAddOrUpdateDto.ScrapMasterAttachmentAdds != null && scrapMasterAddOrUpdateDto.ScrapMasterAttachmentAdds.Count > 0)
            {
                var objs = scrapMasterAddOrUpdateDto.ScrapMasterAttachmentAdds.Select(c => new ScrapMasterAttachment
                {
                    DocumentName = c.DocumentName,
                    DocumentFilePath = $"/ScrapDocs/scrap_dir_{ScrapId}/MasterAttachments/{c.DocumentName}",
                    ScrapId = ScrapId,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    CreatedBy = scrapMasterAddOrUpdateDto.UserId
                }).ToList();

                _context.ScrapMasterAttachments.AddRange(objs);
                await _context.SaveChangesAsync();
            }

            if (scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds != null && scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds.Count > 0)
            {
                // Add new records
                var newRecords = scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds
                    .Where(c => c.ScrapDetailsId == 0)
                    .Select(c => new ScrapMasterDetails
                    {
                        Description = c.Description,
                        MaterialCode = c.MaterialCode,
                        Quantity = c.Quantity,
                        UOMId = c.UOMId,
                        SAPAreaId = c.SAPAreaId,
                        GlCode = c.GlCode,
                        Memo = c.Memo,
                        ScrapId = ScrapId,
                        IsDeleted = false,
                        CreatedAt = DateTime.Now,
                        CreatedBy = scrapMasterAddOrUpdateDto.UserId
                    })
                    .ToList();

                // Update existing records
                var updateRecords = scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds
                    .Where(c => c.ScrapDetailsId > 0)
                    .ToList();

                foreach (var updateRecord in updateRecords)
                {
                    var existingRecord = await _context.ScrapMasterDetails
                        .SingleOrDefaultAsync(r => r.ScrapDetailsId == updateRecord.ScrapDetailsId);

                    if (existingRecord != null)
                    {
                        existingRecord.Description = updateRecord.Description;
                        existingRecord.MaterialCode = updateRecord.MaterialCode;
                        existingRecord.Quantity = updateRecord.Quantity;
                        existingRecord.UOMId = updateRecord.UOMId;
                        existingRecord.SAPAreaId = updateRecord.SAPAreaId;
                        existingRecord.GlCode = updateRecord.GlCode;
                        existingRecord.Memo = updateRecord.Memo;
                        existingRecord.UpdatedAt = DateTime.Now;
                        existingRecord.UpdatedBy = scrapMasterAddOrUpdateDto.UserId;
                    }
                }

                // Add new records to the database
                if (newRecords.Count > 0)
                {
                    _context.ScrapMasterDetails.AddRange(newRecords);
                }

                // Save changes to the database
                await _context.SaveChangesAsync();
            }

            if (scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds != null && scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds.Count > 0)
            {
                // Add new records
                var newRecords = scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds
                    .Where(c => c.ReUseScrapDetailsId == 0)
                    .Select(c => new ReUseScrapMasterDetails
                    {
                        Description = c.Description,
                        MaterialCode = c.MaterialCode,
                        Quantity = c.Quantity,
                        UOMId = c.UOMId,
                        SAPAreaId = c.SAPAreaId,
                        GlCode = c.GlCode,
                        Memo = c.Memo,
                        ScrapId = ScrapId,
                        IsDeleted = false,
                        CreatedAt = DateTime.Now,
                        CreatedBy = scrapMasterAddOrUpdateDto.UserId
                    })
                    .ToList();

                // Update existing records
                var updateRecords = scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds
                    .Where(c => c.ReUseScrapDetailsId > 0)
                    .ToList();

                foreach (var updateRecord in updateRecords)
                {
                    var existingRecord = await _context.ReUseScrapMasterDetails
                        .SingleOrDefaultAsync(r => r.ReUseScrapDetailsId == updateRecord.ReUseScrapDetailsId);

                    if (existingRecord != null)
                    {
                        existingRecord.Description = updateRecord.Description;
                        existingRecord.MaterialCode = updateRecord.MaterialCode;
                        existingRecord.Quantity = updateRecord.Quantity;
                        existingRecord.UOMId = updateRecord.UOMId;
                        existingRecord.SAPAreaId = updateRecord.SAPAreaId;
                        existingRecord.GlCode = updateRecord.GlCode;
                        existingRecord.Memo = updateRecord.Memo;
                        existingRecord.UpdatedAt = DateTime.Now;
                        existingRecord.UpdatedBy = scrapMasterAddOrUpdateDto.UserId;
                    }
                }

                // Add new records to the database
                if (newRecords.Count > 0)
                {
                    _context.ReUseScrapMasterDetails.AddRange(newRecords);
                }

                // Save changes to the database
                await _context.SaveChangesAsync();
            }

            return scrapMasterAddOrUpdateDto;
        }

        public async Task<bool> ScrapMasterDelete(int ScrapId)
        {
            var findScrapMaster = await _context.ScrapMaster.FindAsync(ScrapId);

            if (findScrapMaster != null)
            {
                findScrapMaster.IsDeleted = true;

                await _context.SaveChangesAsync();

                return true;
            }

            return false;
        }

        public async Task<GetScrapMasterSelectionViewModel> GetScrapMasterSelection()
        {
            GetScrapMasterSelectionViewModel data = new GetScrapMasterSelectionViewModel();

            data.ProductLineMasterSelView = await _context.ProductLineMasters.Select(c => new ProductLineMasterSelView
            {
                ProductLineId = c.ProductLineId,
                ProductLineCode = c.ProductLineCode,
                ProductLineName = c.ProductLineName
            }).ToListAsync();

            data.PlantCodeMasterSelView = await _context.PlantCodeMasters.Select(c => new PlantCodeMasterSelView
            {
                PlantCode = c.PlantCode,
                PlantCodeId = c.PlantCodeId,
                PlantCodeName = c.PlantCodeName
            }).ToListAsync();


            data.CategoryMasterSelView = await _context.CategoryMasters.Select(c => new CategoryMasterSelView
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
            }).ToListAsync();

            data.SubCategoryMasterSelView = await _context.SubCategoryMasters.Select(c => new SubCategoryMasterSelView
            {
                CategoryId = c.CategoryId,
                SubCategoryId = c.SubCategoryId,
                SubCategoryName = c.SubCategoryName
            }).ToListAsync();

            data.MaterialTypeMasterSelView = await _context.MaterialTypeMasters.Select(c => new MaterialTypeMasterSelView
            {
                MaterialTypeId = c.MaterialTypeId,
                MaterialTypeName = c.MaterialTypeName
            }).ToListAsync();

            data.MovementTypeMasterSelView = await _context.MovementTypeMasters.Select(c => new MovementTypeMasterSelView
            {
                MovementTypeId = c.MovementTypeId,
                MovementTypeName = c.MovementTypeName
            }).ToListAsync();


            data.SAPMasterSelView = await _context.SAPMaster.Select(c => new SAPMasterSelView
            {
               SAPId = c.SAPId,
               SAPName = c.SAPName

            }).ToListAsync();

            data.UOMMasterSelView = await _context.UOMMaster.Select(c => new UOMMasterSelView
            {
                UOMId = c.UOMId,
                UOMName = c.UOMName

            }).ToListAsync();

            return data;
        }


        #endregion

        #region Delete

        public async Task<List<ScrapMasterAttachmentView>> AddScrapMasterAttchment(ScrapMasterAttachmentAdd scrapMasterAttachmentAdd, int UserId)
        {
            var getScrapMaster = await _context.ScrapMaster.FindAsync(scrapMasterAttachmentAdd.ScrapId);

            if (getScrapMaster != null)
            {
                var newScrapMasterAttchment = new ScrapMasterAttachment()
                {
                    DocumentName = scrapMasterAttachmentAdd.DocumentName,
                    DocumentFilePath = $"/ScrapDocs/scrap_dir_{getScrapMaster.ScrapId}/MasterAttachments/{scrapMasterAttachmentAdd.DocumentName}",
                    ScrapId = getScrapMaster.ScrapId,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    CreatedBy = UserId
                };

                await _context.AddAsync(newScrapMasterAttchment);
                await _context.SaveChangesAsync();
            }

            var getScrapMasterAttchments = await _context.ScrapMasterAttachments.Where(c => c.ScrapId == scrapMasterAttachmentAdd.ScrapId && c.IsDeleted == false)
                   .Select(c => new ScrapMasterAttachmentView
                   {
                       ScrapAttachmentId = c.ScrapAttachmentId,
                       ScrapId = c.ScrapId,
                       DocumentName = c.DocumentName,
                       DocumentFilePath = c.DocumentFilePath
                   }).ToListAsync();

            return getScrapMasterAttchments;

        }

        public async Task<bool> DeleteScrapMasterAttchment(int ScrapAttachmentId)
        {
            var getAttachment = await _context.ScrapMasterAttachments.FindAsync(ScrapAttachmentId);

            if(getAttachment == null)
            {
                return false;
            }

            getAttachment.IsDeleted = true;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteScrapDetails(int ScrapDetailsId)
        {
            var getScrapDetails = await _context.ScrapMasterDetails.FindAsync(ScrapDetailsId);

            if (getScrapDetails == null)
            {
                return false;
            }

            getScrapDetails.IsDeleted = true;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteReUseScrapDetails(int ReUseScrapDetailsId)
        {
            var getReUseScrapDetails = await _context.ReUseScrapMasterDetails.FindAsync(ReUseScrapDetailsId);

            if (getReUseScrapDetails == null)
            {
                return false;
            }

            getReUseScrapDetails.IsDeleted = true;
            await _context.SaveChangesAsync();

            return true;
        }

        #endregion


    }
}
