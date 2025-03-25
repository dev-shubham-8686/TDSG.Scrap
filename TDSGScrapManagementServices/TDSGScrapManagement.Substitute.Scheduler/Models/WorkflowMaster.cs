using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Substitute.Scheduler.Models
{
    [Table("WorkflowMaster")]
    public partial class WorkflowMaster
    {
        [Key]
        public int WorkflowId { get; set; }

        public int? FormId { get; set; }

        public string? FormName { get; set; }

        public string? Role { get; set; }

        public string? DisplayName { get; set; }

        public int? SequenceNo { get; set; }

        public int? AssignedToUserId { get; set; }

        public string? Status { get; set; }

        public int? DelegateUserId { get; set; }

        public int? DelegateBy { get; set; }

        public DateTime? DelegateOn { get; set; }

        public bool? IsSubstitute { get; set; }

        public int? ActionTakenBy { get; set; }

        public DateTime? ActionTakenOn { get; set; }

        public string? Comments { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public int? UpdatedBy { get; set; }
    }
}
