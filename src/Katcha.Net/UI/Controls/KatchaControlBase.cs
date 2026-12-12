using Katcha.Net.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace Katcha.Net.UI.Controls
{
    public abstract class KatchaControlBase : WebControl
    {
        [Bindable(true)]
        [Category("Behavior")]
        [Localizable(false)]
        public string SiteKey
        {
            get
            {
                if (true)
                {
                    if (ViewState["KatchaSiteKey"] == null)
                    {
                        var config = KatchaConfigurationManager.GetConfiguration();
                        ViewState["KatchaSiteKey"] = config.SiteKey;
                    }

                    return (String)ViewState["KatchaSiteKey"];
                }
            }
            set
            {
                ViewState["KatchaSiteKey"] = value;
            }
        }
        [Bindable(true)]
        [Category("Behavior")]
        [Localizable(false)]
        public string WidgetScriptUrl {
            get
            {
                if (true)
                {
                    if (ViewState["KatchaWidgetScriptUrl"] == null)
                    {
                        var config = KatchaConfigurationManager.GetConfiguration();
                        ViewState["KatchaWidgetScriptUrl"] = config.WidgetScriptUrl;
                    }

                    return (String)ViewState["KatchaWidgetScriptUrl"];
                }
            }
            set
            {
                ViewState["KatchaWidgetScriptUrl"] = value;
            }
        }
    }
}
