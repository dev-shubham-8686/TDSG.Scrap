using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{
    [Table("ScrapValidationStatusView")]
    public partial class ScrapValidationStatusView
    {
        [Key]
        public int ScrapId { get; set; }

        public string? IsFullyValidated { get; set; }
        
    }
}
