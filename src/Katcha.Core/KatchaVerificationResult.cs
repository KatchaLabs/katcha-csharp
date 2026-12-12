using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Katcha.NetCore
{

    /// <summary>
    /// Represents the JSON result for Katcha.
    /// </summary>
    public class KatchaVerificationResult
    {
        #region Properties

        /// <summary>
        /// Determines if the Katcha verification was successful.
        /// </summary>
        [JsonProperty("success")]
        public bool Success
        {
            get;
            set;
        }
        #endregion Properties
    }
}
