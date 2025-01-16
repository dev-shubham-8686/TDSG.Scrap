using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{
    [Table("ScrapMasterAttachment")]
    public partial class ScrapMasterAttachment
    {
        [Key]
        public int ScrapAttachmentId { get; set; }

        public int? ScrapId { get; set; }

        public string? DocumentName { get; set; }

        public string? DocumentFilePath { get; set; }   

        public bool? IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public int? UpdatedBy { get; set; }
    }
}
