using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Substitute.Scheduler.Models
{
    [Table("SubstituteView")]
    public partial class SubstituteView
    {
        [Key]
        public int SubstituteID { get; set; }

        public int? EmployeedID { get; set; }

        public int? SubstituteUserID { get; set; }

        public bool? IsSubstitute { get; set; }

        public DateOnly? DateFrom { get; set; }

        public DateOnly? DateTo { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string? FormName { get; set; }
    }
}
