using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{
    [Table("MREF_RingiCategoryMasterView")]
    public partial class MREF_RingiCategoryMasterView
    {
        [Key]
        public int RingiCategoryId { get; set; }
        public string? CategoryType { get; set; }
    }
}
