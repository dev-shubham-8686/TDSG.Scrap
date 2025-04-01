using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.View
{
    public class ExportExcelDateRangeViewModel
    {
        public string? ScrapTicketNo { get; set; }

        public string? Requestor { get; set; }  

        public string? Division { get; set; }

        public string? Department { get; set; }

        public string? MovementTypeName { get; set; }

        public string? CategoryName { get; set; }

        public string? SubCategoryName { get; set; }

        public string? Status { get; set; }

    }


    public class ExportExcelSingleViewModel
    {
        
        public string? Date { get; set; }
        public string? Requestor { get; set; }
        public string? Department { get; set; }
        public string? Division { get; set; }
        public string? Plant { get; set; } 
        public string? SAPName { get; set; } //Storage Location
        public string? MaterialType { get; set; }
        public string? RequestNumber { get; set; }
        public string? RequestStatus { get; set; }
        public string? MovementType { get; set; }
        public string? Category { get; set; }
        public string? MaterialCode { get; set; }
        public string? MaterialNumber { get; set; }
        public string? UOM { get; set; }
        public double? Quantity { get; set; }
        public string? Value { get; set; }
        public string? GlCode { get; set; }
        public string? CostCenter { get; set; }
        public string? SerialNumber { get; set; }
        public string? ReuseSerialNumber { get; set; } //-[x]
        public string? RMReuse { get; set; }
        public string? StorageLocation { get; set; } //-[x]
        public int? ScrapId { get; set; } //-[x]
        public string? PlantCode { get; set; } //-[x]
    }

    public class ExportExcelMultipleViewModel
    {

        public string? Date { get; set; }
        public string? Requestor { get; set; }
        public string? Department { get; set; }
        public string? Division { get; set; }
        public string? Plant { get; set; }
        public string? SAPName { get; set; } //Storage Location
        public string? MaterialType { get; set; }
        public string? RequestNumber { get; set; }
        public string? RequestStatus { get; set; }
        public string? MovementType { get; set; }
        public string? Category { get; set; }
        public string? MaterialCode { get; set; }
        public string? MaterialNumber { get; set; }
        public string? UOM { get; set; }
        public string? Quantity { get; set; }
        public string? Value { get; set; }
        public string? GlCode { get; set; }
        public string? CostCenter { get; set; }
        public string? SerialNumber { get; set; }
        public string? ReuseSerialNumber { get; set; } //-[x]
        public string? RMReuse { get; set; }
        public string? StorageLocation { get; set; } //-[x]
        public int? ScrapId { get; set; } //-[x]
        public string? PlantCode { get; set; } //-[x]
        public int? ID { get; set; } //-[x]
    }
}
