using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Create
{
    public class ScrapMasterAddOrUpdateDto
    {
        public int ScrapId { get; set; }

        public string? ScrapTicketNo { get; set; }

        public string? RequestBy { get; set; }

        public int? DivisionId { get; set; }

        public int? DepartmentId { get; set; }

        public int? MovementTypeId { get; set; }

        public int? CategoryId { get; set; }

        public int? SubCategoryId { get; set; }

        public int? PlantCodeId { get; set; }

        public int? PlantNameId { get; set; }

        public int? ProductionLineId { get; set; }

        public int? MaterialTypeId { get; set; }

        public string? GlCode { get; set; }

        public string? CostCenter { get; set; }

        public string? Comments { get; set; }

        public bool? IsReUseMaterial { get; set; }

        public bool? IsReadAttachedDoc { get; set; }

        public string? Status { get; set; }

        public bool? IsSubmit { get; set; }

        public int? UserId { get; set; }

        public List<ScrapMasterAttachmentAdd> ScrapMasterAttachmentAdds { get; set; } = new();

        public List<ScrapMasterDetailsAdd> ScrapMasterDetailsAdds { get; set; } = new();

        public List<ReUseScrapMasterDetailsAdd> ReUseScrapMasterDetailsAdds {  get; set; }  = new();
    }


    public class ScrapMasterAttachmentAdd
    {
        public int ScrapAttachmentId { get; set; }

        public int? ScrapId { get; set; }

        public string? DocumentName { get; set; }

        public string? DocumentFilePath { get; set; }
    }

    public class ScrapMasterDetailsAdd
    {
        public int ScrapDetailsId { get; set; }

        public int? ScrapId { get; set; }

        public string? Description { get; set; }

        public string? MaterialCode { get; set; }

        public double? Quantity { get; set; }

        public int? UOMId { get; set; }

        public int? SAPAreaId { get; set; }

        public string? GlCode { get; set; }
        public string? Memo { get; set; }

    }

    public class ReUseScrapMasterDetailsAdd
    {
        public int ReUseScrapDetailsId { get; set; }

        public int? ScrapId { get; set; }

        public string? Description { get; set; }

        public string? MaterialCode { get; set; }

        public double? Quantity { get; set; }

        public int? UOMId { get; set; }

        public int? SAPAreaId { get; set; }

        public string? GlCode { get; set; }
        public string? Memo { get; set; }
    }

    public class GeneratScrapMaster_ScrapTicketNo_Result
    {
        [Key]
        public string? ScrapTicketNo { get; set; }
    }
}
