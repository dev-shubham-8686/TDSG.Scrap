using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDSGScrapManagement.Model.View
{

    public class SPP_ExportToScrapPdfViewModel
    {
        public int? ScrapId { get; set; }

        public string? RequestDate { get; set; }

        public string? RequestorName { get; set; }

        public string? RequestNumber { get; set; }

        public string? RequestStatus { get; set; }

        public string? RequestorDepartment { get; set; }

        public string? RequestorDivision { get; set; }

        public string? Plant { get; set; }

        public string? PlantCode { get; set; }

        public string? Category { get; set; }

        public string? MaterialType { get; set; }

        public string? CostCenter { get; set; }

        public string? GlCode { get; set; }

        public string? CivicCode { get; set; }

        public string? MovementTypeName { get; set; }
    }

    public class SPP_ExportScrapDetailsSerialPdfDataViewModel
    {
        public string? SerialNumText { get; set; }
    }

    public class SPP_ExportMaterialDocumentPdfDataDataViewModel
    {
        public string? DocumentNumber { get; set; }
    }

    public class SPP_ExportScrapDetailsPdfDataViewModel
    {
        public string? MaterialCode { get; set; }

        public string? Description { get; set; }

        public string? UOMName { get; set; }

        public double? Quantity { get; set; }

        public string? Value { get; set; }

        public string? SAPName { get; set; }

        public string? GlCode { get; set; }
    }

    public class SPP_ExportReUseScrapDetailsPdfDataViewModel
    {
        public string? MaterialCode { get; set; }

        public string? Description { get; set; }

        public string? UOMName { get; set; }

        public double? Quantity { get; set; }

        public string? Value { get; set; }

        public string? SAPName { get; set; }

        public string? GlCode { get; set; }

    }
}
