using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{
    [Table("ProductLineMaster")]
    public partial class ProductLineMaster
    {
        [Key]
        public int ProductLineId { get; set; }

        public string? ProductLineName { get; set; }

        public string? ProductLineCode { get; set; }

        public int? PlantCodeId { get; set; }

        public bool? IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public int? UpdatedBy { get; set; }
    }
}
