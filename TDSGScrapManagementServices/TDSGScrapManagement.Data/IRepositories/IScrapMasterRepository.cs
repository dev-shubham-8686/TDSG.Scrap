using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.Model.Common;
using TDSGScrapManagement.Model.Create;
using TDSGScrapManagement.Model.Models;
using TDSGScrapManagement.Model.View;

namespace TDSGScrapManagement.Data.IRepositories
{
    public interface IScrapMasterRepository
    {
        Task<string> GetScrapMasterListByUser(int createdBy, int skip, int take, string order, string orderBy, string searchColumn, string searchValue, string divisionID, string departmentID);

        Task<string> GetScrapMasterList(int createdBy, int skip, int take, string order, string orderBy, string searchColumn, string searchValue, string divisionID, string departmentID);

        Task<string> GetScrapMasterApproverList(int employeeId, int skip, int take, string order, string orderBy, string searchColumn, string searchValue, string divisionID, string departmentID);

        Task<ScrapMasterViewModel> GetScrapMasterById(int ScrapId);

        Task<ScrapMasterAddOrUpdateDto> ScrapMasterAddOrUpdate(ScrapMasterAddOrUpdateDto scrapMasterAddOrUpdateDto);

        Task<bool> ScrapMasterDelete(int ScrapId);

        Task<GetScrapMasterSelectionViewModel> GetScrapMasterSelection();

        Task<bool> AddScrapMasterAttchment(ScrapMasterAttachmentAdd scrapMasterAttachmentAdd, int UserId);

        Task<bool> DeleteScrapMasterAttchment(int ScrapAttachmentId);

        Task<bool> DeleteScrapDetails(int ScrapDetailsId);

        Task<bool> DeleteReUseScrapDetails(int ReUseScrapDetailsId);

        Task<bool> DeleteScrapSerialAttchment(int ScrapDetailsAttachmentId);

        Task<List<ScrapMasterDetailsAttachmentView>> AddScrapSerialAttchment(ScrapMasterDetailsAttachmentAdd scrapMasterDetailsAttachmentAdd, int UserId);

        Task<List<SerialNumByScrapDetailsIdView>> GetSerialNumByScrapDetailsId(int ScrapDetailsId);

        Task<List<DivisionViewDto>> GetDivision();

        Task<List<DepartmentViewDto>> GetDepartment();

        Task<bool> UpdateApproveAskToAmend(int workflowId, int userId, ApprovalStatus type, string comment, int scrapId, bool? isSapReversal);

        Task<bool> UpdateApproveAskToAmendv2(int workflowId, int userId, ApprovalStatus type, string comment, int scrapId, bool? isSapReversal);

        Task<bool> PullBackRequest(int scrapId, int userId, string comments);

        Task<List<ScrapWorkFlowDetailsViewModel>> GetScrapWorkFlowData(int scrapId);

        Task<ScrapCurrentApproverViewModel> GetCurrentApproverTask(int scrapId, int userId);

        List<ScrapHistroyDataViewModel> GetScrapHistroyData(int scrapId);

        List<WorkflowPlQcNaSelViewModel> WorkflowPlQcNaSelection();

        IQueryable<EmployeeMasterView> GetAllEmployee();

        Task<bool> IgSaveOrSubmitAction(IgActionDto IgAction);

        Task<bool> InsertDelegate(ScrapDelegateUser delegateUser);

        QcMemberMasterViewModel GetQcMembers();

        Task<string> ExportToExcelSingle(int scrapId);

        Task<string> ExportToExcelWithDateRange(DateTime fromDate, DateTime toDate, int employeeId, int type);

        Task<string> ExportToPdf(int scrapId);

        Task<bool> GenerateRingi(GenerateRingiAdd ringiAdd);

        Task<string> ExportExcelSerialSample();

        Task<string> ExportToExcelOnScrapSelection(GenerateScrapExcelAdd generateScrapExcelAdd);

        Task<List<SPP_Autocomplete_Material>> AutocompleteMaterial(string? materialCode, string? materialDescription, int? plantCodeId);

        Task<string> ExportToPdf_V2(int scrapId);

        Task<ScrapDataChangeTriggerResDto> ScrapDataChangeTrigger(ScrapDataChangeTriggerReqDto scrapDataChangeTriggerReqDto);

        Task<int> GetInReviewCountAsync(int employeeId);

        Task<string> DownloadSerialNumbers(int scrapDetailsId);

        Task<List<string>> GetPlantCodes();

        Task<bool> UpdateReuseScrapAmount(string plantcode, string scrapTicketNo, string materialCode, string storageLocation, decimal quantity, decimal amount, bool isOnly532);

        Task InsertJobRunLogAsync(string jobName, DateTime runTime, string plantCode);

        Task<DateTime?> GetLastRunTimeAsync(string jobName, string plantCode);
    }
}
