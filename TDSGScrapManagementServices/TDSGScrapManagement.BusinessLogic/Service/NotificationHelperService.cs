using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.BusinessLogic.IService;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model.Common;

namespace TDSGScrapManagement.BusinessLogic.Service
{
    public  class NotificationHelperService: INotificationHelperService
    {
        private readonly INotificationHelperRepository  _notificationHelperRepository;

        public NotificationHelperService(INotificationHelperRepository notificationHelperRepository)
        {
            _notificationHelperRepository = notificationHelperRepository;
        }

        public async Task<bool> SendScrapEmail(int requestId, EmailNotificationAction emailNotification, string comment = null, int nextApproverTaskId = 0, int reOpenDeleateUserId = 0)
        {
            return await _notificationHelperRepository.SendScrapEmail(requestId, emailNotification, comment, nextApproverTaskId, reOpenDeleateUserId);
        }

        public async Task<bool> SendDelegateEmail(int formId, EmailNotificationAction emailNotificationAction, int? userId, int delegateId, int? assignedToUserId, string reportNo, string formType, string comment, int requestId)
        {
            return await _notificationHelperRepository.SendDelegateEmail(formId, emailNotificationAction, userId, delegateId, assignedToUserId, reportNo, formType, comment, requestId);
        }
    }
}
