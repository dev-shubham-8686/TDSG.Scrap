using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{
    [Table("RingiMaster")]
    public partial class RingiMaster
    {
        [Key]
        public int RingiId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> RingiApprovalItemId { get; set; }
        public string? RingiNo { get; set; }
        public string? TempRingiNo { get; set; }
        public string? Purpose { get; set; }
        public Nullable<int> PlantId { get; set; }
        public string? CategoryType { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public string? BaseCurrency { get; set; }
        public Nullable<decimal> TotalAmount_INR { get; set; }
        public Nullable<decimal> ConversionRate { get; set; }
        public string? RingiLevel { get; set; }
        public Nullable<bool> PorOption { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; }
        public Nullable<System.DateTime> SubmittedDate { get; set; }
        public Nullable<bool> IsSubmitted { get; set; }
        public Nullable<bool> IsLegalHelpRequired { get; set; }
        public string? LegalHelpComment { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> Option1 { get; set; }
        public Nullable<int> Option2 { get; set; }
        public Nullable<bool> IsSubRingi { get; set; }
        public string? Refer_RingiNo { get; set; }
        public string? Revise_No { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        public Nullable<bool> IsSAPSync { get; set; }
        public Nullable<int> Optional3 { get; set; }
        public Nullable<int> Optional4 { get; set; }
        public Nullable<bool> isConfidenatialRingi { get; set; }
        public Nullable<bool> ResetPORworkflow { get; set; }
    }
}
