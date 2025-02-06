using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model;
using TDSGScrapManagement.Model.Common;
using TDSGScrapManagement.Model.Create;
using TDSGScrapManagement.Model.Models;
using TDSGScrapManagement.Model.View;

namespace TDSGScrapManagement.Data.Repositories
{
    public class ScrapMasterRepository : IScrapMasterRepository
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

        public async Task<string> GetScrapMasterListByUser(int createdBy, int skip, int take, string order, string orderBy, string searchColumn, string searchValue, string DivisionID, string DepartmentID)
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
                command.Parameters.AddWithValue("@DivisionID", DivisionID);
                command.Parameters.AddWithValue("@DepartmentID", DepartmentID);

                await connection.OpenAsync();
                var jsonResult = await command.ExecuteScalarAsync();

                return Convert.ToString(jsonResult);
            }
        }

        public async Task<string> GetScrapMasterList(int createdBy, int skip, int take, string order, string orderBy, string searchColumn, string searchValue, string DivisionID, string DepartmentID)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand("SPP_GetScrapMasterList", connection)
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
                command.Parameters.AddWithValue("@DivisionID", DivisionID);
                command.Parameters.AddWithValue("@DepartmentID", DepartmentID);

                await connection.OpenAsync();
                var jsonResult = await command.ExecuteScalarAsync();

                return Convert.ToString(jsonResult);
            }
        }

        public async Task<ScrapMasterViewModel> GetScrapMasterById(int ScrapId)
        {
            var vWScrapmaster = new ScrapMasterViewModel();

            var findScrapMaster = await _context.ScrapMaster.FindAsync(ScrapId);

            if (findScrapMaster != null)
            {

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
                        Memo = c.Memo,
                        IsFileUpload = c.IsFileUpload,
                        IsSerialAdd = c.IsSerialAdd
                    })
                    .ToListAsync();

                foreach (var detail in getScrapMasterDetails)
                {
                    detail.ScrapMasterDetailsAttachmentView = await _context.ScrapMasterDetailsAttachments
                        .Where(x => x.ScrapDetailsId == detail.ScrapDetailsId && x.IsDeleted == false)
                        .Select(x => new ScrapMasterDetailsAttachmentView
                        {
                            ScrapDetailsAttachmentId = x.ScrapDetailsAttachmentId,
                            ScrapDetailsId = x.ScrapDetailsId,
                            DocumentName = x.DocumentName,
                            DocumentFilePath = x.DocumentFilePath
                        }).ToListAsync();
                }

                foreach (var detail in getScrapMasterDetails)
                {
                    detail.SerialNumMasterView = await _context.SerialNumMasters
                        .Where(x => x.ScrapDetailsId == detail.ScrapDetailsId && x.IsDeleted == false)
                        .Select(x => new SerialNumMasterView
                        {
                            SerialNumId = x.SerialNumId,
                            ScrapDetailsId = x.ScrapDetailsId,
                            SerialNumText = x.SerialNumText
                        }).ToListAsync();
                }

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

        public async Task<string> ScrapSerailValidation(bool Created, bool Updated, ScrapMasterAddOrUpdateDto scrapMasterAddOrUpdateDto)
        {
            try
            {
                if (Created)
                {
                    if (scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds != null && scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds.Count > 0)
                    {
                        var allSerialNumbers = new HashSet<string>(); // Store all serial numbers across all files and manually added

                        foreach (var srpDetailDto in scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds)
                        {
                            bool IsUploadFile = false;
                            double quantity = srpDetailDto.Quantity ?? 0;
                            int totalSerialsCount = 0; // Track total serials for validation
                            var serialsFromFiles = new HashSet<string>();
                            var description = srpDetailDto.Description; // Get description

                            if (srpDetailDto.ScrapMasterDetailsAttachmentAdds != null && srpDetailDto.ScrapMasterDetailsAttachmentAdds.Count > 0)
                            {
                                IsUploadFile = true;

                                // Import serials from all uploaded Excel files
                                //foreach (var serialFile in srpDetailDto.ScrapMasterDetailsAttachmentAdds)
                                //{
                                var serialFile = srpDetailDto.ScrapMasterDetailsAttachmentAdds.FirstOrDefault();

                                var importExcel = await ImportExcel(serialFile.FileBaseString);

                                if (importExcel != null && importExcel.SerialNumTextList != null && importExcel.SerialNumTextList.Count > 0)
                                {
                                    foreach (var serial in importExcel.SerialNumTextList)
                                    {
                                        if (allSerialNumbers.Contains(serial))
                                        {
                                            return $"Duplicate serial number '{serial}' found in uploaded files for '{description}'.";
                                        }
                                        serialsFromFiles.Add(serial);
                                        allSerialNumbers.Add(serial);
                                    }
                                }
                                //}
                                totalSerialsCount += serialsFromFiles.Count;
                            }

                            if (!IsUploadFile)
                            {
                                if (srpDetailDto.SerialNumMasterAdds != null && srpDetailDto.SerialNumMasterAdds.Count > 0)
                                {
                                    foreach (var manualSerial in srpDetailDto.SerialNumMasterAdds)
                                    {
                                        if (allSerialNumbers.Contains(manualSerial.SerialNumText))
                                        {
                                            return $"Duplicate serial number '{manualSerial.SerialNumText}' found in manually added serials for '{description}'.";
                                        }
                                        allSerialNumbers.Add(manualSerial.SerialNumText);
                                    }
                                    totalSerialsCount += srpDetailDto.SerialNumMasterAdds.Count;
                                }
                            }

                            // Validate total serials count matches quantity
                            if (totalSerialsCount != quantity)
                            {
                                return $"Serial number count ({totalSerialsCount}) does not match quantity ({quantity}) for '{description}'.";
                            }
                        }
                    }
                }
                else if (Updated)
                {
                    if (scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds != null && scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds.Count > 0)
                    {
                        var allSerialNumbers = new HashSet<string>(); // Store all serial numbers across all files and manually added

                        foreach (var srpDetailDto in scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds)
                        {
                            bool IsUploadFile = false;
                            double quantity = srpDetailDto.Quantity ?? 0;
                            int totalSerialsCount = 0; // Track total serials for validation
                            var serialsFromFiles = new HashSet<string>();
                            var description = srpDetailDto.Description; // Get description

                            if (srpDetailDto.ScrapMasterDetailsAttachmentAdds != null && srpDetailDto.ScrapMasterDetailsAttachmentAdds.Count > 0)
                            {
                                IsUploadFile = true;
                                // Check the new file and old file

                                var serialNewFile = srpDetailDto.ScrapMasterDetailsAttachmentAdds.Where(c => c.ScrapDetailsAttachmentId == 0).FirstOrDefault();

                                if (serialNewFile != null)
                                {
                                    // Import serials from all uploaded Excel files
                                    //foreach (var serialFile in serialNewFile)
                                    //{
                                    var serialFile = serialNewFile;

                                    if (!string.IsNullOrEmpty(serialFile.FileBaseString))
                                    {
                                        var importExcel = await ImportExcel(serialFile.FileBaseString);

                                        if (importExcel != null && importExcel.SerialNumTextList != null && importExcel.SerialNumTextList.Count > 0)
                                        {
                                            foreach (var serial in importExcel.SerialNumTextList)
                                            {
                                                if (allSerialNumbers.Contains(serial))
                                                {
                                                    return $"Duplicate serial number '{serial}' found in new uploaded files for '{description}'.";
                                                }
                                                serialsFromFiles.Add(serial);
                                                allSerialNumbers.Add(serial);
                                            }
                                        }
                                    }

                                    //}
                                    totalSerialsCount += serialsFromFiles.Count;
                                }
                                else
                                {
                                    var serialExistingFile = srpDetailDto.ScrapMasterDetailsAttachmentAdds.Where(c => c.ScrapDetailsAttachmentId > 0).FirstOrDefault();

                                    if (serialExistingFile != null)
                                    {
                                        var getSerialNum = await _context.SerialNumMasters
                                            .Where(c => c.ScrapDetailsAttachmentId == serialExistingFile.ScrapDetailsAttachmentId && c.IsDeleted == false)
                                            .ToListAsync();

                                        if (getSerialNum != null)
                                        {
                                            foreach (var serial in getSerialNum)
                                            {
                                                if (allSerialNumbers.Contains(serial.SerialNumText))
                                                {
                                                    return $"Duplicate serial number '{serial.SerialNumText}' found in uploaded files for '{description}'.";
                                                }
                                                serialsFromFiles.Add(serial.SerialNumText);
                                                allSerialNumbers.Add(serial.SerialNumText);
                                            }

                                            totalSerialsCount += serialsFromFiles.Count;
                                        }
                                    }

                                }


                            }

                            if (!IsUploadFile)
                            {
                                var chkScrapMasterdetails = await _context.ScrapMasterDetails.FindAsync(srpDetailDto.ScrapDetailsId);
                                if(chkScrapMasterdetails != null)
                                {
                                    if(chkScrapMasterdetails.IsFileUpload == true)
                                    {

                                    }
                                    else
                                    {
                                        if (srpDetailDto.SerialNumMasterAdds != null && srpDetailDto.SerialNumMasterAdds.Count > 0)
                                        {
                                            foreach (var manualSerial in srpDetailDto.SerialNumMasterAdds)
                                            {
                                                if (allSerialNumbers.Contains(manualSerial.SerialNumText))
                                                {
                                                    return $"Duplicate serial number '{manualSerial.SerialNumText}' found in manually added serials for '{description}'.";
                                                }
                                                allSerialNumbers.Add(manualSerial.SerialNumText);
                                            }
                                            totalSerialsCount += srpDetailDto.SerialNumMasterAdds.Count;
                                        }
                                    }
                                }
                                
                            }

                            // Validate total serials count matches quantity
                            if (totalSerialsCount != quantity)
                            {
                                return $"Serial number count ({totalSerialsCount}) does not match quantity ({quantity}) for '{description}'.";
                            }
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                return ex.Message;
            }

            return null; // Validation passed
        }

        public async Task<ScrapMasterAddOrUpdateDto> ScrapMasterAddOrUpdate(ScrapMasterAddOrUpdateDto scrapMasterAddOrUpdateDto)
        {

            var chkScrapMaster = await _context.ScrapMaster.FindAsync(scrapMasterAddOrUpdateDto.ScrapId);
            int ScrapId = 0;
            if (chkScrapMaster == null)
            {

                var validate = await ScrapSerailValidation(true, false, scrapMasterAddOrUpdateDto);

                if (validate != null)
                {
                    scrapMasterAddOrUpdateDto.ValidationMsg = validate;
                    return scrapMasterAddOrUpdateDto;
                }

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
                newScrapMaster.Status = "Draft";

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

                #region Comment-1-21-2025

                //if (scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds != null && scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds.Count > 0)
                //{
                //    // Temporary mapping to link input DTOs with created ScrapMasterDetails
                //    var scrapDetailsMapping = new Dictionary<ScrapMasterDetailsAdd, ScrapMasterDetails>();

                //    // Prepare ScrapMasterDetails list
                //    var scrapMasterDetailsList = scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds.Select(srpDetailDto =>
                //    {
                //        var newScrapMasterDetails = new ScrapMasterDetails
                //        {
                //            Description = srpDetailDto.Description,
                //            MaterialCode = srpDetailDto.MaterialCode,
                //            Quantity = srpDetailDto.Quantity,
                //            UOMId = srpDetailDto.UOMId,
                //            SAPAreaId = srpDetailDto.SAPAreaId,
                //            GlCode = srpDetailDto.GlCode,
                //            Memo = srpDetailDto.Memo,
                //            ScrapId = ScrapId,
                //            IsDeleted = false,
                //            CreatedAt = DateTime.Now,
                //            CreatedBy = scrapMasterAddOrUpdateDto.UserId
                //        };

                //        scrapDetailsMapping[srpDetailDto] = newScrapMasterDetails;
                //        return newScrapMasterDetails;
                //    }).ToList();

                //    await _context.ScrapMasterDetails.AddRangeAsync(scrapMasterDetailsList);

                //    // Prepare ScrapMasterDetailsAttachments list
                //    var scrapMasterDetailsAttachments = new List<ScrapMasterDetailsAttachment>();
                //    foreach (var srpDetailDto in scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds)
                //    {
                //        if (srpDetailDto.ScrapMasterDetailsAttachmentAdds != null && srpDetailDto.ScrapMasterDetailsAttachmentAdds.Count > 0)
                //        {
                //            // Use the mapping to get the correct ScrapMasterDetails object
                //            var associatedScrapDetail = scrapDetailsMapping[srpDetailDto];

                //            scrapMasterDetailsAttachments.AddRange(
                //                srpDetailDto.ScrapMasterDetailsAttachmentAdds.Select(attachment => new ScrapMasterDetailsAttachment
                //                {
                //                    DocumentName = attachment.DocumentName,
                //                    DocumentFilePath = $"/ScrapDocs/scrap_dir_{ScrapId}/SerialNumAttachments/{attachment.DocumentName}",
                //                    ScrapDetailsId = associatedScrapDetail.ScrapDetailsId, // Correctly linked ScrapDetailsId
                //                    IsDeleted = false,
                //                    CreatedAt = DateTime.Now,
                //                    CreatedBy = scrapMasterAddOrUpdateDto.UserId
                //                })
                //            );
                //        }
                //    }

                //    if (scrapMasterDetailsAttachments.Any())
                //    {
                //        await _context.ScrapMasterDetailsAttachments.AddRangeAsync(scrapMasterDetailsAttachments);
                //    }
                //}

                //if (scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds != null && scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds.Count > 0)
                //{
                //    // Prepare ReUseScrapMasterDetails list
                //    var reuseScrapMasterDetailsList = scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds.Select(c => new ReUseScrapMasterDetails
                //    {
                //        Description = c.Description,
                //        MaterialCode = c.MaterialCode,
                //        Quantity = c.Quantity,
                //        UOMId = c.UOMId,
                //        SAPAreaId = c.SAPAreaId,
                //        GlCode = c.GlCode,
                //        Memo = c.Memo,
                //        ScrapId = ScrapId,
                //        IsDeleted = false,
                //        CreatedAt = DateTime.Now,
                //        CreatedBy = scrapMasterAddOrUpdateDto.UserId
                //    }).ToList();

                //    await _context.ReUseScrapMasterDetails.AddRangeAsync(reuseScrapMasterDetailsList);
                //}

                //// Save all changes in a single transaction
                //await _context.SaveChangesAsync();

                #endregion

                #region Create Record

                if (scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds != null && scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds.Count > 0)
                {
                    //var objs = scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds.Select(c => new ScrapMasterDetails
                    //{
                    //    Description = c.Description,
                    //    MaterialCode = c.MaterialCode,
                    //    Quantity = c.Quantity,
                    //    UOMId = c.UOMId,
                    //    SAPAreaId = c.SAPAreaId,
                    //    GlCode = c.GlCode,
                    //    Memo = c.Memo,
                    //    ScrapId = ScrapId,
                    //    IsDeleted = false,
                    //    CreatedAt = DateTime.Now,
                    //    CreatedBy = scrapMasterAddOrUpdateDto.UserId
                    //}).ToList();

                    //_context.ScrapMasterDetails.AddRange(objs);
                    //await _context.SaveChangesAsync();

                    foreach (var srpDetailDto in scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds)
                    {
                        var newScrapMasterDetails = new ScrapMasterDetails();
                        newScrapMasterDetails.Description = srpDetailDto.Description;
                        newScrapMasterDetails.MaterialCode = srpDetailDto.MaterialCode;
                        newScrapMasterDetails.Quantity = srpDetailDto.Quantity;
                        newScrapMasterDetails.UOMId = srpDetailDto.UOMId;
                        newScrapMasterDetails.SAPAreaId = srpDetailDto.SAPAreaId;
                        newScrapMasterDetails.GlCode = srpDetailDto.GlCode;
                        newScrapMasterDetails.Memo = srpDetailDto.Memo;
                        newScrapMasterDetails.ScrapId = ScrapId;
                        newScrapMasterDetails.IsDeleted = false;
                        newScrapMasterDetails.CreatedAt = DateTime.Now;
                        newScrapMasterDetails.CreatedBy = scrapMasterAddOrUpdateDto.UserId;

                        await _context.ScrapMasterDetails.AddAsync(newScrapMasterDetails);
                        await _context.SaveChangesAsync();

                        bool IsUploadFile = false;

                        if (srpDetailDto.ScrapMasterDetailsAttachmentAdds != null && srpDetailDto.ScrapMasterDetailsAttachmentAdds.Count > 0)
                        {
                            IsUploadFile = true;

                            newScrapMasterDetails.IsFileUpload = true;

                            var objs = srpDetailDto.ScrapMasterDetailsAttachmentAdds.Select(c => new ScrapMasterDetailsAttachment
                            {
                                FileBaseString = c.FileBaseString,
                                DocumentName = c.DocumentName,
                                DocumentFilePath = $"/ScrapDocs/scrap_dir_{ScrapId}/SerialNumAttachment/{c.DocumentName}",
                                ScrapDetailsId = newScrapMasterDetails.ScrapDetailsId,
                                IsDeleted = false,
                                CreatedAt = DateTime.Now,
                                CreatedBy = scrapMasterAddOrUpdateDto.UserId
                            }).ToList();

                            await _context.ScrapMasterDetailsAttachments.AddRangeAsync(objs);
                            await _context.SaveChangesAsync();

                            //import excel
                            foreach (var serialFile in objs)
                            {
                                var importExcel = await ImportExcel(serialFile.FileBaseString);

                                if (importExcel != null)
                                {
                                    if (importExcel.SerialNumTextList != null && importExcel.SerialNumTextList.Count > 0)
                                    {
                                        foreach (var serial in importExcel.SerialNumTextList)
                                        {
                                            var addSerialNum = new SerialNumMaster()
                                            {
                                                ScrapDetailsAttachmentId = serialFile.ScrapDetailsAttachmentId,
                                                CreatedAt = DateTime.Now,
                                                CreatedBy = scrapMasterAddOrUpdateDto.UserId,
                                                SerialNumText = serial,
                                                ScrapDetailsId = serialFile.ScrapDetailsId,
                                                IsDeleted = false
                                            };

                                            await _context.AddAsync(addSerialNum);
                                        }

                                        await _context.SaveChangesAsync();
                                    }
                                }
                            }

                        }

                        if (IsUploadFile == false)
                        {
                            if (srpDetailDto.SerialNumMasterAdds != null && srpDetailDto.SerialNumMasterAdds.Count > 0)
                            {
                                newScrapMasterDetails.IsSerialAdd = true;

                                var objs = srpDetailDto.SerialNumMasterAdds.Select(c => new SerialNumMaster
                                {
                                    ScrapDetailsId = newScrapMasterDetails.ScrapDetailsId,
                                    SerialNumText = c.SerialNumText,
                                    IsDeleted = false,
                                    CreatedAt = DateTime.Now,
                                    CreatedBy = scrapMasterAddOrUpdateDto.UserId
                                }).ToList();

                                await _context.SerialNumMasters.AddRangeAsync(objs);
                                await _context.SaveChangesAsync();

                            }
                        }

                    }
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

                #endregion

                return scrapMasterAddOrUpdateDto;

            }
            else if (chkScrapMaster != null)
            {

                var validate = await ScrapSerailValidation(false, true, scrapMasterAddOrUpdateDto);

                if (validate != null)
                {
                    scrapMasterAddOrUpdateDto.ValidationMsg = validate;
                    return scrapMasterAddOrUpdateDto;
                }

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
                    #region Add Records
                    // Add new records
                    var newRecords = scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds
                        .Where(c => c.ScrapDetailsId == 0)
                        .ToList();

                    foreach (var srpDetailDto in newRecords)
                    {
                        var newScrapMasterDetails = new ScrapMasterDetails();
                        newScrapMasterDetails.Description = srpDetailDto.Description;
                        newScrapMasterDetails.MaterialCode = srpDetailDto.MaterialCode;
                        newScrapMasterDetails.Quantity = srpDetailDto.Quantity;
                        newScrapMasterDetails.UOMId = srpDetailDto.UOMId;
                        newScrapMasterDetails.SAPAreaId = srpDetailDto.SAPAreaId;
                        newScrapMasterDetails.GlCode = srpDetailDto.GlCode;
                        newScrapMasterDetails.Memo = srpDetailDto.Memo;
                        newScrapMasterDetails.ScrapId = ScrapId;
                        newScrapMasterDetails.IsDeleted = false;
                        newScrapMasterDetails.CreatedAt = DateTime.Now;
                        newScrapMasterDetails.CreatedBy = scrapMasterAddOrUpdateDto.UserId;

                        await _context.ScrapMasterDetails.AddAsync(newScrapMasterDetails);
                        await _context.SaveChangesAsync();

                        bool IsUploadFile = false;

                        if (srpDetailDto.ScrapMasterDetailsAttachmentAdds != null && srpDetailDto.ScrapMasterDetailsAttachmentAdds.Count > 0)
                        {
                            IsUploadFile = true;

                            newScrapMasterDetails.IsFileUpload = true;

                            var objs = srpDetailDto.ScrapMasterDetailsAttachmentAdds.Select(c => new ScrapMasterDetailsAttachment
                            {
                                FileBaseString = c.FileBaseString,
                                DocumentName = c.DocumentName,
                                DocumentFilePath = $"/ScrapDocs/scrap_dir_{ScrapId}/SerialNumAttachment/{c.DocumentName}",
                                ScrapDetailsId = newScrapMasterDetails.ScrapDetailsId,
                                IsDeleted = false,
                                CreatedAt = DateTime.Now,
                                CreatedBy = scrapMasterAddOrUpdateDto.UserId
                            }).ToList();

                            await _context.ScrapMasterDetailsAttachments.AddRangeAsync(objs);
                            await _context.SaveChangesAsync();

                            //import excel
                            foreach (var serialFile in objs)
                            {


                                var importExcel = await ImportExcel(serialFile.FileBaseString);

                                if (importExcel != null)
                                {
                                    if (importExcel.SerialNumTextList != null && importExcel.SerialNumTextList.Count > 0)
                                    {
                                        foreach (var serial in importExcel.SerialNumTextList)
                                        {
                                            var addSerialNum = new SerialNumMaster()
                                            {
                                                ScrapDetailsAttachmentId = serialFile.ScrapDetailsAttachmentId,
                                                CreatedAt = DateTime.Now,
                                                CreatedBy = scrapMasterAddOrUpdateDto.UserId,
                                                SerialNumText = serial,
                                                ScrapDetailsId = serialFile.ScrapDetailsId,
                                                IsDeleted = false
                                            };

                                            await _context.AddAsync(addSerialNum);
                                        }

                                        await _context.SaveChangesAsync();
                                    }
                                }
                            }
                        }

                        if (IsUploadFile == false)
                        {
                            if (srpDetailDto.SerialNumMasterAdds != null && srpDetailDto.SerialNumMasterAdds.Count > 0)
                            {
                                newScrapMasterDetails.IsSerialAdd = true;

                                var objs = srpDetailDto.SerialNumMasterAdds.Select(c => new SerialNumMaster
                                {
                                    ScrapDetailsId = newScrapMasterDetails.ScrapDetailsId,
                                    SerialNumText = c.SerialNumText,
                                    IsDeleted = false,
                                    CreatedAt = DateTime.Now,
                                    CreatedBy = scrapMasterAddOrUpdateDto.UserId
                                }).ToList();

                                await _context.SerialNumMasters.AddRangeAsync(objs);
                                await _context.SaveChangesAsync();

                            }
                        }

                    }

                    #endregion

                    #region Comment-1-21-2025

                    // Temporary mapping to link input DTOs with created ScrapMasterDetails
                    //var scrapDetailsMapping = new Dictionary<ScrapMasterDetailsAdd, ScrapMasterDetails>();

                    //// Prepare ScrapMasterDetails list
                    //var scrapMasterDetailsList = scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds.Where(c => c.ScrapDetailsId == 0).Select(srpDetailDto =>
                    //{
                    //    var newScrapMasterDetails = new ScrapMasterDetails
                    //    {
                    //        Description = srpDetailDto.Description,
                    //        MaterialCode = srpDetailDto.MaterialCode,
                    //        Quantity = srpDetailDto.Quantity,
                    //        UOMId = srpDetailDto.UOMId,
                    //        SAPAreaId = srpDetailDto.SAPAreaId,
                    //        GlCode = srpDetailDto.GlCode,
                    //        Memo = srpDetailDto.Memo,
                    //        ScrapId = ScrapId,
                    //        IsDeleted = false,
                    //        CreatedAt = DateTime.Now,
                    //        CreatedBy = scrapMasterAddOrUpdateDto.UserId
                    //    };

                    //    scrapDetailsMapping[srpDetailDto] = newScrapMasterDetails;
                    //    return newScrapMasterDetails;
                    //}).ToList();

                    //await _context.ScrapMasterDetails.AddRangeAsync(scrapMasterDetailsList);

                    //// Prepare ScrapMasterDetailsAttachments list
                    //var scrapMasterDetailsAttachments = new List<ScrapMasterDetailsAttachment>();
                    //foreach (var srpDetailDto in scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds)
                    //{
                    //    if (srpDetailDto.ScrapMasterDetailsAttachmentAdds != null && srpDetailDto.ScrapMasterDetailsAttachmentAdds.Count > 0)
                    //    {
                    //        // Use the mapping to get the correct ScrapMasterDetails object
                    //        var associatedScrapDetail = scrapDetailsMapping[srpDetailDto];

                    //        scrapMasterDetailsAttachments.AddRange(
                    //            srpDetailDto.ScrapMasterDetailsAttachmentAdds.Select(attachment => new ScrapMasterDetailsAttachment
                    //            {
                    //                DocumentName = attachment.DocumentName,
                    //                DocumentFilePath = $"/ScrapDocs/scrap_dir_{ScrapId}/SerialNumAttachments/{attachment.DocumentName}",
                    //                ScrapDetailsId = associatedScrapDetail.ScrapDetailsId, // Correctly linked ScrapDetailsId
                    //                IsDeleted = false,
                    //                CreatedAt = DateTime.Now,
                    //                CreatedBy = scrapMasterAddOrUpdateDto.UserId
                    //            })
                    //        );
                    //    }
                    //}

                    //if (scrapMasterDetailsAttachments.Any())
                    //{
                    //    await _context.ScrapMasterDetailsAttachments.AddRangeAsync(scrapMasterDetailsAttachments);
                    //}
                    #endregion

                    #region Update Records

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

                        bool IsUploadFile = false;

                        if (updateRecord.ScrapMasterDetailsAttachmentAdds != null && updateRecord.ScrapMasterDetailsAttachmentAdds.Count > 0)
                        {
                            IsUploadFile = true;

                            var objs = updateRecord.ScrapMasterDetailsAttachmentAdds.Where(c => c.ScrapDetailsAttachmentId == 0).Select(c => new ScrapMasterDetailsAttachment
                            {
                                FileBaseString = c.FileBaseString,
                                DocumentName = c.DocumentName,
                                DocumentFilePath = $"/ScrapDocs/scrap_dir_{ScrapId}/SerialNumAttachment/{c.DocumentName}",
                                ScrapDetailsId = updateRecord.ScrapDetailsId,
                                IsDeleted = false,
                                CreatedAt = DateTime.Now,
                                CreatedBy = scrapMasterAddOrUpdateDto.UserId
                            }).ToList();

                            await _context.ScrapMasterDetailsAttachments.AddRangeAsync(objs);
                            await _context.SaveChangesAsync();

                            //import excel
                            foreach (var serialFile in objs)
                            {

                                var importExcel = await ImportExcel(serialFile.FileBaseString);

                                if (importExcel != null)
                                {
                                    if (importExcel.SerialNumTextList != null && importExcel.SerialNumTextList.Count > 0)
                                    {
                                        foreach (var serial in importExcel.SerialNumTextList)
                                        {
                                            var addSerialNum = new SerialNumMaster()
                                            {
                                                ScrapDetailsAttachmentId = serialFile.ScrapDetailsAttachmentId,
                                                CreatedAt = DateTime.Now,
                                                CreatedBy = scrapMasterAddOrUpdateDto.UserId,
                                                SerialNumText = serial,
                                                ScrapDetailsId = serialFile.ScrapDetailsId,
                                                IsDeleted = false
                                            };

                                            await _context.AddAsync(addSerialNum);
                                        }

                                        await _context.SaveChangesAsync();
                                    }
                                }
                            }
                        }

                        if (IsUploadFile == false)
                        {
                            if (updateRecord.SerialNumMasterAdds != null && updateRecord.SerialNumMasterAdds.Count > 0)
                            {
                                var createObjs = updateRecord.SerialNumMasterAdds.Where(c => c.SerialNumId == 0 && c.ScrapDetailsId > 0).Select(c =>
                                new SerialNumMaster
                                {
                                    ScrapDetailsId = updateRecord.ScrapDetailsId,
                                    SerialNumText = c.SerialNumText,
                                    IsDeleted = false,
                                    CreatedAt = DateTime.Now,
                                    CreatedBy = scrapMasterAddOrUpdateDto.UserId
                                }).ToList();

                                var updateObjs = updateRecord.SerialNumMasterAdds.Where(c => c.SerialNumId > 0 && c.ScrapDetailsId > 0).ToList();

                                foreach (var c in updateObjs)
                                {
                                    var data = await _context.SerialNumMasters.Where(x => x.SerialNumId == c.SerialNumId).SingleOrDefaultAsync();

                                    if (data != null)
                                    {
                                        data.SerialNumText = c.SerialNumText;
                                        data.UpdatedAt = DateTime.Now;
                                        data.UpdatedBy = scrapMasterAddOrUpdateDto.UserId;
                                    }
                                }

                                await _context.SerialNumMasters.AddRangeAsync(createObjs);
                                //await _context.SaveChangesAsync();

                            }
                        }

                    }

                    foreach (var ScrapDetailsAttachmentId in scrapMasterAddOrUpdateDto.DeletedScrapDetailsAttachmentIds)
                    {
                        var getAttachment = await _context.ScrapMasterDetailsAttachments.FindAsync(ScrapDetailsAttachmentId);
                        if (getAttachment != null)
                        {
                            getAttachment.IsDeleted = true;

                            var getSerialNums = await _context.SerialNumMasters.Where(c => c.ScrapDetailsAttachmentId == ScrapDetailsAttachmentId).ToListAsync();

                            foreach (var serialNum in getSerialNums)
                            {
                                serialNum.DeletedAt = DateTime.Now;
                                serialNum.IsDeleted = true;
                            }

                        }


                    }

                    foreach (var deleteSerial in scrapMasterAddOrUpdateDto.SerialNumMasterDeletes)
                    {
                        if (deleteSerial.SerialNumId > 0 && deleteSerial.ScrapDetailsId > 0)
                        {
                            var getSerial = await _context.SerialNumMasters.FindAsync(deleteSerial.SerialNumId);
                            getSerial.DeletedAt = DateTime.Now;
                            getSerial.IsDeleted = true;
                        }
                    }

                    // Save changes to the database
                    await _context.SaveChangesAsync();

                    #endregion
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

        public async Task<List<SerialNumByScrapDetailsIdView>> GetSerialNumByScrapDetailsId(int ScrapDetailsId)
        {
            var serialNumList = await _context.SerialNumMasters.Where(c => c.ScrapDetailsId == ScrapDetailsId && c.IsDeleted == false)
                .Select(c => new SerialNumByScrapDetailsIdView
                {
                    SerialNumId = c.SerialNumId,
                    ScrapDetailsId = c.ScrapDetailsId,
                    SerialNumText = c.SerialNumText
                })
                .ToListAsync();

            return serialNumList;
        }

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

        public async Task<List<ScrapMasterDetailsAttachmentView>> AddScrapSerialAttchment(ScrapMasterDetailsAttachmentAdd scrapMasterDetailsAttachmentAdd, int UserId)
        {
            try
            {
                var getScrapMasterDetails = await _context.ScrapMasterDetails.FindAsync(scrapMasterDetailsAttachmentAdd.ScrapDetailsId);

                if (getScrapMasterDetails != null)
                {
                    var importExcel = await ImportExcel(scrapMasterDetailsAttachmentAdd.FileBaseString);

                    if (importExcel != null)
                    {
                        var getExistingSerials = await _context.SerialNumMasters.Where(c => c.ScrapDetailsId == scrapMasterDetailsAttachmentAdd.ScrapDetailsId).ToListAsync();

                        if (getExistingSerials != null && getExistingSerials.Count > 0)
                        {
                            foreach (var s in getExistingSerials)
                            {
                                s.IsDeleted = true;
                                s.DeletedAt = DateTime.Now;
                            }
                        }

                        if (importExcel.SerialNumTextList != null && importExcel.SerialNumTextList.Count > 0)
                        {
                            foreach (var serial in importExcel.SerialNumTextList)
                            {
                                var addSerialNum = new SerialNumMaster()
                                {
                                    CreatedAt = DateTime.Now,
                                    CreatedBy = UserId,
                                    SerialNumText = serial,
                                    ScrapDetailsId = scrapMasterDetailsAttachmentAdd.ScrapDetailsId,
                                    IsDeleted = false
                                };

                                await _context.AddAsync(addSerialNum);
                            }
                        }


                    }

                    var newScrapMasterDetailsAttchment = new ScrapMasterDetailsAttachment()
                    {
                        FileBaseString = scrapMasterDetailsAttachmentAdd.FileBaseString,
                        DocumentName = scrapMasterDetailsAttachmentAdd.DocumentName,
                        DocumentFilePath = $"/ScrapDocs/scrap_dir_{getScrapMasterDetails.ScrapId}/SerialNumAttachments/{scrapMasterDetailsAttachmentAdd.DocumentName}",
                        ScrapDetailsId = getScrapMasterDetails.ScrapDetailsId,
                        IsDeleted = false,
                        CreatedAt = DateTime.Now,
                        CreatedBy = UserId
                    };

                    await _context.AddAsync(newScrapMasterDetailsAttchment);
                    await _context.SaveChangesAsync();
                }

                var getScrapMasterDetilsAttchments = await _context.ScrapMasterDetailsAttachments.Where(c => c.ScrapDetailsId == scrapMasterDetailsAttachmentAdd.ScrapDetailsId && c.IsDeleted == false)
                       .Select(c => new ScrapMasterDetailsAttachmentView
                       {
                           ScrapDetailsAttachmentId = c.ScrapDetailsAttachmentId,
                           ScrapDetailsId = c.ScrapDetailsId,
                           DocumentName = c.DocumentName,
                           DocumentFilePath = c.DocumentFilePath
                       }).ToListAsync();

                return getScrapMasterDetilsAttchments;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion

        #region Delete

        public async Task<bool> DeleteScrapMasterAttchment(int ScrapAttachmentId)
        {
            var getAttachment = await _context.ScrapMasterAttachments.FindAsync(ScrapAttachmentId);

            if (getAttachment == null)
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

        public async Task<bool> DeleteScrapSerialAttchment(int ScrapDetailsAttachmentId)
        {
            var getAttachment = await _context.ScrapMasterDetailsAttachments.FindAsync(ScrapDetailsAttachmentId);

            if (getAttachment == null)
            {
                return false;
            }

            getAttachment.IsDeleted = true;
            await _context.SaveChangesAsync();

            return true;
        }

        #endregion

        #region Import Excel Function

        public async Task<ImportExcelData> ImportExcel(string fileBase64String)
        {
            var extractedData = new ImportExcelData(); // Store serial numbers

            try
            {

                if (string.IsNullOrEmpty(fileBase64String))
                {
                    throw new Exception("No file provided.");
                }

                // Remove the data URL prefix if it exists
                if (fileBase64String.StartsWith("data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;base64,"))
                {
                    fileBase64String = fileBase64String.Substring("data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;base64,".Length);
                }

                // Decode the Base64 string to byte array
                byte[] fileBytes = Convert.FromBase64String(fileBase64String);

                // Load the byte array into a MemoryStream
                using (var memoryStream = new MemoryStream(fileBytes))
                {
                    // Load the worksheet using ClosedXML
                    using (var workbook = new XLWorkbook(memoryStream))
                    {
                        var worksheet = workbook.Worksheet(1); // Assuming first sheet, adjust as necessary

                        if (worksheet == null)
                        {
                            throw new Exception("Worksheet is empty.");
                        }

                        // Get headers
                        var firstRow = worksheet.FirstRowUsed();
                        var headers = firstRow.CellsUsed().Select(cell => cell.Value.ToString().Trim()).ToList();

                        if (!headers.Contains("SerialNumbers"))
                        {
                            throw new Exception("Invalid Excel format. Required column: 'SerialNumbers'.");
                        }

                        // Find the column index for 'SerialNumbers'
                        int serialColumnIndex = headers.IndexOf("SerialNumbers") + 1;

                        var serialNumbersSet = new HashSet<string>(); // For duplicate check


                        // Iterate through rows, skipping the header row
                        foreach (var row in worksheet.RowsUsed().Skip(1))
                        {
                            var serialCell = row.Cell(serialColumnIndex);

                            // Validate 'SerialNumbers' column (should not be empty)
                            string serialNumber = serialCell.GetString().Trim();
                            if (string.IsNullOrEmpty(serialNumber))
                            {
                                throw new Exception($"Serial number is missing at row {row.RowNumber()}.");
                            }
                            if (!serialNumbersSet.Add(serialNumber))
                            {
                                throw new Exception($"Duplicate serial number '{serialNumber}' found at row {row.RowNumber()}.");
                            }

                            // Add valid serial number to the list
                            extractedData.SerialNumTextList.Add(serialNumber);
                        }

                        // If everything is valid, process extractedData
                        //await ProcessExtractedData(extractedData);

                        return extractedData;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error importing Excel: {ex.Message}");
                return extractedData;
            }
        }

        // Mock function for further processing
        private async Task ProcessExtractedData(List<string> extractedData)
        {
            await Task.Delay(100); // Simulate async processing
            Console.WriteLine($"Processed {extractedData.Count} serial numbers successfully.");
        }

        #endregion

        #region Department AND Division

        public async Task<List<DivisionViewDto>> GetDivision()
        {
            var divisionList = await _masterContext.DivisionMasters.Where(c => c.IsActive == true).Select(c => new DivisionViewDto
            {
                DivisionID = c.DivisionID,
                Name = c.Name

            }).ToListAsync();

            return divisionList;
        }

        public async Task<List<DepartmentViewDto>> GetDepartment()
        {
            var departmentList = await _masterContext.DepartmentMasters.Where(c => c.IsActive == true).Select(c => new DepartmentViewDto
            {
                DepartmentID = c.DepartmentID,
                Name = c.Name

            }).ToListAsync();

            return departmentList;
        }

        #endregion

    }
}
