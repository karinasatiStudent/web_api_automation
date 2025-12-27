using Microsoft.Extensions.Configuration;

namespace web_api_automation.Configuration
{
    public static class ConfigHelp
    {
        private static readonly IConfigurationRoot Configuration;

        static ConfigHelp()
        {
            Configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }

        public static string GetBaseUrl() => Configuration["ApiConfiguration:BaseUrl"];
        public static string GetEndpoint(string key) => Configuration[$"ApiConfiguration:Endpoints:{key}"];
        public static string GetAuthConfig(string key) => Configuration[$"ApiConfiguration:Auth:{key}"];
    }
}