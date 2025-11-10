using System;

namespace SAPB1.ServiceLayer.API.Models
{
    public class ServiceLayerConfig
    {
        public string ServiceLayerUrl { get; set; } = string.Empty;
        public string CompanyDB { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public TimeSpan SessionTimeout { get; set; } = TimeSpan.FromMinutes(30);
    }
}