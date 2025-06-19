using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TDSGScrapManagement.Model.Models
{
    [Table("ScrapFlagMasterLog")]
    public class ScrapFlagMasterLog
    {
        [Key]
        public int ScrapFlagMasterLogId { get; set; }

        public int? ScrapDetailsId { get; set; }

        public int? ScrapFlagMasterId { get; set; }

        public string? SerialNumber { get; set; }

        public int? SerialNumId { get; set; }

        [StringLength(10)]
        public string? Flag { get; set; }

        public decimal? Amount { get; set; }

        public string? SAP_DocNo { get; set; }

        public DateTime? CreatedAt { get; set; }

        public bool? IsSuccess { get; set; }

        public string? ErrorMessage { get; set; }
    }
}
