namespace SAPB1.ServiceLayer.API.Models
{
    public class BusinessPartnerDto
    {
        public string CardCode { get; set; } = string.Empty;
        public string CardName { get; set; } = string.Empty;
        public string? CardType { get; set; }
        public int? GroupCode { get; set; }
        public string? Phone1 { get; set; }
        public string? Phone2 { get; set; }
        public string? Cellular { get; set; }
        public string? EmailAddress { get; set; }
        public string? Website { get; set; }
        public string? Notes { get; set; }
        public string? FederalTaxID { get; set; }
        public string? Active { get; set; }
    }
}