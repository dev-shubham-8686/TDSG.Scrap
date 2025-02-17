using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{
    [Table("QcMemberMaster")]
    public partial class QcMemberMaster
    {
        [Key]
        public int Id { get; set; }

        public int? PlantCodeId { get; set; }

        public int? UserId { get; set; }

        public bool? IsActive { get; set; }
    }
}
