using Azure;
using IronPdf;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.AspNetCore.Mvc;
using System.Drawing.Printing;
using System.Web;
using TDSGScrapManagement.BusinessLogic.IService;
using TDSGScrapManagement.Model.Common;
using TDSGScrapManagement.Model.Create;
using TDSGScrapManagement.Model.View;


namespace TDSGScrapManagementServices.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ScrapMasterController : ControllerBase
    {
        #region Properties
        private readonly IScrapMasterService _scrapMasterService;

        private readonly IExceptionService _exceptionService;

        #endregion

        #region Constructor
        public ScrapMasterController(IScrapMasterService scrapMasterService, IExceptionService exceptionService)
        {
            _scrapMasterService = scrapMasterService;
            _exceptionService = exceptionService;
        }
        #endregion

        [HttpGet("GetScrapMasterListByUser")]
        public async Task<IActionResult> GetScrapMasterListByUser(int createdBy, int skip, int take, string order = "", string orderBy = "", 
            string searchColumn = "", string searchValue = "", string divisionID = "", string departmentID = "")
        {
            try
            {
                var getUserId = GetUserId();

                var response = new ResponseModel();

                var data = await _scrapMasterService.GetScrapMasterListByUser(getUserId, skip, take, order, orderBy, searchColumn, searchValue, divisionID, departmentID);

                response.Data = data;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(data);
            }
            catch(Exception ex)
            {
                SaveException(ex, "GetScrapMasterListByUser");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }

            
        }

        [HttpGet("GetScrapMasterApproverList")]
        public async Task<IActionResult> GetScrapMasterApproverList(int employeeId, int skip, int take, string order = "", string orderBy = "",
            string searchColumn = "", string searchValue = "", string divisionID = "", string departmentID = "")
        {
            try
            {
                var getUserId = GetUserId();

                var response = new ResponseModel();

                var data = await _scrapMasterService.GetScrapMasterApproverList(getUserId, skip, take, order, orderBy, searchColumn, searchValue, divisionID, departmentID);

                response.Data = data;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(data);
            }
            catch (Exception ex)
            {
                SaveException(ex, "GetScrapMasterApproverList");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }


        }

        [HttpGet("GetScrapMasterList")]
        public async Task<IActionResult> GetScrapMasterList(int createdBy, int skip, int take, string order = "", string orderBy = "",
            string searchColumn = "", string searchValue = "", string divisionID = "", string departmentID = "")
        {
            try
            {
                var getUserId = GetUserId();

                var response = new ResponseModel();

                var data = await _scrapMasterService.GetScrapMasterList(getUserId, skip, take, order, orderBy, searchColumn, searchValue, divisionID, departmentID);

                response.Data = data;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(data);
            }
            catch (Exception ex)
            {
                SaveException(ex, "GetScrapMasterList");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }


        }

        [HttpGet("GetScrapMasterById")]
        public async Task<IActionResult> GetScrapMasterById(int ScrapId)
        {
            

            try
            {
                var response = new ResponseModel();

                var getScrapMaster = await _scrapMasterService.GetScrapMasterById(ScrapId);

                response.Data = getScrapMaster;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch(Exception ex)
            {
                SaveException(ex, "GetScrapMasterById");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }

        }

        [HttpPost("ScrapMasterAddOrUpdate")]
        public async Task<IActionResult> ScrapMasterAddOrUpdate(ScrapMasterAddOrUpdateDto scrapMasterAddOrUpdateDto)
        {
            
            try
            {
                var getUserId = GetUserId();

                scrapMasterAddOrUpdateDto.UserId = getUserId;

                var response = new ResponseModel();

                var getScrapMaster = await _scrapMasterService.ScrapMasterAddOrUpdate(scrapMasterAddOrUpdateDto);

                response.Data = getScrapMaster;

                if(scrapMasterAddOrUpdateDto.ScrapId == 0)
                {
                    response.Message = ApiMessages.CreateSuccess;
                }
                else if(scrapMasterAddOrUpdateDto.ScrapId > 0)
                {
                    response.Message = ApiMessages.UpdateSuccess;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "ScrapMasterAddOrUpdate");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpDelete("ScrapMasterDelete")]
        public async Task<IActionResult> ScrapMasterDelete(int ScrapId)
        {
           

            try
            {
                var response = new ResponseModel();

                var scrapMasterDelete = await _scrapMasterService.ScrapMasterDelete(ScrapId);

                response.Data = scrapMasterDelete;

                response.Message = ApiMessages.DeleteSuccess;

                return Ok(response);
            }

            catch (Exception ex)
            {
                SaveException(ex, "ScrapMasterDelete");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }

        }

        [HttpGet("GetScrapMasterSelection")]
        public async Task<IActionResult> GetScrapMasterSelection()
        {
            
            try
            {
                var response = new ResponseModel();

                var getScrapMasterSel = await _scrapMasterService.GetScrapMasterSelection();

                response.Data = getScrapMasterSel;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "GetScrapMasterSelection");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }

        }

        [HttpDelete("DeleteScrapMasterAttchment")]
        public async Task<IActionResult> DeleteScrapMasterAttchment(int ScrapAttachmentId)
        {

            try
            {
                var response = new ResponseModel();

                var deleteScrapMasterAttchment = await _scrapMasterService.DeleteScrapMasterAttchment(ScrapAttachmentId);

                response.Data = deleteScrapMasterAttchment;

                response.Message = ApiMessages.DeleteSuccess;

                return Ok(response);
            }

            catch (Exception ex)
            {
                SaveException(ex, "DeleteScrapMasterAttchment");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }

        }

        [HttpDelete("DeleteScrapDetails")]
        public async Task<IActionResult> DeleteScrapDetails(int ScrapDetailsId)
        {


            try
            {
                var response = new ResponseModel();

                var deleteScrapDetails = await _scrapMasterService.DeleteScrapDetails(ScrapDetailsId);

                response.Data = deleteScrapDetails;

                response.Message = ApiMessages.DeleteSuccess;

                return Ok(response);
            }

            catch (Exception ex)
            {
                SaveException(ex, "DeleteScrapDetails");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }

        }

        [HttpDelete("DeleteReUseScrapDetails")]
        public async Task<IActionResult> DeleteReUseScrapDetails(int ReUseScrapDetailsId)
        {


            try
            {
                var response = new ResponseModel();

                var deleteReUseScrapDetails = await _scrapMasterService.DeleteReUseScrapDetails(ReUseScrapDetailsId);

                response.Data = deleteReUseScrapDetails;

                response.Message = ApiMessages.DeleteSuccess;

                return Ok(response);
            }

            catch (Exception ex)
            {
                SaveException(ex, "DeleteReUseScrapDetails");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }

        }

        [HttpPost("AddScrapMasterAttchment")]
        public async Task<IActionResult> AddScrapMasterAttchment(int UserId, ScrapMasterAttachmentAdd scrapMasterAttachmentAdd)
        {

            try
            {
                var getUserId = GetUserId();

                var response = new ResponseModel();

                var addScrapMasterAttchment = await _scrapMasterService.AddScrapMasterAttchment(scrapMasterAttachmentAdd, getUserId);

                response.Data = addScrapMasterAttchment;

                response.Message = ApiMessages.CreateSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "AddScrapMasterAttchment");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpPost("AddScrapSerialAttchment")]
        public async Task<IActionResult> AddScrapSerialAttchment(int UserId, ScrapMasterDetailsAttachmentAdd scrapMasterDetailsAttachmentAdd)
        {

            try
            {
                var getUserId = GetUserId();

                var response = new ResponseModel();

                var addScrapMasterAttchment = await _scrapMasterService.AddScrapSerialAttchment(scrapMasterDetailsAttachmentAdd, getUserId);

                response.Data = addScrapMasterAttchment;

                response.Message = ApiMessages.CreateSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "AddScrapSerialAttchment");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpDelete("DeleteScrapSerialAttchment")]
        public async Task<IActionResult> DeleteScrapSerialAttchment(int ScrapDetailsAttachmentId)
        {

            try
            {
                var response = new ResponseModel();

                var deleteScrapMasterAttchment = await _scrapMasterService.DeleteScrapSerialAttchment(ScrapDetailsAttachmentId);

                response.Data = deleteScrapMasterAttchment;

                response.Message = ApiMessages.DeleteSuccess;

                return Ok(response);
            }

            catch (Exception ex)
            {
                SaveException(ex, "DeleteScrapSerialAttchment");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }

        }

        [HttpGet("GetSerialNumByScrapDetailsId")]
        public async Task<IActionResult> GetSerialNumByScrapDetailsId(int ScrapDetailsId)
        {

            try
            {
                var response = new ResponseModel();

                var getSerialNumList = await _scrapMasterService.GetSerialNumByScrapDetailsId(ScrapDetailsId);

                response.Data = getSerialNumList;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "GetSerialNumByScrapDetailsId");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }

        }

        [HttpGet("GetDivision")]
        public async Task<IActionResult> GetDivision()
        {
            try
            {
                var response = new ResponseModel();

                var getDivisionList = await _scrapMasterService.GetDivision();

                response.Data = getDivisionList;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch(Exception ex)
            {
                SaveException(ex, "GetDivision");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpGet("GetDepartment")]
        public async Task<IActionResult> GetDepartment()
        {
            try
            {
                var response = new ResponseModel();

                var getDepartmentList = await _scrapMasterService.GetDepartment();

                response.Data = getDepartmentList;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);

            }
            catch(Exception ex)
            {
                SaveException(ex, "GetDepartment");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpPost("UpdateApproveAskToAmend")]
        public async Task<IActionResult> UpdateApproveAskToAmend(int workflowId, ApprovalStatus type, string comment, int scrapId, bool? isSapReversal)
        {
            try
            {
                var userId = GetUserId();

                var response = new ResponseModel();

                var workflowAction = await _scrapMasterService.UpdateApproveAskToAmendv2(workflowId, userId, type, comment, scrapId, isSapReversal);

                response.Data = workflowAction;

                response.Message = ApiMessages.UpdateSuccess;

                return Ok(response);
            }
            catch (Exception ex) {
                SaveException(ex, "UpdateApproveAskToAmend");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpPost("PullBackRequest")]
        public async Task<IActionResult> PullBackRequest(int scrapId, string comments)
        {

            try
            {
                var userId = GetUserId();

                var response = new ResponseModel();

                var workflowAction = await _scrapMasterService.PullBackRequest(scrapId, userId, comments);

                response.Data = workflowAction;

                response.Message = ApiMessages.UpdateSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "PullBackRequest");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpGet("GetScrapWorkFlow")]
        public async Task<IActionResult> GetScrapWorkFlow(int scrapId)
        {
            

            try
            {
                var response = new ResponseModel();

                var workflowActionData = await _scrapMasterService.GetScrapWorkFlowData(scrapId);

                response.Data = workflowActionData;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "GetScrapWorkFlow");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpGet("GetCurrentApproverTask")]
        public async Task<IActionResult> GetCurrentApproverTask(int scrapId)
        {
            try
            {
                var userId = GetUserId();

                var response = new ResponseModel();

                var workflowActionData = await _scrapMasterService.GetCurrentApproverTask(scrapId, userId);

                response.Data = workflowActionData;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "GetCurrentApproverTask");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpGet("GetScrapHistroyData")]
        public IActionResult GetScrapHistroyData(int scrapId)
        {
           

            try
            {
                var response = new ResponseModel();

                var workflowActionData = _scrapMasterService.GetScrapHistroyData(scrapId);

                response.Data = workflowActionData;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "GetScrapHistroyData");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpGet("WorkflowPlQcNaSelection")]
        public IActionResult WorkflowPlQcNaSelection()
        {

            try
            {
                var response = new ResponseModel();

                var workflowActionData = _scrapMasterService.WorkflowPlQcNaSelection();

                response.Data = workflowActionData;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "WorkflowPlQcNaSelection");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpGet("GetAllEmployee")]
        public IActionResult GetAllEmployee()
        {
            try
            {
                var response = new ResponseModel();

                var empList = _scrapMasterService.GetAllEmployee().ToList();

                response.Data = empList;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "GetAllEmployee");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpPost("IgSaveOrSubmitAction")]
        public async Task<IActionResult> IgSaveOrSubmitAction(IgActionDto igAction)
        {

            try
            {
                var userId = GetUserId();
                igAction.UserId = userId;

                var response = new ResponseModel();

                var workflowAction = await _scrapMasterService.IgSaveOrSubmitAction(igAction);

                response.Data = workflowAction;

                response.Message = ApiMessages.UpdateSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "IgSaveOrSubmitAction");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpPost("InsertDelegate")]
        public async Task<IActionResult> InsertDelegate(ScrapDelegateUser delegateUser)
        {

            try
            {
                var userId = GetUserId();
                delegateUser.UserId = userId;

                var response = new ResponseModel();

                var workflowAction = await _scrapMasterService.InsertDelegate(delegateUser);

                response.Data = workflowAction;

                response.Message = ApiMessages.UpdateSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "InsertDelegate");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }
        
        [HttpGet("GetQcMembers")]
        public IActionResult GetQcMembers()
        {
            try
            {
                var response = new ResponseModel();

                var qcList = _scrapMasterService.GetQcMembers();

                response.Data = qcList;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "GetQcMembers");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpGet("ExportToExcelWithDateRange")]
        public async Task<IActionResult> ExportToExcelWithDateRange(DateTime fromDate, DateTime toDate, int employeeId, int type)
        {

            try
            {
                var userId = GetUserId();

                var response = new ResponseModel();

                var action = await _scrapMasterService.ExportToExcelWithDateRange(fromDate, toDate, userId, type);

                response.Data = action;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "ExportToExcelWithDateRange");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpGet("ExportToExcelSingle")]
        public async Task<IActionResult> ExportToExcelSingle(int scrapId)
        {
            try
            {
                var response = new ResponseModel();

                var action = await _scrapMasterService.ExportToExcelSingle(scrapId);

                response.Data = action;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "ExportToExcelSingle");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpGet("ExportToPdf")]
        public async Task<IActionResult> ExportToPdf(int scrapId)
        {
            try
            {
                var response = new ResponseModel();

                var action = await _scrapMasterService.ExportToPdf_V2(scrapId);

                response.Data = action;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "ExportToPdf");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpPost("GenerateRingi")]
        public async Task<IActionResult> GenerateRingi(GenerateRingiAdd generateRingiAdd)
        {

            try
            {
                var userId = GetUserId();
                var departmentId = GetDepartmentId();
                generateRingiAdd.UserId = userId;
                generateRingiAdd.DepartmentId = departmentId;

                var response = new ResponseModel();

                var ringiAction = await _scrapMasterService.GenerateRingi(generateRingiAdd);

                response.Data = ringiAction;

                response.Message = ApiMessages.CreateSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "GenerateRingi");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }
       
        [HttpGet("ExportExcelSerialSample")]
        public async Task<IActionResult> ExportExcelSerialSample()
        {
            try
            {
                var response = new ResponseModel();

                var action = await _scrapMasterService.ExportExcelSerialSample();

                response.Data = action;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "ExportExcelSerialSample");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpGet("DownloadSerialNumbers")]
        public async Task<IActionResult> DownloadSerialNumbers(int scrapDetailsId)
        {
            try
            {
                var response = new ResponseModel();

                var action = await _scrapMasterService.DownloadSerialNumbers(scrapDetailsId);

                response.Data = action;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "DownloadSerialNumbers");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpPost("ExportToExcelOnScrapSelection")]
        public async Task<IActionResult> ExportToExcelOnScrapSelection(GenerateScrapExcelAdd generateScrapExcelAdd)
        {
            try
            {
                var response = new ResponseModel();

                var action = await _scrapMasterService.ExportToExcelOnScrapSelection(generateScrapExcelAdd);

                response.Data = action;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);

            }
            catch(Exception ex)
            {
                SaveException(ex, "ExportToExcelOnScrapSelection");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }


        [HttpGet("AutocompleteMaterial")]
        public async Task<IActionResult> AutocompleteMaterial(string? materialCode, string? materialDescription, int? plantCodeId)
        {
            try
            {
                var response = new ResponseModel();

                var action = await _scrapMasterService.AutocompleteMaterial(materialCode, materialDescription, plantCodeId);

                response.Data = action;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "AutocompleteMaterial");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }

        [HttpPost("ScrapDataChangeTrigger")]
        public async Task<IActionResult> ScrapDataChangeTrigger(ScrapDataChangeTriggerReqDto scrapDataChangeTriggerReqDto)
        {
            try
            {
                var response = new ResponseModel();

                var action = await _scrapMasterService.ScrapDataChangeTrigger(scrapDataChangeTriggerReqDto);

                response.Data = action;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "ScrapDataChangeTrigger");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }
        
        [HttpGet("GetInReviewCountAsync")]
        public async Task<IActionResult> GetInReviewCountAsync()
        {
            try
            {
                var userId = GetUserId();

                var response = new ResponseModel();

                var action = await _scrapMasterService.GetInReviewCountAsync(userId);

                response.Data = action;

                response.Message = ApiMessages.FetchSuccess;

                return Ok(response);
            }
            catch (Exception ex)
            {
                SaveException(ex, "GetInReviewCountAsync");
                return BadRequest(ResponseModel.ErrorResponse(ex.Message));
            }
        }


        private int GetUserId()
        {
            if (int.TryParse(User.Identity.Name, out int userId))
            {
                return userId;
            }
            else
            {
                throw new Exception("Invalid User ID format.");
            }
        }

        private int GetDepartmentId()
        {
            var departmentClaim = User.FindFirst("DepartmentId")?.Value;

            if (int.TryParse(departmentClaim, out int departmentId))
            {
                return departmentId;
            }

            throw new Exception("Invalid Department ID format or missing claim.");
        }

        private void SaveException(Exception ex, string methodName)
        {
            int userId = 0;

            try
            {
                userId = GetUserId();
            }
            catch (Exception parseEx)
            {
                // Log the parsing exception separately
                _exceptionService.CallException(parseEx, "GetUserId", userId);

                // Optionally, set userId to a default value (e.g., system user)
                userId = -1; // Use -1 or another identifier for unknown users
            }

            _exceptionService.CallException(ex, methodName, userId);
        }

    }
}
