using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDSGScrapManagement.Model.Models;

namespace TDSGScrapManagement.Model.View
{
    public class WorkflowMasterViewModel
    {
    }

    public class ScrapHistroyDataViewModel
    {
        public int historyID { get; set; }

        public int formID { get; set; }

        public string formType { get; set; } = null!;

        public string? actionTakenDateTime { get; set; }

        public string? status { get; set; }

        public string? actionTakenBy { get; set; }
        public int? actionTakenByUserID { get; set; }

        public string? role { get; set; }

        public string? comment { get; set; }

        public string? actionType { get; set; }

        public int? delegateUserId { get; set; }

        public bool isActive { get; set; }
    }

    public class ScrapWorkFlowDetailsViewModel
    {
        public int WorkflowId { get; set; }
        public string? FormName { get; set; }
        public int? FormId { get; set; }
        public int? AssignedToUserId { get; set; }
        public int? DelegateUserId { get; set; }
        public int? DelegateBy { get; set; }
        public DateTime? DelegateOn { get; set; }
        public string? Status { get; set; }
        public string? Role { get; set; }
        public string? DisplayName { get; set; }
        public int? SequenceNo { get; set; }
        public string? Comments { get; set; }
        public int? ActionTakenBy { get; set; }
        public DateTime? ActionTakenOn { get; set; }
        public int? CreatedBy { get; set; }
        public System.DateTime CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool? IsActive { get; set; }
        public string? employeeName { get; set; }
        public string? employeeNameWithoutCode { get; set; }
        public string? email { get; set; }
    }

    public class ScrapCurrentApproverViewModel
    {
        public int workflowId { get; set; }
        public int? userId { get; set; }
        public string? status { get; set; }
        public int? seqNumber { get; set; }
        public bool? isSubstitute { get; set; }
        public bool? isNA { get; set; }
    }

    public class WorkflowPlQcNaSelViewModel
    {
        public int Id { get; set; }

        public string Type { get; set; }    

    }

    public class EmployeeMasterView
    {

        public int EmployeeID { get; set; }

        public string? EmployeeName { get; set; }

        public string? Email { get; set; }

        public string? EmployeeCode { get; set; }

    }

    public class QcMemberMasterViewModel
    {
        public List<PlantSelection> PlantCodes { get; set; } = new();

        public List<QcMemberMasterView> QcMemberMasterViews { get; set; } = new();
    }

    public class PlantSelection
    {
        public int PlantCodeId { get; set; }

        public string? PlantCode { get; set; }
    }
}
