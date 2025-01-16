using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{
    [Table("UserRoleMaster")]
    public class UserRoleMaster
    {
        [Key]
        public int UserRoleId { get; set; }

        public int EmployeeId { get; set; }

        public int RoleId { get; set; }
    }
}
