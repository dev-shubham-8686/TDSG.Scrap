using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.Model;
using TDSGScrapManagement.Model.Common;
using Microsoft.EntityFrameworkCore;
using TDSGScrapManagement.Model.Models;
using TDSGScrapManagement.Data.IRepositories;
using DocumentFormat.OpenXml.Wordprocessing;
using Azure.Core;

namespace TDSGScrapManagement.Data.Repositories
{
    public class NotificationHelperRepository : INotificationHelperRepository
    {
        #region Properties
        private readonly TDSGScrapManagementDbContext _context;
        private readonly string _connectionString;
        private readonly IConfiguration _configuration;
        private readonly IExceptionRepository _exceptionRepository;
        #endregion

        #region Constructor
        public NotificationHelperRepository(TDSGScrapManagementDbContext context, IConfiguration configuration, IExceptionRepository exceptionRepository)
        {
            _context = context;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _configuration = configuration;
            _exceptionRepository = exceptionRepository;
        }
        #endregion

        private bool SendEmailNotification(List<string> toAddressIds, List<string> ccAddress, StringBuilder emailBody, string emailSubject)
        {
            bool emailSent = false;
            string? smtpUserName = _configuration["SMTPUserName"];
            string? smtpPassword = _configuration["SMTPPassword"];

            try
            {
                if (toAddressIds?.Count > 0 && emailBody?.Length > 0)
                {
                    string? IsDevelopmentStage = _configuration["IsDevelopmentStage"]?.ToUpper();
                    if (IsDevelopmentStage == "NO")
                    {
                        List<string> ccAddressIds = new List<string>();

                        if (ccAddress?.Count > 0)
                        {
                            foreach (var ccAddressObj in ccAddress)
                            {
                                ccAddressIds.Add(ccAddressObj);
                            }
                        }
                        emailSent = SendEmailBySharePoint(toAddressIds, ccAddressIds, emailSubject, emailBody);
                        return emailSent;
                    }
                    else
                    {
                        string? emailFromAddress = _configuration["MailSettings:From"];
                        string? host = _configuration["MailSettings:Host"];

                        using (MailMessage mailMessage = new MailMessage())
                        {
                            mailMessage.From = new MailAddress(emailFromAddress);
                            if (toAddressIds?.Count > 0)
                            {
                                foreach (var toAddress in toAddressIds)
                                {
                                    mailMessage.To.Add(toAddress);
                                }
                            }
                            mailMessage.Subject = emailSubject;
                            mailMessage.Body = emailBody?.ToString();
                            mailMessage.IsBodyHtml = true;

                            if (ccAddress?.Count > 0)
                            {
                                foreach (var ccAddressObj in ccAddress)
                                {
                                    mailMessage.CC.Add(ccAddressObj);
                                }
                            }

                            using (SmtpClient smtpClient = new SmtpClient(host))
                            {
                                smtpClient.Send(mailMessage);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "SendEmailNotification");
                return false;
            }

            return emailSent;
        }

        private bool SendEmailBySharePoint(List<string> toAddress, List<string> ccAddress, string subject, StringBuilder body)
        {
            bool emailSent = false;
            try
            {
                string IsMailSendBySMTPSP = _configuration["IsMailSendBySMTPSP"].ToUpper();
                if (IsMailSendBySMTPSP == "YES")
                {
                    string smtpUserName = _configuration["SMTPUserName"];
                    string smtpPassword = _configuration["SMTPPassword"];

                    using (MailMessage mm = new MailMessage())
                    {
                        mm.Subject = subject;
                        mm.Body = body.ToString();
                        mm.From = new MailAddress(smtpUserName, _configuration["SmtpSettings:From"]);

                        if (toAddress?.Count > 0)
                        {
                            foreach (var toId in toAddress)
                            {
                                mm.To.Add(toId);
                            }
                        }

                        if (ccAddress?.Count > 0)
                        {
                            foreach (var ccId in ccAddress)
                            {
                                // Ensure ccId is not null or empty before adding
                                if (!string.IsNullOrEmpty(ccId))
                                {
                                    mm.CC.Add(ccId);
                                }
                            }
                        }

                        mm.IsBodyHtml = true;

                        using (SmtpClient smtp = new SmtpClient(_configuration["MailSettings:Host"]))
                        {
                            smtp.EnableSsl = Convert.ToBoolean(_configuration["MailSettings:EnableSsl"]);
                            smtp.UseDefaultCredentials = false;
                            smtp.Credentials = new NetworkCredential(smtpUserName, smtpPassword);
                            smtp.Port = Convert.ToInt32(_configuration["MailSettings:Port"]);
                            smtp.Send(mm);
                            emailSent = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "SendEmailBySharePoint");
                return false;
            }

            return emailSent;
        }

        public async Task<bool> SendScrapEmail(int requestId, EmailNotificationAction emailNotification, string comment = null, int nextApproverTaskId = 0, int reOpenDeleateUserId = 0)
        {
            bool emailSent = false;

            try
            {
                StringBuilder emailBody = new StringBuilder();

                string? templateDirectory = _configuration["TemplateSettings:Normal_Mail"];

                List<string?> emailToAddressList = new List<string?>();

                List<string?> emailCCAddressList = new List<string?>();

                bool isApprovedtask = false;
                bool isInReviewTask = false;
                bool isIsAmendTask = false;
                bool approvelink = false;
                bool userEditLinkFromEmail = false;
                bool isAutoApprovedtask = false;

                bool isRequestorinToEmail = false;
                bool isRequestorinCCEmail = false;

                bool allPersonInCc = false;
                bool isIGTeaminToEmail = false;

                string? requesterUserName = null;
                string? requesterUserEmail = null;

                string? emailSubject = null;
                string? templateFile = null;
                string? templateFilePath = null;
                string? adminEmailNotification = _configuration["AdminEmailNotification"];
                string? documentLink = _configuration["SPSiteUrl"] + _configuration["SCRAPURL"];

                string? reqName = null;
                string? reqDiv = null;
                string? reqDept = null;

                if (requestId > 0)
                {
                    var _getScrap = await _context.ScrapMaster.FindAsync(requestId);

                    if (_getScrap == null)
                    {
                        return false;
                    }

                    var _userDetails = await _context.AllEmployeeViews.Where(c => c.EmployeeID == _getScrap.CreatedBy).SingleOrDefaultAsync();

                    if (_userDetails != null)
                    {
                        requesterUserName = _userDetails.EmployeeName;
                        requesterUserEmail = _userDetails.Email;
                        reqName = _userDetails.EmployeeName;
                        reqDiv = _userDetails.Division;
                        reqDept = _userDetails.Department;
                    }

                    var _approverData = await _context.GetScrapWorkFlowData(requestId);

                    switch (emailNotification)
                    {
                        case EmailNotificationAction.Submitted:
                            templateFile = "Scrap_Submitted.html";
                            emailSubject = string.Format("[Action taken!] SCRAP_{0} has been Submitted", _getScrap.ScrapTicketNo);
                            isInReviewTask = true;
                            isRequestorinCCEmail = true;
                            break;

                        case EmailNotificationAction.ReSubmitted:
                            templateFile = "Scrap_ReSubmitted.html";
                            emailSubject = string.Format("[Action required!] SCRAP_{0} has been Resubmitted for Approval", _getScrap.ScrapTicketNo);
                            isInReviewTask = true;
                            approvelink = true;
                            isRequestorinCCEmail = true;
                            break;

                        case EmailNotificationAction.Approved:
                            templateFile = "Scrap_Approved.html";
                            emailSubject = string.Format("[Action required!] SCRAP_{0} has been Submitted for Approval", _getScrap.ScrapTicketNo);
                            isInReviewTask = true;
                            isApprovedtask = true;
                            approvelink = true;
                            isRequestorinCCEmail = true;
                            break;

                        case EmailNotificationAction.AutoApproved:
                            templateFile = "Scrap_AutoApprove.html";
                            emailSubject = string.Format("[Action required!] SCRAP_{0} has been Auto Approved", _getScrap.ScrapTicketNo);
                            isAutoApprovedtask = true;
                            approvelink = true;
                            isRequestorinCCEmail = true;
                            break;

                        case EmailNotificationAction.ApproveInformed:
                            templateFile = "Scrap_ApprovedInfo.html";
                            emailSubject = string.Format("[Action taken!] SCRAP_{0} has been Approved", _getScrap.ScrapTicketNo);
                            isRequestorinToEmail = true;
                            break;

                        case EmailNotificationAction.Amended:
                            templateFile = "Scrap_AskForAmendment.html";
                            emailSubject = string.Format("[Action taken!] SCRAP_{0} has been Asked for Amendment", _getScrap.ScrapTicketNo);
                            isRequestorinToEmail = true;
                            userEditLinkFromEmail = true;
                            approvelink = true;
                            break;

                        case EmailNotificationAction.PullBack:
                            templateFile = "Scrap_PullBack.html";
                            emailSubject = string.Format("[Action taken!] SCRAP_{0} has been Pull Backed", _getScrap.ScrapTicketNo);
                            isApprovedtask = true;
                            isInReviewTask = true;
                            isRequestorinCCEmail = true;
                            break;

                        case EmailNotificationAction.Completed:
                            templateFile = "Scrap_Completed.html";
                            emailSubject = string.Format("[Action taken!]  SCRAP_{0} has been Completed", _getScrap.ScrapTicketNo);
                            isRequestorinToEmail = true;
                            isIGTeaminToEmail = true;
                            break;

                        case EmailNotificationAction.Rejected:
                            templateFile = "Scrap_Rejected.html";
                            emailSubject = string.Format("[Action taken!]  SCRAP_{0} has been Rejected", _getScrap.ScrapTicketNo);
                            isRequestorinToEmail = true;
                            allPersonInCc = true;
                            break;
                        case EmailNotificationAction.SerialNumberValidated:
                            templateFile = "Scrap_SerialNumberValidated.html";
                            emailSubject = string.Format("[Action required!]  for SCRAP_{0} Serial Numbers are Verified !", _getScrap.ScrapTicketNo);
                            isRequestorinToEmail = true;
                            userEditLinkFromEmail = true;
                            approvelink = true;
                            break;

                        default:
                            break;
                    }


                    if (isRequestorinToEmail)
                    {
                        emailToAddressList.Add(requesterUserEmail);
                        emailCCAddressList.Remove(requesterUserEmail);
                    }

                    if (isRequestorinCCEmail)
                    {
                        emailCCAddressList.Add(requesterUserEmail);
                    }

                    if (isInReviewTask)
                    {
                        if (nextApproverTaskId > 0)
                        {
                            foreach (var item in _approverData)
                            {
                                if (item.Status == ApprovalTaskStatus.InReview.ToString() && item.WorkflowId == nextApproverTaskId)
                                {
                                    if (!string.IsNullOrEmpty(item.email))
                                    {
                                        emailToAddressList.Add(item.email);
                                    }
                                    else
                                    {
                                        if (item.SequenceNo == 4)
                                        {
                                            if (string.IsNullOrEmpty(item.email))
                                            {
                                                var getIgTeam = await _context.IgMemberMasterViews.Where(c => c.IsActive == true).ToListAsync();

                                                if (getIgTeam != null && getIgTeam.Count > 0)
                                                {

                                                    foreach (var ig in getIgTeam)
                                                    {
                                                        if (!string.IsNullOrEmpty(ig.Email))
                                                        {
                                                            emailToAddressList.Add(ig.Email);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in _approverData)
                            {
                                if (item.Status == ApprovalTaskStatus.InReview.ToString())
                                {
                                    if (!string.IsNullOrEmpty(item.email))
                                    {
                                        emailToAddressList.Add(item.email);
                                    }
                                    else
                                    {
                                        if (item.SequenceNo == 4)
                                        {
                                            if (string.IsNullOrEmpty(item.email))
                                            {
                                                var getIgTeam = await _context.IgMemberMasterViews.Where(c => c.IsActive == true).ToListAsync();

                                                if (getIgTeam != null && getIgTeam.Count > 0)
                                                {

                                                    foreach (var ig in getIgTeam)
                                                    {
                                                        if (!string.IsNullOrEmpty(ig.Email))
                                                        {
                                                            emailToAddressList.Add(ig.Email);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (isApprovedtask)
                    {
                        if (nextApproverTaskId > 0)
                        {
                            foreach (var item in _approverData)
                            {
                                if (item.Status == ApprovalTaskStatus.Approved.ToString() && item.WorkflowId == nextApproverTaskId)
                                {
                                    if (!string.IsNullOrEmpty(item.email))
                                    {
                                        emailToAddressList.Add(item.email);
                                    }
                                    else
                                    {
                                        if (item.SequenceNo == 4)
                                        {
                                            if (string.IsNullOrEmpty(item.email))
                                            {
                                                var getIgTeam = await _context.IgMemberMasterViews.Where(c => c.IsActive == true).ToListAsync();

                                                if (getIgTeam != null && getIgTeam.Count > 0)
                                                {

                                                    foreach (var ig in getIgTeam)
                                                    {
                                                        if (!string.IsNullOrEmpty(ig.Email))
                                                        {
                                                            emailToAddressList.Add(ig.Email);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in _approverData)
                            {
                                if (item.Status == ApprovalTaskStatus.Approved.ToString())
                                {
                                    if (!string.IsNullOrEmpty(item.email))
                                    {
                                        emailToAddressList.Add(item.email);
                                    }
                                    else
                                    {
                                        if (item.SequenceNo == 4)
                                        {
                                            if (string.IsNullOrEmpty(item.email))
                                            {
                                                var getIgTeam = await _context.IgMemberMasterViews.Where(c => c.IsActive == true).ToListAsync();

                                                if (getIgTeam != null && getIgTeam.Count > 0)
                                                {

                                                    foreach (var ig in getIgTeam)
                                                    {
                                                        if (!string.IsNullOrEmpty(ig.Email))
                                                        {
                                                            emailToAddressList.Add(ig.Email);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (isAutoApprovedtask)
                    {
                        if (nextApproverTaskId > 0)
                        {
                            foreach (var item in _approverData)
                            {
                                if (item.Status == ApprovalTaskStatus.AutoApproved.ToString() && item.WorkflowId == nextApproverTaskId)
                                {
                                    if (!string.IsNullOrEmpty(item.email))
                                    {
                                        emailToAddressList.Add(item.email);
                                    }

                                }
                            }
                        }
                        else
                        {
                            foreach (var item in _approverData)
                            {
                                if (item.Status == ApprovalTaskStatus.AutoApproved.ToString())
                                {
                                    if (!string.IsNullOrEmpty(item.email))
                                    {
                                        emailToAddressList.Add(item.email);
                                    }
                                }
                            }
                        }
                    }

                    if (isIsAmendTask)
                    {
                        if (nextApproverTaskId > 0)
                        {
                            foreach (var item in _approverData)
                            {
                                if (item.Status == ApprovalTaskStatus.UnderAmendment.ToString() && item.WorkflowId == nextApproverTaskId)
                                {
                                    if (!string.IsNullOrEmpty(item.email))
                                    {
                                        emailToAddressList.Add(item.email);
                                    }
                                }
                            }
                        }
                    }

                    if (allPersonInCc)
                    {
                        foreach (var item in _approverData)
                        {

                            if (item.Status == ApprovalTaskStatus.Approved.ToString())
                            {
                                if (!string.IsNullOrEmpty(item.email))
                                {
                                    emailToAddressList.Add(item.email);
                                }
                            }
                        }
                    }

                    if (isIGTeaminToEmail)
                    {
                        var getIgTeam = await _context.IgMemberMasterViews.Where(c => c.IsActive == true).ToListAsync();
                        if (getIgTeam != null && getIgTeam.Count > 0)
                        {
                            foreach (var ig in getIgTeam)
                            {
                                if (!string.IsNullOrEmpty(ig.Email))
                                {
                                    emailToAddressList.Add(ig.Email);
                                }
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(templateFile))
                    {
                        string baseDirectory = AppContext.BaseDirectory;

                        string docLink = documentLink + "form/view/" + requestId;

                        templateFilePath = Path.Combine(baseDirectory, templateDirectory, templateFile);

                        if (!string.IsNullOrEmpty(templateFilePath))
                        {
                            emailBody.Append(File.ReadAllText(templateFilePath));
                        }


                        if (emailBody?.Length > 0)
                        {
                            if (userEditLinkFromEmail == true && approvelink == true)
                            {
                                docLink = documentLink + "form/edit/" + requestId;
                            }
                            else if (approvelink)
                            {

                                docLink = documentLink.Replace("#", "?action=approval#") + "form/view/" + requestId;
                            }
                            else
                            {
                                docLink = documentLink + "form/view/" + requestId;
                            }


                            emailBody = emailBody.Replace("#Requestor#", requesterUserName);
                            emailBody = emailBody.Replace("#RequestorName#", reqName);
                            emailBody = emailBody.Replace("#RequestorDiv#", reqDiv);
                            emailBody = emailBody.Replace("#RequestorDept#", reqDept);
                            emailBody = emailBody.Replace("#RequestNumber#", _getScrap.ScrapTicketNo);
                            emailBody = emailBody.Replace("#Comment#", comment);
                            emailBody = emailBody.Replace("#ScrapLink#", docLink);
                            emailBody = emailBody.Replace("#AdminEmailID#", adminEmailNotification);


                            emailSent = SendEmailNotification(emailToAddressList.Distinct().ToList(), emailCCAddressList.Distinct().ToList(), emailBody, emailSubject);

                            var requestData = new EmailLogMaster()
                            {
                                FormId = requestId,
                                EmailBody = emailBody.ToString(),
                                EmailCC = string.Join(",", emailCCAddressList.Distinct().ToList()),
                                EmailTo = string.Join(",", emailToAddressList.Distinct().ToList()),
                                EmailSubject = emailSubject.ToString(),
                                EmailSentTime = DateTime.Now,
                                IsDeleted = false,
                                IsEmailSent = emailSent
                            };

                            _context.EmailLogMasters.Add(requestData);
                            await _context.SaveChangesAsync();
                        }
                    }
                }

            }
            catch (Exception ex)
            {

                CallException(ex, "SendScrapEmail");
                return false;
            }
            emailSent = true;
            return emailSent;
        }

        public async Task<bool> SendDelegateEmail(int formId, EmailNotificationAction emailNotificationAction, int? userId, int delegateId, int? assignedToUserId, string reportNo, string formType, string comment, int requestId)
        {
            bool emailSent = false;
            try
            {
                string? templateDirectory = _configuration["TemplateSettings:Normal_Mail"];
                string? adminEmailNotification = _configuration["AdminEmailNotification"];

                List<string> emailToAddressList = new List<string>();
                List<string> emailCCAddressList = new List<string>();

                StringBuilder emailBody = new StringBuilder();

                string? templateFile = null, templateFilePath = null;

                string emailSubject = $"[{formType} Delegate Information!] " + reportNo;

                string? baseUrl = _configuration["SPSiteUrl"];
                string? documentationLink = null;

                // Mapping formType to the appropriate URL
                if (formType == FormType.ScrapManagement.ToString())
                {
                    documentationLink = baseUrl + _configuration["SCRAPURL"];
                }

                if (formId > 0)
                {
                    var _employeeRequestUser = await _context.AllEmployeeViews.Where(x => x.EmployeeID == userId).FirstOrDefaultAsync();
                    var _delegateUser = await _context.AllEmployeeViews.Where(x => x.EmployeeID == delegateId).FirstOrDefaultAsync();
                    var _approverUser = await _context.AllEmployeeViews.Where(x => x.EmployeeID == assignedToUserId).FirstOrDefaultAsync();

                    templateFile = "EmailTemplate_Delegate.html";

                    if (!string.IsNullOrEmpty(templateFile))
                    {
                        string baseDirectory = AppContext.BaseDirectory;

                        templateFilePath = Path.Combine(baseDirectory, templateDirectory, templateFile);

                        if (!string.IsNullOrEmpty(templateFilePath))
                        {
                            emailBody.Append(System.IO.File.ReadAllText(templateFilePath));
                        }

                        if (emailBody?.Length > 0)
                        {
                            string docLink = "";

                            if (formType == FormType.ScrapManagement.ToString())
                            {
                                docLink = documentationLink.Replace("#", "?action=approval#") + "form/view/" + requestId;
                            }

                            emailBody = emailBody.Replace("#ControlNo#", reportNo);
                            emailBody = emailBody.Replace("#Comment#", comment);
                            emailBody = emailBody.Replace("#ApprovedBy#", _approverUser.EmployeeName);
                            emailBody = emailBody.Replace("#AdminUserName#", _employeeRequestUser.EmployeeName);
                            emailBody = emailBody.Replace("#AdminEmailID#", adminEmailNotification);
                            emailBody = emailBody.Replace("#FormName#", formType);
                            emailBody = emailBody.Replace("#DocumentationLink#", docLink);

                            emailToAddressList.Add(_delegateUser.Email);
                            emailCCAddressList.Add(_employeeRequestUser.Email);
                            emailCCAddressList.Add(_approverUser.Email);

                            emailSent = SendEmailNotification(emailToAddressList.Distinct().ToList(), emailCCAddressList.Distinct().ToList(), emailBody, emailSubject);
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                CallException(ex, "SendDelegateEmail");
                return false;
            }
            emailSent = true;
            return emailSent;
        }

        public async Task<bool> SendRingiEmail(EmailNotificationAction emailNotification, string? ringiNo = null, List<string>? scrapSelections = null, int? actionTakenUserId = null)
        {
            bool emailSent = false;

            try
            {

                StringBuilder emailBody = new StringBuilder();

                string? templateDirectory = _configuration["TemplateSettings:Normal_Mail"];

                List<string?> emailToAddressList = new List<string?>();

                List<string?> emailCCAddressList = new List<string?>();

                string? emailSubject = null;
                string? templateFile = null;
                string? templateFilePath = null;
                string? adminEmailNotification = _configuration["AdminEmailNotification"];
                string? documentLink = _configuration["SPSiteUrl"] + _configuration["SCRAPURL"];


                bool isRingiMail = true;

                switch (emailNotification)
                {
                    case EmailNotificationAction.RingiGenerate:
                        templateFile = "Scrap_RingiGenerate.html";
                        emailSubject = string.Format("[Action Taken!] RINGI_{0} Generated for Selected Scrap Tickets", ringiNo);
                        isRingiMail = true;
                        break;

                    default:
                        break;
                }

                var getIgTeam = await _context.IgMemberMasterViews.Where(c => c.IsActive == true).ToListAsync();

                if (getIgTeam != null && getIgTeam.Count > 0)
                {

                    foreach (var ig in getIgTeam)
                    {
                        if (!string.IsNullOrEmpty(ig.Email))
                        {
                            emailToAddressList.Add(ig.Email);
                        }
                    }
                }

                if (!string.IsNullOrEmpty(templateFile))
                {
                    string baseDirectory = AppContext.BaseDirectory;


                    templateFilePath = Path.Combine(baseDirectory, templateDirectory, templateFile);

                    if (!string.IsNullOrEmpty(templateFilePath))
                    {
                        emailBody.Append(File.ReadAllText(templateFilePath));
                    }

                    if (isRingiMail)
                    {
                        if (scrapSelections != null && scrapSelections.Count > 0 && actionTakenUserId > 0)
                        {

                            string tblStr = "";

                            string ringiRequestorName = await _context.AllEmployeeViews.Where(c => c.EmployeeID == actionTakenUserId).Select(c => c.EmployeeName).FirstOrDefaultAsync() ?? "";

                            foreach (var scrapSelection in scrapSelections)
                            {
                                tblStr += $"<tr><td class=\"tableFormat\">{scrapSelection}</td></tr>";
                            }

                            emailBody = emailBody.Replace("#RingiRequestorName#", ringiRequestorName);
                            emailBody = emailBody.Replace("#RingiNo#", ringiNo);
                            emailBody = emailBody.Replace("#RingiCount#", (scrapSelections.Count() + 1).ToString());
                            emailBody = emailBody.Replace("<!-- #ScrapSection# -->", tblStr);

                            emailSent = SendEmailNotification(emailToAddressList.Distinct().ToList(), emailCCAddressList.Distinct().ToList(), emailBody, emailSubject);

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                CallException(ex, "SendRingiEmail");
                return false;
            }

            emailSent = true;
            return emailSent;
        }

        #region Call Exception

        private void CallException(Exception ex, string methodName, int userId = 0)
        {
            _exceptionRepository.CallException(ex, methodName, userId);
        }

        private void CallException(string message)
        {
            throw new Exception(message);
        }

        #endregion
    }
}
