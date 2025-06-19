using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TDSGScrapManagement.Model.Models
{
    [Table("ScrapErrorView")]
    public partial class ScrapErrorView
    {
        [Key]
        public int ScrapId { get; set; }

        public string? Error { get; set; }

    }
}