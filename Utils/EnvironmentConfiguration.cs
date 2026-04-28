using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;



namespace Portal.Utils
{
    public static class EnvironmentConfiguration
    {
        public static IConfiguration GetEnvConfiguration(string environment)
        {
            var builder = new ConfigurationBuilder()
            .SetBasePath(TestContext.CurrentContext.TestDirectory)
            .AddJsonFile($"appsettings.{environment}.json", optional: false, reloadOnChange: true);            

            return builder.Build();
        }
    }

}
