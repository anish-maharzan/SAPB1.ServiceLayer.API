using SAPB1.ServiceLayer.API.Exceptions;
using SAPB1.ServiceLayer.API.Models;

namespace SAPB1.ServiceLayer.API.Middleware
{
    public class CompanyContextMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly CompanyConfigurations _companyConfigurations;
        private const string CompanyCodeQueryParam = "companyCode";

        public CompanyContextMiddleware(RequestDelegate next, CompanyConfigurations companyConfigurations)
        {
            _next = next;
            _companyConfigurations = companyConfigurations;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var companyCode = context.Request.Query[CompanyCodeQueryParam].ToString();

            if (string.IsNullOrEmpty(companyCode))
            {
                throw new BadRequestException($"The {CompanyCodeQueryParam} query parameter is required");
            }

            if (!_companyConfigurations.Companies.ContainsKey(companyCode))
            {
                throw new BadRequestException($"Invalid company code: {companyCode}");
            }

            // Store the company code in HttpContext.Items for use in ServiceLayerClient
            context.Items["CompanyCode"] = companyCode;

            await _next(context);
        }
    }
}