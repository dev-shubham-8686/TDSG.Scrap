using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.BusinessLogic.IService;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model.Models;

namespace TDSGScrapManagement.BusinessLogic.Service
{
    public class CategoryMasterService : BaseService<CategoryMaster>, ICategoryMasterService
    {
        #region Properties
        private readonly ICategoryMasterRepository _categoryMasterRepository;
        #endregion

        #region Constructors
        public CategoryMasterService(ICategoryMasterRepository categoryMasterRepository)
          : base(categoryMasterRepository)
        {
            this._categoryMasterRepository = categoryMasterRepository;
        }
        #endregion

        public Task<IEnumerable<CategoryMaster>> GetAllAsync()
        {
            return _categoryMasterRepository.GetAllAsync();
        }   
    }
}
