using DocumentFormat.OpenXml.Office2016.Drawing.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.BusinessLogic.IService;
using TDSGScrapManagement.Data.IRepositories;

namespace TDSGScrapManagement.BusinessLogic.Service
{
    public class ExceptionService: IExceptionService
    {

        private readonly IExceptionRepository _exceptionRepository;

        public ExceptionService(IExceptionRepository exceptionRepository)
        {
            _exceptionRepository = exceptionRepository;
        }

        public void CallException(Exception ex, string methodName, int userId = 0)
        {
            _exceptionRepository.CallException(ex, methodName, userId);
        }
    }
}
