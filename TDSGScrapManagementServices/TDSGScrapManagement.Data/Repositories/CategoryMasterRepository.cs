using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model;
using TDSGScrapManagement.Model.Models;

namespace TDSGScrapManagement.Data.Repositories
{
    public class CategoryMasterRepository: ICategoryMasterRepository
    {
        #region Properties
        private readonly TDSGScrapManagementDbContext _context;
        #endregion

        #region Constructor
        public CategoryMasterRepository(TDSGScrapManagementDbContext context)
        {
            _context = context;
        }
        #endregion

        public async Task<IEnumerable<CategoryMaster>> GetAllAsync()
        {
            return await _context.CategoryMasters.ToListAsync();
        }
       
    }
}
