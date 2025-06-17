using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.Models
{
    [Table("RingiScrapTableQtyView")]
    public partial class RingiScrapTableQtyView
    {
        [Key]
        public int ScrapId { get; set; }

        public string? ScrapTicketNo { get; set; }

        public string? DepartmentName { get; set; }

        public string? CategoryName { get; set; }

        public int? DepartmentId { get; set; }

        public int? CategoryId { get; set; }

        public double? ScrapTotalQuantity { get; set; }

        public double? ScrapTotalAmount { get; set; }

        public double? ScrapTotalAmountInMn { get; set; }

        public double? ReUseScrapTotalQuantity { get; set; }

        public double? ReUseScrapTotalAmount { get; set; }

        public double? ReUseScrapTotalAmountInMn { get; set; }

        public double? GrandTotalQuantity { get; set; }

        public double? GrandTotalAmount { get; set; }

        public double? GrandTotalAmountInMn { get; set; }
    }
}
