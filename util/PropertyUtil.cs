
using Microsoft.Extensions.Configuration;

namespace VitalWatch.util
{
    public class PropertyUtil
    {
        private static readonly IConfiguration configuration;

        static PropertyUtil()
        {
            configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }

        public static string GetPropertyString()
        {
            string connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Database connection string was not found."
                );

            return connectionString;
        }
    }
}
