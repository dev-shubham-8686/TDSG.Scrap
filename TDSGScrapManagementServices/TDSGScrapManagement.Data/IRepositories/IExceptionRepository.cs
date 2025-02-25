using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Data.IRepositories
{
    public interface IExceptionRepository
    {
        void CallException(Exception ex, string methodName, int userId = 0);
    }
}
