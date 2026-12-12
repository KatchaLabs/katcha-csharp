using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Katcha.Core.Configuration;

namespace Katcha.Net.Configuration
{
    /// <summary>
    /// Represents a singleton class that manages Katcha configuration.
    /// </summary>
    public static class KatchaConfigurationManager
    {
        private static KatchaConfiguration arcConfig;
        /// <summary>
        /// Gets the configuration from the default source.
        /// </summary>
        /// <returns>Returns configuration as an instance of the <see cref="KatchaConfiguration"/> class.</returns>
        public static KatchaConfiguration GetConfiguration()
        {
            if (arcConfig != null)
                return arcConfig;
            string secretKey = "", siteKey = "", verficationUrl = "", widgetScriptUrl = "";
            if (ConfigurationManager.AppSettings.AllKeys.Contains("KatchaSecretKey"))
            {
                secretKey = ConfigurationManager.AppSettings["KatchaSecretKey"];
            }
            if (ConfigurationManager.AppSettings.AllKeys.Contains("KatchaSiteKey"))
            {
                siteKey = ConfigurationManager.AppSettings["KatchaSiteKey"];
            }
            if (ConfigurationManager.AppSettings.AllKeys.Contains("KatchaVerificationUrl"))
            {
                verficationUrl = ConfigurationManager.AppSettings["KatchaVerificationUrl"];
            }
            if (ConfigurationManager.AppSettings.AllKeys.Contains("KatchaWidgetScriptUrl"))
            {
                widgetScriptUrl = ConfigurationManager.AppSettings["KatchaWidgetScriptUrl"];
            }
            arcConfig = new KatchaConfiguration(siteKey, secretKey, verficationUrl, widgetScriptUrl);
            
            return arcConfig;
        }
    }
}
