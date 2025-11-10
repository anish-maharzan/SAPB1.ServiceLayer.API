namespace SAPB1.ServiceLayer.API.Models
{
    public class ErrorResponse
    {
        public string Message { get; set; } = string.Empty;
        public string? Details { get; set; }
        public string? TraceId { get; set; }
        public IDictionary<string, string[]>? ValidationErrors { get; set; }
    }
}