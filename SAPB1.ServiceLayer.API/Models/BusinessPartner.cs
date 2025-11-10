using System.Text.Json.Serialization;

namespace SAPB1.ServiceLayer.API.Models
{
    public class BusinessPartner : ServiceLayerEntity
    {
        [JsonPropertyName("CardCode")]
        public string CardCode { get; set; } = string.Empty;

        [JsonPropertyName("CardName")]
        public string CardName { get; set; } = string.Empty;

        [JsonPropertyName("CardType")]
        public string CardType { get; set; } = "cCustomer";

        [JsonPropertyName("GroupCode")]
        public int? GroupCode { get; set; }

        [JsonPropertyName("Phone1")]
        public string? Phone1 { get; set; }

        [JsonPropertyName("Phone2")]
        public string? Phone2 { get; set; }

        [JsonPropertyName("Cellular")]
        public string? Cellular { get; set; }

        [JsonPropertyName("EmailAddress")]
        public string? EmailAddress { get; set; }

        [JsonPropertyName("Website")]
        public string? Website { get; set; }

        [JsonPropertyName("Notes")]
        public string? Notes { get; set; }

        [JsonPropertyName("FederalTaxID")]
        public string? FederalTaxID { get; set; }

        [JsonPropertyName("Active")]
        public string Active { get; set; } = "tYES";
    }
}