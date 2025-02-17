using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{

    [Table("QcMemberMasterView")]
    public partial class QcMemberMasterView
    {
        [Key]
        public int Id { get; set; }

        public int? PlantCodeId { get; set; }

        public int? UserId { get; set; }

        public bool? IsActive { get; set; }

        public string? PlantCode { get; set; }    

        public string? EmployeeName { get; set; }

        public string? Email { get; set; }
    }
}
