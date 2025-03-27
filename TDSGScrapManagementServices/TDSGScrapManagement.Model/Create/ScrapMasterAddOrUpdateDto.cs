using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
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

        public List<ReUseScrapMasterDetailsAdd> ReUseScrapMasterDetailsAdds { get; set; } = new();
        public List<SerialNumMasterDelete> SerialNumMasterDeletes { get; set; } = new();

        public List<int> DeletedScrapDetailsAttachmentIds { get; set; } = new();

        public string? ValidationMsg { get; set; }

        public int? SeqNumber { get; set; }

        public bool? IsAmendReSubmitTask { get; set; }

        public int? SelectedUserId { get; set; }

        public bool? IsNa {  get; set; }    

        public string? WorkflowComments { get; set; }

        public bool? IsQcApproval { get; set; } 

        public string? MovementTypeMaster_Other { get; set; }   

        public bool? IsAnyQtyAddOrUpdate { get; set; }

        public string? CivicCode { get; set; }

        public string? Category_Other { get; set; }

        public string? SubCategory_Other { get; set; }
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

        public int? MaterialId { get; set; }

        public string? Description { get; set; }

        public string? MaterialCode { get; set; }

        public double? Quantity { get; set; }

        public int? UOMId { get; set; }

        public int? SAPAreaId { get; set; }
        [NotMapped]
        public string? GlCode { get; set; }
        public string? Memo { get; set; }
        public List<ScrapMasterDetailsAttachmentAdd> ScrapMasterDetailsAttachmentAdds { get; set; } = new();

        public List<SerialNumMasterAdd> SerialNumMasterAdds { get; set; } = new();


    }

    public class ReUseScrapMasterDetailsAdd
    {
        public int ReUseScrapDetailsId { get; set; }

        public int? ScrapId { get; set; }

        public int? MaterialId { get; set; }

        public string? Description { get; set; }

        public string? MaterialCode { get; set; }

        public double? Quantity { get; set; }

        public int? UOMId { get; set; }

        public int? SAPAreaId { get; set; }
        [NotMapped]
        public string? GlCode { get; set; }
        public string? Memo { get; set; }
    }

    public class ScrapMasterDetailsAttachmentAdd
    {
        public int ScrapDetailsAttachmentId { get; set; }

        public int? ScrapDetailsId { get; set; }

        public string? DocumentName { get; set; }

        public string? DocumentFilePath { get; set; }

        public string? FileBaseString { get; set; }
    }


    public class GeneratScrapMaster_ScrapTicketNo_Result
    {
        [Key]
        public string? ScrapTicketNo { get; set; }
    }


    public class SerialNumMasterAdd
    {
        public int SerialNumId { get; set; }

        public int? ScrapDetailsId { get; set; }

        public string? SerialNumText { get; set; }
    }

    public class SerialNumMasterDelete
    {
        public int SerialNumId { get; set; }

        public int? ScrapDetailsId { get; set; }

        public string? SerialNumText { get; set; }
    }

    public class ImportExcelData
    {
       public List<string>  SerialNumTextList { get; set; } = new List<string>();
    }

    public class SPP_GenerateRingiNumber_Result
    {
        [Key]
        public string? RingiNo { get; set; }
    }


    public class  GenerateRingiAdd
    {
        public List<int> ScrapIds { get; set; } = new();

        public string? Purpose {  get; set; }   

        public int UserId { get; set; }

        public int DepartmentId { get; set; }
    }


    public class GenerateScrapExcelAdd
    {
        public List<int> ScrapIds { get; set; } = new();
    }

    public class ScrapDataChangeTriggerResDto
    {
        public bool? Result { get; set; }

        public string? ValidationMsg { get; set; }
    }

    public class ScrapDataChangeTriggerReqDto
    {
        public int ScrapId { get; set; }

        public bool? IsReUseMaterial { get; set; }

        public List<ScrapMasterDetailsDataChangeDto> ScrapMasterDetailsDataChangeDtos { get; set; } = new();

        public List<ReUseScrapMasterDetailsDataChangeDto> ReUseScrapMasterDetailsDataChangeDtos { get; set; } = new();
    }

    public class ScrapMasterDetailsDataChangeDto
    {
        public int ScrapDetailsId { get; set; }

        public int? ScrapId { get; set; }

        public double? Quantity { get; set; }
       
    }

    public class ReUseScrapMasterDetailsDataChangeDto
    {
        public int ReUseScrapDetailsId { get; set; }

        public int? ScrapId { get; set; }

        public double? Quantity { get; set; }

    }
}
