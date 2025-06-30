using System.Text.Json.Serialization;

namespace TDSGScrapManagement.Model.Models
{
    public class ReUseScrapApiResponse
    {
        public string WERKS { get; set; }
        public string MATNR { get; set; }
        public string LGORT { get; set; }
        public decimal MENGE { get; set; }
        public decimal DMBTR { get; set; }
        public string BWART { get; set; }
        public string MBLNR { get; set; }
        public string AUFNR { get; set; }
        public string KTEXT { get; set; }
    }

    public class SerialNumberValidationDto
    {
        public int ScrapDetailsId { get; set; }
        public decimal Quantity { get; set; }
        public string PlantCode { get; set; }
        public string Code { get; set; }
        public string SAPName { get; set; }
        public string SerialNumbers { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public List<string> SerialNumberList =>
        !string.IsNullOrWhiteSpace(SerialNumbers)
        ? SerialNumbers.Split(',').Select(s => s.Trim()).ToList()
        : new List<string>();
    }

    public class SerialNumberPostDto
    {
        public string ScrapTicketNo { get; set; }
        public int ScrapDetailsId { get; set; }
        public int Quantity { get; set; }
        public string PlantCode { get; set; }
        public string Code { get; set; }
        public string SAPName { get; set; }
        public string SerialNumbers { get; set; }
        public List<string> SerialNumberList =>
        !string.IsNullOrWhiteSpace(SerialNumbers)
        ? SerialNumbers.Split(',').Select(s => s.Trim()).ToList()
        : new List<string>();
        public string GlCode { get; set; }
        public string CostCenter { get; set; }
        public string CivicCode { get; set; }
        public string MovementTypeName { get; set; }
        public string Requester_id { get; set; }
    }

    public class ValidateSerialNumberResponse
    {
        [JsonPropertyName("QTY")]
        public decimal QTY { get; set; }
    }

    public class PostScrapDetailsApiResponse
    {
        public string ZSCR_TICKET_NO { get; set; }
        public string PLANT { get; set; }
        public string MATERIAL { get; set; }
        public string LGORT { get; set; }
        public decimal MATERIAL_QTY { get; set; }
        public decimal VALUE { get; set; }
        public string FLAG { get; set; }
        public string DOC_NO { get; set; }
        public string MESSAGE { get; set; }
    }
}
