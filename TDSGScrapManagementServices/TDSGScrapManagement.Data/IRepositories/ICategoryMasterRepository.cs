using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.Model.Models;

namespace TDSGScrapManagement.Data.IRepositories
{
    public interface  ICategoryMasterRepository: IBaseRepository<CategoryMaster>
    {
        Task<IEnumerable<CategoryMaster>> GetAllAsync();
    }
}
