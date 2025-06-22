using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{
    [Table("ScrapMasterDetailsView")]
    public partial class ScrapMasterDetailsDbView
    {
        [Key]
        public int ScrapDetailsId { get; set; }

        public int? ScrapId { get; set; }

        public int? MaterialId { get; set; }

        public string? Description { get; set; }

        public string? MaterialCode { get; set; }

        public double? Quantity { get; set; }

        public string? UOM { get; set; }

        public int? SAPAreaId { get; set; }

        public string? GlCode { get; set; }

        public string? Memo { get; set; }

        public bool? IsFileUpload { get; set; }

        public bool? IsSerialAdd { get; set; }

        public bool? IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public int? UpdatedBy { get; set; }

        public string? ValidationStatus { get; set; }

        public string? ValidationErrors { get; set; }
    }
}
