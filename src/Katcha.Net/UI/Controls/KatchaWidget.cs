using Katcha.Core;
using Katcha.Net.Configuration;
using Katcha.NetCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;

namespace Katcha.Net.UI.Controls
{
    [ToolboxData("<{0}:KatchaWidget runat=server></{0}:KatchaWidget>")]
    public class KatchaWidget : KatchaControlBase
    {
        #region Fields

        private KatchaVerificationHelper _verificationHelper = null;

        #endregion Fields

        #region Properties

        /// <summary>
        /// Gets or sets the secret key of the Katcha widget.
        /// </summary>
        /// <remarks>The value of the <see cref="SecretKey"/> property is required when Katcha response is to be verified. The key can be set either directly through this property or as an appSettings key (Katcha:secretkey) in the application configuration file.</remarks>
        [Bindable(true)]
        [Category("Behavior")]
        [Localizable(false)]
        public string SecretKey
        {
            get
            {
                if (ViewState["KatchaSecretKey"] == null)
                {
                    var config = KatchaConfigurationManager.GetConfiguration();
                    ViewState["KatchaSecretKey"] = config.SecretKey;
                }

                return (String)ViewState["KatchaSecretKey"];
            }
            set
            {
                ViewState["KatchaSecretKey"] = value;
            }
        }

        /// <summary>
        /// Gets or sets the Verification URL of the Katcha widget.
        /// </summary>
        /// <remarks>The value of the <see cref="SecretKey"/> property is required when Katcha response is to be verified. The key can be set either directly through this property or as an appSettings key (Katcha:secretkey) in the application configuration file.</remarks>
        [Bindable(true)]
        [Category("Behavior")]
        [Localizable(false)]
        public string VerificationUrl
        {
            get
            {
                if (ViewState["KatchaVerification"] == null)
                {
                    var config = KatchaConfigurationManager.GetConfiguration();
                    ViewState["KatchaVerification"] = config.VerificationUrl;
                }

                return (String)ViewState["KatchaVerification"];
            }
            set
            {
                ViewState["KatchaVerification"] = value;
            }
        }

        /// <summary>
        /// Determines whether to render API script.
        /// </summary>
        /// <remarks>The default value is true.</remarks>
        [Bindable(true)]
        [Category("Behavior")]
        [DefaultValue(true)]
        [Localizable(false)]
        public bool RenderApiScript
        {
            get
            {
                if (ViewState["KatchaRenderApiScript"] == null)
                {
                    ViewState["KatchaRenderApiScript"] = true;
                }

                return (bool)ViewState["KatchaRenderApiScript"];
            }

            set
            {
                ViewState["KatchaRenderApiScript"] = value;
            }
        }

        /// <summary>
        /// Gets the user's response to the Katcha challenge.
        /// </summary>
        [Bindable(true)]
        [Category("Data")]
        [Localizable(false)]
        public string Response
        {
            get
            {
                if (_verificationHelper != null)
                {
                    return _verificationHelper.Response;
                }

                return String.Empty;
            }
        }

        #endregion Properties

        #region Control Events

        /// <summary>
        /// Calls the OnLoad method of the parent class <see cref="System.Web.UI.WebControls.WebControl"/> and initializes the internal state of the <see cref="KatchaWidget"/> control for verification of the user's response to the Katcha challenge.
        /// </summary>
        /// <param name="e">The <see cref="EventArgs"/> object passed to the Load event of the control.</param>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (this.Page.IsPostBack)
            {
                _verificationHelper = new KatchaVerificationHelper(SecretKey, SiteKey, VerificationUrl);
            }
        }

        /// <summary>
        /// Redners the HTML output. This method is automatically called by ASP.NET during the rendering process.
        /// </summary>
        /// <param name="output">The output object to which the method will write HTML to.</param>
        /// <exception cref="InvalidOperationException">The exception is thrown if the public key is not set.</exception>
        protected override void RenderContents(HtmlTextWriter output)
        {
            if (this.DesignMode)
            {
                output.Write("<p>Katcha Control</p>");
            }
            else
            {
                var htmlHelper = new KatchaHtmlHelper(SiteKey, WidgetScriptUrl);
                output.Write(htmlHelper.CreateWidgetHtml(RenderApiScript));
            }
        }

        #endregion Control Events

        #region Public Methods

        /// <summary>
        /// Verifies the user's answer to the Katcha challenge.
        /// </summary>
        /// <returns>Returns the verification result as <see cref="KatchaVerificationResult"/> enum value.</returns>
        ///<exception cref="InvalidOperationException">The private key is null or empty.</exception>
        ///<exception cref="System.Net.WebException">The time-out period for the Katcha verification request expired.</exception>
        public KatchaVerificationResult Verify()
        {
            if (_verificationHelper == null)
            {
                _verificationHelper = new KatchaVerificationHelper(SecretKey, SiteKey, VerificationUrl);
            }

            return _verificationHelper.VerifyKatchaResponse();
        }

        /// <summary>
        /// Verifies the user's answer to the Katcha challenge.
        /// </summary>
        /// <returns>Returns the verification result as <see cref="KatchaVerificationResult"/> enum value.</returns>
        ///<exception cref="InvalidOperationException">The private key is null or empty.</exception>
        ///<exception cref="System.Net.WebException">The time-out period for the Katcha verification request expired.</exception>
        public Task<KatchaVerificationResult> VerifyAsync()
        {
            if (_verificationHelper == null)
            {
                _verificationHelper = new KatchaVerificationHelper(SecretKey, SiteKey, VerificationUrl);
            }

            return _verificationHelper.VerifyKatchaResponseAsync();
        }

        #endregion Public Methods
    }
}
