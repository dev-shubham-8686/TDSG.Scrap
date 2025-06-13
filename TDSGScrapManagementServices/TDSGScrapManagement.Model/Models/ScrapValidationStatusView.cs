using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TDSGScrapManagement.Model.Models
{
    [Table("ScrapValidationStatusView")]
    public partial class ScrapValidationStatusView
    {
        [Key]
        public int ScrapId { get; set; }

        public bool? IsFullyValidated { get; set; }

    }
}