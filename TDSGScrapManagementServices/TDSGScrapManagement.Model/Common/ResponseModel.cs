using System.Net;

namespace TDSGScrapManagement.Model.Common
{
    public class ResponseModel
    {
        public object? Data { get; set; }

        public int? TotalCount { get; set; }

        public string? Message { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; } = string.Empty;

        public HttpStatusCode HttpStatus { get; set; } = HttpStatusCode.OK;

        public static ResponseModel ErrorResponse(string errorMessage, HttpStatusCode statusCode = HttpStatusCode.BadRequest)
        {
            return new ResponseModel
            {
                ErrorMessage = errorMessage,
                HttpStatus = statusCode,
            };
        }
    }
}
