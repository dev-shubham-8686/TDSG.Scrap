using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{
    [Table("MREF_DepartmentMasterView")]
    public partial class DepartmentMaster
    {
        [Key]
        public int DepartmentID { get; set; }
        public int SPID { get; set; }
        public int CostCenterID { get; set; }
        public int DivisionID { get; set; }
        public string? Name { get; set; }
        public string? HRMSDeptName { get; set; }
        public int? Head { get; set; }
        public int PurchasingGroupID { get; set; }
        public bool? IsActive { get; set; }
    }
}
