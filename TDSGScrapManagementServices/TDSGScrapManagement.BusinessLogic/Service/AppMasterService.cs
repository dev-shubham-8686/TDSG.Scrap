using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.BusinessLogic.IService;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model.Create;
using TDSGScrapManagement.Model.View;

namespace TDSGScrapManagement.BusinessLogic.Service
{
    public class AppMasterService: IAppMasterService
    {
        private readonly IAppMasterRepository _appMasterRepository;
        public AppMasterService(IAppMasterRepository appMasterRepository)
        {
            _appMasterRepository = appMasterRepository;
        }

        public async Task<MasterViewModel> GetList(string MasterName)
        {
            return await _appMasterRepository.GetList(MasterName);
        }

        public async Task<MasterAddOrUpdateDto> AddOrUpdate(string MasterName, MasterAddOrUpdateDto dto)
        {
            return await _appMasterRepository.AddOrUpdate(MasterName, dto);
        }

        public async Task<string> GetJsonList(string MasterName)
        {
            return await _appMasterRepository.GetJsonList(MasterName);
        }
    }
}
