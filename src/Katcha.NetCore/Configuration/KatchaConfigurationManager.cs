using Katcha.Core.Configuration;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Katcha.NetCore.Configuration
{
    /// <summary>
    /// Represents a class that manages Katcha configuration.
    /// </summary>
    public static class KatchaConfigurationManager
    {
        private static IConfiguration _configuration = null;

        private static KatchaConfiguration arcConfig = null;
        /// <summary>
        /// Initializes the configuration context.
        /// </summary>
        /// <param name="configuration">The configuration context of the application.</param>
        public static void SetConfiguration(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            IConfigurationSection section = _configuration.GetSection("Katcha");
            string widgetScriptUrl = (section.AsEnumerable().Any(x => x.Key.Contains("WidgetScriptUrl"))) ? section["WidgetScriptUrl"] : "";
            arcConfig = new KatchaConfiguration(section["SiteKey"], section["SecretKey"], section["VerificationUrl"], widgetScriptUrl);
        }


        /// <summary>
        /// Gets the configuration from the default source.
        /// </summary>
        /// <returns>Returns configuration as an instance of the <see cref="KatchaConfiguration"/> class.</returns>
        public static KatchaConfiguration GetConfiguration()
        {
            return arcConfig;
        }
    }
}
