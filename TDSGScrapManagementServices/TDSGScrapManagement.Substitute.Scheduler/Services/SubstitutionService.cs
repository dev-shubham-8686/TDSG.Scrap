using Azure.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TDSGScrapManagement.Substitute.Scheduler.Models;

namespace TDSGScrapManagement.Substitute.Scheduler.Services
{
    public class SubstitutionService
    {
        private readonly IConfiguration _configuration;
        private readonly TDSGScrapManagementDbContext _context;
        private readonly NotificationHelper _notificationHelper;

        public SubstitutionService(IConfiguration configuration, TDSGScrapManagementDbContext context, NotificationHelper notificationHelper)
        {
            _configuration = configuration;
            _context = context;
            _notificationHelper = notificationHelper;
        }

        public async Task SubstitutionCheckAsync()
        {
            try
            {
                string? adminEmail = _configuration["AdminEmailNotification"];

                DateTime dateToCompare = DateTime.Now.AddDays(-1);
                var substitutes = await _context.SubstituteViews
                    .Where(r => r.DateTo == DateOnly.FromDateTime(dateToCompare) && r.FormName == "ScrapManagement")
                    .ToListAsync();

                if (!substitutes.Any())
                {
                    Log.Information("No Records Found for Substitution");
                    return;
                }

                foreach (var item in substitutes)
                {
                    DateTime? fromDate = item.DateFrom?.ToDateTime(TimeOnly.MinValue);
                    DateTime? toDate = item.DateTo?.ToDateTime(TimeOnly.MinValue);

                    var approverTasks = await _context.WorkflowMasters
                        .Where(x =>
                            ((fromDate.HasValue && toDate.HasValue && x.CreatedAt >= fromDate.Value && x.CreatedAt <= toDate.Value) ||
                            (x.UpdatedAt.HasValue && fromDate.HasValue && toDate.HasValue && x.UpdatedAt.Value >= fromDate.Value && x.UpdatedAt.Value <= toDate.Value))
                        && ((x.Status == "InReview" || x.Status == "Pending")
                        && x.AssignedToUserId == item.SubstituteUserID
                        && x.IsSubstitute == true))
                        .ToListAsync();

                    if (!approverTasks.Any())
                    {
                        Log.Information($"No ApproverTask Records Found for  SubstituteUserId: {item.SubstituteUserID}");
                        continue;
                    }

                    List<string> emailAddresses = new();
                    List<SubstituteRecord> substitutionRecords = new();
                    int formId = 0;

                    var employees = await _context.AllEmployeeViews.ToListAsync();

                    if (item.EmployeedID > 0)
                    {
                        var originalUser = employees.FirstOrDefault(x => x.EmployeeID == item.EmployeedID);
                        if (originalUser != null)
                        {
                            emailAddresses.Add(originalUser.Email ?? "");
                        }
                    }

                    foreach (var approverTask in approverTasks)
                    {
                        var scrapScheduleDetails = await _context.ScrapMasters.FirstOrDefaultAsync(x => x.ScrapId == approverTask.FormId
                        && (x.IsDeleted == null || x.IsDeleted == false));
                        if (scrapScheduleDetails == null)
                        {
                            continue;
                        }
                        else
                        {
                            formId = approverTask.FormId ?? 0;
                            approverTask.AssignedToUserId = item.EmployeedID ?? 0;
                            approverTask.UpdatedAt = DateTime.Now;
                            await _context.SaveChangesAsync();

                            bool approvelink = true;
                            string documentationLink = $"{_configuration["SPSiteUrl"]}{_configuration["SCRAPURL"]}";
                            string docLink = documentationLink + "form/view/" + scrapScheduleDetails.ScrapId;

                            if (approvelink)
                            {
                                docLink = documentationLink.Replace("#", "?action=approval#") + "form/view/" + scrapScheduleDetails.ScrapId;
                            }

                            substitutionRecords.Add(new SubstituteRecord
                            {
                                ScrapTicketNo = scrapScheduleDetails.ScrapTicketNo ?? "",
                                RequestDate = scrapScheduleDetails.CreatedAt?.ToString("dd-MM-yyyy") ?? "",
                                RequestedBy = employees.FirstOrDefault(x => x.EmployeeID == scrapScheduleDetails.CreatedBy)?.EmployeeName ?? "",
                                Link = docLink
                            });
                        }
                    }

                    string emailBodyTemplate = LoadEmailTemplate("Scrap_Substitution.html");
                    StringBuilder emailBody = new(emailBodyTemplate);
                    emailBody = emailBody.Replace("#table#", GenerateHtmlTable(substitutionRecords));
                    emailBody = emailBody.Replace("#AdminEmailID#", adminEmail);
                    string emailSubject = "Substitute Request Assign to Original";

                    if (substitutionRecords.Any())
                    {
                        Log.Information($"Total Substitution Records: {substitutionRecords.Count}");
                        Log.Information($"Substitution Records: {JsonSerializer.Serialize(substitutionRecords)}");

                        bool emailSent = await _notificationHelper.SendEmailNotification(emailAddresses, new List<string>(), emailBody, emailSubject);
                        var newEmailLog = new EmailLogMaster()
                        {
                            FormId = formId,
                            EmailBody = emailBody.ToString(),
                            EmailCC = "",
                            EmailTo = string.Join(",", emailAddresses.Distinct().ToList()),
                            EmailSubject = emailSubject,
                            EmailSentTime = DateTime.Now,
                            IsDeleted = false,
                            IsEmailSent = emailSent,
                        };

                        await _context.EmailLogMasters.AddAsync(newEmailLog);
                        await _context.SaveChangesAsync();

                        Log.Information($"Email Sent: {emailSent}");
                    }
                    else
                    {
                        Log.Information("Email Not Sent because Count is 0");
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message + ex?.StackTrace + ex?.InnerException + " SubstitutionCheckAsync");
                CallException(ex,"SubstitutionCheckAsync");
            }
        }

        private string LoadEmailTemplate(string templateFileName)
        {
            string baseDirectory = AppContext.BaseDirectory;
            string templateDirectory = _configuration["TemplateSettings:Normal_Mail"];
            string templateFilePath = Path.Combine(baseDirectory, templateDirectory, templateFileName);

            return File.Exists(templateFilePath) ? File.ReadAllText(templateFilePath) : string.Empty;
        }

        private string GenerateHtmlTable(List<SubstituteRecord> records)
        {
            StringBuilder sb = new();
            sb.Append("<table border='1' cellspacing='0' cellpadding='5' style='border-collapse: collapse;'>");
            sb.Append("<tr><th>Scrap Request Number</th><th>Request Date</th><th>Requested By</th><th>Link</th></tr>");

            foreach (var record in records)
            {
                sb.Append("<tr>");
                sb.Append($"<td>{record.ScrapTicketNo}</td>");
                sb.Append($"<td>{record.RequestDate}</td>");
                sb.Append($"<td>{record.RequestedBy}</td>");
                sb.Append($"<td><a href='{record.Link}'>Link</a></td>");
                sb.Append("</tr>");
            }

            sb.Append("</table>");
            return sb.ToString();
        }

        public void CallException(Exception ex, string methodName, int userId = 0)
        {
            string? StackTrace = "";
            string message = "";

            message = ex.Message + " Inner Exception: = " + ex.InnerException?.Message;
            StackTrace = ex.StackTrace + " Inner Exception Trace: = " + ex.InnerException?.StackTrace ?? null;
            StackTrace += " || Exception object: ";

            _context.ExceptionLog(message, "", StackTrace, methodName, userId);
        }
    }
}
