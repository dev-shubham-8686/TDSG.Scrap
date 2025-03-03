using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.Model.Common;

namespace TDSGScrapManagement.BusinessLogic.IService
{
    public interface INotificationHelperService
    {
        Task<bool> SendScrapEmail(int requestId, EmailNotificationAction emailNotification, string comment = null, int nextApproverTaskId = 0, int reOpenDeleateUserId = 0);

        Task<bool> SendDelegateEmail(int formId, EmailNotificationAction emailNotificationAction, int? userId, int delegateId, int? assignedToUserId, string reportNo, string formType, string comment, int requestId);
    }
}
