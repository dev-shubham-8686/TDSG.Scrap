using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Substitute.Scheduler.Models
{
    [Table("AllEmployeeView")]
    public partial class AllEmployeeView
    {
        [Key]
        public int EmployeeID { get; set; }

        public string? EmployeeName { get; set; }

        public string? EmployeeCode { get; set; }

        public string? Email { get; set; }

        public string? Department { get; set; }

        public string? Division { get; set; }

        public string? DivisionCode { get; set; }

        public int? DivisionID { get; set; }

        public int? DepartmentID { get; set; }

        public int? DepartmentHeadId { get; set; }

        public int? DivisionHeadId { get; set; }

        public bool? IsActive { get; set; }

        public bool? IsAdmin { get; set; }
        public string? PlantID { get; set; }
    }
}
