using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Data;
using TDSGScrapManagement.Data.ApiCalls;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model;
using TDSGScrapManagement.Model.Common;
using TDSGScrapManagement.Model.Models;

namespace TDSGScrapManagement.Data.Repositories
{
    public class SerialNumberValidator : ISerialNumberValidator
    {
        private readonly TDSGScrapManagementDbContext _context;
        private readonly ApiCallHelper _apiCallHelper;
        private readonly INotificationHelperRepository _notificationHelperRepository;
        private readonly ILogger<SerialNumberValidator> _logger;
        private readonly string _connectionString;

        public SerialNumberValidator(
            TDSGScrapManagementDbContext context,
            ApiCallHelper apiCallHelper,
            INotificationHelperRepository notificationHelperRepository,
            ILogger<SerialNumberValidator> logger,
            IConfiguration configuration)
        {
            _context = context;
            _apiCallHelper = apiCallHelper;
            _notificationHelperRepository = notificationHelperRepository;
            _logger = logger;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task ValidateSerialNumber(int scrapId)
        {
            try
            {
                var result = new List<SerialNumberValidationDto>();

                var materialType = await _context.ScrapMaster.Join(_context.MaterialTypeMasters, sm => sm.MaterialTypeId, mtm => mtm.MaterialTypeId, (sm, mtm) => new { sm, mtm }).Where(x => x.sm.ScrapId == scrapId).Select(x => x.mtm.MaterialTypeName).FirstOrDefaultAsync();
                if (materialType != null && materialType != MaterialType.FOCRM.ToString())
                {
                    using (var connection = new SqlConnection(_connectionString))
                    using (var command = new SqlCommand("SPP_GetSerialNumbersForValidation", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@ScrapId", scrapId);

                        await connection.OpenAsync();

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var dto = new SerialNumberValidationDto
                                {
                                    ScrapDetailsId = reader["ScrapDetailsId"] != DBNull.Value ? Convert.ToInt32(reader["ScrapDetailsId"]) : 0,
                                    Quantity = reader["Quantity"] != DBNull.Value ? Convert.ToDecimal(reader["Quantity"]) : 0,
                                    PlantCode = reader["PlantCode"]?.ToString() ?? string.Empty,
                                    Code = reader["Code"]?.ToString() ?? string.Empty,
                                    SAPName = reader["SAPName"]?.ToString() ?? string.Empty,
                                    SerialNumbers = reader["SerialNumbers"]?.ToString() ?? string.Empty
                                };

                                result.Add(dto);
                            }
                        }
                    }

                    foreach (var item in result)
                    {
                        var scrapDetails = await _context.ScrapMasterDetails.FirstOrDefaultAsync(x => x.ScrapDetailsId == item.ScrapDetailsId);
                        if (scrapDetails != null)
                        {
                            scrapDetails.ValidationStatus = ValidationStatus.ValidationInProgress.ToString();
                            await _context.SaveChangesAsync();
                        }

                        decimal quantity = await _apiCallHelper.ValidateSerialNumbers(item.PlantCode, item.Code, item.SAPName);

                        if (quantity < item.Quantity)
                        {
                            item.ErrorMessage = $"Quantity : {item.Quantity} is not available at SAP, SAP Available Quantity : {quantity}.\n";
                        }
                        else
                        {
                            List<string> serialNumbers = item.SerialNumberList;
                            foreach (string serialNum in serialNumbers)
                            {
                                decimal isValid = await _apiCallHelper.ValidateSerialNumbers(item.PlantCode, item.Code, item.SAPName, serialNum);
                                if (isValid <= 0)
                                {
                                    item.ErrorMessage += $"Serial Number : {serialNum} is not Valid.\n";
                                }
                            }
                        }
                    }

                    foreach (var item in result)
                    {
                        var scrapDetails = await _context.ScrapMasterDetails.FirstOrDefaultAsync(x => x.ScrapDetailsId == item.ScrapDetailsId);
                        if (scrapDetails != null)
                        {
                            if (!string.IsNullOrEmpty(item.ErrorMessage))
                            {
                                scrapDetails.ValidationErrors = item.ErrorMessage;
                                scrapDetails.ValidationStatus = ValidationStatus.ValidationFailed.ToString();
                            }
                            else
                            {
                                scrapDetails.ValidationErrors = null;
                                scrapDetails.ValidationStatus = ValidationStatus.Validated.ToString();

                                if (item.SerialNumberList?.Count > 0)
                                {
                                    await _notificationHelperRepository.SendScrapEmail(scrapId, EmailNotificationAction.SerialNumberValidated);
                                }
                            }

                            await _context.SaveChangesAsync();
                        }
                    }
                }
                else
                {
                    var scrapDetails = await _context.ScrapMasterDetails.Where(x => x.ScrapId == scrapId && (x.IsDeleted == null || x.IsDeleted == false)).ToListAsync();
                    if (scrapDetails != null && scrapDetails.Count > 0)
                    {
                        foreach (var item in scrapDetails)
                        {
                            item.ValidationStatus = ValidationStatus.Validated.ToString();
                            item.ValidationErrors = null;
                        }
                        await _context.SaveChangesAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while validating serial numbers for ScrapId: {ScrapId}", scrapId);
            }
        }
    }
}