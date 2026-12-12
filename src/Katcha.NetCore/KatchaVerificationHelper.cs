using Katcha.NetCore.Configuration;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Katcha.NetCore
{
    /// <summary>
    /// Represents the functionality for verifying user's response to the Katcha challenge.
    /// </summary>
    public class KatchaVerificationHelper
    {
        #region Fields
        private static readonly HttpClient _client;
        #endregion
        #region Constructors

        static KatchaVerificationHelper()
        {
            _client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(5) };
        }
        private KatchaVerificationHelper()
        { }

        /// <summary>
        /// Creates an instance of the <see cref="KatchaVerificationHelper"/> class.
        /// </summary>
        /// <param name="secretKey">Sets the secret key of the Katcha verification request.</param>
        /// <param name="siteKey">Sets the site key of the Katcha verification request.</param>
        /// <param name="verificationUrl">Sets the verification Url of the Katcha verification request.</param>
        internal KatchaVerificationHelper(HttpContext httpContext, string secretKey, string siteKey, string verificationUrl)
        {
            if (string.IsNullOrEmpty(secretKey))
            {
                throw new InvalidOperationException("Secret key cannot be null or empty.");
            }

            if (string.IsNullOrEmpty(siteKey))
            {
                throw new InvalidOperationException("Site key cannot be null or empty.");
            }

            if (!Uri.TryCreate(verificationUrl, UriKind.Absolute, out var endpoint) ||
                endpoint.Scheme != Uri.UriSchemeHttps || !string.IsNullOrEmpty(endpoint.UserInfo))
            {
                throw new InvalidOperationException("A full HTTPS Katcha verification URL is required.");
            }

            if (httpContext == null)
            {
                throw new ArgumentNullException(nameof(httpContext));
            }

            var request = httpContext.Request;


            SecretKey = secretKey;
            SiteKey = siteKey;
            VerificationUrl = endpoint.AbsoluteUri;
            Response = request.Form["katcha-token"];
        }

        #endregion Constructors

        #region Properties
        /// <summary>
        /// Gets the secret key of the Katcha verification request.
        /// </summary>
        public string SecretKey
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets the site key of the Katcha verification request.
        /// </summary>
        public string SiteKey
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets the verification URL of the Katcha verification request.
        /// </summary>
        public string VerificationUrl
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets the user's response to the Katcha challenge of the Katcha verification request.
        /// </summary>
        public string Response
        {
            get;
            private set;
        }

        #endregion Properties

        #region Public Methods
        /// <summary>
        /// Verifies whether the user's response to the Katcha request is correct.
        /// </summary>
        /// <returns>Returns the result as a value of the <see cref="KatchaVerificationResult"/> enum.</returns>
        public KatchaVerificationResult VerifyKatchaResponse()
        {
            string postData = JsonConvert.SerializeObject(new { secret_key = SecretKey, challenge_id = Response, site_key = SiteKey });

            var content = new StringContent(postData, Encoding.UTF8, "application/json");

            var result = _client.PostAsync(VerificationUrl, content).Result;

            if (!result.IsSuccessStatusCode) return new KatchaVerificationResult();

            var resString = result.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<KatchaVerificationResult>(resString);
        }

        /// <summary>
        /// Verifies whether the user's response to the Katcha request is correct.
        /// </summary>
        /// <returns>Returns the result as a value of the <see cref="KatchaVerificationResult"/> enum.</returns>
        public Task<KatchaVerificationResult> VerifyKatchaResponseAsync()
        {
            return Task.Run(() => VerifyKatchaResponse());
        }

        #endregion Public Methods

    }
}
