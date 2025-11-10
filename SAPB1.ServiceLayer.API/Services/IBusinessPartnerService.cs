using SAPB1.ServiceLayer.API.Models;

namespace SAPB1.ServiceLayer.API.Services
{
    public interface IBusinessPartnerService
    {
        Task<IEnumerable<BusinessPartner>?> GetBusinessPartnersAsync(string? filter = null, int? top = null, int? skip = null, string? orderBy = null);
        Task<BusinessPartner?> GetBusinessPartnerByCardCodeAsync(string cardCode);
        Task<BusinessPartner?> CreateBusinessPartnerAsync(BusinessPartnerDto businessPartner);
        Task<BusinessPartner?> UpdateBusinessPartnerAsync(string cardCode, BusinessPartnerDto businessPartner);
        Task DeleteBusinessPartnerAsync(string cardCode);
    }
}