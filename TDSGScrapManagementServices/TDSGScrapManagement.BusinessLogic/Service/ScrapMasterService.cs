using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.BusinessLogic.IService;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model;
using TDSGScrapManagement.Model.Common;
using TDSGScrapManagement.Model.Create;
using TDSGScrapManagement.Model.Models;
using TDSGScrapManagement.Model.View;

namespace TDSGScrapManagement.BusinessLogic.Service
{
    public class ScrapMasterService: IScrapMasterService
    {
        private readonly IScrapMasterRepository _scrapMasterRepository;

        public ScrapMasterService(IScrapMasterRepository scrapMasterRepository) {
            _scrapMasterRepository = scrapMasterRepository;
        }

        public async Task<string> GetScrapMasterListByUser(int createdBy, int skip, int take, string order, string orderBy, string searchColumn, string searchValue, string divisionID, string departmentID)
        {
            return await _scrapMasterRepository.GetScrapMasterListByUser(createdBy, skip, take, order, orderBy, searchColumn, searchValue, divisionID, departmentID);
        }

        public async Task<string> GetScrapMasterList(int createdBy, int skip, int take, string order, string orderBy, string searchColumn, string searchValue, string divisionID, string departmentID)
        {
            return await _scrapMasterRepository.GetScrapMasterList(createdBy, skip, take, order, orderBy, searchColumn, searchValue, divisionID, departmentID);
        }

        public async Task<string> GetScrapMasterApproverList(int employeeId, int skip, int take, string order, string orderBy, string searchColumn, string searchValue, string divisionID, string departmentID)
        {
            return await _scrapMasterRepository.GetScrapMasterApproverList(employeeId, skip, take, order, orderBy, searchColumn, searchValue, divisionID, departmentID);
        }

        public async Task<ScrapMasterViewModel> GetScrapMasterById(int ScrapId)
        {
            return await _scrapMasterRepository.GetScrapMasterById(ScrapId);
        }

        public async Task<ScrapMasterAddOrUpdateDto> ScrapMasterAddOrUpdate(ScrapMasterAddOrUpdateDto scrapMasterAddOrUpdateDto)
        {
            return await _scrapMasterRepository.ScrapMasterAddOrUpdate(scrapMasterAddOrUpdateDto);
        }

        public async Task<bool> ScrapMasterDelete(int ScrapId)
        {
            return await _scrapMasterRepository.ScrapMasterDelete(ScrapId);
        }

        public async Task<GetScrapMasterSelectionViewModel> GetScrapMasterSelection()
        {
            return await _scrapMasterRepository.GetScrapMasterSelection();
        }

        public async Task<bool> AddScrapMasterAttchment(ScrapMasterAttachmentAdd scrapMasterAttachmentAdd, int UserId)
        {
            return await _scrapMasterRepository.AddScrapMasterAttchment(scrapMasterAttachmentAdd, UserId);
        }

        public async Task<bool> DeleteScrapMasterAttchment(int ScrapAttachmentId)
        {
            return await _scrapMasterRepository.DeleteScrapMasterAttchment(ScrapAttachmentId);
        }

        public async Task<bool> DeleteScrapDetails(int ScrapDetailsId)
        {
            return await _scrapMasterRepository.DeleteScrapDetails(ScrapDetailsId);
        }

        public async Task<bool> DeleteReUseScrapDetails(int ReUseScrapDetailsId)
        {
            return await _scrapMasterRepository.DeleteReUseScrapDetails(ReUseScrapDetailsId);
        }

        public async Task<bool> DeleteScrapSerialAttchment(int ScrapDetailsAttachmentId)
        {
            return await _scrapMasterRepository.DeleteScrapSerialAttchment(ScrapDetailsAttachmentId);
        }

        public async Task<List<ScrapMasterDetailsAttachmentView>> AddScrapSerialAttchment(ScrapMasterDetailsAttachmentAdd scrapMasterDetailsAttachmentAdd, int UserId)
        {
            return await _scrapMasterRepository.AddScrapSerialAttchment(scrapMasterDetailsAttachmentAdd, UserId);
        }

        public async Task<List<SerialNumByScrapDetailsIdView>> GetSerialNumByScrapDetailsId(int ScrapDetailsId)
        {
            return await _scrapMasterRepository.GetSerialNumByScrapDetailsId(ScrapDetailsId);
        }

        public async Task<List<DivisionViewDto>> GetDivision()
        {
            return await _scrapMasterRepository.GetDivision();
        }

        public async Task<List<DepartmentViewDto>> GetDepartment()
        {
            return await _scrapMasterRepository.GetDepartment();
        }

