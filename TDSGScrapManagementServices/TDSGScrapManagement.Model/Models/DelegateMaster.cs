using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{
    [Table("DelegateMaster")]
    public partial class DelegateMaster
    {
        [Key]
        public int DelegateId { get; set; }

        public int? FormId { get; set; }

        public string? FormName { get; set; }

        public int? UserId { get; set; }

        public int? DelegateUserId { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public int? UpdatedBy { get; set; }
    }
}
