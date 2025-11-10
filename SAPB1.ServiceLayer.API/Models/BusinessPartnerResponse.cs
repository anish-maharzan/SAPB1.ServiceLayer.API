using System.Text.Json.Serialization;

namespace SAPB1.ServiceLayer.API.Models
{
    public class BusinessPartnerResponse
    {
        [JsonPropertyName("odata.metadata")]
        public string? Metadata { get; set; }

        [JsonPropertyName("value")]
        public BusinessPartner[]? Value { get; set; }
    }
}