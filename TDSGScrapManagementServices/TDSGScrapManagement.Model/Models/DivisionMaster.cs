using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{
    [Table("MREF_DivisionMasterView")]
    public partial class DivisionMaster
    {
        [Key]
        public int DivisionID { get; set; }
        public int SPID { get; set; }
        public string ShortCode { get; set; }
        public string Name { get; set; }
        public int? Head { get; set; }
        public int? DeputyDivisionHead { get; set; }
        public bool? IsActive { get; set; }
    }
}