        public async Task<bool> UpdateApproveAskToAmend(int workflowId, int userId, ApprovalStatus type, string comment, int scrapId, bool? isSapReversal)
        {
            return await _scrapMasterRepository.UpdateApproveAskToAmend(workflowId, userId, type, comment, scrapId, isSapReversal);
        }

        public async Task<bool> UpdateApproveAskToAmendv2(int workflowId, int userId, ApprovalStatus type, string comment, int scrapId, bool? isSapReversal)
        {
            return await _scrapMasterRepository.UpdateApproveAskToAmendv2(workflowId, userId, type, comment, scrapId, isSapReversal);
        }

        public async Task<bool> PullBackRequest(int scrapId, int userId, string comments)
        {
            return await _scrapMasterRepository.PullBackRequest(scrapId, userId, comments);
        }

        public async Task<List<ScrapWorkFlowDetailsViewModel>> GetScrapWorkFlowData(int scrapId)
        {
            return await _scrapMasterRepository.GetScrapWorkFlowData(scrapId);
        }

        public async Task<ScrapCurrentApproverViewModel> GetCurrentApproverTask(int scrapId, int userId)
        {
            return await _scrapMasterRepository.GetCurrentApproverTask(scrapId, userId);    
        }

        public List<ScrapHistroyDataViewModel> GetScrapHistroyData(int scrapId)
        {
            return _scrapMasterRepository.GetScrapHistroyData(scrapId);
        }

        public List<WorkflowPlQcNaSelViewModel> WorkflowPlQcNaSelection()
        {
            return _scrapMasterRepository.WorkflowPlQcNaSelection();
        }

        public IQueryable<EmployeeMasterView> GetAllEmployee()
        {
            return _scrapMasterRepository.GetAllEmployee();
        }

        public async Task<bool> IgSaveOrSubmitAction(IgActionDto IgAction)
        {
            return await _scrapMasterRepository.IgSaveOrSubmitAction(IgAction);
        }

        public async Task<bool> InsertDelegate(ScrapDelegateUser delegateUser)
        {
            return await _scrapMasterRepository.InsertDelegate(delegateUser);
        }

        public QcMemberMasterViewModel GetQcMembers()
        {
            return _scrapMasterRepository.GetQcMembers();
        }

        public async Task<string> ExportToExcelSingle(int scrapId)
        {
            return await _scrapMasterRepository.ExportToExcelSingle(scrapId);
        }

        public async Task<string> ExportToExcelWithDateRange(DateTime fromDate, DateTime toDate, int employeeId, int type)
        {
            return await _scrapMasterRepository.ExportToExcelWithDateRange(fromDate, toDate, employeeId, type);
        }

        public async Task<string> ExportToPdf(int scrapId)
        {
            return await _scrapMasterRepository.ExportToPdf(scrapId);
        }

        public async Task<bool> GenerateRingi(GenerateRingiAdd ringiAdd)
        {
            return await _scrapMasterRepository.GenerateRingi(ringiAdd);
        }

        public async Task<string> ExportExcelSerialSample()
        {
            return await _scrapMasterRepository.ExportExcelSerialSample();
        }

        public async Task<string> ExportToExcelOnScrapSelection(GenerateScrapExcelAdd generateScrapExcelAdd)
        {
            return await _scrapMasterRepository.ExportToExcelOnScrapSelection(generateScrapExcelAdd);
        }

        public async Task<List<SPP_Autocomplete_Material>> AutocompleteMaterial(string? materialCode, string? materialDescription, int? plantCodeId)
        {
            return await _scrapMasterRepository.AutocompleteMaterial(materialCode, materialDescription, plantCodeId);
        }

        public async Task<string> ExportToPdf_V2(int scrapId)
        {
            return await _scrapMasterRepository.ExportToPdf_V2(scrapId);
        }

        public async Task<ScrapDataChangeTriggerResDto> ScrapDataChangeTrigger(ScrapDataChangeTriggerReqDto scrapDataChangeTriggerReqDto)
        {
            return await _scrapMasterRepository.ScrapDataChangeTrigger(scrapDataChangeTriggerReqDto);
        }

        public async Task<int> GetInReviewCountAsync(int employeeId)
        {
            return await _scrapMasterRepository.GetInReviewCountAsync(employeeId);
        }

        public async Task<string> DownloadSerialNumbers(int scrapDetailsId)
        {
            return await _scrapMasterRepository.DownloadSerialNumbers(scrapDetailsId);
        }
    }
}
