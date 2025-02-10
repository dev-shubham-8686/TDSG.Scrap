using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{
    [Table("WorkflowHistroyMaster")]
    public class WorkflowHistroyMaster
    {
        [Key]
        public int WorkflowHistoryId { get; set; }

        public int? FormId { get; set; }

        public string? FormName { get; set; }

        public string? Role { get; set; }

        public string? Status { get; set; }

        public string? Comments { get; set; }

        public string? ActionType { get; set; }

        public int? DelegateUserId { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

    }
}
