using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.Model.Create;
using TDSGScrapManagement.Model.View;

namespace TDSGScrapManagement.BusinessLogic.IService
{
    public interface IAppMasterService
    {
        Task<MasterViewModel> GetList(string MasterName);

        Task<MasterAddOrUpdateDto> AddOrUpdate(string MasterName, MasterAddOrUpdateDto dto);

        Task<string> GetJsonList(string MasterName);
    }
}
