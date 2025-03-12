using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Create
{
    public class WorkflowActionDto
    {
    }

    public class IgActionDto
    {
        public int? WorkflowId { get; set; }

        public int? UserId { get; set; }

        public int? ScrapId { get; set; }

        public string? DocNumOne { get; set; }

        public string? DocNumTwo { get; set; }

        public int? MovementTypeId { get; set; }

        public string? MovementTypeMaster_Other { get; set; }

        public string? Action { get; set; }
    }

    public class ScrapDelegateUser
    {
        public int FormId { get; set; }
        public int? UserId { get; set; } // who is delegating(admin id)
        public int? ActiveUserId { get; set; } // who u want to delegate
        public int? DelegateUserId { get; set; } // with whom u want to delegate
        public string? Comments { get; set; }
    }

}
