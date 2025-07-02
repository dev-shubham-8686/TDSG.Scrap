using ClosedXML.Excel;
using IronPdf;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Buffers;
using System.Data;
using System.Text;
using TDSGScrapManagement.Data.ApiCalls;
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
        private readonly string _connectionString;
        private readonly INotificationHelperRepository _notificationHelperRepository;
        private readonly IExceptionRepository _exceptionRepository;
        private readonly ApiCallHelper _apiCallHelper;
        private readonly ILogger<ScrapMasterRepository> _logger;
        #endregion

        #region Constructor
        public ScrapMasterRepository(TDSGScrapManagementDbContext context, IConfiguration configuration, INotificationHelperRepository notificationHelperRepository, IExceptionRepository exceptionRepository, ApiCallHelper apiCallHelper, ILogger<ScrapMasterRepository> logger)
        {
            _context = context;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _notificationHelperRepository = notificationHelperRepository;
            _exceptionRepository = exceptionRepository;
            _apiCallHelper = apiCallHelper;
            _logger = logger;
        }
        #endregion

        #region CRUD

        public async Task<string> GetScrapMasterListByUser(int createdBy, int skip, int take, string order, string orderBy, string searchColumn, string searchValue, string divisionID, string departmentID)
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
                command.Parameters.AddWithValue("@DivisionID", divisionID);
                command.Parameters.AddWithValue("@DepartmentID", departmentID);

                await connection.OpenAsync();
                var jsonResult = await command.ExecuteScalarAsync();

                return Convert.ToString(jsonResult);
            }
        }

        public async Task<string> GetScrapMasterList(int createdBy, int skip, int take, string order, string orderBy, string searchColumn, string searchValue, string divisionID, string departmentID)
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
                command.Parameters.AddWithValue("@DivisionID", divisionID);
                command.Parameters.AddWithValue("@DepartmentID", departmentID);

                await connection.OpenAsync();
                var jsonResult = await command.ExecuteScalarAsync();

                return Convert.ToString(jsonResult);
            }
        }

        public async Task<string> GetScrapMasterApproverList(int employeeId, int skip, int take, string order, string orderBy, string searchColumn, string searchValue, string divisionID, string departmentID)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand("SPP_GetScrapMasterApproverList", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.AddWithValue("@employeeId", employeeId);
                command.Parameters.AddWithValue("@skip", skip);
                command.Parameters.AddWithValue("@take", take);
                command.Parameters.AddWithValue("@order", order);
                command.Parameters.AddWithValue("@orderBy", orderBy);
                command.Parameters.AddWithValue("@searchColumn", searchColumn);
                command.Parameters.AddWithValue("@searchValue", searchValue);
                command.Parameters.AddWithValue("@DivisionID", divisionID);
                command.Parameters.AddWithValue("@DepartmentID", departmentID);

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
                vWScrapmaster.DocNumOne = findScrapMaster.DocNumOne;
                vWScrapmaster.DocNumTwo = findScrapMaster.DocNumTwo;
                vWScrapmaster.IsQcApproval = findScrapMaster.IsQcApproval;
                vWScrapmaster.MovementTypeMaster_Other = findScrapMaster.MovementTypeMaster_Other;
                vWScrapmaster.IsSapReversal = findScrapMaster.IsSapReversal;
                vWScrapmaster.CivicCode = findScrapMaster.CivicCode;
                vWScrapmaster.Category_Other = findScrapMaster.Category_Other;
                vWScrapmaster.SubCategory_Other = findScrapMaster.SubCategory_Other;

                var findEmp = await _context.AllEmployeeViews.Where(x => x.EmployeeID == findScrapMaster.CreatedBy).SingleOrDefaultAsync();

                vWScrapmaster.RequestBy = findEmp?.EmployeeName;
                vWScrapmaster.DepartmentName = findEmp?.Department;
                vWScrapmaster.DepartmentId = findEmp?.DepartmentID;
                vWScrapmaster.DivisionName = findEmp?.Division;
                vWScrapmaster.DivisionId = findEmp?.DivisionID;

                int? seqNum = await _context.WorkflowMasters.Where(x => x.FormId == ScrapId && x.IsActive == true && x.Status == ApprovalTaskStatus.Approved.ToString())
                                            .OrderByDescending(x => x.WorkflowId).Select(x => x.SequenceNo).FirstOrDefaultAsync();

                vWScrapmaster.SeqNumber = seqNum;

                var scrapStatusCheck = await _context.ScrapErrorViews.Where(c => c.ScrapId == ScrapId).FirstOrDefaultAsync();
                if (scrapStatusCheck != null)
                {
                    vWScrapmaster.Error = scrapStatusCheck.Error;
                }

                var ringiId = await _context.GetRingiIdViews.Where(c => c.ScrapId == ScrapId).FirstOrDefaultAsync();
                if (ringiId != null)
                {
                    vWScrapmaster.RingiId = ringiId.RingiId;
                }

                var scrapApprovers = await _context.WorkflowMasters.FirstOrDefaultAsync(x => x.FormId == ScrapId && x.Status == ApprovalTaskStatus.InReview.ToString() && x.IsActive == true);

                if (scrapApprovers != null)
                {
                    if (scrapApprovers.DelegateUserId > 0)
                    {
                        vWScrapmaster.ActiveUserId = scrapApprovers.DelegateUserId;
                    }
                    else
                    {
                        vWScrapmaster.ActiveUserId = scrapApprovers.AssignedToUserId;
                    }
                }

                var getScrapMasterAttchments = await _context.ScrapMasterAttachments.Where(c => c.ScrapId == ScrapId && c.IsDeleted == false)
                    .Select(c => new ScrapMasterAttachmentView
                    {
                        ScrapAttachmentId = c.ScrapAttachmentId,
                        ScrapId = c.ScrapId,
                        DocumentName = c.DocumentName,
                        DocumentFilePath = c.DocumentFilePath
                    }).ToListAsync();

                vWScrapmaster.ScrapMasterAttachmentView = getScrapMasterAttchments.Any() ? getScrapMasterAttchments : new List<ScrapMasterAttachmentView>();

                var getScrapMasterDetails = await _context.ScrapMasterDetailsDbViews.Where(c => c.ScrapId == ScrapId && c.IsDeleted == false)
                    .Select(c => new ScrapMasterDetailsView
                    {
                        ScrapDetailsId = c.ScrapDetailsId,
                        ScrapId = c.ScrapId,
                        MaterialId = c.MaterialId,
                        Description = c.Description,
                        MaterialCode = c.MaterialCode,
                        Quantity = c.Quantity,
                        UOM = c.UOM,
                        SAPAreaId = c.SAPAreaId,
                        GlCode = c.GlCode,
                        Memo = c.Memo,
                        IsFileUpload = c.IsFileUpload,
                        IsSerialAdd = c.IsSerialAdd,
                        ValidationStatus = c.ValidationStatus,
                        ValidationErrors = c.ValidationErrors,
                        IsSerialValidated = c.ValidationStatus == ValidationStatus.Validated.ToString(),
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

                var getReUseScrapMaster = await _context.ReUseScrapMasterDetailsDbViews.Where(c => c.ScrapId == ScrapId && c.IsDeleted == false)
                    .Select(c => new ReUseScrapMasterDetailsView
                    {
                        ReUseScrapDetailsId = c.ReUseScrapDetailsId,
                        MaterialId = c.MaterialId,
                        ScrapId = c.ScrapId,
                        Description = c.Description,
                        MaterialCode = c.MaterialCode,
                        Quantity = c.Quantity,
                        UOM = c.UOM,
                        SAPAreaId = c.SAPAreaId,
                        GlCode = c.GlCode,
                        Memo = c.Memo,
                        Is532Done = c.Is532Done,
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
                var materialTypeName = await _context.MaterialTypeMasters.Where(x => x.MaterialTypeId == scrapMasterAddOrUpdateDto.MaterialTypeId).Select(x => x.MaterialTypeName).FirstOrDefaultAsync();
                if (Created)
                {
                    if (scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds != null && scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds.Count > 0)
                    {
                        var allSerialNumbers = new HashSet<string>();

                        foreach (var srpDetailDto in scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds)
                        {
                            bool IsUploadFile = false;
                            double quantity = srpDetailDto.Quantity ?? 0;
                            int totalSerialsCount = 0;
                            var serialsFromFiles = new HashSet<string>();
                            var description = srpDetailDto.Description;

                            if (srpDetailDto.ScrapMasterDetailsAttachmentAdds != null && srpDetailDto.ScrapMasterDetailsAttachmentAdds.Count > 0)
                            {
                                IsUploadFile = true;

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

                            if ((materialTypeName.ToLower() != "rm" && materialTypeName.ToLower() != "sfg") && totalSerialsCount != quantity)
                            {
                                return $"Serial number count : {totalSerialsCount} does not match quantity : {quantity} for '{description}'.";
                            }
                        }
                    }
                }
                else if (Updated)
                {
                    if (scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds != null && scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds.Count > 0)
                    {
                        var allSerialNumbers = new HashSet<string>();

                        foreach (var srpDetailDto in scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds)
                        {
                            bool IsUploadFile = false;
                            double quantity = srpDetailDto.Quantity ?? 0;
                            int totalSerialsCount = 0;
                            var serialsFromFiles = new HashSet<string>();
                            var description = srpDetailDto.Description;
                            bool isNewScrapDetail = srpDetailDto.ScrapId > 0;

                            if (srpDetailDto.ScrapMasterDetailsAttachmentAdds != null && srpDetailDto.ScrapMasterDetailsAttachmentAdds.Count > 0)
                            {
                                IsUploadFile = true;

                                var serialNewFile = srpDetailDto.ScrapMasterDetailsAttachmentAdds.Where(c => c.ScrapDetailsAttachmentId == 0).FirstOrDefault();

                                if (serialNewFile != null)
                                {
                                    #region NewFile Upload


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


                                    totalSerialsCount += serialsFromFiles.Count;

                                    #endregion
                                }
                                else
                                {
                                    #region ExstingFile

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

                                    #endregion
                                }


                            }

                            if (!IsUploadFile)
                            {

                                if (isNewScrapDetail == true)
                                {
                                    #region NewSerial Entry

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

                                    #endregion

                                }
                                else if (isNewScrapDetail == false)
                                {
                                    #region OldSerial Entry

                                    var chkScrapMasterdetails = await _context.ScrapMasterDetails.FindAsync(srpDetailDto.ScrapDetailsId);

                                    if (chkScrapMasterdetails != null && chkScrapMasterdetails.IsFileUpload == true)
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

                                    #endregion
                                }
                            }

                            if ((materialTypeName.ToLower() != "rm" && materialTypeName.ToLower() != "sfg") && totalSerialsCount != quantity)
                            {
                                return $"Serial number count : {totalSerialsCount} does not match quantity : {quantity} for '{description}'.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "ScrapSerailValidation");
            }

            return null;
        }

        public async Task<ScrapMasterAddOrUpdateDto> ScrapMasterAddOrUpdate(ScrapMasterAddOrUpdateDto scrapMasterAddOrUpdateDto)
        {
            var chkScrapMaster = await _context.ScrapMaster.FindAsync(scrapMasterAddOrUpdateDto.ScrapId);
            int ScrapId = 0;
            bool isSerialNumberChange = false;

            if (chkScrapMaster == null)
            {
                var getProductLine = await _context.ProductLineMasters.SingleOrDefaultAsync(c => c.ProductLineId == scrapMasterAddOrUpdateDto.ProductionLineId);
                var getDivision = await _context.MREF_DivisionMasterViews.SingleOrDefaultAsync(c => c.DivisionID == scrapMasterAddOrUpdateDto.DivisionId);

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
                newScrapMaster.DepartmentId = scrapMasterAddOrUpdateDto.DepartmentId;
                newScrapMaster.DivisionId = scrapMasterAddOrUpdateDto.DivisionId;
                newScrapMaster.RequestBy = scrapMasterAddOrUpdateDto.RequestBy;
                newScrapMaster.IsSubmit = scrapMasterAddOrUpdateDto.IsSubmit ?? false;
                newScrapMaster.IsDeleted = false;
                newScrapMaster.Status = ApprovalTaskStatus.Draft.ToString();
                newScrapMaster.IsQcApproval = scrapMasterAddOrUpdateDto.IsQcApproval;
                newScrapMaster.MovementTypeId = scrapMasterAddOrUpdateDto.MovementTypeId;
                newScrapMaster.MovementTypeMaster_Other = scrapMasterAddOrUpdateDto.MovementTypeMaster_Other;
                newScrapMaster.CivicCode = scrapMasterAddOrUpdateDto.CivicCode;
                newScrapMaster.Category_Other = scrapMasterAddOrUpdateDto.Category_Other;
                newScrapMaster.SubCategory_Other = scrapMasterAddOrUpdateDto.SubCategory_Other;
                newScrapMaster.Error = null;

                await _context.AddAsync(newScrapMaster);

                await _context.SaveChangesAsync();

                ScrapId = newScrapMaster.ScrapId;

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
                }

                #region Create Record

                if (scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds != null && scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds.Count > 0)
                {
                    foreach (var srpDetailDto in scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds)
                    {
                        var newScrapMasterDetails = new ScrapMasterDetails();
                        newScrapMasterDetails.MaterialId = srpDetailDto.MaterialId;
                        newScrapMasterDetails.Quantity = srpDetailDto.Quantity;
                        //newScrapMasterDetails.UOMId = srpDetailDto.UOMId;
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

                if (scrapMasterAddOrUpdateDto.IsReUseMaterial == true)
                {
                    if (scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds != null && scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds.Count > 0)
                    {
                        var objs = scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds.Select(c => new ReUseScrapMasterDetails
                        {
                            MaterialId = c.MaterialId,
                            Quantity = c.Quantity,
                            //UOMId = c.UOMId,
                            SAPAreaId = c.SAPAreaId,
                            GlCode = c.GlCode,
                            Memo = c.Memo,
                            ScrapId = ScrapId,
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            CreatedBy = scrapMasterAddOrUpdateDto.UserId
                        }).ToList();

                        _context.ReUseScrapMasterDetails.AddRange(objs);
                    }
                }

                await _context.SaveChangesAsync();

                #endregion

                //if (scrapMasterAddOrUpdateDto.IsSubmit == true && scrapMasterAddOrUpdateDto.IsAmendReSubmitTask == false)
                //{
                //    var data = await SubmitRequest(ScrapId, scrapMasterAddOrUpdateDto.UserId ?? 0, scrapMasterAddOrUpdateDto.SelectedUserId, scrapMasterAddOrUpdateDto.IsNa);
                //}
                //else if (scrapMasterAddOrUpdateDto.IsSubmit == true && scrapMasterAddOrUpdateDto.IsAmendReSubmitTask == true)
                //{
                //    await ReSubmitRequest(ScrapId, scrapMasterAddOrUpdateDto.UserId ?? 0, scrapMasterAddOrUpdateDto.WorkflowComments ?? "ReSubmit Request", scrapMasterAddOrUpdateDto.SelectedUserId, scrapMasterAddOrUpdateDto.IsNa);
                //}
                //else
                //{
                await InsertHistoryData(ScrapId, FormType.ScrapManagement.ToString(), "Requestor", "Update Status as Draft", "Draft", scrapMasterAddOrUpdateDto.UserId ?? 0, HistoryAction.Save.ToString(), 0);
                await ValidateSerialNumber(ScrapId);
                //}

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

                var getProductLine = await _context.ProductLineMasters.SingleOrDefaultAsync(c => c.ProductLineId == scrapMasterAddOrUpdateDto.ProductionLineId);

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
                if (chkScrapMaster.PlantCodeId != scrapMasterAddOrUpdateDto.PlantCodeId || chkScrapMaster.ProductionLineId != scrapMasterAddOrUpdateDto.ProductionLineId)
                {
                    var parts = chkScrapMaster.ScrapTicketNo.Split('-');
                    parts[3] = getProductLine?.ProductLineCode;
                    chkScrapMaster.ScrapTicketNo = string.Join("-", parts);
                }
                chkScrapMaster.ProductionLineId = scrapMasterAddOrUpdateDto.ProductionLineId;
                chkScrapMaster.PlantNameId = scrapMasterAddOrUpdateDto.PlantNameId;
                chkScrapMaster.PlantCodeId = scrapMasterAddOrUpdateDto.PlantCodeId;
                chkScrapMaster.DepartmentId = scrapMasterAddOrUpdateDto.DepartmentId;
                chkScrapMaster.DivisionId = scrapMasterAddOrUpdateDto.DivisionId;
                chkScrapMaster.RequestBy = scrapMasterAddOrUpdateDto.RequestBy;
                //chkScrapMaster.IsSubmit = scrapMasterAddOrUpdateDto.IsSubmit ?? false;
                chkScrapMaster.IsQcApproval = scrapMasterAddOrUpdateDto.IsQcApproval;
                chkScrapMaster.MovementTypeId = scrapMasterAddOrUpdateDto.MovementTypeId;
                chkScrapMaster.MovementTypeMaster_Other = scrapMasterAddOrUpdateDto.MovementTypeMaster_Other;
                chkScrapMaster.CivicCode = scrapMasterAddOrUpdateDto.CivicCode;
                chkScrapMaster.Category_Other = scrapMasterAddOrUpdateDto.Category_Other;
                chkScrapMaster.SubCategory_Other = scrapMasterAddOrUpdateDto.SubCategory_Other;
                chkScrapMaster.Error = null;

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
                    var newRecords = scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds
                        .Where(c => c.ScrapDetailsId == 0)
                        .ToList();

                    foreach (var srpDetailDto in newRecords)
                    {
                        var newScrapMasterDetails = new ScrapMasterDetails();
                        newScrapMasterDetails.MaterialId = srpDetailDto.MaterialId;
                        newScrapMasterDetails.Quantity = srpDetailDto.Quantity;
                        // newScrapMasterDetails.UOMId = srpDetailDto.UOMId;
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

                                        isSerialNumberChange = true;

                                        await _context.SaveChangesAsync();
                                    }
                                }
                            }
                        }

                        if (IsUploadFile == false)
                        {
                            if (srpDetailDto.SerialNumMasterAdds != null && srpDetailDto.SerialNumMasterAdds.Count > 0)
                            {
                                isSerialNumberChange = true;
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

                    #region Update Records

                    var updateRecords = scrapMasterAddOrUpdateDto.ScrapMasterDetailsAdds
                        .Where(c => c.ScrapDetailsId > 0)
                        .ToList();

                    foreach (var updateRecord in updateRecords)
                    {
                        var existingRecord = await _context.ScrapMasterDetails
                            .SingleOrDefaultAsync(r => r.ScrapDetailsId == updateRecord.ScrapDetailsId);

                        if (existingRecord != null)
                        {
                            existingRecord.MaterialId = updateRecord.MaterialId;
                            existingRecord.Quantity = updateRecord.Quantity;
                            //existingRecord.UOMId = updateRecord.UOMId;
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

                            foreach (var serialFile in objs)
                            {
                                var importExcel = await ImportExcel(serialFile.FileBaseString);

                                if (importExcel != null)
                                {
                                    if (importExcel.SerialNumTextList != null && importExcel.SerialNumTextList.Count > 0)
                                    {
                                        foreach (var serial in importExcel.SerialNumTextList)
                                        {
                                            isSerialNumberChange = true;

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
                                        if (data.SerialNumText != c.SerialNumText)
                                        {
                                            isSerialNumberChange = true;
                                        }
                                        data.SerialNumText = c.SerialNumText;
                                        data.UpdatedAt = DateTime.Now;
                                        data.UpdatedBy = scrapMasterAddOrUpdateDto.UserId;
                                    }
                                }

                                await _context.SerialNumMasters.AddRangeAsync(createObjs);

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

                    await _context.SaveChangesAsync();

                    #endregion
                }

                if (scrapMasterAddOrUpdateDto.IsReUseMaterial == true)
                {
                    if (scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds != null && scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds.Count > 0)
                    {
                        var newRecords = scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds
                            .Where(c => c.ReUseScrapDetailsId == 0)
                            .Select(c => new ReUseScrapMasterDetails
                            {
                                MaterialId = c.MaterialId,
                                Quantity = c.Quantity,
                                //UOMId = c.UOMId,
                                SAPAreaId = c.SAPAreaId,
                                GlCode = c.GlCode,
                                Memo = c.Memo,
                                ScrapId = ScrapId,
                                IsDeleted = false,
                                CreatedAt = DateTime.Now,
                                CreatedBy = scrapMasterAddOrUpdateDto.UserId
                            })
                            .ToList();

                        var updateRecords = scrapMasterAddOrUpdateDto.ReUseScrapMasterDetailsAdds
                            .Where(c => c.ReUseScrapDetailsId > 0)
                            .ToList();

                        foreach (var updateRecord in updateRecords)
                        {
                            var existingRecord = await _context.ReUseScrapMasterDetails
                                .SingleOrDefaultAsync(r => r.ReUseScrapDetailsId == updateRecord.ReUseScrapDetailsId);

                            if (existingRecord != null)
                            {
                                existingRecord.MaterialId = updateRecord.MaterialId;
                                existingRecord.Quantity = updateRecord.Quantity;
                                //existingRecord.UOMId = updateRecord.UOMId;
                                existingRecord.SAPAreaId = updateRecord.SAPAreaId;
                                existingRecord.GlCode = updateRecord.GlCode;
                                existingRecord.Memo = updateRecord.Memo;
                                existingRecord.UpdatedAt = DateTime.Now;
                                existingRecord.UpdatedBy = scrapMasterAddOrUpdateDto.UserId;
                            }
                        }

                        if (newRecords.Count > 0)
                        {
                            _context.ReUseScrapMasterDetails.AddRange(newRecords);
                        }

                        await _context.SaveChangesAsync();
                    }
                }
                else
                {
                    await _context.SPP_UpdateScrapMaster_Remove_On_IsReUseMaterial(scrapMasterAddOrUpdateDto.ScrapId, false, scrapMasterAddOrUpdateDto.UserId ?? 0);
                }

                if (scrapMasterAddOrUpdateDto.SeqNumber == 0)
                {
                    if (scrapMasterAddOrUpdateDto.IsSubmit == true && scrapMasterAddOrUpdateDto.IsAmendReSubmitTask == false)
                    {
                        var data = await SubmitRequest(ScrapId, scrapMasterAddOrUpdateDto.UserId ?? 0, scrapMasterAddOrUpdateDto.SelectedUserId, scrapMasterAddOrUpdateDto.IsNa);
                    }
                    else if (scrapMasterAddOrUpdateDto.IsSubmit == true && scrapMasterAddOrUpdateDto.IsAmendReSubmitTask == true)
                    {
                        if (scrapMasterAddOrUpdateDto.IsAnyQtyAddOrUpdate == true)
                        {
                            if (isSerialNumberChange)
                            {
                                await ValidateSerialNumber(ScrapId);
                            }

                            await ReSubmitRequest(ScrapId, scrapMasterAddOrUpdateDto.UserId ?? 0, scrapMasterAddOrUpdateDto.WorkflowComments ?? "ReSubmit Request", scrapMasterAddOrUpdateDto.SelectedUserId, scrapMasterAddOrUpdateDto.IsNa);
                        }
                        else
                        {
                            await ReSubmitRequestFlowContinue(ScrapId, scrapMasterAddOrUpdateDto.UserId ?? 0, scrapMasterAddOrUpdateDto.WorkflowComments ?? "ReSubmit Request");
                        }
                    }
                    else
                    {
                        await InsertHistoryData(ScrapId, FormType.ScrapManagement.ToString(), "Requestor", "Update Status as Draft", "Draft", scrapMasterAddOrUpdateDto.UserId ?? 0, HistoryAction.Save.ToString(), 0);
                        await ValidateSerialNumber(ScrapId);
                    }
                }
            }

            return scrapMasterAddOrUpdateDto;
        }

        public async Task<bool> ScrapMasterDelete(int ScrapId)
        {
            var findScrapMaster = await _context.ScrapMaster.FindAsync(ScrapId);

            if (findScrapMaster != null)
            {
                if (findScrapMaster.Status != ApprovalTaskStatus.Draft.ToString())
                {
                    string movementType = await _context.ScrapMaster
                        .Join(_context.MovementTypeMasters, sm => sm.MovementTypeId, mtm => mtm.MovementTypeId, (sm, mtm) => new { sm, mtm })
                        .Where(x => string.IsNullOrEmpty(x.sm.MovementTypeMaster_Other) && x.sm.ScrapId == ScrapId && (x.sm.IsDeleted == null || x.sm.IsDeleted == false))
                        .Select(x => x.mtm.MovementTypeName).FirstOrDefaultAsync();
                    if (movementType != null)
                    {
                        if (movementType == "Regular scrap.")
                        {
                            (bool success, string error) = await PostScrapDetails(ScrapId, "D");
                            _logger.LogInformation($"PostScrapDetails result: success={success}, error={error}, movementType={movementType}");
                            if (success)
                            {
                                (bool success1, string error1) = await PostScrapDetails(ScrapId, "B");
                                _logger.LogInformation($"PostScrapDetails result: success={success1}, error={error1}, movementType={movementType}");
                                if (!success1)
                                {
                                    findScrapMaster.Error = error1;
                                    await _context.SaveChangesAsync();
                                    return false;
                                }
                            }
                            else
                            {
                                findScrapMaster.Error = error;
                                await _context.SaveChangesAsync();
                                return false;
                            }
                        }
                        else if (movementType == "Material consumption" || movementType == "Recoverable")
                        {
                            (bool success, string error) = await PostScrapDetails(ScrapId, "F");
                            _logger.LogInformation($"PostScrapDetails result: success={success}, error={error}, movementType={movementType}");
                            if (success)
                            {
                                (bool success1, string error1) = await PostScrapDetails(ScrapId, "B");
                                _logger.LogInformation($"PostScrapDetails result: success={success1}, error={error1}, movementType={movementType}");
                                if (!success1)
                                {
                                    findScrapMaster.Error = error1;
                                    await _context.SaveChangesAsync();
                                    return false;
                                }
                            }
                            else
                            {
                                findScrapMaster.Error = error;
                                await _context.SaveChangesAsync();
                                return false;
                            }
                        }
                        else
                        {
                            (bool success, string error) = await PostScrapDetails(ScrapId, "H");
                            _logger.LogInformation($"PostScrapDetails result: success={success}, error={error}, movementType={movementType}");
                            if (success)
                            {

                                (bool success1, string error1) = await PostScrapDetails(ScrapId, "B");
                                _logger.LogInformation($"PostScrapDetails result: success={success1}, error={error1}, movementType={movementType}");
                                if (!success1)
                                {
                                    findScrapMaster.Error = error1;
                                    await _context.SaveChangesAsync();
                                    return false;
                                }
                            }
                            else
                            {
                                findScrapMaster.Error = error;
                                await _context.SaveChangesAsync();
                                return false;
                            }
                        }
                    }

                    findScrapMaster.Status = ApprovalTaskStatus.Cancelled.ToString();

                    await _context.SaveChangesAsync();

                    return true;
                }
                else
                {
                    findScrapMaster.Status = ApprovalTaskStatus.Cancelled.ToString();

                    await _context.SaveChangesAsync();

                    return true;
                }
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
                ProductLineName = c.ProductLineName,
                PlantCodeId = c.PlantCodeId,
                IsDeleted = c.IsDeleted
            }).ToListAsync();

            data.PlantCodeMasterSelView = await _context.PlantCodeMasters.Select(c => new PlantCodeMasterSelView
            {
                PlantCode = c.PlantCode,
                PlantCodeId = c.PlantCodeId,
                PlantCodeName = c.PlantCodeName,
                IsDeleted = c.IsDeleted
            }).ToListAsync();


            data.CategoryMasterSelView = await _context.CategoryMasters.Select(c => new CategoryMasterSelView
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                IsDeleted = c.IsDeleted
            }).ToListAsync();

            //data.CategoryMasterSelView.Add(new CategoryMasterSelView { CategoryId = -1, CategoryName = "Other", IsDeleted = false });

            data.SubCategoryMasterSelView = await _context.SubCategoryMasters.Select(c => new SubCategoryMasterSelView
            {
                CategoryId = c.CategoryId,
                SubCategoryId = c.SubCategoryId,
                SubCategoryName = c.SubCategoryName,
                IsDeleted = c.IsDeleted
            }).ToListAsync();

            //data.SubCategoryMasterSelView.Add(new SubCategoryMasterSelView { CategoryId = -1, SubCategoryId = -1, IsDeleted = false, SubCategoryName = "Other" });

            data.MaterialTypeMasterSelView = await _context.MaterialTypeMasters.Select(c => new MaterialTypeMasterSelView
            {
                MaterialTypeId = c.MaterialTypeId,
                MaterialTypeName = c.MaterialTypeName,
                IsDeleted = c.IsDeleted
            }).ToListAsync();

            data.MovementTypeMasterSelView = await _context.MovementTypeMasters.Select(c => new MovementTypeMasterSelView
            {
                MovementTypeId = c.MovementTypeId,
                MovementTypeName = c.MovementTypeName,
                IsDeleted = c.IsDeleted
            }).ToListAsync();

            //data.MovementTypeMasterSelView.Add(new MovementTypeMasterSelView { MovementTypeId = -1, MovementTypeName = "Other", IsDeleted = false });

            data.SAPMasterSelView = await _context.SAPMaster.Select(c => new SAPMasterSelView
            {
                SAPId = c.SAPId,
                SAPName = c.SAPName,
                IsDeleted = c.IsDeleted,
                PlantCodeId = c.PlantCodeId,
            }).ToListAsync();

            data.UOMMasterSelView = await _context.UOMMaster.Select(c => new UOMMasterSelView
            {
                UOMId = c.UOMId,
                UOMName = c.UOMName,
                IsDeleted = c.IsDeleted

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

        public async Task<bool> AddScrapMasterAttchment(ScrapMasterAttachmentAdd scrapMasterAttachmentAdd, int UserId)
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

            return true;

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
                CallException(ex, "AddScrapSerialAttchment");
            }

            return null;
        }

        public async Task<ScrapDataChangeTriggerResDto> ScrapDataChangeTrigger(ScrapDataChangeTriggerReqDto scrapDataChangeTriggerReqDto)
        {
            var chkScrapMaster = await _context.ScrapMaster.FindAsync(scrapDataChangeTriggerReqDto.ScrapId);
            int ScrapId = 0;
            bool isAnyQtyAddOrUpdate = false;

            var res = new ScrapDataChangeTriggerResDto() { Result = false, ValidationMsg = null };

            if (chkScrapMaster != null)
            {
                ScrapId = chkScrapMaster.ScrapId;

                if (scrapDataChangeTriggerReqDto.ScrapMasterDetailsDataChangeDtos != null && scrapDataChangeTriggerReqDto.ScrapMasterDetailsDataChangeDtos.Count > 0)
                {
                    #region Add Records
                    var newRecords = scrapDataChangeTriggerReqDto.ScrapMasterDetailsDataChangeDtos
                        .Where(c => c.ScrapDetailsId == 0)
                        .ToList();

                    foreach (var srpDetailDto in newRecords)
                    {
                        if (srpDetailDto.Quantity > 0)
                        {
                            isAnyQtyAddOrUpdate = true;
                        }
                    }

                    #endregion

                    #region Update Records

                    var updateRecords = scrapDataChangeTriggerReqDto.ScrapMasterDetailsDataChangeDtos
                        .Where(c => c.ScrapDetailsId > 0)
                        .ToList();

                    foreach (var updateRecord in updateRecords)
                    {
                        var existingRecord = await _context.ScrapMasterDetails
                            .SingleOrDefaultAsync(r => r.ScrapDetailsId == updateRecord.ScrapDetailsId);

                        if (existingRecord != null)
                        {
                            if (existingRecord.Quantity != updateRecord.Quantity)
                            {
                                isAnyQtyAddOrUpdate = true;
                            }

                        }
                    }
                    #endregion
                }

                if (scrapDataChangeTriggerReqDto.IsReUseMaterial == true)
                {
                    if (scrapDataChangeTriggerReqDto.ReUseScrapMasterDetailsDataChangeDtos != null && scrapDataChangeTriggerReqDto.ReUseScrapMasterDetailsDataChangeDtos.Count > 0)
                    {
                        #region Add Records
                        var newRecords = scrapDataChangeTriggerReqDto.ReUseScrapMasterDetailsDataChangeDtos
                            .Where(c => c.ReUseScrapDetailsId == 0)
                            .ToList();

                        foreach (var srpDetailDto in newRecords)
                        {
                            if (srpDetailDto.Quantity > 0)
                            {
                                isAnyQtyAddOrUpdate = true;
                            }
                        }

                        #endregion

                        #region Update Records

                        var updateRecords = scrapDataChangeTriggerReqDto.ReUseScrapMasterDetailsDataChangeDtos
                            .Where(c => c.ReUseScrapDetailsId > 0)
                            .ToList();

                        foreach (var updateRecord in updateRecords)
                        {
                            var existingRecord = await _context.ReUseScrapMasterDetails
                                .SingleOrDefaultAsync(r => r.ReUseScrapDetailsId == updateRecord.ReUseScrapDetailsId);
                            if (existingRecord != null)
                            {
                                if (existingRecord.Quantity != updateRecord.Quantity)
                                {
                                    isAnyQtyAddOrUpdate = true;
                                }
                            }
                        }
                        #endregion
                    }
                }
            }

            if (isAnyQtyAddOrUpdate == true)
            {
                res.Result = true;
            }

            return res;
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

            await RemoveOnScrapMasterDetailsAsync(ScrapDetailsId, 0);

            return true;
        }

        private async Task RemoveOnScrapMasterDetailsAsync(int scrapDetailsId, int updatedBy)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SPP_SerialNumMaster_Remove_On_ScrapMasterDetails", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ScrapDetailsId", scrapDetailsId);
                    cmd.Parameters.AddWithValue("@UpdatedBy", updatedBy);

                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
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
            var extractedData = new ImportExcelData();

            try
            {
                if (string.IsNullOrEmpty(fileBase64String))
                {
                    throw new Exception("No file provided.");
                }

                if (fileBase64String.StartsWith("data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;base64,"))
                {
                    fileBase64String = fileBase64String.Substring("data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;base64,".Length);
                }

                byte[] fileBytes = Convert.FromBase64String(fileBase64String);

                using (var memoryStream = new MemoryStream(fileBytes))
                {
                    using (var workbook = new XLWorkbook(memoryStream))
                    {
                        var worksheet = workbook.Worksheet(1);

                        if (worksheet == null)
                        {
                            throw new Exception("Worksheet is empty.");
                        }

                        var firstRow = worksheet.FirstRowUsed();
                        var headers = firstRow.CellsUsed().Select(cell => cell.Value.ToString().Trim()).ToList();

                        if (!headers.Contains("SerialNumbers"))
                        {
                            throw new Exception("Invalid Excel format. Required column: 'SerialNumbers'.");
                        }

                        int serialColumnIndex = headers.IndexOf("SerialNumbers") + 1;

                        var serialNumbersSet = new HashSet<string>();

                        foreach (var row in worksheet.RowsUsed().Skip(1))
                        {
                            var serialCell = row.Cell(serialColumnIndex);

                            string serialNumber = serialCell.GetString().Trim();
                            if (string.IsNullOrEmpty(serialNumber))
                            {
                                throw new Exception($"Serial number is missing at row {row.RowNumber()}.");
                            }
                            if (!serialNumbersSet.Add(serialNumber))
                            {
                                throw new Exception($"Duplicate serial number '{serialNumber}' found at row {row.RowNumber()}.");
                            }

                            extractedData.SerialNumTextList.Add(serialNumber);
                        }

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

        #endregion

        #region Department AND Division Selection

        public async Task<List<DivisionViewDto>> GetDivision()
        {
            var divisionList = await _context.MREF_DivisionMasterViews.Where(c => c.IsActive == true).Select(c => new DivisionViewDto
            {
                DivisionID = c.DivisionID,
                Name = c.Name

            }).ToListAsync();

            return divisionList;
        }

        public async Task<List<DepartmentViewDto>> GetDepartment()
        {
            var departmentList = await _context.MREF_DepartmentMasterViews.Where(c => c.IsActive == true).Select(c => new DepartmentViewDto
            {
                DepartmentID = c.DepartmentID,
                Name = c.Name,
                DivisionID = c.DivisionID

            }).ToListAsync();

            return departmentList;
        }

        #endregion

        #region WorkFlow Request
        public async Task InsertHistoryData(int formId, string formtype, string role, string comment, string status, int actionByUserID, string actionType, int delegateUserId)
        {
            var workFlowHistroy = new WorkflowHistroyMaster()
            {
                FormId = formId,
                FormName = formtype,
                CreatedAt = DateTime.Now,
                CreatedBy = actionByUserID,
                Role = role,
                Status = status,
                Comments = comment,
                ActionType = actionType,
                DelegateUserId = delegateUserId,
            };
            await _context.WorkflowHistroyMasters.AddAsync(workFlowHistroy);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> SubmitRequest(int formId, int userId, int? selectedUserId, bool? IsNa)
        {
            try
            {
                var getScrapMaster = await _context.ScrapMaster.SingleOrDefaultAsync(c => c.ScrapId == formId && c.IsDeleted == false);
                if (getScrapMaster != null)
                {
                    string movementType = await _context.ScrapMaster
                    .Join(_context.MovementTypeMasters, sm => sm.MovementTypeId, mtm => mtm.MovementTypeId, (sm, mtm) => new { sm, mtm })
                    .Where(x => string.IsNullOrEmpty(x.sm.MovementTypeMaster_Other) && x.sm.ScrapId == formId && (x.sm.IsDeleted == null || x.sm.IsDeleted == false))
                    .Select(x => x.mtm.MovementTypeName).FirstOrDefaultAsync();
                    if (movementType != null)
                    {
                        (bool success, string error) = await PostScrapDetails(formId, "A");
                        _logger.LogInformation($"PostScrapDetails result: success={success}, error={error}, movementType={movementType}");
                        if (!success)
                        {
                            getScrapMaster.Error = error;
                            await _context.SaveChangesAsync();
                            return false;
                        }
                    }
                    getScrapMaster.IsSubmit = true;
                    getScrapMaster.Status = ApprovalTaskStatus.InReview.ToString();
                    await _context.SaveChangesAsync();

                    await InsertHistoryData(formId, FormType.ScrapManagement.ToString(), "Requestor", "Submit the Form", ApprovalTaskStatus.InReview.ToString(), userId, HistoryAction.Submit.ToString(), 0);
                    await ScrapApproverMatrix(userId, formId, selectedUserId, IsNa);
                    await _notificationHelperRepository.SendScrapEmail(formId, EmailNotificationAction.Submitted, string.Empty, 0);

                    return true;
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "SubmitRequest");
            }

            return false;
        }

        public async Task<bool> ReSubmitRequest(int formId, int userId, string comments, int? selectedUserId, bool? IsNa)
        {
            try
            {
                var getScrapMaster = await _context.ScrapMaster.SingleOrDefaultAsync(c => c.ScrapId == formId && c.IsDeleted == false);
                if (getScrapMaster != null)
                {
                    (bool success, string error) = await PostScrapDetails(formId, "A");
                    _logger.LogInformation($"PostScrapDetails result: success={success}, error={error}");
                    if (!success)
                    {
                        getScrapMaster.Error = error;
                        await _context.SaveChangesAsync();
                        return false;
                    }

                    getScrapMaster.Status = ApprovalTaskStatus.InReview.ToString();
                    await _context.SaveChangesAsync();

                    var approverTaskDetails = await _context.WorkflowMasters.Where(c => c.FormId == formId).ToListAsync();

                    approverTaskDetails.ForEach(a =>
                    {
                        a.IsActive = false;
                        a.UpdatedBy = userId;
                        a.UpdatedAt = DateTime.Now;
                    });

                    await _context.SaveChangesAsync();

                    await ScrapApproverMatrix(userId, formId, selectedUserId, IsNa);

                    var updatedApprovers = await _context.WorkflowMasters
                    .Where(c => c.FormId == formId && c.IsActive == true)
                    .ToListAsync();

                    foreach (var updated in updatedApprovers)
                    {
                        if (updated.SequenceNo < 4)
                        {
                            var old = approverTaskDetails.FirstOrDefault(x => x.SequenceNo == updated.SequenceNo && x.SequenceNo < 4 && updated.SequenceNo < 4);
                            if (old != null)
                            {
                                updated.DelegateUserId = old.DelegateUserId;
                                updated.DelegateBy = old.DelegateBy;
                                updated.DelegateOn = old.DelegateOn;
                                updated.UpdatedBy = userId;
                                updated.UpdatedAt = DateTime.Now;
                            }
                        }
                    }

                    await _context.SaveChangesAsync();

                    await InsertHistoryData(formId, FormType.ScrapManagement.ToString(), "Requestor", "ReSubmit the Form", ApprovalTaskStatus.InReview.ToString(), userId, HistoryAction.ReSubmitted.ToString(), 0);
                    await _notificationHelperRepository.SendScrapEmail(formId, EmailNotificationAction.ReSubmitted, "ReSubmit the Form", 0);

                    return true;
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "ReSubmitRequest");
            }

            return false;
        }

        public async Task<bool> ReSubmitRequestFlowReinitiated(int scrapId, int userId, string comments)
        {
            try
            {
                var getScrapMaster = await _context.ScrapMaster.Where(c => c.ScrapId == scrapId && c.IsDeleted == false).SingleOrDefaultAsync();

                if (getScrapMaster != null)
                {
                    getScrapMaster.IsSubmit = false;
                    getScrapMaster.Status = ApprovalTaskStatus.Draft.ToString();
                    getScrapMaster.UpdatedBy = userId;

                    await _context.SaveChangesAsync();
                    await InsertHistoryData(scrapId, FormType.ScrapManagement.ToString(), "Requestor", comments, ApprovalTaskStatus.ReSubmitted.ToString(), userId, HistoryAction.ReSubmitted.ToString(), 0);

                    var sendNotification = await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.ReSubmitted, comments, 0);

                    var approverTaskDetails = await _context.WorkflowMasters.Where(x => x.FormId == scrapId).ToListAsync();
                    foreach (var item in approverTaskDetails)
                    {
                        item.IsActive = false;
                        item.UpdatedBy = userId;
                        item.UpdatedAt = DateTime.Now;
                    }

                    await _context.SaveChangesAsync();

                    return true;
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "ReSubmitRequestReinitiated");
            }

            return false;
        }

        public async Task<bool> ReSubmitRequestFlowContinue(int scrapId, int userId, string comments)
        {
            try
            {
                var getScrapMaster = await _context.ScrapMaster.Where(c => c.ScrapId == scrapId && c.IsDeleted == false).SingleOrDefaultAsync();

                if (getScrapMaster != null)
                {
                    getScrapMaster.Status = ApprovalTaskStatus.InReview.ToString();

                    await _context.SaveChangesAsync();

                    var askToAmendTaskDetail = await _context.WorkflowMasters.Where(x => x.FormId == scrapId
                    && x.Status == ApprovalTaskStatus.UnderAmendment.ToString() &&
                    x.IsActive == true).FirstOrDefaultAsync();

                    if (askToAmendTaskDetail != null)
                    {
                        askToAmendTaskDetail.Status = ApprovalTaskStatus.InReview.ToString();
                        askToAmendTaskDetail.Comments = null;
                        askToAmendTaskDetail.ActionTakenOn = null;
                        askToAmendTaskDetail.ActionTakenBy = 0;

                        await _context.SaveChangesAsync();

                        await InsertHistoryData(scrapId, FormType.ScrapManagement.ToString(), "Requestor", comments, ApprovalTaskStatus.ReSubmitted.ToString(), userId, HistoryAction.ReSubmitted.ToString(), 0);
                        await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.ReSubmitted, comments, 0);
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "ReSubmitRequestReinitiated");
            }

            return false;
        }

        //not in use
        public async Task<bool> UpdateApproveAskToAmend(int workflowId, int userId, ApprovalStatus type, string comment, int scrapId, bool? isSapReversal = null)
        {
            try
            {
                var requestTaskData = await _context.WorkflowMasters.Where(x => x.WorkflowId == workflowId && x.IsActive == true
                                     && x.FormId == scrapId
                                     && x.Status == ApprovalTaskStatus.InReview.ToString()).FirstOrDefaultAsync();

                if (requestTaskData == null)
                {
                    return false;
                }

                if (type == ApprovalStatus.Approved)
                {
                    requestTaskData.ActionTakenBy = userId;
                    requestTaskData.ActionTakenOn = DateTime.Now;
                    requestTaskData.Status = ApprovalTaskStatus.Approved.ToString();
                    requestTaskData.UpdatedBy = userId;
                    requestTaskData.UpdatedAt = DateTime.Now;
                    requestTaskData.Comments = comment;

                    if (requestTaskData.SequenceNo == 4)
                    {
                        requestTaskData.AssignedToUserId = userId;
                    }

                    await _context.SaveChangesAsync();

                    await InsertHistoryData(scrapId, FormType.ScrapManagement.ToString(), requestTaskData.Role, requestTaskData.Comments, requestTaskData.Status, requestTaskData.UpdatedBy ?? 0, HistoryAction.Approved.ToString(), 0);

                    //var sendNotification = await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.ApproveInformed, comment, workflowId);

                    var currentApproverTask = await _context.WorkflowMasters.Where(x => x.FormId == scrapId
                    && x.IsActive == true && x.WorkflowId == requestTaskData.WorkflowId && x.Status == ApprovalTaskStatus.Approved.ToString()).FirstOrDefaultAsync();

                    if (currentApproverTask != null)
                    {
                        var nextApproveTask = await _context.WorkflowMasters.Where(x => x.FormId == scrapId && x.IsActive == true
                             && x.Status == ApprovalTaskStatus.Pending.ToString() && x.SequenceNo == (currentApproverTask.SequenceNo) + 1).ToListAsync();

                        if (nextApproveTask.Any())
                        {
                            foreach (var nextTask in nextApproveTask)
                            {
                                nextTask.Status = ApprovalTaskStatus.InReview.ToString();
                                nextTask.UpdatedAt = DateTime.Now;
                                await _context.SaveChangesAsync();
                                var sendNotification2 = await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.Approved, null, nextTask.WorkflowId);

                                return true;
                            }
                        }
                        else
                        {
                            var getScrapMaster = await _context.ScrapMaster.Where(c => c.ScrapId == scrapId && c.IsDeleted == false).SingleOrDefaultAsync();

                            if (getScrapMaster != null)
                            {
                                getScrapMaster.Status = ApprovalTaskStatus.Completed.ToString();
                                await _context.SaveChangesAsync();
                                var sendNotification3 = await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.Completed, null, 0);
                                return true;
                            }
                        }
                    }
                    else
                    {

                    }
                }
                if (type == ApprovalStatus.AskToAmend)
                {
                    requestTaskData.Status = ApprovalTaskStatus.UnderAmendment.ToString();
                    requestTaskData.UpdatedAt = DateTime.Now;
                    requestTaskData.UpdatedBy = userId;
                    requestTaskData.ActionTakenBy = userId;
                    requestTaskData.ActionTakenOn = DateTime.Now;
                    requestTaskData.Comments = comment;

                    await _context.SaveChangesAsync();

                    var getScrapMaster = await _context.ScrapMaster.Where(c => c.ScrapId == scrapId && c.IsDeleted == false).SingleOrDefaultAsync();

                    if (getScrapMaster != null)
                    {
                        getScrapMaster.IsSapReversal = isSapReversal ?? null;
                        getScrapMaster.Status = ApprovalTaskStatus.UnderAmendment.ToString();
                        await InsertHistoryData(scrapId, FormType.ScrapManagement.ToString(), requestTaskData.Role, requestTaskData.Comments, requestTaskData.Status, userId, HistoryAction.AskToAmend.ToString(), 0);

                        var sendNotification4 = await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.Amended, comment, workflowId);

                        return true;
                    }
                }
                if (type == ApprovalStatus.Rejected)
                {
                    requestTaskData.Status = ApprovalTaskStatus.Rejected.ToString();
                    requestTaskData.UpdatedAt = DateTime.Now;
                    requestTaskData.UpdatedBy = userId;
                    requestTaskData.ActionTakenBy = userId;
                    requestTaskData.ActionTakenOn = DateTime.Now;
                    requestTaskData.Comments = comment;

                    await _context.SaveChangesAsync();

                    var getScrapMaster = await _context.ScrapMaster.Where(c => c.ScrapId == scrapId && c.IsDeleted == false).SingleOrDefaultAsync();

                    if (getScrapMaster != null)
                    {
                        getScrapMaster.Status = ApprovalTaskStatus.Rejected.ToString();
                        await InsertHistoryData(scrapId, FormType.ScrapManagement.ToString(), requestTaskData.Role, requestTaskData.Comments, requestTaskData.Status, userId, HistoryAction.Rejected.ToString(), 0);

                        var sendNotification4 = await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.Rejected, comment, workflowId);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "UpdateApproveAskToAmend");
            }

            return false;
        }

        public async Task<bool> UpdateApproveAskToAmendv2(int workflowId, int userId, ApprovalStatus type, string comment, int scrapId, bool? isSapReversal = null)
        {
            try
            {
                var requestTaskData = await _context.WorkflowMasters.Where(x => x.WorkflowId == workflowId && x.IsActive == true
                                     && x.FormId == scrapId
                                     && x.Status == ApprovalTaskStatus.InReview.ToString()).FirstOrDefaultAsync();

                if (requestTaskData == null)
                {
                    return false;
                }

                if (type == ApprovalStatus.Approved)
                {
                    if (requestTaskData.SequenceNo == 4)
                    {
                        var getScrapMaster = await _context.ScrapMaster.Where(c => c.ScrapId == scrapId && c.IsDeleted == false).SingleOrDefaultAsync();
                        if (getScrapMaster != null)
                        {
                            string movementType = await _context.ScrapMaster
                                .Join(_context.MovementTypeMasters, sm => sm.MovementTypeId, mtm => mtm.MovementTypeId, (sm, mtm) => new { sm, mtm })
                                .Where(x => string.IsNullOrEmpty(x.sm.MovementTypeMaster_Other) && x.sm.ScrapId == scrapId && (x.sm.IsDeleted == null || x.sm.IsDeleted == false))
                                .Select(x => x.mtm.MovementTypeName).FirstOrDefaultAsync();
                            if (movementType != null)
                            {
                                if (movementType == "Regular scrap.")
                                {
                                    (bool success, string error) = await PostScrapDetails(scrapId, "C");
                                    _logger.LogInformation($"PostScrapDetails result: success={success}, error={error}, movementType={movementType}");
                                    if (!success)
                                    {
                                        getScrapMaster.Error = error;
                                        await _context.SaveChangesAsync();
                                        return false;
                                    }
                                }
                                else if (movementType == "Material consumption" || movementType == "Recoverable")
                                {
                                    (bool success, string error) = await PostScrapDetails(scrapId, "E");
                                    _logger.LogInformation($"PostScrapDetails result: success={success}, error={error}, movementType={movementType}");
                                    if (!success)
                                    {
                                        getScrapMaster.Error = error;
                                        await _context.SaveChangesAsync();
                                        return false;
                                    }
                                }
                                else
                                {
                                    (bool success, string error) = await PostScrapDetails(scrapId, "G");
                                    _logger.LogInformation($"PostScrapDetails result: success={success}, error={error}, movementType={movementType}");
                                    if (!success)
                                    {
                                        getScrapMaster.Error = error;
                                        await _context.SaveChangesAsync();
                                        return false;
                                    }
                                }
                            }
                        }

                        requestTaskData.AssignedToUserId = userId;
                    }

                    requestTaskData.ActionTakenBy = userId;
                    requestTaskData.ActionTakenOn = DateTime.Now;
                    requestTaskData.Status = ApprovalTaskStatus.Approved.ToString();
                    requestTaskData.UpdatedBy = userId;
                    requestTaskData.UpdatedAt = DateTime.Now;
                    requestTaskData.Comments = comment;

                    await _context.SaveChangesAsync();

                    await InsertHistoryData(scrapId, FormType.ScrapManagement.ToString(), requestTaskData.Role, requestTaskData.Comments, requestTaskData.Status, requestTaskData.UpdatedBy ?? 0, HistoryAction.Approved.ToString(), 0);

                    //var sendNotification = await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.ApproveInformed, comment, workflowId);

                    var currentApproverTask = await _context.WorkflowMasters.Where(x => x.FormId == scrapId
                    && x.IsActive == true && x.WorkflowId == requestTaskData.WorkflowId && x.Status == ApprovalTaskStatus.Approved.ToString()).FirstOrDefaultAsync();


                    if (currentApproverTask != null)
                    {
                        var nextApproveTask = await _context.WorkflowMasters.Where(x => x.FormId == scrapId && x.IsActive == true
                             && x.Status == ApprovalTaskStatus.Pending.ToString()).OrderBy(c => c.SequenceNo).ToListAsync();

                        int? currentUserId = currentApproverTask.DelegateUserId > 0 ? currentApproverTask.DelegateUserId : currentApproverTask.AssignedToUserId;

                        if (nextApproveTask.Any())
                        {
                            foreach (var nextTask in nextApproveTask)
                            {
                                if (nextTask.AssignedToUserId != null && nextTask.AssignedToUserId == currentUserId)
                                {
                                    nextTask.ActionTakenBy = userId;
                                    nextTask.ActionTakenOn = DateTime.Now;
                                    nextTask.Status = ApprovalTaskStatus.AutoApproved.ToString();
                                    nextTask.UpdatedAt = DateTime.Now;
                                    nextTask.UpdatedBy = userId;
                                    nextTask.Comments = comment;
                                    await _context.SaveChangesAsync();

                                    var sendNotification2 = await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.AutoApproved, comment, nextTask.WorkflowId);
                                }
                                else
                                {
                                    nextTask.Status = ApprovalTaskStatus.InReview.ToString();
                                    nextTask.UpdatedAt = DateTime.Now;
                                    await _context.SaveChangesAsync();
                                    var sendNotification3 = await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.Approved, null, nextTask.WorkflowId);

                                    break;
                                }
                            }

                            return true;
                        }
                        else
                        {
                            var getScrapMaster = await _context.ScrapMaster.Where(c => c.ScrapId == scrapId && c.IsDeleted == false).SingleOrDefaultAsync();
                            if (getScrapMaster != null)
                            {
                                getScrapMaster.Status = ApprovalTaskStatus.Completed.ToString();
                                await _context.SaveChangesAsync();
                                var sendNotification3 = await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.Completed, null, 0);

                                return true;
                            }
                        }
                    }
                    else
                    {

                    }
                }
                if (type == ApprovalStatus.AskToAmend)
                {
                    if (isSapReversal == true)
                    {
                        (bool success, string error) = await PostScrapDetails(scrapId, "B");
                        _logger.LogInformation($"PostScrapDetails result: success={success}, error={error}");
                        if (!success)
                        {
                            var getScrapMaster1 = await _context.ScrapMaster.Where(c => c.ScrapId == scrapId && c.IsDeleted == false).SingleOrDefaultAsync();
                            if (getScrapMaster1 != null)
                            {
                                getScrapMaster1.Error = error;
                                await _context.SaveChangesAsync();
                            }
                            return false;
                        }

                        var scrapdetails = await _context.ScrapMasterDetails.Where(x => x.ScrapId == scrapId && (x.IsDeleted == null || x.IsDeleted == false)).ToListAsync();
                        foreach (var scrapDetail in scrapdetails)
                        {
                            scrapDetail.ValidationStatus = null;
                            scrapDetail.ValidationErrors = null;
                        }
                        await _context.SaveChangesAsync();
                    }

                    requestTaskData.Status = ApprovalTaskStatus.UnderAmendment.ToString();
                    requestTaskData.UpdatedAt = DateTime.Now;
                    requestTaskData.UpdatedBy = userId;
                    requestTaskData.ActionTakenBy = userId;
                    requestTaskData.ActionTakenOn = DateTime.Now;
                    requestTaskData.Comments = comment;

                    await _context.SaveChangesAsync();

                    var getScrapMaster = await _context.ScrapMaster.Where(c => c.ScrapId == scrapId && c.IsDeleted == false).SingleOrDefaultAsync();
                    if (getScrapMaster != null)
                    {
                        getScrapMaster.IsSapReversal = isSapReversal ?? null;
                        getScrapMaster.Status = ApprovalTaskStatus.UnderAmendment.ToString();
                        await InsertHistoryData(scrapId, FormType.ScrapManagement.ToString(), requestTaskData.Role, requestTaskData.Comments, requestTaskData.Status, userId, HistoryAction.AskToAmend.ToString(), 0);

                        var sendNotification4 = await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.Amended, comment, workflowId);

                        return true;
                    }
                }

                if (type == ApprovalStatus.Rejected)
                {
                    (bool success, string error) = await PostScrapDetails(scrapId, "B");
                    _logger.LogInformation($"PostScrapDetails result: success={success}, error={error}");
                    if (!success)
                    {
                        var getScrapMaster1 = await _context.ScrapMaster.Where(c => c.ScrapId == scrapId && c.IsDeleted == false).SingleOrDefaultAsync();
                        if (getScrapMaster1 != null)
                        {
                            getScrapMaster1.Error = error;
                            await _context.SaveChangesAsync();
                        }
                        return false;
                    }

                    var scrapdetails = await _context.ScrapMasterDetails.Where(x => x.ScrapId == scrapId && (x.IsDeleted == null || x.IsDeleted == false)).ToListAsync();
                    foreach (var scrapDetail in scrapdetails)
                    {
                        scrapDetail.ValidationStatus = null;
                        scrapDetail.ValidationErrors = null;
                    }
                    await _context.SaveChangesAsync();

                    requestTaskData.Status = ApprovalTaskStatus.Rejected.ToString();
                    requestTaskData.UpdatedAt = DateTime.Now;
                    requestTaskData.UpdatedBy = userId;
                    requestTaskData.ActionTakenBy = userId;
                    requestTaskData.ActionTakenOn = DateTime.Now;
                    requestTaskData.Comments = comment;

                    await _context.SaveChangesAsync();

                    var getScrapMaster = await _context.ScrapMaster.Where(c => c.ScrapId == scrapId && c.IsDeleted == false).SingleOrDefaultAsync();

                    if (getScrapMaster != null)
                    {
                        getScrapMaster.Status = ApprovalTaskStatus.Rejected.ToString();
                        await InsertHistoryData(scrapId, FormType.ScrapManagement.ToString(), requestTaskData.Role, requestTaskData.Comments, requestTaskData.Status, userId, HistoryAction.Rejected.ToString(), 0);

                        var sendNotification4 = await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.Rejected, comment, workflowId);

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "UpdateApproveAskToAmendv2");
            }

            return false;
        }

        public async Task<bool> PullBackRequest(int scrapId, int userId, string comments)
        {
            try
            {
                var getScrapMaster = await _context.ScrapMaster.Where(c => c.ScrapId == scrapId && c.IsDeleted == false).SingleOrDefaultAsync();
                if (getScrapMaster != null)
                {
                    var flagCounts = await _context.ScrapFlagMasters
                    .Where(x => x.ScrapId == scrapId)
                    .OrderByDescending(x => x.ScrapFlagMasterId)
                    .ToListAsync();
                    if (flagCounts != null && flagCounts.Any(x => x.Flag == "A"))
                    {
                        (bool success, string error) = await PostScrapDetails(scrapId, "B");
                        _logger.LogInformation($"PostScrapDetails result: success={success}, error={error}");
                        if (!success)
                        {
                            getScrapMaster.Error = error;
                            await _context.SaveChangesAsync();
                            return false;
                        }

                        var scrapdetails = await _context.ScrapMasterDetails.Where(x => x.ScrapId == scrapId && (x.IsDeleted == null || x.IsDeleted == false)).ToListAsync();
                        foreach (var scrapDetail in scrapdetails)
                        {
                            scrapDetail.ValidationStatus = null;
                            scrapDetail.ValidationErrors = null;
                        }
                        await _context.SaveChangesAsync();
                    }

                    getScrapMaster.IsSubmit = false;
                    getScrapMaster.Status = ApprovalTaskStatus.Draft.ToString();
                    getScrapMaster.UpdatedBy = userId;

                    await _context.SaveChangesAsync();
                    await InsertHistoryData(scrapId, FormType.ScrapManagement.ToString(), "Requestor", comments, ApprovalTaskStatus.PullBack.ToString(), userId, HistoryAction.PullBack.ToString(), 0);

                    var sendNotification = await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.PullBack, comments, 0);

                    var approverTaskDetails = await _context.WorkflowMasters.Where(x => x.FormId == scrapId).ToListAsync();
                    foreach (var item in approverTaskDetails)
                    {
                        item.IsActive = false;
                        item.UpdatedBy = userId;
                        item.UpdatedAt = DateTime.Now;
                    }

                    await _context.SaveChangesAsync();

                    return true;
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "PullBackRequest");
                return false;
            }

            return false;
        }

        public async Task ScrapApproverMatrix(int userId, int scrapId, int? selectedUserId, bool? IsNa)
        {
            await _context.CallScrapApproverMatrix(userId, scrapId, selectedUserId, IsNa);

            if (IsNa == true)
            {
                var approverTaskDetails = await _context.WorkflowMasters.Where(c => c.FormId == scrapId && c.IsActive == true).ToListAsync();

                if (approverTaskDetails != null && approverTaskDetails.Count > 0)
                {
                    var applyFirstApprove = approverTaskDetails.Where(c => c.SequenceNo == 1).FirstOrDefault();
                    if (applyFirstApprove != null)
                    {
                        applyFirstApprove.Status = ApprovalTaskStatus.Approved.ToString();
                        applyFirstApprove.UpdatedAt = DateTime.Now;
                        applyFirstApprove.UpdatedBy = userId;
                        applyFirstApprove.ActionTakenBy = userId;
                        applyFirstApprove.ActionTakenOn = DateTime.Now;
                        applyFirstApprove.Comments = "NA";
                        applyFirstApprove.IsActive = false;
                        await _context.SaveChangesAsync();

                        //await InsertHistoryData(scrapId, FormType.ScrapManagement.ToString(), applyFirstApprove.Role, applyFirstApprove.Comments, applyFirstApprove.Status, applyFirstApprove.UpdatedBy ?? 0, ApprovalTaskStatus.Approved.ToString(), 0);

                        //var sendNotification = await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.ApproveInformed, "NA", applyFirstApprove.WorkflowId);
                        var nextApproveTask = await _context.WorkflowMasters.Where(x => x.FormId == scrapId && x.IsActive == true
                             && x.Status == ApprovalTaskStatus.Pending.ToString() && x.SequenceNo == 2).ToListAsync();
                        if (nextApproveTask.Any())
                        {
                            foreach (var nextTask in nextApproveTask)
                            {
                                nextTask.Status = ApprovalTaskStatus.InReview.ToString();
                                nextTask.UpdatedAt = DateTime.Now;
                                await _context.SaveChangesAsync();
                                var sendNotification1 = await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.Approved, null, nextTask.WorkflowId);
                            }
                        }
                    }
                }
            }
        }

        public async Task<List<ScrapWorkFlowDetailsViewModel>> GetScrapWorkFlowData(int scrapId)
        {
            var approverData = await _context.GetScrapWorkFlowData(scrapId);
            var processedData = new List<ScrapWorkFlowDetailsViewModel>();
            foreach (var entry in approverData)
            {
                processedData.Add(entry);
            }
            return processedData;
        }

        public async Task<ScrapCurrentApproverViewModel> GetCurrentApproverTask(int scrapId, int userId)
        {
            var scrapApprovers = await _context.WorkflowMasters.Where(x => x.FormId == scrapId && x.Status == ApprovalTaskStatus.InReview.ToString() && x.IsActive == true).ToListAsync();

            var data = new ScrapCurrentApproverViewModel();

            if (scrapApprovers != null && scrapApprovers.Count > 0)
            {
                var chkIsNa = scrapApprovers.FirstOrDefault(c => c.SequenceNo == 4);

                var chkUserInIgMember = await _context.IgMemberMasters.Where(c => c.UserId == userId && c.IsActive == true).FirstOrDefaultAsync();

                if (chkIsNa != null && chkUserInIgMember != null)
                {
                    data.workflowId = chkIsNa.WorkflowId;
                    data.userId = chkIsNa.AssignedToUserId ?? userId;
                    data.status = chkIsNa.Status;
                    data.seqNumber = chkIsNa.SequenceNo;
                    data.isSubstitute = chkIsNa.IsSubstitute;
                    data.isNA = true;

                    return data;
                }
            }

            if (scrapApprovers != null && scrapApprovers.Count > 0)
            {
                var delegate_user = scrapApprovers.FirstOrDefault(c => c.DelegateUserId == userId);

                var assign_user = scrapApprovers.FirstOrDefault(c => c.AssignedToUserId == userId);

                if (delegate_user != null)
                {
                    if (scrapApprovers != null)
                    {
                        data.workflowId = delegate_user.WorkflowId;
                        data.userId = delegate_user.DelegateUserId ?? 0;
                        data.status = delegate_user.Status;
                        data.seqNumber = delegate_user.SequenceNo;
                        data.isSubstitute = delegate_user.IsSubstitute;
                    }

                    return data;
                }
                else if (assign_user != null)
                {
                    if (scrapApprovers != null)
                    {
                        data.workflowId = assign_user.WorkflowId;
                        data.userId = assign_user.AssignedToUserId ?? 0;
                        data.status = assign_user.Status;
                        data.seqNumber = assign_user.SequenceNo;
                        data.isSubstitute = assign_user.IsSubstitute;
                    }

                }
            }

            return data;
        }

        public List<ScrapHistroyDataViewModel> GetScrapHistroyData(int scrapId)
        {
            var getScrapHistroy = _context.WorkflowHistroyMasters.Where(c => c.FormId == scrapId).ToList();

            return getScrapHistroy.Select(x => new ScrapHistroyDataViewModel
            {
                historyID = x.WorkflowHistoryId,
                formID = x.FormId ?? 0,
                status = x.Status,
                actionTakenDateTime = x.CreatedAt?.ToString("dd-MM-yyyy HH:mm:ss"),
                actionType = x.ActionType,
                role = x.Role,
                comment = x.Comments,
                actionTakenBy = _context.AllEmployeeViews
                                  .Where(emp => emp.EmployeeID == x.CreatedBy)
                                  .Select(emp => emp.EmployeeName)
                                  .FirstOrDefault() ?? "Unknown"

            }).ToList();

        }

        public List<WorkflowPlQcNaSelViewModel> WorkflowPlQcNaSelection()
        {
            var selection = new List<WorkflowPlQcNaSelViewModel>();

            selection.Add(new WorkflowPlQcNaSelViewModel { Id = 1, Type = "PL" });
            selection.Add(new WorkflowPlQcNaSelViewModel { Id = 2, Type = "QC" });
            selection.Add(new WorkflowPlQcNaSelViewModel { Id = 3, Type = "NA" });

            return selection;
        }

        public async Task<bool> IgSaveOrSubmitAction(IgActionDto IgAction)
        {
            try
            {
                var getScrapMaster = await _context.ScrapMaster.FindAsync(IgAction.ScrapId);

                var getWorkflow = await _context.WorkflowMasters.FindAsync(IgAction.WorkflowId);

                if (getScrapMaster == null)
                {
                    return false;
                }

                getScrapMaster.MovementTypeId = IgAction.MovementTypeId;
                getScrapMaster.MovementTypeMaster_Other = IgAction.MovementTypeMaster_Other;

                if (IgAction.Action == "save" && getWorkflow != null)
                {
                    getScrapMaster.DocNumOne = IgAction.DocNumOne ?? null;
                    getScrapMaster.DocNumTwo = IgAction.DocNumTwo ?? null;

                    string comment = "";

                    if (getWorkflow.SequenceNo == 2)
                    {
                        comment = "Document Number: " + IgAction.DocNumOne;
                    }
                    else if (getWorkflow.SequenceNo == 5)
                    {
                        comment = "Document Number: " + IgAction.DocNumTwo;
                    }

                    await _context.SaveChangesAsync();

                    await InsertHistoryData(IgAction.ScrapId ?? 0, FormType.ScrapManagement.ToString(), "IG", comment, ApprovalTaskStatus.InReview.ToString(), IgAction.UserId ?? 0, HistoryAction.Draft.ToString(), 0);

                    return true;
                }
                else if (IgAction.Action == "submit" && getWorkflow != null)
                {
                    getScrapMaster.DocNumOne = IgAction.DocNumOne ?? null;
                    getScrapMaster.DocNumTwo = IgAction.DocNumTwo ?? null;

                    string comment = "";

                    if (getWorkflow.SequenceNo == 2)
                    {
                        comment = "Document Number: " + IgAction.DocNumOne;
                    }
                    else if (getWorkflow.SequenceNo == 5)
                    {
                        comment = "Document Number: " + IgAction.DocNumTwo;
                    }

                    await UpdateApproveAskToAmend(IgAction.WorkflowId ?? 0, IgAction.UserId ?? 0, ApprovalStatus.Approved, comment, IgAction.ScrapId ?? 0);

                    await _context.SaveChangesAsync();
                    return true;
                }

            }
            catch (Exception ex)
            {
                CallException(ex, "IgSaveOrSubmitAction");
            }

            return false;
        }

        public IQueryable<EmployeeMasterView> GetAllEmployee()
        {

            IQueryable<EmployeeMasterView> res = _context.EmployeeViews
                                           .Select(x => new EmployeeMasterView
                                           {
                                               Email = x.Email,
                                               EmployeeID = x.EmployeeID,
                                               EmployeeName = x.EmployeeName,
                                               EmployeeCode = x.EmployeeCode
                                           });
            return res;
        }

        public QcMemberMasterViewModel GetQcMembers()
        {
            var result = new QcMemberMasterViewModel();

            List<PlantSelection> plantCodes = _context.PlantCodeMasters.Where(c => c.IsDeleted == false).Select(c => new PlantSelection
            {
                PlantCodeId = c.PlantCodeId,
                PlantCode = c.PlantCode
            }).ToList();

            plantCodes.Add(new PlantSelection { PlantCode = "NA", PlantCodeId = -1 });

            List<QcMemberMasterView> qcMembers = _context.QcMemberMasterViews.Where(c => c.IsActive == true).ToList();

            result.PlantCodes = plantCodes;
            result.QcMemberMasterViews = qcMembers;

            return result;
        }

        public async Task<int> GetInReviewCountAsync(int employeeId)
        {
            int inReviewCount = 0;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SPP_UserInReviewCount", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employeeId", employeeId);

                    conn.Open();
                    var result = await cmd.ExecuteScalarAsync();

                    if (result != null && result != DBNull.Value)
                    {
                        inReviewCount = Convert.ToInt32(result);
                    }
                }
            }
            return inReviewCount;
        }
        #endregion

        #region Insert Delegate
        public async Task<bool> InsertDelegate(ScrapDelegateUser delegateUser)
        {
            try
            {
                var getApprover = await _context.WorkflowMasters.Where(
                x =>
                    ((x.AssignedToUserId == delegateUser.ActiveUserId && x.DelegateUserId == 0)
                    || (x.DelegateUserId == delegateUser.ActiveUserId && x.DelegateUserId != 0)) &&
                    x.FormId == delegateUser.FormId && x.IsActive == true).FirstOrDefaultAsync();

                if (getApprover != null)
                {
                    getApprover.DelegateUserId = delegateUser.DelegateUserId;
                    getApprover.DelegateBy = delegateUser.UserId;
                    getApprover.DelegateOn = DateTime.Now;
                    await _context.SaveChangesAsync();

                    var existingScrapDelegate = _context.DelegateMasters.Where(x => x.FormId == delegateUser.FormId && x.FormName == FormType.ScrapManagement.ToString()).FirstOrDefault();

                    if (existingScrapDelegate != null)
                    {

                        existingScrapDelegate.DelegateUserId = delegateUser.DelegateUserId;
                        existingScrapDelegate.UpdatedAt = DateTime.Now;
                        existingScrapDelegate.UpdatedBy = delegateUser.UserId;
                    }
                    else
                    {
                        var scrapDelegate = new DelegateMaster();
                        scrapDelegate.FormId = delegateUser.FormId;
                        scrapDelegate.FormName = FormType.ScrapManagement.ToString();
                        scrapDelegate.UserId = delegateUser.ActiveUserId;
                        scrapDelegate.DelegateUserId = delegateUser.DelegateUserId;
                        scrapDelegate.CreatedAt = DateTime.Now;
                        scrapDelegate.CreatedBy = delegateUser.UserId;
                        await _context.DelegateMasters.AddAsync(scrapDelegate);

                    }
                    await _context.SaveChangesAsync();
                    await InsertHistoryData(delegateUser.FormId, FormType.ScrapManagement.ToString(), "TDSG Admin", delegateUser.Comments ?? "", ApprovalTaskStatus.InReview.ToString(), delegateUser.UserId ?? 0, HistoryAction.Delegate.ToString(), 0);

                    var getScrap = await _context.ScrapMaster.SingleOrDefaultAsync(c => c.ScrapId == delegateUser.FormId && c.IsDeleted == false);

                    if (getScrap != null)
                    {
                        var sendNotification = await _notificationHelperRepository.SendDelegateEmail(delegateUser.FormId, EmailNotificationAction.delegateUser, delegateUser.UserId, delegateUser.DelegateUserId ?? 0, delegateUser.ActiveUserId, getScrap.ScrapTicketNo, FormType.ScrapManagement.ToString(), delegateUser.Comments, delegateUser.FormId);
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "InsertDelegate");
            }


            return false;
        }

        #endregion

        #region Export To Excel And Pdf 

        public async Task<string> ExportToExcelSingle(int scrapId)
        {
            try
            {
                var excelData = await _context.ExportToScrapExcel(scrapId);
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Scrap Management");

                    var properties = excelData.GetType().GetGenericArguments()[0].GetProperties();
                    var columnsToExclude = new List<int>() { 19, 21, 22, 23 };

                    int columnIndex = 1;

                    foreach (var property in properties)
                    {
                        if (!columnsToExclude.Contains(Array.IndexOf(properties, property)))
                        {
                            var cell = worksheet.Cell(1, columnIndex);
                            string headerText = ColumnHeaderMappingOfSingleExport.ContainsKey(property.Name) ? ColumnHeaderMappingOfSingleExport[property.Name] : CapitalizeFirstLetter(property.Name);
                            cell.Value = headerText;

                            cell.Style.Fill.BackgroundColor = XLColor.LightBlue;
                            cell.Style.Font.Bold = true;
                            cell.Style.Border.BottomBorder = XLBorderStyleValues.Thick;
                            columnIndex++;
                        }
                    }

                    for (int i = 0; i < excelData.Count; i++)
                    {
                        var item = excelData[i];
                        columnIndex = 1;

                        var rmReuseProp = properties.FirstOrDefault(p => p.Name == "RMReuse");
                        bool isRMReuseYes = rmReuseProp != null &&
                                            rmReuseProp.GetValue(item)?.ToString()?.Trim().ToLower() == "yes";

                        foreach (var property in properties)
                        {
                            int propertyIndex = Array.IndexOf(properties, property);

                            if (!columnsToExclude.Contains(propertyIndex))
                            {
                                var cell = worksheet.Cell(i + 2, columnIndex);
                                string propName = property.Name;

                                if (isRMReuseYes)
                                {
                                    if (propName == "CostCenter" || propName == "GlCode")
                                    {
                                        cell.Value = string.Empty;
                                    }
                                    else if (propName == "MovementType")
                                    {
                                        cell.Value = "reuse";
                                    }
                                    else
                                    {
                                        var value = property.GetValue(item, null);

                                        if (propName == "Quantity" && value != null && int.TryParse(value.ToString(), out int intValue))
                                        {
                                            cell.Value = intValue;
                                        }
                                        else if (propName == "Value" && value != null && double.TryParse(value.ToString(), out double doubleValue))
                                        {
                                            cell.Value = doubleValue;
                                        }
                                        else
                                        {
                                            cell.Value = value != null ? value.ToString() : string.Empty;
                                        }
                                    }
                                }
                                else
                                {
                                    var value = property.GetValue(item, null);

                                    if (propName == "Quantity" && value != null && int.TryParse(value.ToString(), out int intValue))
                                    {
                                        cell.Value = intValue;
                                    }
                                    else if (propName == "Value" && value != null && double.TryParse(value.ToString(), out double doubleValue))
                                    {
                                        cell.Value = doubleValue;
                                    }
                                    else
                                    {
                                        cell.Value = value != null ? value.ToString() : string.Empty;
                                    }
                                }

                                columnIndex++;
                            }
                        }
                    }

                    worksheet.Range(1, 1, 1, columnIndex - 1).SetAutoFilter();

                    worksheet.Columns().AdjustToContents();

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;

                        byte[] byteArray = stream.ToArray();
                        string base64String = Convert.ToBase64String(byteArray);

                        return base64String;
                    }
                }

            }
            catch (Exception ex)
            {
                CallException(ex, "ExportToExcelSingle");
            }

            return null;
        }

        public async Task<string> ExportToExcelOnScrapSelection(GenerateScrapExcelAdd generateScrapExcelAdd)
        {
            try
            {
                string? comma_sep_scrapIds = "";

                if (generateScrapExcelAdd != null)
                {
                    if (generateScrapExcelAdd.ScrapIds != null && generateScrapExcelAdd.ScrapIds.Count > 0)
                    {
                        comma_sep_scrapIds = string.Join(",", generateScrapExcelAdd.ScrapIds);
                    }
                }

                var excelData = await _context.ExportToScrapExcelMultiple(comma_sep_scrapIds);

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Scrap Management");

                    var properties = excelData.GetType().GetGenericArguments()[0].GetProperties();
                    var columnsToExclude = new List<int>() { 19, 21, 22, 23, 24 };

                    int columnIndex = 1;

                    foreach (var property in properties)
                    {
                        if (!columnsToExclude.Contains(Array.IndexOf(properties, property)))
                        {
                            var cell = worksheet.Cell(1, columnIndex);
                            string headerText = ColumnHeaderMappingOfSingleExport.ContainsKey(property.Name) ? ColumnHeaderMappingOfSingleExport[property.Name] : CapitalizeFirstLetter(property.Name);
                            cell.Value = headerText;

                            cell.Style.Fill.BackgroundColor = XLColor.LightBlue;
                            cell.Style.Font.Bold = true;
                            cell.Style.Border.BottomBorder = XLBorderStyleValues.Thick;
                            columnIndex++;
                        }
                    }

                    for (int i = 0; i < excelData.Count; i++)
                    {
                        var item = excelData[i];
                        columnIndex = 1;

                        var rmReuseProp = properties.FirstOrDefault(p => p.Name == "RMReuse");
                        bool isRMReuseYes = rmReuseProp != null &&
                                            rmReuseProp.GetValue(item)?.ToString()?.Trim().ToLower() == "yes";

                        foreach (var property in properties)
                        {
                            int propertyIndex = Array.IndexOf(properties, property);

                            if (!columnsToExclude.Contains(propertyIndex))
                            {
                                var cell = worksheet.Cell(i + 2, columnIndex);
                                string propName = property.Name;

                                if (isRMReuseYes)
                                {
                                    if (propName == "CostCenter" || propName == "GlCode")
                                    {
                                        cell.Value = string.Empty;
                                    }
                                    else if (propName == "MovementType")
                                    {
                                        cell.Value = "reuse";
                                    }
                                    else
                                    {
                                        var value = property.GetValue(item, null);

                                        if (propName == "Quantity" && value != null && int.TryParse(value.ToString(), out int intValue))
                                        {
                                            cell.Value = intValue;
                                        }
                                        else if (propName == "Value" && value != null && double.TryParse(value.ToString(), out double doubleValue))
                                        {
                                            cell.Value = doubleValue;
                                        }
                                        else
                                        {
                                            cell.Value = value != null ? value.ToString() : string.Empty;
                                        }
                                    }
                                }
                                else
                                {
                                    var value = property.GetValue(item, null);

                                    if (propName == "Quantity" && value != null && int.TryParse(value.ToString(), out int intValue))
                                    {
                                        cell.Value = intValue;
                                    }
                                    else if (propName == "Value" && value != null && double.TryParse(value.ToString(), out double doubleValue))
                                    {
                                        cell.Value = doubleValue;
                                    }
                                    else
                                    {
                                        cell.Value = value != null ? value.ToString() : string.Empty;
                                    }
                                }

                                columnIndex++;
                            }
                        }
                    }

                    worksheet.Range(1, 1, 1, columnIndex - 1).SetAutoFilter();

                    worksheet.Columns().AdjustToContents();

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;

                        byte[] byteArray = stream.ToArray();
                        string base64String = Convert.ToBase64String(byteArray);

                        return base64String;
                    }
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "ExportToExcelOnScrapSelection");
            }

            return null;
        }

        public async Task<string> ExportToExcelWithDateRange(DateTime fromDate, DateTime toDate, int employeeId, int type)
        {
            try
            {
                var excelData = await _context.ExportToScrapExcelDateRange(fromDate, toDate, employeeId, type);
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Scrap Management");

                    var properties = excelData.GetType().GetGenericArguments()[0].GetProperties();
                    var columnsToExclude = new List<int>() { };

                    int columnIndex = 1;

                    foreach (var property in properties)
                    {
                        if (!columnsToExclude.Contains(Array.IndexOf(properties, property)))
                        {
                            var cell = worksheet.Cell(1, columnIndex);
                            string headerText = ColumnHeaderMapping.ContainsKey(property.Name) ? ColumnHeaderMapping[property.Name] : CapitalizeFirstLetter(property.Name);
                            cell.Value = headerText;

                            cell.Style.Fill.BackgroundColor = XLColor.LightBlue;
                            cell.Style.Font.Bold = true;
                            cell.Style.Border.BottomBorder = XLBorderStyleValues.Thick;
                            columnIndex++;
                        }
                    }

                    for (int i = 0; i < excelData.Count; i++)
                    {
                        var item = excelData[i];
                        columnIndex = 1;

                        foreach (var property in properties)
                        {
                            if (!columnsToExclude.Contains(Array.IndexOf(properties, property)))
                            {
                                var value = property.GetValue(item, null);
                                string stringValue = value != null ? value.ToString() : string.Empty;

                                worksheet.Cell(i + 2, columnIndex).Value = stringValue;
                                columnIndex++;
                            }
                        }
                    }

                    worksheet.Range(1, 1, 1, columnIndex - 1).SetAutoFilter();

                    worksheet.Columns().AdjustToContents();

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;

                        byte[] byteArray = stream.ToArray();
                        string base64String = Convert.ToBase64String(byteArray);

                        return base64String;
                    }
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "ExportToExcelWithDateRange");
            }

            return null;
        }

        public async Task<string> ExportToPdf(int scrapId)
        {
            try
            {
                var getScrap = await _context.ScrapMaster.Where(c => c.ScrapId == scrapId && c.IsDeleted == false).SingleOrDefaultAsync();

                if (getScrap != null)
                {
                    var scrapView = await _context.ExportToScrapPdf(scrapId);
                    var scrapDetailsView = await _context.ExportScrapDetailsPdfData(scrapId);
                    var scrapSerialTextView = await _context.ExportScrapDetailsSerialPdfData(scrapId);
                    var scrapReuseDetailsView = await _context.ExportReUseScrapDetailsPdfData(scrapId);


                    StringBuilder sb = new StringBuilder();
                    string? htmlTemplatePath = "PDFTemplate";
                    string baseDirectory = AppContext.BaseDirectory;
                    DirectoryInfo? directoryInfo = new DirectoryInfo(baseDirectory);
                    string templateFile = "ScrapTicket.html";
                    string templateFilePath = Path.Combine(baseDirectory, htmlTemplatePath, templateFile);
                    string? htmlTemplate = System.IO.File.ReadAllText(templateFilePath);
                    sb.Append(htmlTemplate);

                    sb.Replace("#RequestDate#", scrapView?.FirstOrDefault()?.RequestDate ?? "");
                    sb.Replace("#RequestorName#", scrapView?.FirstOrDefault()?.RequestorName ?? "");
                    sb.Replace("#RequestorNumber#", scrapView?.FirstOrDefault()?.RequestNumber ?? "");
                    sb.Replace("#RequestStatus#", scrapView?.FirstOrDefault()?.RequestStatus ?? "");
                    sb.Replace("#RequestDepartment#", scrapView?.FirstOrDefault()?.RequestorDepartment ?? "");
                    sb.Replace("#RequestDivision#", scrapView?.FirstOrDefault()?.RequestorDivision ?? "");
                    sb.Replace("#Plant#", scrapView?.FirstOrDefault()?.PlantCode ?? "");
                    sb.Replace("#Category#", scrapView?.FirstOrDefault()?.Category ?? "");
                    sb.Replace("#MaterialType#", scrapView?.FirstOrDefault()?.MaterialType ?? "");

                    string strScrapDetailsSection = "";

                    if (scrapDetailsView != null && scrapDetailsView.Count > 0)
                    {
                        foreach (var sd in scrapDetailsView)
                        {
                            strScrapDetailsSection += "<tr>";
                            strScrapDetailsSection += $"<td style='width: 12.5000%;'>{sd.MaterialCode}</td>";
                            strScrapDetailsSection += $"<td style='width: 12.5000%;'>{sd.Description}</td>";
                            strScrapDetailsSection += $"<td style='width: 12.5000%;'>{sd.UOMName}</td>";
                            strScrapDetailsSection += $"<td style='width: 12.5000%;'>{sd.Quantity}</td>";
                            strScrapDetailsSection += $"<td style='width: 12.5000%;'>{sd.Value}</td>";
                            strScrapDetailsSection += $"<td style='width: 12.5000%;'>{sd.SAPName}</td>";
                            strScrapDetailsSection += $"<td style='width: 12.5000%;'>{sd.GlCode}</td>";
                            strScrapDetailsSection += $"<td style='width: 12.5000%;'>{scrapView?.FirstOrDefault()?.CostCenter}</td>";
                            strScrapDetailsSection += "</tr>";
                        }
                    }
                    else
                    {
                        strScrapDetailsSection += "<tr>";
                        for (int i = 0; i < 8; i++)
                        {
                            strScrapDetailsSection += "<td style='width: 12.5000%;'>&nbsp;</td>";
                        }
                        strScrapDetailsSection += "</tr>";
                    }

                    sb.Replace("<!--#ScrapDetailsSection#-->", strScrapDetailsSection ?? "");

                    string strScrapSerialSection = "";

                    if (scrapSerialTextView != null && scrapSerialTextView.Count > 0)
                    {
                        int count = 0;

                        foreach (var sr in scrapSerialTextView)
                        {
                            if (count % 8 == 0)
                            {
                                if (count > 0) strScrapSerialSection += "</tr>";
                                strScrapSerialSection += "<tr>";
                            }

                            strScrapSerialSection += $"<td style='width: 12.5000%;'>{sr.SerialNumText}</td>";
                            count++;
                        }

                        int remainingCells = 8 - (count % 8);
                        if (remainingCells < 8)
                        {
                            for (int i = 0; i < remainingCells; i++)
                            {
                                strScrapSerialSection += "<td style='width: 12.5000%;'></td>";
                            }
                        }

                        strScrapSerialSection += "</tr>";
                    }
                    else
                    {
                        strScrapSerialSection += "<tr>";
                        for (int i = 0; i < 8; i++)
                        {
                            strScrapSerialSection += "<td style='width: 12.5000%;'>&nbsp;</td>";
                        }
                        strScrapSerialSection += "</tr>";
                    }

                    sb.Replace("<!--#ScrapDetailsSerialSection#-->", strScrapSerialSection ?? "");

                    string strReUseScrapSection = "";
                    if (scrapReuseDetailsView != null && scrapReuseDetailsView.Count > 0)
                    {
                        foreach (var sd in scrapReuseDetailsView)
                        {
                            strReUseScrapSection += "<tr>";
                            strReUseScrapSection += $"<td style='width: 12.5000%;'>{sd.MaterialCode}</td>";
                            strReUseScrapSection += $"<td style='width: 12.5000%;'>{sd.Description}</td>";
                            strReUseScrapSection += $"<td style='width: 12.5000%;'>{sd.UOMName}</td>";
                            strReUseScrapSection += $"<td style='width: 12.5000%;'>{sd.Quantity}</td>";
                            strReUseScrapSection += $"<td style='width: 12.5000%;'>{sd.Value}</td>";
                            strReUseScrapSection += $"<td style='width: 12.5000%;'>{sd.SAPName}</td>";
                            strReUseScrapSection += $"<td style='width: 12.5000%;'>{sd.GlCode}</td>";
                            strReUseScrapSection += $"<td style='width: 12.5000%;'>{scrapView?.FirstOrDefault()?.CostCenter}</td>";
                            strReUseScrapSection += "</tr>";
                        }
                    }
                    else
                    {
                        strReUseScrapSection += "<tr>";
                        for (int i = 0; i < 8; i++)
                        {
                            strReUseScrapSection += "<td style='width: 12.5000%;'>&nbsp;</td>";
                        }
                        strReUseScrapSection += "</tr>";
                    }

                    sb.Replace("<!--#ReUseScrapDetailsSection#-->", strReUseScrapSection ?? "");

                    var renderer = new HtmlToPdf(new PdfPrintOptions()
                    {
                        PaperSize = PdfPrintOptions.PdfPaperSize.A4,
                        MarginTop = 20,
                        MarginBottom = 20,
                        MarginLeft = 15,
                        MarginRight = 15,
                        DPI = 300,
                        EnableJavaScript = true,
                        RenderDelay = 500,
                        CssMediaType = PdfPrintOptions.PdfCssMediaType.Print,
                        FitToPaperWidth = true
                    });

                    IronPdf.License.LicenseKey = "IRONPDF-BOARD4ALL.BIZ-451230-29D9D2-4EFD099A3F-9D9E70DC-NEx-4IZ";

                    var PDF = renderer.RenderHtmlAsPdf(sb.ToString());

                    string tempPath = Path.GetTempFileName();
                    PDF.SaveAs(tempPath);

                    byte[] PDFBytes = File.ReadAllBytes(tempPath);

                    File.Delete(tempPath);

                    string base64StringPDF = Convert.ToBase64String(PDFBytes);

                    return base64StringPDF;
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "ExportToPdf");
            }

            return null;
        }

        private async Task<string> ScrapPage1(int scrapId)
        {
            var scrapView = await _context.ExportToScrapPdf(scrapId);
            var scrapDetailsView = await _context.ExportScrapDetailsPdfData(scrapId);

            StringBuilder sb = new StringBuilder();
            string? htmlTemplatePath = "PDFTemplate";
            string baseDirectory = AppContext.BaseDirectory;
            DirectoryInfo? directoryInfo = new DirectoryInfo(baseDirectory);
            string templateFile = "ScrapPage1.html";
            string templateFilePath = Path.Combine(baseDirectory, htmlTemplatePath, templateFile);
            string? htmlTemplate = System.IO.File.ReadAllText(templateFilePath);
            sb.Append(htmlTemplate);

            sb.Replace("#RequestDate#", scrapView?.FirstOrDefault()?.RequestDate ?? "");
            sb.Replace("#RequestorNumber#", scrapView?.FirstOrDefault()?.RequestNumber ?? "");
            sb.Replace("#RequestDivision#", scrapView?.FirstOrDefault()?.RequestorDivision ?? "");
            sb.Replace("#RequestDepartment#", scrapView?.FirstOrDefault()?.RequestorDepartment ?? "");
            sb.Replace("#RequestorName#", scrapView?.FirstOrDefault()?.RequestorName ?? "");
            sb.Replace("#RequestStatus#", scrapView?.FirstOrDefault()?.RequestStatus ?? "");
            sb.Replace("#Plant#", scrapView?.FirstOrDefault()?.PlantCode ?? "");
            sb.Replace("#MaterialType#", scrapView?.FirstOrDefault()?.MaterialType ?? "");
            sb.Replace("#Category#", scrapView?.FirstOrDefault()?.Category ?? "");
            sb.Replace("#MovementType#", scrapView?.FirstOrDefault()?.MovementTypeName ?? "");
            sb.Replace("#CostCenter#", scrapView?.FirstOrDefault()?.CostCenter ?? "");
            sb.Replace("#Glcode#", scrapView?.FirstOrDefault()?.GlCode ?? "");


            sb.Replace("#CivicCode#", scrapView?.FirstOrDefault()?.CivicCode ?? "");

            if ("Asset (CWIP) Posting" == scrapView?.FirstOrDefault()?.MovementTypeName)
            {
                sb.Replace("#section-civic-code-show#", "block");
                sb.Replace("#section-cost-gl-code-show#", "none");
            }
            else
            {
                sb.Replace("#section-cost-gl-code-show#", "block");
                sb.Replace("#section-civic-code-show#", "none");
            }

            string strScrapDetailsSection = "";
            double totalQuantity = 0;
            double totalAmount = 0;

            if (scrapDetailsView != null && scrapDetailsView.Count > 0)
            {
                int srIndex = 1;
                foreach (var sd in scrapDetailsView)
                {
                    totalQuantity += sd?.Quantity ?? 0;
                    if (double.TryParse(sd?.Value, out double val))
                    {
                        totalAmount += val;
                    }

                    strScrapDetailsSection += "<tr>";
                    strScrapDetailsSection += $"<td style='width: 8.417%; text-align: center;'>{srIndex}</td>";
                    strScrapDetailsSection += $"<td style='width: 18.1067%; text-align: center;'>{sd?.MaterialCode}</td>";
                    strScrapDetailsSection += $"<td style='width: 19.9074%; text-align: center;'>{sd?.Description}</td>";
                    strScrapDetailsSection += $"<td style='width: 8.5648%; text-align: center;' colspan='2'>{sd?.UOMName}</td>";
                    strScrapDetailsSection += $"<td style='width: 10.9838%; text-align: center;'>{(sd?.Quantity > 0 ? "-" : "")}{sd?.Quantity}</td>";
                    strScrapDetailsSection += $"<td style='width: 12.9629%; text-align: center;' colspan='2'>{(val > 0 ? "-" : "")}{sd?.Value}</td>";
                    strScrapDetailsSection += $"<td style='width: 21.2346%; text-align: center;'>{sd?.SAPName}</td>";
                    strScrapDetailsSection += "</tr>";

                    srIndex++;
                }
            }

            strScrapDetailsSection += "<tr>";
            strScrapDetailsSection += "<td style='width: 8.417%; text-align: center;'><strong>Total</strong></td>";
            strScrapDetailsSection += "<td style='width: 18.1067%;'></td>";
            strScrapDetailsSection += "<td style='width: 19.9074%;'></td>";
            strScrapDetailsSection += "<td style='width: 8.5648%;' colspan='2'></td>";
            strScrapDetailsSection += $"<td style='width: 10.9838%; text-align: center;'><strong>{(totalQuantity > 0 ? "-" : "")}{totalQuantity}</strong></td>";
            strScrapDetailsSection += $"<td style='width: 12.9629%;  text-align: center;' colspan='2'>{(totalAmount > 0 ? "-" : "")}{totalAmount}</td>";
            strScrapDetailsSection += "<td style='width: 21.2346%;'></td>";
            strScrapDetailsSection += "</tr>";


            sb.Replace("<!--#ScrapDetailsSection#-->", strScrapDetailsSection ?? "");

            return sb.ToString();
        }

        private async Task<string> ScrapPage2(int scrapId)
        {
            var scrapSerialTextView = await _context.ExportScrapDetailsSerialPdfData(scrapId);

            StringBuilder sb = new StringBuilder();
            string? htmlTemplatePath = "PDFTemplate";
            string baseDirectory = AppContext.BaseDirectory;
            DirectoryInfo? directoryInfo = new DirectoryInfo(baseDirectory);
            string templateFile = "ScrapPage2.html";
            string templateFilePath = Path.Combine(baseDirectory, htmlTemplatePath, templateFile);
            string? htmlTemplate = System.IO.File.ReadAllText(templateFilePath);
            sb.Append(htmlTemplate);

            string strScrapSerialSection = "";
            int maxSerialsPerPage = 116;

            if (scrapSerialTextView != null && scrapSerialTextView.Count > 0)
            {
                int totalItems = scrapSerialTextView.Count;
                int totalPages = (int)Math.Ceiling(totalItems / (double)maxSerialsPerPage);
                int totalCols = 4;

                for (int page = 0; page < totalPages; page++)
                {
                    if (page > 0)
                    {
                        strScrapSerialSection += "<div class='page-break'></div>";
                    }

                    strScrapSerialSection += @"
        <table>
            <tr>
                <td style='width: 5.3241%; text-align: center; background-color: #e9e9e9;'><strong>Sr.No.</strong></td>
                <td style='width: 19.6759%; text-align: center;'></td>
                <td style='width: 6.3301%; text-align: center; background-color: #e9e9e9;'><strong>Sr.No.</strong></td>
                <td style='width: 18.6699%; text-align: center;'></td>
                <td style='width: 6.3937%; text-align: center; background-color: #e9e9e9;'><strong>Sr.No.</strong></td>
                <td style='width: 18.6063%; text-align: center;'></td>
                <td style='width: 6.2423%; text-align: center; background-color: #e9e9e9;'><strong>Sr.No.</strong></td>
                <td style='width: 18.7577%; text-align: center;'></td>
            </tr>";

                    int startIdx = page * maxSerialsPerPage;
                    int endIdx = Math.Min(startIdx + maxSerialsPerPage, totalItems);
                    int serialsOnPage = endIdx - startIdx;
                    int totalRows = (int)Math.Ceiling(serialsOnPage / (double)totalCols);

                    for (int i = 0; i < totalRows; i++)
                    {
                        strScrapSerialSection += "<tr>";

                        for (int j = 0; j < totalCols; j++)
                        {
                            int index = startIdx + i + (j * totalRows);

                            if (index < endIdx)
                            {
                                strScrapSerialSection += $"<td style='width: 5.3241%; text-align: center; font-weight: normal !important;'>{index + 1}</td>";
                                strScrapSerialSection += $"<td style='width: 19.6759%; text-align: center; font-weight: normal !important;'>{scrapSerialTextView[index].SerialNumText}</td>";
                            }
                            else
                            {
                                strScrapSerialSection += "<td style='width: 5.3241%;'></td><td style='width: 19.6759%;'></td>";
                            }
                        }

                        strScrapSerialSection += "</tr>";
                    }

                    strScrapSerialSection += "</table>";
                }
            }
            else
            {
                strScrapSerialSection += @"
    <table>
        <tr>
            <td style='width: 5.3241%; text-align: center; background-color: #e9e9e9;'><strong>Sr.No.</strong></td>
            <td style='width: 19.6759%; text-align: center;'></td>
            <td style='width: 6.3301%; text-align: center; background-color: #e9e9e9;'><strong>Sr.No.</strong></td>
            <td style='width: 18.6699%; text-align: center;'></td>
            <td style='width: 6.3937%; text-align: center; background-color: #e9e9e9;'><strong>Sr.No.</strong></td>
            <td style='width: 18.6063%; text-align: center;'></td>
            <td style='width: 6.2423%; text-align: center; background-color: #e9e9e9;'><strong>Sr.No.</strong></td>
            <td style='width: 18.7577%; text-align: center;'></td>
        </tr>
        <tr>
            <td colspan='8' style='text-align: center;'>No serial numbers available.</td>
        </tr>
    </table>";
            }

            sb.Replace("<!--#ScrapDetailsSerialSection#-->", strScrapSerialSection ?? "");


            return sb.ToString();

        }

        private async Task<string> ScrapPage3(int scrapId)
        {
            var scrapReuseDetailsView = await _context.ExportReUseScrapDetailsPdfData(scrapId);

            StringBuilder sb = new StringBuilder();
            string? htmlTemplatePath = "PDFTemplate";
            string baseDirectory = AppContext.BaseDirectory;
            DirectoryInfo? directoryInfo = new DirectoryInfo(baseDirectory);
            string templateFile = "ScrapPage3.html";
            string templateFilePath = Path.Combine(baseDirectory, htmlTemplatePath, templateFile);
            string? htmlTemplate = System.IO.File.ReadAllText(templateFilePath);
            sb.Append(htmlTemplate);

            string strReUseScrapSection = "";
            double totalQuantity = 0;
            double totalAmount = 0;

            if (scrapReuseDetailsView != null && scrapReuseDetailsView.Count > 0)
            {
                int srIndex = 1;
                foreach (var sd in scrapReuseDetailsView)
                {
                    totalQuantity += sd?.Quantity ?? 0;
                    if (double.TryParse(sd?.Value, out double val))
                    {
                        totalAmount += val;
                    }

                    strReUseScrapSection += "<tr>";
                    strReUseScrapSection += $"<td style='width: 8.417%; text-align: center;'>{srIndex}</td>";
                    strReUseScrapSection += $"<td style='width: 18.1067%; text-align: center;'>{sd?.MaterialCode}</td>";
                    strReUseScrapSection += $"<td style='width: 19.9074%; text-align: center;'>{sd?.Description}</td>";
                    strReUseScrapSection += $"<td style='width: 8.5648%; text-align: center;' colspan='2'>{sd?.UOMName}</td>";
                    strReUseScrapSection += $"<td style='width: 10.9838%; text-align: center;'>{sd?.Quantity}</td>";
                    strReUseScrapSection += $"<td style='width: 12.9629%; text-align: center;' colspan='2'>{sd?.Value}</td>";
                    strReUseScrapSection += $"<td style='width: 21.2346%; text-align: center;'>{sd?.SAPName}</td>";
                    strReUseScrapSection += "</tr>";

                    srIndex++;
                }
            }

            strReUseScrapSection += "<tr>";
            strReUseScrapSection += "<td style='width: 8.417%; text-align: center;'><strong>Total</strong></td>";
            strReUseScrapSection += "<td style='width: 18.1067%;'></td>";
            strReUseScrapSection += "<td style='width: 19.9074%;'></td>";
            strReUseScrapSection += "<td style='width: 8.5648%;' colspan='2'></td>";
            strReUseScrapSection += $"<td style='width: 10.9838%; text-align: center;'><strong>{totalQuantity}</strong></td>";
            strReUseScrapSection += $"<td style='width: 12.9629%; text-align: center;' colspan='2'>{totalAmount}</td>";
            strReUseScrapSection += "<td style='width: 21.2346%;'></td>";
            strReUseScrapSection += "</tr>";

            sb.Replace("<!--#ReUseScrapDetailsSection#-->", strReUseScrapSection ?? "");

            return sb.ToString();
        }

        private async Task<string> ScrapPage4(int scrapId)
        {
            var scrapView = await _context.ExportToScrapPdf(scrapId);
            var scrapWorkflowView = await _context.GetScrapWorkFlowData(scrapId);

            StringBuilder sb = new StringBuilder();
            string? htmlTemplatePath = "PDFTemplate";
            string baseDirectory = AppContext.BaseDirectory;
            DirectoryInfo? directoryInfo = new DirectoryInfo(baseDirectory);
            string templateFile = "ScrapPage4.html";
            string templateFilePath = Path.Combine(baseDirectory, htmlTemplatePath, templateFile);
            string? htmlTemplate = System.IO.File.ReadAllText(templateFilePath);
            sb.Append(htmlTemplate);

            var scrapSerialTextView = await _context.ExportMaterialDocumentPdfData(scrapId);

            string templateFile2 = "ScrapPage5.html";
            string templateFilePath2 = Path.Combine(baseDirectory, htmlTemplatePath, templateFile2);
            string? htmlTemplate2 = System.IO.File.ReadAllText(templateFilePath2);

            string strScrapSerialSection = "";
            int maxSerialsPerPage = 116;

            var dtime = await _context.ScrapMaster.Where(c => c.ScrapId == scrapId).Select(c => c.CreatedAt).SingleOrDefaultAsync();
            var approve_qc = scrapWorkflowView.FirstOrDefault(c => c.SequenceNo == 1);
            var approve_hod = scrapWorkflowView.FirstOrDefault(c => c.SequenceNo == 2);
            var approve_div = scrapWorkflowView.FirstOrDefault(c => c.SequenceNo == 3);
            var approve_ig = scrapWorkflowView.FirstOrDefault(c => c.SequenceNo == 4);

            var reqOfname = scrapView?.FirstOrDefault()?.RequestorName ?? "";
            var reqOfDate = scrapView?.FirstOrDefault()?.RequestDate ?? "";
            var reqOfTime = dtime?.ToString("HH:mm:ss") ?? "";
            var reqOfStatus = scrapView?.FirstOrDefault()?.RequestStatus ?? "";

            var nameOfQc = string.IsNullOrEmpty(approve_qc?.employeeNameWithoutCode) ? "NA" : approve_qc?.employeeNameWithoutCode;
            var actionDateOfQc = approve_qc?.ActionTakenOn?.ToString("dd-MM-yyyy") ?? "";
            var actionTimeOfQc = approve_qc?.ActionTakenOn?.ToString("HH:mm:ss") ?? "";
            var statusOfqc = approve_qc?.Status;

            var nameOfHod = approve_hod?.employeeNameWithoutCode ?? "NA";
            var actionDateOfHod = approve_hod?.ActionTakenOn?.ToString("dd-MM-yyyy") ?? "";
            var actiontimeOfHod = approve_hod?.ActionTakenOn?.ToString("HH:mm:ss") ?? "";
            var statusOfHod = approve_hod?.Status;

            var nameOfDiv = approve_div?.employeeNameWithoutCode ?? "NA";
            var actionDateOfDiv = approve_div?.ActionTakenOn?.ToString("dd-MM-yyyy") ?? "";
            var actiontimeOfDiv = approve_div?.ActionTakenOn?.ToString("HH:mm:ss") ?? "";
            var statusOfDiv = approve_div?.Status;

            var nameOfIg = approve_ig?.employeeNameWithoutCode ?? "NA";
            var actionDateOfIg = approve_ig?.ActionTakenOn?.ToString("dd-MM-yyyy") ?? "";
            var actiontimeOfIg = approve_ig?.ActionTakenOn?.ToString("HH:mm:ss") ?? "";
            var statusOfIg = approve_ig?.Status;

            sb.Replace("#ReqName#", reqOfname);
            sb.Replace("#date#", reqOfDate);
            sb.Replace("#time#", reqOfTime);
            sb.Replace("#scrap_status#", reqOfStatus);

            sb.Replace("#QcName#", nameOfQc);
            sb.Replace("#qc_date#", actionDateOfQc);
            sb.Replace("#qc_time#", actionTimeOfQc);
            sb.Replace("#qc_status#", statusOfqc);

            sb.Replace("#HodName#", nameOfHod);
            sb.Replace("#hod_date#", actionDateOfHod);
            sb.Replace("#hod_time#", actiontimeOfHod);
            sb.Replace("#hod_status#", statusOfHod);

            sb.Replace("#DivName#", nameOfDiv);
            sb.Replace("#div_date#", actionDateOfDiv);
            sb.Replace("#div_time#", actiontimeOfDiv);
            sb.Replace("#div_status#", statusOfDiv);

            sb.Replace("#IgName#", nameOfIg);
            sb.Replace("#ig_date#", actionDateOfIg);
            sb.Replace("#ig_time#", actiontimeOfIg);
            sb.Replace("#ig_status#", statusOfIg);

            sb.Append("<br />");
            sb.Append("<br />");
            sb.Append("<br />");
            sb.Append("<br />");

            sb.Append(htmlTemplate2);

            if (scrapSerialTextView != null && scrapSerialTextView.Count > 0)
            {
                int totalItems = scrapSerialTextView.Count;
                int totalPages = (int)Math.Ceiling(totalItems / (double)maxSerialsPerPage);
                int totalCols = 4;

                for (int page = 0; page < totalPages; page++)
                {
                    if (page > 0)
                    {
                        strScrapSerialSection += "<div class='page-break'></div>";
                    }

                    strScrapSerialSection += @"
                    <table>
                        <tr>
                            <td style='width: 5.3241%; text-align: center; background-color: #e9e9e9;'><strong>Sr.No.</strong></td>
                            <td style='width: 19.6759%; text-align: center;'></td>
                            <td style='width: 6.3301%; text-align: center; background-color: #e9e9e9;'><strong>Sr.No.</strong></td>
                            <td style='width: 18.6699%; text-align: center;'></td>
                            <td style='width: 6.3937%; text-align: center; background-color: #e9e9e9;'><strong>Sr.No.</strong></td>
                            <td style='width: 18.6063%; text-align: center;'></td>
                            <td style='width: 6.2423%; text-align: center; background-color: #e9e9e9;'><strong>Sr.No.</strong></td>
                            <td style='width: 18.7577%; text-align: center;'></td>
                        </tr>";

                    int startIdx = page * maxSerialsPerPage;
                    int endIdx = Math.Min(startIdx + maxSerialsPerPage, totalItems);
                    int serialsOnPage = endIdx - startIdx;
                    int totalRows = (int)Math.Ceiling(serialsOnPage / (double)totalCols);

                    for (int i = 0; i < totalRows; i++)
                    {
                        strScrapSerialSection += "<tr>";

                        for (int j = 0; j < totalCols; j++)
                        {
                            int index = startIdx + i + (j * totalRows);

                            if (index < endIdx)
                            {
                                strScrapSerialSection += $"<td style='width: 5.3241%; text-align: center; font-weight: normal !important;'>{index + 1}</td>";
                                strScrapSerialSection += $"<td style='width: 19.6759%; text-align: center; font-weight: normal !important;'>{scrapSerialTextView[index].DocumentNumber}</td>";
                            }
                            else
                            {
                                strScrapSerialSection += "<td style='width: 5.3241%;'></td><td style='width: 19.6759%;'></td>";
                            }
                        }

                        strScrapSerialSection += "</tr>";
                    }

                    strScrapSerialSection += "</table>";
                }
            }
            else
            {
                strScrapSerialSection += @"
                <table>
                    <tr>
                        <td style='width: 5.3241%; text-align: center; background-color: #e9e9e9;'><strong>Sr.No.</strong></td>
                        <td style='width: 19.6759%; text-align: center;'></td>
                        <td style='width: 6.3301%; text-align: center; background-color: #e9e9e9;'><strong>Sr.No.</strong></td>
                        <td style='width: 18.6699%; text-align: center;'></td>
                        <td style='width: 6.3937%; text-align: center; background-color: #e9e9e9;'><strong>Sr.No.</strong></td>
                        <td style='width: 18.6063%; text-align: center;'></td>
                        <td style='width: 6.2423%; text-align: center; background-color: #e9e9e9;'><strong>Sr.No.</strong></td>
                        <td style='width: 18.7577%; text-align: center;'></td>
                    </tr>
                    <tr>
                        <td colspan='8' style='text-align: center;'>No Material Document numbers available.</td>
                    </tr>
                </table>";
            }

            sb.Replace("<!--#MaterialDocumentSection#-->", strScrapSerialSection ?? "");

            return sb.ToString();
        }

        public async Task<string> ExportToPdf_V2(int scrapId)
        {
            try
            {
                var getScrap = await _context.ScrapMaster
                    .Join(_context.MaterialTypeMasters, sm => sm.MaterialTypeId, mtm => mtm.MaterialTypeId, (sm, mtm) => new { sm, mtm })
                    .Where(c => c.sm.ScrapId == scrapId)
                    .SingleOrDefaultAsync();

                if (getScrap != null)
                {
                    string materialTypeName = getScrap.mtm.MaterialTypeName;

                    var page1 = await ScrapPage1(scrapId);

                    var page2 = await ScrapPage2(scrapId);

                    var page3 = await ScrapPage3(scrapId);

                    var page4 = await ScrapPage4(scrapId);

                    List<string> htmlPages = new List<string>();

                    if (materialTypeName.ToLower().Equals("rm"))
                    {
                        htmlPages = new List<string>
                        {
                            page1,
                            page4
                        };
                    }
                    else
                    {
                        htmlPages = new List<string>
                        {
                            page1,
                            page2,
                            page3,
                            page4
                        };
                    }

                    string combinedHtml = string.Join(
                        "<div style='page-break-after: always;'></div>", htmlPages);

                    var renderer = new HtmlToPdf(new PdfPrintOptions()
                    {
                        PaperSize = PdfPrintOptions.PdfPaperSize.A4,
                        MarginTop = 20,
                        MarginBottom = 20,
                        MarginLeft = 15,
                        MarginRight = 15,
                        DPI = 300,
                        EnableJavaScript = true,
                        RenderDelay = 500,
                        CssMediaType = PdfPrintOptions.PdfCssMediaType.Print,
                        FitToPaperWidth = true,
                        Footer = new SimpleHeaderFooter() { RightText = "Page {page} of {total-pages}", FontSize = 8, Spacing = 5 }
                    });

                    IronPdf.License.LicenseKey = "IRONPDF-BOARD4ALL.BIZ-451230-29D9D2-4EFD099A3F-9D9E70DC-NEx-4IZ";

                    PdfDocument finalPdf = renderer.RenderHtmlAsPdf(combinedHtml);

                    string tempPath = Path.GetTempFileName();
                    finalPdf.SaveAs(tempPath);

                    byte[] pdfBytes = File.ReadAllBytes(tempPath);
                    string base64StringPDF = Convert.ToBase64String(pdfBytes);

                    File.Delete(tempPath);

                    return base64StringPDF;
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "ExportToPdf");
            }

            return null;
        }

        private static readonly Dictionary<string, string> ColumnHeaderMapping = new Dictionary<string, string>
        {
            {"ScrapTicketNo", "Scrap Ticket No" },
            {"Requestor","Requestor" },
            {"Division","Division" },
            {"Department","Department" },
            {"MovementTypeName","Movement Type" },
            {"CategoryName", "Category" },
            {"SubCategoryName", "Sub Category" },
            {"Status", "Status" }
        };

        private static readonly Dictionary<string, string> ColumnHeaderMappingOfSingleExport = new Dictionary<string, string>
        {
            {"ScrapId", "Scrap Id" },
            {"Date", "Date" },
            {"Requestor","Requestor" },
            {"Department", "Department" },
            {"Division","Division" },
            {"Plant","Plant" },
            {"PlantCode","Plant Code" },
            {"SAPName","Storage Location" },
            {"MaterialType","Material Type" },
            {"RequestNumber", "Request Number" },
            {"RequestStatus", "Request Status " },
            {"MovementType", "Movement Type" },
            {"Category", "Category" },
            {"CostCenter", "Cost Center" },
            {"MaterialCode", "Material Code" },
            {"MaterialNumber", "Material Number" },
            {"UOM", "UOM" },
            {"Quantity", "Quantity" },
            {"Value", "Value" },
            {"GlCode", "GL Code" },
            {"SerialNumber", "Serial Number" },
            {"ReuseSerialNumber", "Re-use Serial Number" },
            {"RMReuse", "RM Re-use" },
            {"StorageLocation","Storage Location" },
        };

        private string CapitalizeFirstLetter(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return char.ToUpper(input[0]) + input.Substring(1);
        }

        public async Task<string> ExportExcelSerialSample()
        {
            string? excelTemplate = "ExcelTemplate";
            string baseDirectory = AppContext.BaseDirectory;
            DirectoryInfo? directoryInfo = new DirectoryInfo(baseDirectory);
            string templateFile = "SerialNumberLayout.xlsx";
            string templateFilePath = Path.Combine(baseDirectory, excelTemplate, templateFile);

            byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(templateFilePath);
            string base64String = Convert.ToBase64String(fileBytes);

            return base64String;
        }
        #endregion

        #region Generate Ringi
        public async Task<bool> GenerateRingi(GenerateRingiAdd ringiAdd)
        {
            try
            {
                int ringiId = 0;
                int departmentId = ringiAdd.DepartmentId;
                string generateRingiNumber = "";
                string description0 = "";
                string description1 = "";
                string description2 = "";
                int? ringiApprovalItemId = null;
                int PlantId = 0;
                string? categoryType = null;
                List<string> createdDates = new List<string>();
                List<string> departmentNames = new List<string>();
                double grandTotalMn = 0;
                double grandTotal = 0;

                List<string?> scrapTicketNos = new List<string?>();
                List<int?> plantIds = new List<int?>();
                List<DepartmentScrapData> ringiScrapTblView = new List<DepartmentScrapData>();
                var getUser = await _context.AllEmployeeViews.SingleOrDefaultAsync(c => c.EmployeeID == ringiAdd.UserId);
                var departments = await GetDepartment();

                foreach (var srpId in ringiAdd.ScrapIds)
                {
                    var getScrap = await _context.ScrapMaster.Where(c => c.ScrapId == srpId && c.IsDeleted == false).Select(c => new { c.ScrapTicketNo, c.PlantCodeId, c.CreatedAt, c.DepartmentId }).SingleOrDefaultAsync();

                    var getRingiScrapTblQtyview = await _context.RingiScrapTableQtyViews.FirstOrDefaultAsync(c => c.ScrapId == srpId);

                    if (getScrap != null)
                    {
                        createdDates.Add(FormatToMonthYear(getScrap.CreatedAt));
                        departmentNames.Add(departments.FirstOrDefault(x => x.DepartmentID == getScrap.DepartmentId).Name + " team");
                        scrapTicketNos.Add(getScrap.ScrapTicketNo);
                        plantIds.Add(getScrap.PlantCodeId);
                    }

                    if (getRingiScrapTblQtyview != null)
                    {
                        ringiScrapTblView.Add(new DepartmentScrapData
                        {
                            Category = getRingiScrapTblQtyview.CategoryName,
                            Department = getRingiScrapTblQtyview.DepartmentName,
                            ScrapTicketNo = getRingiScrapTblQtyview.ScrapTicketNo,
                            MinusQty = getRingiScrapTblQtyview.ScrapTotalQuantity,
                            MinusAmount = getRingiScrapTblQtyview.ScrapTotalAmount,
                            MinusAmountMn = getRingiScrapTblQtyview.ScrapTotalAmountInMn,
                            Category2 = "Receipt by-Product (Re-use)",
                            SumQty = getRingiScrapTblQtyview.ReUseScrapTotalQuantity,
                            SumAmount = getRingiScrapTblQtyview.ReUseScrapTotalAmount,
                            SumAmountMn = getRingiScrapTblQtyview.ReUseScrapTotalAmountInMn,
                        });
                    }
                }

                if (plantIds.Distinct().Count() > 1)
                {
                    CallException("All plant IDs must be the same.");
                }

                if (plantIds.Count > 0)
                {
                    var firstPlantId = plantIds?.First().Value;

                    var getPlantId = await _context.PlantCodeMasterViews.SingleOrDefaultAsync(c => c.PlantCodeId == firstPlantId);

                    if (getPlantId != null)
                    {
                        if (getPlantId.F_IsActive == false)
                        {
                            CallException("Plant Is InActive In Ringi App.");
                        }

                        PlantId = getPlantId.F_PlantID ?? 0;

                        if (getUser != null)
                        {
                            var getUserPlants = getUser?.PlantID?.Split(',').Select(p => p.Trim()).ToArray() ?? null;

                            if (getUserPlants != null)
                            {
                                bool userhavePlant = getUserPlants.Contains(PlantId.ToString());

                                if (userhavePlant == false)
                                {
                                    CallException("User Does Not Have Access Of PlantCode In Ringi App.");
                                }
                            }
                        }
                    }
                    else
                    {
                        CallException("Plant Code Is Not Found.");
                    }
                }

                (description1, grandTotalMn, grandTotal) = GenerateScrapReportTablev2(ringiScrapTblView);

                description0 = GenerateScrapSummary(createdDates.Distinct().ToList(), departmentNames.Distinct().ToList(), grandTotalMn);


                #region Description 2

                description2 += "<table border='1'>";
                description2 += "<tr><th>S#</th><th>Scrap Ticket No.</th></tr>";

                int serialNumber = 1;
                foreach (var srpTicket in scrapTicketNos)
                {
                    description2 += $"<tr><td>{serialNumber}</td><td>{srpTicket}</td></tr>";
                    serialNumber++;
                }

                description2 += "</table>";

                #endregion

                var getDefaultCategoryType = await _context.MREF_RingiCategoryMasterViews.Where(c => c.CategoryType == "NON PROCUREMENT ITEM").FirstOrDefaultAsync();

                if (getDefaultCategoryType != null)
                {
                    categoryType = getDefaultCategoryType.RingiCategoryId.ToString();

                    if (departmentId > 0)
                    {
                        int spid = 56;
                        string itemName = "Declaring the assets of the company as surplus, unserviceable, obsolete or scrap";

                        var getRingiApproveritem = await _context.MREF_RingiAprovalItemMasterViews
                            .Where(c =>
                            c.ItemName ==
                            itemName
                            && c.DepartmentId == departmentId
                            && c.RingiCategoryType == getDefaultCategoryType.RingiCategoryId.ToString()
                            ).FirstOrDefaultAsync();

                        if (getRingiApproveritem != null)
                        {
                            ringiApprovalItemId = getRingiApproveritem.RingiApprovalItemId;
                        }
                        else
                        {
                            RingiApprovalItem ringiApprovalItem = new RingiApprovalItem();
                            ringiApprovalItem.SPID = spid;
                            ringiApprovalItem.DepartmentId = departmentId;
                            ringiApprovalItem.RingiCategoryType = getDefaultCategoryType.RingiCategoryId.ToString();
                            ringiApprovalItem.ItemName = itemName;
                            ringiApprovalItem.IsPORRequired = false;
                            ringiApprovalItem.IsFirstLevelRequired = true;
                            ringiApprovalItem.IsSecondLevelRequired = false;
                            ringiApprovalItem.ValidateAmount = null;
                            ringiApprovalItem.IsActive = true;

                            int result = await _context.InsertRingiApprovalItemAsync(ringiApprovalItem);

                            var newRingiApproveritem = await _context.MREF_RingiAprovalItemMasterViews
                            .Where(c =>
                            c.ItemName ==
                            itemName
                            && c.DepartmentId == departmentId
                            && c.RingiCategoryType == getDefaultCategoryType.RingiCategoryId.ToString()
                            ).FirstOrDefaultAsync();

                            if (newRingiApproveritem != null)
                            {
                                ringiApprovalItemId = newRingiApproveritem.RingiApprovalItemId;
                            }
                        }
                    }
                }
                else
                {
                    CallException("Category 'NON PROCUREMENT ITEM' Is Not Found In Ringi App.");
                }

                var addRingiMaster = new RingiMaster
                {
                    DepartmentId = departmentId,
                    RingiApprovalItemId = ringiApprovalItemId,
                    RingiNo = null,
                    Refer_RingiNo = "",
                    IsSubRingi = false,
                    TempRingiNo = "",
                    Purpose = ringiAdd.Purpose,
                    PlantId = PlantId,
                    IsDeleted = false,
                    CategoryType = categoryType,
                    Amount = Math.Round((decimal)grandTotal, 4),
                    RingiLevel = "1",
                    PorOption = false,
                    Revise_No = null,
                    Description = description0 + "<br />" + description1 + "<br />" + description2,
                    Status = "Save",
                    SubmittedDate = System.DateTime.Now,
                    IsSubmitted = false,
                    IsLegalHelpRequired = false,
                    LegalHelpComment = null,
                    CreatedBy = ringiAdd.UserId,
                    Option1 = 0,
                    Option2 = 0,
                    Optional3 = 0,
                    Optional4 = 0,
                    isConfidenatialRingi = true,
                    BaseCurrency = "INR",
                    ConversionRate = 0,
                    TotalAmount_INR = 0,
                    CreatedDate = System.DateTime.Now
                };

                int? saveRingiId = await InsertRingiAsync(addRingiMaster);

                if (saveRingiId != null && saveRingiId > 0)
                {
                    ringiId = saveRingiId ?? 0;

                    var ringiIdParam = new Microsoft.Data.SqlClient.SqlParameter("@RingiNo", ringiId);

                    var departmentIdParam = new Microsoft.Data.SqlClient.SqlParameter("@DepartmentId", departmentId);

                    var ringiNumberCall = await _context.Database
                                           .SqlQueryRaw<SPP_GenerateRingiNumber_Result>(
                                                        "EXEC SPP_GenerateRingiNumber @RingiNo, @DepartmentId",
                                                         ringiIdParam, departmentIdParam)
                                           .ToListAsync();

                    generateRingiNumber = ringiNumberCall?.FirstOrDefault()?.RingiNo ?? "";

                    if (!string.IsNullOrEmpty(generateRingiNumber))
                    {
                        var updateRingiNo = await UpdateRingiNoAsync(ringiId, generateRingiNumber);

                        if (!string.IsNullOrEmpty(updateRingiNo))
                        {
                            foreach (var srpId in ringiAdd.ScrapIds)
                            {
                                var getSrpMaster = await _context.ScrapMaster.FindAsync(srpId);
                                if (getSrpMaster != null)
                                {
                                    getSrpMaster.RingiId = ringiId;
                                }
                            }

                            await _context.SaveChangesAsync();

                            var sendNotification = await _notificationHelperRepository.SendRingiEmail(EmailNotificationAction.RingiGenerate, generateRingiNumber, scrapTicketNos, ringiAdd.UserId);

                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "GenerateRingi");
            }

            return false;
        }

        public string GenerateScrapReportTable(List<DepartmentScrapData> data)
        {
            StringBuilder table = new StringBuilder();
            table.Append("<table style='width: 100%; border-collapse: collapse; border: 1px solid black;'><tbody>");

            table.Append("<tr>");
            string[] headers = { "Sr.No", "Department", "Category", "Sum of Qty", "Sum of Amt", "Amt. in Mn INR" };
            foreach (var header in headers)
            {
                table.Append($"<th style='border: 1px solid black; padding: 5px; text-align: center;'>{header}</th>");
            }
            table.Append("</tr>");

            int srNo = 1;
            int grandTotalQty = 0;

            foreach (var department in data.GroupBy(d => d.Department))
            {
                int departmentTotalQty = 0;
                int rowSpan = department.Count();

                bool isFirstRow = true;
                foreach (var item in department)
                {
                    table.Append("<tr>");

                    if (isFirstRow)
                    {
                        table.Append($"<td rowspan='{rowSpan}' style='border: 1px solid black; text-align: center;'>{srNo}</td>");
                        table.Append($"<td rowspan='{rowSpan}' style='border: 1px solid black; text-align: center;'>{item.Department}</td>");
                        isFirstRow = false;
                    }

                    table.Append($"<td style='border: 1px solid black; text-align: center;'>{item.Category}</td>");
                    table.Append($"<td style='border: 1px solid black; text-align: center;'>{item.SumQty}</td>");
                    table.Append($"<td style='border: 1px solid black;'></td>");
                    table.Append($"<td style='border: 1px solid black;'></td>");

                    table.Append("</tr>");

                    departmentTotalQty += Convert.ToInt32(item.SumQty);
                }

                table.Append("<tr>");
                table.Append($"<td style='border: 1px solid black; font-weight: bold;'> {department.Key} Total</td>");
                table.Append($"<td style='border: 1px solid black;'></td>");
                table.Append($"<td style='border: 1px solid black;'></td>");
                table.Append($"<td style='border: 1px solid black;'></td>");
                table.Append($"<td style='border: 1px solid black; text-align: center; font-weight: bold;'>{departmentTotalQty}</td>");
                table.Append($"<td style='border: 1px solid black;'></td>");
                table.Append("</tr>");

                grandTotalQty += departmentTotalQty;
                srNo++;
            }

            table.Append("<tr>");
            table.Append("<td style='border: 1px solid black; font-weight: bold;'>Grand Total</td>");
            table.Append("<td style='border: 1px solid black;'></td>");
            table.Append("<td style='border: 1px solid black;'></td>");
            table.Append("<td style='border: 1px solid black;'></td>");
            table.Append($"<td style='border: 1px solid black; text-align: center; font-weight: bold;'>{grandTotalQty}</td>");
            table.Append("<td style='border: 1px solid black;'></td>");
            table.Append("<td style='border: 1px solid black;'></td>");
            table.Append("</tr>");

            table.Append("</tbody></table>");
            return table.ToString();
        }

        private async Task<int?> InsertRingiAsync(RingiMaster ringi)
        {
            int? newRingiId = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    using (SqlCommand command = new SqlCommand("SPP_InsertRingiMaster", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.Add(new SqlParameter("@DepartmentId", ringi.DepartmentId.HasValue ? (object)ringi.DepartmentId.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@RingiApprovalItemId", ringi.RingiApprovalItemId.HasValue ? (object)ringi.RingiApprovalItemId.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@RingiNo", ringi.RingiNo ?? (object)DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@Refer_RingiNo", ringi.Refer_RingiNo ?? (object)DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@IsSubRingi", ringi.IsSubRingi.HasValue ? (object)ringi.IsSubRingi.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@TempRingiNo", ringi.TempRingiNo ?? (object)DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@Purpose", ringi.Purpose ?? (object)DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@PlantId", ringi.PlantId.HasValue ? (object)ringi.PlantId.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@IsDeleted", ringi.IsDeleted.HasValue ? (object)ringi.IsDeleted.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@CategoryType", ringi.CategoryType ?? (object)DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@Amount", ringi.Amount.HasValue ? (object)ringi.Amount.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@RingiLevel", ringi.RingiLevel ?? (object)DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@PorOption", ringi.PorOption.HasValue ? (object)ringi.PorOption.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@Revise_No", ringi.Revise_No ?? (object)DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@Description", ringi.Description ?? (object)DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@Status", ringi.Status ?? (object)DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@SubmittedDate", ringi.SubmittedDate.HasValue ? (object)ringi.SubmittedDate.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@IsSubmitted", ringi.IsSubmitted.HasValue ? (object)ringi.IsSubmitted.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@IsLegalHelpRequired", ringi.IsLegalHelpRequired.HasValue ? (object)ringi.IsLegalHelpRequired.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@LegalHelpComment", ringi.LegalHelpComment ?? (object)DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@CreatedBy", ringi.CreatedBy.HasValue ? (object)ringi.CreatedBy.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@Option1", ringi.Option1.HasValue ? (object)ringi.Option1.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@Option2", ringi.Option2.HasValue ? (object)ringi.Option2.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@Optional3", ringi.Optional3.HasValue ? (object)ringi.Optional3.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@Optional4", ringi.Optional4.HasValue ? (object)ringi.Optional4.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@isConfidenatialRingi", ringi.isConfidenatialRingi.HasValue ? (object)ringi.isConfidenatialRingi.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@BaseCurrency", ringi.BaseCurrency ?? (object)DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@ConversionRate", ringi.ConversionRate.HasValue ? (object)ringi.ConversionRate.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@TotalAmount_INR", ringi.TotalAmount_INR.HasValue ? (object)ringi.TotalAmount_INR.Value : DBNull.Value));
                        command.Parameters.Add(new SqlParameter("@CreatedDate", ringi.CreatedDate.HasValue ? (object)ringi.CreatedDate.Value : DBNull.Value));

                        SqlParameter outputParam = new SqlParameter("@RingiId", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        command.Parameters.Add(outputParam);

                        await command.ExecuteNonQueryAsync();

                        newRingiId = outputParam.Value != DBNull.Value ? (int?)outputParam.Value : null;
                    }
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "InsertRingiAsync");
            }

            return newRingiId;
        }

        private async Task<string?> UpdateRingiNoAsync(int ringiId, string ringiNo)
        {
            string? updatedRingiNo = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    using (SqlCommand command = new SqlCommand("SPP_UpdateRingiMaster_RingiNo", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.Add(new SqlParameter("@RingiId", SqlDbType.Int) { Value = ringiId });
                        command.Parameters.Add(new SqlParameter("@RingiNo", SqlDbType.VarChar, 50) { Value = ringiNo });

                        SqlParameter outputParam = new SqlParameter("@Return_RingiNo", SqlDbType.VarChar, 50)
                        {
                            Direction = ParameterDirection.Output
                        };
                        command.Parameters.Add(outputParam);

                        await command.ExecuteNonQueryAsync();

                        updatedRingiNo = outputParam.Value.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "UpdateRingiNoAsync");
            }

            return updatedRingiNo;
        }

        public static string GenerateScrapSummary(List<string> months, List<string> departments, double scrapAmount)
        {
            string monthPart = string.Join(", ", months);
            string departmentPart = string.Join(", ", departments);
            string amountPart = $"<b>{scrapAmount:0.0000} Mn INR</b>";

            string message = $"<p>Dear Sirs,</p>" +
                     $"<p>Based on SCRAP ticket received ({monthPart}) from {departmentPart}. " +
                     $"Total SCRAP Amount is {amountPart}.</p>";

            return message;
        }

        public (string, double, double) GenerateScrapReportTablev2(List<DepartmentScrapData> data)
        {
            StringBuilder table = new StringBuilder();
            table.Append("<table style='width: 100%; border-collapse: collapse; border: 1px solid black;'><tbody>");

            table.Append("<tr>");
            string[] headers = { "Sr.No", "Department", "Category", "Sum of Qty", "Sum of Amt", "Amt. in Mn INR" };
            foreach (var header in headers)
            {
                table.Append($"<th style='border: 1px solid black; padding: 5px; text-align: center;'>{header}</th>");
            }
            table.Append("</tr>");

            int srNo = 1;
            double grandTotalQty = 0;
            double grandTotalAmt = 0;
            double grandTotalAmtMn = 0;

            foreach (var department in data.GroupBy(d => d.Department))
            {
                double departmentTotalQty = 0;
                double departmentTotalAmt = 0;
                double departmentTotalAmtMn = 0;
                int departmentRowCount = department.Sum(item => (Math.Abs(item.SumQty ?? 0) != 0) ? 2 : 1);
                bool isFirstRow = true;

                foreach (var item in department)
                {
                    double minusQty = Math.Round(item.MinusQty ?? 0, 4, MidpointRounding.AwayFromZero);
                    double minusAmt = Math.Round(item.MinusAmount ?? 0, 4, MidpointRounding.AwayFromZero);
                    double minusAmtMn = Math.Round(item.MinusAmountMn ?? 0, 4, MidpointRounding.AwayFromZero);

                    double sumQty = Math.Round(item.SumQty.HasValue ? item.SumQty.Value * -1 : 0, 4, MidpointRounding.AwayFromZero);
                    double sumAmt = Math.Round(item.SumAmount.HasValue ? item.SumAmount.Value * -1 : 0, 4, MidpointRounding.AwayFromZero);
                    double sumAmtMn = Math.Round(item.SumAmountMn.HasValue ? item.SumAmountMn.Value * -1 : 0, 4, MidpointRounding.AwayFromZero);

                    string formattedMinusQty = Math.Abs(minusQty) == 0 ? "0" : minusQty.ToString();
                    string formattedMinusAmt = Math.Abs(minusAmt) == 0 ? "0" : minusAmt.ToString();
                    string formattedMinusAmtMn = Math.Abs(minusAmtMn) == 0 ? "0" : minusAmtMn.ToString();
                    string formattedSumQty = Math.Abs(sumQty) == 0 ? "0" : sumQty.ToString();
                    string formattedSumAmt = Math.Abs(sumAmt) == 0 ? "0" : sumAmt.ToString();
                    string formattedSumAmtMn = Math.Abs(sumAmtMn) == 0 ? "0" : sumAmtMn.ToString();

                    table.Append("<tr>");
                    if (isFirstRow)
                    {
                        table.Append($"<td rowspan='{departmentRowCount}' style='border: 1px solid black; text-align: center;'>{srNo}</td>");
                        table.Append($"<td rowspan='{departmentRowCount}' style='border: 1px solid black; text-align: center;'>{item.Department}</td>");
                        isFirstRow = false;
                    }
                    table.Append($"<td style='border: 1px solid black; text-align: center;'>{item.Category}</td>");
                    table.Append($"<td style='border: 1px solid black; text-align: center;'>{formattedMinusQty}</td>");
                    table.Append($"<td style='border: 1px solid black;'>{formattedMinusAmt}</td>");
                    table.Append($"<td style='border: 1px solid black;'>{formattedMinusAmtMn}</td>");
                    table.Append("</tr>");

                    if (Math.Abs(sumQty) != 0)
                    {
                        table.Append("<tr>");
                        table.Append($"<td style='border: 1px solid black; text-align: center;'>{item.Category2}</td>");
                        table.Append($"<td style='border: 1px solid black; text-align: center;'>{formattedSumQty}</td>");
                        table.Append($"<td style='border: 1px solid black;'>{formattedSumAmt}</td>");
                        table.Append($"<td style='border: 1px solid black;'>{formattedSumAmtMn}</td>");
                        table.Append("</tr>");
                    }

                    departmentTotalQty += sumQty + minusQty;
                    departmentTotalAmt += sumAmt + minusAmt;
                    departmentTotalAmtMn += sumAmtMn + minusAmtMn;
                }

                table.Append("<tr>");
                table.Append($"<td colspan='3' style='border: 1px solid black; font-weight: bold;'>{department.Key} Total</td>");
                //table.Append($"<td colspan='4' style='border: 1px solid black; font-weight: bold;'>{department.Key} Total</td>");
                table.Append("<td style='border: 1px solid black; text-align: center; font-weight: bold;'>" + (Math.Abs(departmentTotalQty) == 0 ? "0" : Math.Round(departmentTotalQty, 4, MidpointRounding.AwayFromZero).ToString()) + "</td>");
                table.Append("<td style='border: 1px solid black;'>" + (Math.Abs(departmentTotalAmt) == 0 ? "0" : Math.Round(departmentTotalAmt, 4, MidpointRounding.AwayFromZero).ToString()) + "</td>");
                table.Append("<td style='border: 1px solid black;'>" + (Math.Abs(departmentTotalAmtMn) == 0 ? "0" : Math.Round(departmentTotalAmtMn, 4, MidpointRounding.AwayFromZero).ToString()) + "</td>");
                table.Append("</tr>");

                grandTotalQty += departmentTotalQty;
                grandTotalAmt += departmentTotalAmt;
                grandTotalAmtMn += departmentTotalAmtMn;
                srNo++;
            }

            table.Append("<tr>");
            table.Append("<td colspan='3' style='border: 1px solid black; font-weight: bold;'>Grand Total</td>");
            //table.Append("<td colspan='4' style='border: 1px solid black; font-weight: bold;'>Grand Total</td>");
            table.Append("<td style='border: 1px solid black; text-align: center; font-weight: bold;'>" + (Math.Abs(grandTotalQty) == 0 ? "0" : Math.Round(grandTotalQty, 4, MidpointRounding.AwayFromZero).ToString()) + "</td>");
            table.Append("<td style='border: 1px solid black;'>" + (Math.Abs(grandTotalAmt) == 0 ? "0" : Math.Round(grandTotalAmt, 4, MidpointRounding.AwayFromZero).ToString()) + "</td>");
            table.Append("<td style='border: 1px solid black;'>" + (Math.Abs(grandTotalAmtMn) == 0 ? "0" : Math.Round(grandTotalAmtMn, 4, MidpointRounding.AwayFromZero).ToString()) + "</td>");
            table.Append("</tr>");

            table.Append("</tbody></table>");
            return (table.ToString(), Math.Round(grandTotalAmtMn, 4, MidpointRounding.AwayFromZero), Math.Round(grandTotalAmt, 4, MidpointRounding.AwayFromZero));
        }
        #endregion

        #region Call Exception

        private void CallException(Exception ex, string methodName, int userId = 0)
        {
            _exceptionRepository.CallException(ex, methodName, userId);

            throw ex;

        }

        private void CallException(string message)
        {
            throw new Exception(message);
        }

        #endregion

        #region AutoComplete Request
        public async Task<List<SPP_Autocomplete_Material>> AutocompleteMaterial(string? materialCode, string? materialDescription, int? plantCodeId)
        {
            var data = await _context.SPP_Autocomplete_Material(materialCode, materialDescription, plantCodeId);

            return data;
        }

        #endregion

        public async Task<string> DownloadSerialNumbers(int scrapDetailsId)
        {
            try
            {
                var serialNumList = await _context.SerialNumMasters
                    .Where(c => c.ScrapDetailsId == scrapDetailsId && c.IsDeleted == false)
                    .Select(c => new SerialNumByScrapDetailsIdView
                    {
                        SerialNumId = c.SerialNumId,
                        ScrapDetailsId = c.ScrapDetailsId,
                        SerialNumText = c.SerialNumText
                    })
                    .OrderBy(c => c.SerialNumId)
                    .ToListAsync();

                string excelTemplate = "ExcelTemplate";
                string baseDirectory = AppContext.BaseDirectory;
                string templateFile = "SerialNumberLayout.xlsx";
                string templateFilePath = Path.Combine(baseDirectory, excelTemplate, templateFile);

                if (!System.IO.File.Exists(templateFilePath))
                    throw new FileNotFoundException("Template file not found.", templateFilePath);

                byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(templateFilePath);

                using var stream = new MemoryStream(fileBytes);
                using var package = new OfficeOpenXml.ExcelPackage(stream);

                var worksheet = package.Workbook.Worksheets.First();

                for (int i = 0; i < serialNumList.Count; i++)
                {
                    worksheet.Cells[$"A{i + 2}"].Value = serialNumList[i].SerialNumText;
                }

                using var outputStream = new MemoryStream();
                package.SaveAs(outputStream);
                var updatedBytes = outputStream.ToArray();
                string base64String = Convert.ToBase64String(updatedBytes);

                return base64String;
            }
            catch (Exception ex)
            {
                CallException(ex, "DownloadSerialNumbers");
                return "";
            }
        }

        public async Task<List<string>> GetPlantCodes()
        {
            List<string> plantCodes = new List<string>();
            try
            {
                plantCodes = await _context.PlantCodeMasters.Where(x => x.IsDeleted == false || x.IsDeleted == null).Select(x => x.PlantCode).ToListAsync();
            }
            catch (Exception ex)
            {
                CallException(ex, "GetPlantCodes");
            }
            return plantCodes;
        }

        public async Task ValidateSerialNumber(int scrapId)
        {
            try
            {
                var result = new List<SerialNumberValidationDto>();

                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand("SPP_GetSerialNumbersForValidation", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ScrapId", scrapId);

                    await connection.OpenAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var dto = new SerialNumberValidationDto
                            {
                                ScrapDetailsId = reader["ScrapDetailsId"] != DBNull.Value ? Convert.ToInt32(reader["ScrapDetailsId"]) : 0,
                                Quantity = reader["Quantity"] != DBNull.Value ? Convert.ToDecimal(reader["Quantity"]) : 0,
                                PlantCode = reader["PlantCode"] != DBNull.Value ? reader["PlantCode"].ToString() : string.Empty,
                                Code = reader["Code"] != DBNull.Value ? reader["Code"].ToString() : string.Empty,
                                SAPName = reader["SAPName"] != DBNull.Value ? reader["SAPName"].ToString() : string.Empty,
                                SerialNumbers = reader["SerialNumbers"] != DBNull.Value ? reader["SerialNumbers"].ToString() : string.Empty
                            };

                            result.Add(dto);
                        }
                    }
                }

                foreach (var item in result)
                {
                    var scrapDetails = await _context.ScrapMasterDetails.Where(x => x.ScrapDetailsId == item.ScrapDetailsId).FirstOrDefaultAsync();
                    if (scrapDetails != null)
                    {
                        scrapDetails.ValidationStatus = ValidationStatus.ValidationInProgress.ToString();

                        await _context.SaveChangesAsync();
                    }

                    decimal quantity = await _apiCallHelper.ValidateSerialNumbers(item.PlantCode, item.Code, item.SAPName);

                    if (quantity < item.Quantity)
                    {
                        item.ErrorMessage = $"Quantity : {item.Quantity} is not available at SAP, SAP Available Quantity : {quantity}.\n";
                    }
                    else
                    {
                        List<string> serialNumbers = item.SerialNumberList;
                        foreach (string serialNum in serialNumbers)
                        {
                            decimal isValid = await _apiCallHelper.ValidateSerialNumbers(item.PlantCode, item.Code, item.SAPName, serialNum);
                            if (isValid > 0)
                            {
                                continue;
                            }
                            else
                            {
                                item.ErrorMessage += $"Serial Number : {serialNum} is not Valid.\n";
                            }
                        }
                    }
                }

                foreach (var item in result)
                {
                    var scrapDetails = await _context.ScrapMasterDetails.Where(x => x.ScrapDetailsId == item.ScrapDetailsId).FirstOrDefaultAsync();
                    if (!string.IsNullOrEmpty(item.ErrorMessage))
                    {
                        if (scrapDetails != null)
                        {
                            scrapDetails.ValidationErrors = item.ErrorMessage;
                            scrapDetails.ValidationStatus = ValidationStatus.ValidationFailed.ToString();

                            await _context.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        if (scrapDetails != null)
                        {
                            scrapDetails.ValidationErrors = null;
                            scrapDetails.ValidationStatus = ValidationStatus.Validated.ToString();

                            await _context.SaveChangesAsync();
                            if (item.SerialNumberList == null || item.SerialNumberList.Count == 0)
                            {
                            }
                            else
                            {
                                await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.SerialNumberValidated);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "ValidateSerialNumber");
            }
        }

        public async Task<(bool, string)> PostScrapDetails(int scrapId, string flag)
        {
            var newFlagMaster = new ScrapFlagMaster
            {
                ScrapId = scrapId,
                Flag = flag,
                CreatedAt = DateTime.Now,
                Action = ""
            };

            _context.ScrapFlagMasters.Add(newFlagMaster);
            _context.SaveChanges();

            int newId = newFlagMaster.ScrapFlagMasterId;

            var result = new List<SerialNumberPostDto>();

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("[dbo].[SPP_GetSerialNumbersForPost]", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ScrapId", scrapId);

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var dto = new SerialNumberPostDto
                        {
                            ScrapTicketNo = reader["ScrapTicketNo"] != DBNull.Value ? reader["ScrapTicketNo"].ToString() : string.Empty,
                            ScrapDetailsId = reader["ScrapDetailsId"] != DBNull.Value ? Convert.ToInt32(reader["ScrapDetailsId"]) : 0,
                            Quantity = reader["Quantity"] != DBNull.Value ? Convert.ToInt32(reader["Quantity"]) : 0,
                            PlantCode = reader["PlantCode"] != DBNull.Value ? reader["PlantCode"].ToString() : string.Empty,
                            Code = reader["Code"] != DBNull.Value ? reader["Code"].ToString() : string.Empty,
                            SAPName = reader["SAPName"] != DBNull.Value ? reader["SAPName"].ToString() : string.Empty,
                            SerialNumbers = reader["SerialNumbers"] != DBNull.Value ? reader["SerialNumbers"].ToString() : string.Empty,
                            GlCode = reader["GlCode"] != DBNull.Value ? reader["GlCode"].ToString() : string.Empty,
                            CostCenter = reader["CostCenter"] != DBNull.Value ? reader["CostCenter"].ToString() : string.Empty,
                            CivicCode = reader["CivicCode"] != DBNull.Value ? reader["CivicCode"].ToString() : string.Empty,
                            MovementTypeName = reader["MovementTypeName"] != DBNull.Value ? reader["MovementTypeName"].ToString() : string.Empty,
                            Requester_id = reader["Requester_id"] != DBNull.Value ? reader["Requester_id"].ToString() : string.Empty,
                        };

                        result.Add(dto);
                    }
                }
            }

            foreach (var item in result)
            {
                List<string> serialNumbers = item.SerialNumberList;
                decimal totalAmount = 0;
                foreach (string serialNum in serialNumbers)
                {
                    (string doc_no, decimal amount, string error) = (string.Empty, 0, string.Empty);
                    if (item.MovementTypeName.Contains("asset", StringComparison.CurrentCultureIgnoreCase))
                    {
                        (doc_no, amount, error) = await _apiCallHelper.PostScrapDetails(item.ScrapTicketNo, item.PlantCode, item.Code, item.SAPName, Convert.ToString(item.Quantity), flag, item.Requester_id, serialNumber: serialNum, assetCode: item.CivicCode);
                    }
                    else
                    {
                        (doc_no, amount, error) = await _apiCallHelper.PostScrapDetails(item.ScrapTicketNo, item.PlantCode, item.Code, item.SAPName, Convert.ToString(item.Quantity), flag, item.Requester_id, serialNumber: serialNum, gLCode: item.GlCode, costCenter: item.CostCenter);
                    }

                    totalAmount += amount;

                    _context.ScrapFlagMasterLogs.Add(new ScrapFlagMasterLog
                    {
                        ScrapDetailsId = item.ScrapDetailsId,
                        ScrapFlagMasterId = newId,
                        Flag = flag,
                        SerialNumber = serialNum,
                        SAP_DocNo = doc_no,
                        Amount = amount,
                        IsSuccess = string.IsNullOrEmpty(error),
                        ErrorMessage = error,
                        CreatedAt = DateTime.Now,
                    });

                    _context.SaveChanges();

                    if (!string.IsNullOrEmpty(error))
                    {
                        return (false, error);
                    }
                }

                var scrapdetails = _context.ScrapMasterDetails.Where(x => x.ScrapDetailsId == item.ScrapDetailsId).FirstOrDefault();
                if (scrapdetails != null && (flag == "C" || flag == "E" || flag == "G"))
                {
                    scrapdetails.Amount = totalAmount;

                    _context.SaveChanges();
                }
            }

            return (true, null);
        }

        public async Task<bool> UpdateReuseScrapAmount(string plantcode, string scrapTicketNo, string materialCode, string storageLocation, decimal quantity, decimal amount, bool isOnly532)
        {
            var connection = _context.Database.GetDbConnection();

            try
            {
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = "SPP_UpdateReuseScrapDetailsAmount";
                command.CommandType = CommandType.StoredProcedure;


                command.Parameters.Add(new SqlParameter("@PlantCode", SqlDbType.NVarChar, 100) { Value = plantcode });
                command.Parameters.Add(new SqlParameter("@StorageLocation", SqlDbType.NVarChar, 100) { Value = storageLocation });
                command.Parameters.Add(new SqlParameter("@MaterialCode", SqlDbType.NVarChar, 100) { Value = materialCode });
                command.Parameters.Add(new SqlParameter("@Quantity", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = quantity });
                command.Parameters.Add(new SqlParameter("@ScrapTicketNo", SqlDbType.NVarChar, 50) { Value = scrapTicketNo });
                command.Parameters.Add(new SqlParameter("@Amount", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = amount });
                command.Parameters.Add(new SqlParameter("@IsOnly532", SqlDbType.Bit) { Value = isOnly532 });

                await command.ExecuteNonQueryAsync();

                return true;
            }
            catch (Exception ex)
            {
                CallException(ex, "UpdateReuseScrapAmount");
                return false;
            }
            finally
            {
                await connection.CloseAsync();
            }
        }

        public async Task InsertJobRunLogAsync(string jobName, DateTime runTime, string plantCode)
        {
            var log = new JobRunLog
            {
                JobName = jobName,
                PlantCode = plantCode,
                RunTime = runTime
            };

            _context.JobRunLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task<DateTime?> GetLastRunTimeAsync(string jobName, string plantCode)
        {
            return await _context.JobRunLogs
                .Where(j => j.JobName.ToLower() == jobName.ToLower() && j.PlantCode.ToLower() == plantCode.ToLower())
                .OrderByDescending(j => j.RunTime)
                .Select(j => (DateTime?)j.RunTime)
                .FirstOrDefaultAsync();
        }

        public static string FormatToMonthYear(DateTime? date)
        {
            return date?.ToString("MMM yy");
        }
    }
}
