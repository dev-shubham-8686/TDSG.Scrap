using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{
    [Table("PlantCodeMasterView")]
    public partial class PlantCodeMasterView
    {
        [Key]
        public int PlantCodeId { get; set; }

        public string? PlantCodeName { get; set; }

        public string? PlantCode { get; set; }

        public bool? IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public int? UpdatedBy { get; set; }

        public int? F_PlantID { get; set; }

        public bool? F_IsActive { get; set; }
    }
}
