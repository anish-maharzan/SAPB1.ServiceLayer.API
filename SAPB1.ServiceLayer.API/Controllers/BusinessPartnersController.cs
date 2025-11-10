using Microsoft.AspNetCore.Mvc;
using SAPB1.ServiceLayer.API.Models;
using SAPB1.ServiceLayer.API.Services;

namespace SAPB1.ServiceLayer.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BusinessPartnersController : ControllerBase
    {
        private readonly IBusinessPartnerService _businessPartnerService;
        private readonly ILogger<BusinessPartnersController> _logger;

        public BusinessPartnersController(IBusinessPartnerService businessPartnerService, ILogger<BusinessPartnersController> logger)
        {
            _businessPartnerService = businessPartnerService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BusinessPartner>>> GetBusinessPartners(
            [FromQuery] string? filter,
            [FromQuery] int? top,
            [FromQuery] int? skip,
            [FromQuery] string? orderBy)
        {
            var result = await _businessPartnerService.GetBusinessPartnersAsync(filter, top, skip, orderBy);
            return Ok(result);
        }

        [HttpGet("{cardCode}")]
        public async Task<ActionResult<BusinessPartner>> GetBusinessPartner(string cardCode)
        {
            var result = await _businessPartnerService.GetBusinessPartnerByCardCodeAsync(cardCode);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<BusinessPartner>> CreateBusinessPartner(BusinessPartnerDto businessPartner)
        {
            var result = await _businessPartnerService.CreateBusinessPartnerAsync(businessPartner);
            return CreatedAtAction(nameof(GetBusinessPartner), new { cardCode = result?.CardCode }, result);
        }

        [HttpPatch("{cardCode}")]
        public async Task<ActionResult<BusinessPartner>> UpdateBusinessPartner(string cardCode, BusinessPartnerDto businessPartner)
        {
            var result = await _businessPartnerService.UpdateBusinessPartnerAsync(cardCode, businessPartner);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpDelete("{cardCode}")]
        public async Task<IActionResult> DeleteBusinessPartner(string cardCode)
        {
            await _businessPartnerService.DeleteBusinessPartnerAsync(cardCode);
            return NoContent();
        }
    }
}