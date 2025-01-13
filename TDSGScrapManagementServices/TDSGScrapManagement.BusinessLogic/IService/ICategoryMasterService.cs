using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.Model.Models;

namespace TDSGScrapManagement.BusinessLogic.IService
{
    public interface ICategoryMasterService: IBaseService<CategoryMaster>
    {
        Task<IEnumerable<CategoryMaster>> GetAllAsync();
    }
}
