namespace Gepeto9.Models
{
    public static class ConfigurationHelper
    {
        public static IConfiguration GetConfiguration()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory) // Ruta base
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            return builder.Build();
        }

        public static string GetConnectionString(string name)
        {
            var configuration = GetConfiguration();
            return configuration.GetConnectionString(name);
        }
    }
}
