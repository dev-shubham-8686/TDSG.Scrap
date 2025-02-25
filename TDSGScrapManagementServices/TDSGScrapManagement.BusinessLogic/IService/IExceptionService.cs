using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.BusinessLogic.IService
{
    public interface IExceptionService
    {
        void CallException(Exception ex, string methodName, int userId = 0);
    }
}
