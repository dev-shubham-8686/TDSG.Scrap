using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Create
{
    public class RingiApprovalItem
    {
        public int? SPID { get; set; }
        public int? DepartmentId { get; set; }
        public string? RingiCategoryType { get; set; }
        public string? ItemName { get; set; }
        public bool? IsPORRequired { get; set; }
        public bool? IsFirstLevelRequired { get; set; }
        public bool? IsSecondLevelRequired { get; set; }
        public decimal? ValidateAmount { get; set; }
        public bool? IsActive { get; set; }
    }
}
