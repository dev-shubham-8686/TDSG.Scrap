using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TDSGScrapManagement.Model.Models
{
    [Table("GetRingiIdView")]
    public partial class GetRingiIdView
    {
        [Key]
        public int ScrapId { get; set; }

        public int? RingiId { get; set; }
    }
}
