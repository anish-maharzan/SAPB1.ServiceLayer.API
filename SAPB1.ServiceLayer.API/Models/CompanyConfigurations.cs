namespace SAPB1.ServiceLayer.API.Models
{
    public class CompanyConfigurations
    {
        public Dictionary<string, ServiceLayerConfig> Companies { get; set; } = new();

        public CompanyConfigurations()
        {
            // Initialize with sample company configurations
            Companies.Add("COMP1", new ServiceLayerConfig
            {
                ServiceLayerUrl = "https://comp1-server:50000/b1s/v1",
                CompanyDB = "SBODemoDB_COMP1",
                Username = "manager",
                Password = "1234"
            });

            Companies.Add("COMP2", new ServiceLayerConfig
            {
                ServiceLayerUrl = "https://comp2-server:50000/b1s/v1",
                CompanyDB = "SBODemoDB_COMP2",
                Username = "manager",
                Password = "5678"
            });
        }
    }
}