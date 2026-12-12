using Katcha.Core;
using Katcha.NetCore.Configuration;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Katcha.NetCore.MVC
{
    /// <summary>
    /// Represents the Katcha method extensions container for the <see cref="System.Web.Mvc.HtmlHelper"/> and <see cref="System.Web.Mvc.Controller"/> classes.
    /// </summary>
    public static class KatchaMvcExtenstions
    {
        #region Public Methods
        /// <summary>
        /// Renders the Katcha HTML in an MVC view. It is an extension method to the <see cref="System.Web.Mvc.HtmlHelper"/> class.
        /// </summary>
        /// <param name="htmlHelper">The <see cref="System.Web.Mvc.HtmlHelper"/> object to which the extension is added.</param>
        /// <param name="siteKey">Sets the site key of Katcha.</param>
        /// <param name="widgetScriptUrl">Sets the widget script of Katcha.</param>
        /// <param name="renderApiScript">Determines if the API script call is to be rendered.</param>
        /// <returns>Returns an instance of the IHtmlString type.</returns>
        public static IHtmlContent KatchaWidget(
            this IHtmlHelper htmlHelper,
            string siteKey = null,
            string widgetScriptUrl = null,
            bool renderApiScript = true)
        {
            var config = KatchaConfigurationManager.GetConfiguration();

            var rHtmlHelper = new KatchaHtmlHelper(siteKey ?? config.SiteKey, widgetScriptUrl?? config.WidgetScriptUrl);
            return new HtmlString(rHtmlHelper.CreateWidgetHtml(renderApiScript));
        }

        /// <summary>
        /// Renders the Katcha HTML in an MVC view. It is an extension method to the <see cref="System.Web.Mvc.HtmlHelper"/> class.
        /// </summary>
        /// <param name="htmlHelper">The <see cref="System.Web.Mvc.HtmlHelper"/> object to which the extension is added.</param>
        /// <param name="siteKey">Sets the site key of Katcha.</param>
        /// <param name="widgetScriptUrl">Sets the widget script of Katcha.</param>
        /// <returns>Returns an instance of the IHtmlString type.</returns>
        public static IHtmlContent KatchaApiScript(
            this IHtmlHelper htmlHelper,
            string siteKey = null,
            string widgetScriptUrl = null
            )
        {
            var config = KatchaConfigurationManager.GetConfiguration();

            var rHtmlHelper = new KatchaHtmlHelper(siteKey ?? config.SiteKey, widgetScriptUrl?? config.WidgetScriptUrl);
            return new HtmlString(rHtmlHelper.CreateApiScripttHtml());
        }

        /// <summary>
        /// Gets an instance of the <see cref="KatchaVerificationHelper"/> class that can be used to verify user's response to the Katcha's challenge. 
        /// </summary>
        /// <param name="controller">The <see cref="System.Web.Mvc.Controller"/> object to which the extension method is added to.</param>
        /// <param name="secretKey">The secret key required for making the Katcha verification request.</param>
        /// <param name="siteKey">The site key required for making the Katcha verification request.</param>
        /// <param name="verificationUrl">The verification Url required for making the Katcha verification request.</param>
        /// <returns>Returns an instance of the <see cref="KatchaVerificationHelper"/> class.</returns>
        public static KatchaVerificationHelper GetKatchaVerificationHelper(this ControllerBase controller, string secretKey, string siteKey, string verificationUrl)
        {
            return new KatchaVerificationHelper(controller.HttpContext, secretKey, siteKey, verificationUrl);
        }
        /// <summary>
        /// Verifies whether the user's response to the Katcha request is correct.
        /// </summary>
        /// <param name="controller"></param>
        /// <param name="secretKey">The secret key required for making the Katcha verification request.</param>
        /// <param name="siteKey">The site key required for making the Katcha verification request.</param>
        /// <param name="verificationUrl">The verification Url required for making the Katcha verification request.</param>
        /// <returns>Returns the result as a value of the <see cref="KatchaVerificationResult"/> enum.</returns>

        public static KatchaVerificationResult VerifyKatchaResponse(this ControllerBase controller, string secretKey, string siteKey, string verificationUrl)
        {
            var verificationHelper = new KatchaVerificationHelper(controller.HttpContext, secretKey, siteKey, verificationUrl);
            return verificationHelper.VerifyKatchaResponse();
        }

        /// <summary>
        /// Verifies whether the user's response to the Katcha request is correct.
        /// <param name="controller"></param>
        /// <param name="secretKey">The secret key required for making the Katcha verification request.</param>
        /// <param name="siteKey">The site key required for making the Katcha verification request.</param>
        /// <param name="verificationUrl">The verification Url required for making the Katcha verification request.</param>
        /// </summary>
        /// <returns>Returns the result as a value of the <see cref="KatchaVerificationResult"/> enum.</returns>
        public static Task<KatchaVerificationResult> VerifyKatchaResponseAsync(this ControllerBase controller, string secretKey, string siteKey, string verificationUrl)
        {
            var verificationHelper = new KatchaVerificationHelper(controller.HttpContext, secretKey, siteKey, verificationUrl);
            return verificationHelper.VerifyKatchaResponseAsync();
        }

        /// <summary>
        /// Gets an instance of the <see cref="KatchaVerificationHelper"/> class that can be used to verify user's response to the Katcha's challenge. 
        /// </summary>
        /// <param name="controller">The <see cref="System.Web.Mvc.Controller"/> object to which the extension method is added to.</param>
        /// <returns>Returns an instance of the <see cref="KatchaVerificationHelper"/> class.</returns>
        public static KatchaVerificationHelper GetKatchaVerificationHelper(this ControllerBase controller)
        {
            var verificationHelper = CreateKatchaVerificationHelper(controller);
            return verificationHelper;
        }

        /// <summary>
        /// Verifies whether the user's response to the Katcha request is correct.
        /// </summary>
        /// <param name="controller"></param>
        /// <returns>Returns the result as a value of the <see cref="KatchaVerificationResult"/> enum.</returns>
        public static KatchaVerificationResult VerifyKatchaResponse(this ControllerBase controller)
        {
            var verificationHelper = CreateKatchaVerificationHelper(controller);
            return verificationHelper.VerifyKatchaResponse();
        }

        /// <summary>
        /// Verifies whether the user's response to the Katcha request is correct.
        /// </summary>
        /// <returns>Returns the result as a value of the <see cref="KatchaVerificationResult"/> enum.</returns>
        public static Task<KatchaVerificationResult> VerifyKatchaResponseAsync(this ControllerBase controller)
        {
            var verificationHelper = CreateKatchaVerificationHelper(controller);
            return verificationHelper.VerifyKatchaResponseAsync();
        }


        #endregion Public Methods

        #region Private Methods
        private static KatchaVerificationHelper CreateKatchaVerificationHelper(ControllerBase controller)
        {
            var config = KatchaConfigurationManager.GetConfiguration();
            return new KatchaVerificationHelper(controller.HttpContext, config.SecretKey, config.SiteKey, config.VerificationUrl);
        }
        #endregion
    }
}
