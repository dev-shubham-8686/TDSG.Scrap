using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.BusinessLogic.IService;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model;
using TDSGScrapManagement.Model.Create;
using TDSGScrapManagement.Model.View;

namespace TDSGScrapManagement.BusinessLogic.Service
{
    public class ScrapMasterService: IScrapMasterService
    {
        private readonly IScrapMasterRepository _scrapMasterRepository;

        public ScrapMasterService(IScrapMasterRepository scrapMasterRepository) {
            _scrapMasterRepository = scrapMasterRepository;
        }

        public async Task<string> GetScrapMasterListByUser(int createdBy, int skip, int take, string order, string orderBy, string searchColumn, string searchValue, string DivisionID, string DepartmentID)
        {
            return await _scrapMasterRepository.GetScrapMasterListByUser(createdBy, skip, take, order, orderBy, searchColumn, searchValue, DivisionID, DepartmentID);
        }

        public async Task<string> GetScrapMasterList(int createdBy, int skip, int take, string order, string orderBy, string searchColumn, string searchValue, string DivisionID, string DepartmentID)
        {
            return await _scrapMasterRepository.GetScrapMasterList(createdBy, skip, take, order, orderBy, searchColumn, searchValue, DivisionID, DepartmentID);
        }

        public async Task<ScrapMasterViewModel> GetScrapMasterById(int ScrapId)
        {
            return await _scrapMasterRepository.GetScrapMasterById(ScrapId);
        }

        public async Task<ScrapMasterAddOrUpdateDto> ScrapMasterAddOrUpdate(ScrapMasterAddOrUpdateDto scrapMasterAddOrUpdateDto)
        {
            return await _scrapMasterRepository.ScrapMasterAddOrUpdate(scrapMasterAddOrUpdateDto);
        }

        public async Task<bool> ScrapMasterDelete(int ScrapId)
        {
            return await _scrapMasterRepository.ScrapMasterDelete(ScrapId);
        }

        public async Task<GetScrapMasterSelectionViewModel> GetScrapMasterSelection()
        {
            return await _scrapMasterRepository.GetScrapMasterSelection();
        }

        public async Task<List<ScrapMasterAttachmentView>> AddScrapMasterAttchment(ScrapMasterAttachmentAdd scrapMasterAttachmentAdd, int UserId)
        {
            return await _scrapMasterRepository.AddScrapMasterAttchment(scrapMasterAttachmentAdd, UserId);
        }

        public async Task<bool> DeleteScrapMasterAttchment(int ScrapAttachmentId)
        {
            return await _scrapMasterRepository.DeleteScrapMasterAttchment(ScrapAttachmentId);
        }

        public async Task<bool> DeleteScrapDetails(int ScrapDetailsId)
        {
            return await _scrapMasterRepository.DeleteScrapDetails(ScrapDetailsId);
        }

        public async Task<bool> DeleteReUseScrapDetails(int ReUseScrapDetailsId)
        {
            return await _scrapMasterRepository.DeleteReUseScrapDetails(ReUseScrapDetailsId);
        }

        public async Task<bool> DeleteScrapSerialAttchment(int ScrapDetailsAttachmentId)
        {
            return await _scrapMasterRepository.DeleteScrapSerialAttchment(ScrapDetailsAttachmentId);
        }

        public async Task<List<ScrapMasterDetailsAttachmentView>> AddScrapSerialAttchment(ScrapMasterDetailsAttachmentAdd scrapMasterDetailsAttachmentAdd, int UserId)
        {
            return await _scrapMasterRepository.AddScrapSerialAttchment(scrapMasterDetailsAttachmentAdd, UserId);
        }

        public async Task<List<SerialNumByScrapDetailsIdView>> GetSerialNumByScrapDetailsId(int ScrapDetailsId)
        {
            return await _scrapMasterRepository.GetSerialNumByScrapDetailsId(ScrapDetailsId);
        }

        public async Task<List<DivisionViewDto>> GetDivision()
        {
            return await _scrapMasterRepository.GetDivision();
        }

        public async Task<List<DepartmentViewDto>> GetDepartment()
        {
            return await _scrapMasterRepository.GetDepartment();
        }
    }
}
