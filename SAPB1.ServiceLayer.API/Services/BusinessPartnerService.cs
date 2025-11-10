using SAPB1.ServiceLayer.API.Exceptions;
using SAPB1.ServiceLayer.API.Models;

namespace SAPB1.ServiceLayer.API.Services
{
    public class BusinessPartnerService : IBusinessPartnerService
    {
        private readonly IServiceLayerClient _client;
        private const string Endpoint = "BusinessPartners";
        private const string EntityType = "Business Partner";

        public BusinessPartnerService(IServiceLayerClient client)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
        }

        public async Task<IEnumerable<BusinessPartner>?> GetBusinessPartnersAsync(
            string? filter = null,
            int? top = null,
            int? skip = null,
            string? orderBy = null)
        {
            try
            {
                var response = await _client.GetAsync<BusinessPartnerResponse>(Endpoint, filter, top, skip, orderBy);

                return response?.Value;
            }
            catch (HttpRequestException ex)
            {
                throw new BadRequestException("Failed to retrieve business partners", ex);
            }
        }

        public async Task<BusinessPartner?> GetBusinessPartnerByCardCodeAsync(string cardCode)
        {
            ArgumentException.ThrowIfNullOrEmpty(cardCode);

            try
            {
                return await _client.GetAsync<BusinessPartner>($"{Endpoint}('{cardCode}')");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
            catch (HttpRequestException ex)
            {
                throw new BadRequestException($"Failed to retrieve business partner with code {cardCode}", ex);
            }
        }

        public async Task<BusinessPartner?> CreateBusinessPartnerAsync(BusinessPartnerDto businessPartner)
        {
            ArgumentNullException.ThrowIfNull(businessPartner);

            try
            {
                return await _client.PostAsync<BusinessPartner>(Endpoint, businessPartner);
            }
            catch (HttpRequestException ex)
            {
                throw new BadRequestException("Failed to create business partner", ex);
            }
        }

        public async Task<BusinessPartner?> UpdateBusinessPartnerAsync(string cardCode, BusinessPartnerDto businessPartner)
        {
            ArgumentException.ThrowIfNullOrEmpty(cardCode);
            ArgumentNullException.ThrowIfNull(businessPartner);

            try
            {
                return await _client.PatchAsync<BusinessPartner>($"{Endpoint}('{cardCode}')", businessPartner);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
            catch (HttpRequestException ex)
            {
                throw new BadRequestException($"Failed to update business partner with code {cardCode}", ex);
            }
        }

        public async Task DeleteBusinessPartnerAsync(string cardCode)
        {
            ArgumentException.ThrowIfNullOrEmpty(cardCode);

            try
            {
                await _client.DeleteAsync($"{Endpoint}('{cardCode}')");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                throw new NotFoundException(EntityType, cardCode);
            }
            catch (HttpRequestException ex)
            {
                throw new BadRequestException($"Failed to delete business partner with code {cardCode}", ex);
            }
        }
    }
}