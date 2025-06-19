using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TDSGScrapManagement.Model.Models
{
    [Table("JobRunLog")]
    public class JobRunLog
    {
        [Key]
        public int Id { get; set; }

        public string JobName { get; set; }

        public string PlantCode { get; set; }

        public DateTime RunTime { get; set; }
    }
}
