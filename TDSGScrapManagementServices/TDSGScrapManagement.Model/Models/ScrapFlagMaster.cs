using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TDSGScrapManagement.Model.Models
{
    [Table("ScrapFlagMaster")]
    public class ScrapFlagMaster
    {
        [Key]
        public int ScrapFlagMasterId { get; set; }

        public int? ScrapId { get; set; }

        [StringLength(10)]
        public string? Flag { get; set; }

        public string? Action { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}