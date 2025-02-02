using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{
    [Table("SerialNumMaster")]
    public partial class SerialNumMaster
    {
        [Key]
        public int SerialNumId { get; set; }

        public int? ScrapDetailsId { get; set; }  

        public int? ScrapDetailsAttachmentId { get; set; }

        public string? SerialNumText { get; set; }

        public bool? IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public int? UpdatedBy { get; set; }

        public DateTime? DeletedAt { get; set; }
    }
}
