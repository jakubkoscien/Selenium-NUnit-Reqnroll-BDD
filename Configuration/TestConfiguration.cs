using Microsoft.Extensions.Configuration;

namespace SauceDemoTesting.Configuration
{
    public class TestConfiguration
    {
        private readonly IConfigurationRoot _config;
        public TestConfiguration()
        {
            _config = new ConfigurationBuilder()
                .AddJsonFile("Configuration\\configurationsettings.json")
                .Build();
        }

        public string GetUrl(string key) => _config[$"TestSettings:{key}"];
    }
}
