using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{
    [Table("ScrapMaster")]
    public partial class ScrapMaster
    {
        [Key]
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

        public bool? IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public int? UpdatedBy { get; set; }

        public string? DocNumOne { get; set; }

        public string? DocNumTwo { get; set; }
        public int? RingiId { get; set; }

        public bool? IsQcApproval { get; set; }

        public string? MovementTypeMaster_Other { get; set; }

        public bool? IsSapReversal { get; set; }

        [Description("The Original label is CiwipCode")]
        public string? CivicCode { get; set; }

        public string? Category_Other { get; set; }

        public string? SubCategory_Other { get; set; }

        public string? Error { get; set; }
    }
}
