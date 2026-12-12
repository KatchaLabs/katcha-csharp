<h1>Katcha library for .NET</h1>
Katcha for .NET is one of the most popular and well-documented Katcha libraries used by thousands of .NET developers in their ASP.NET web applications. </a>.
<h2>Highlights</h2>
<p>The following are the highlights of the library:</p>
<ul>
    <li>Renders Katcha widget and verifies Katcha response with minimal amount of code</li>
    <li>Provides Katcha web control (ASP.NET Web Forms for .NET Framework 4.5 and above</li>
    <li>Provides HTML helper to quickly render Katcha widget (ASP.NET MVC 5 / ASP.NET Core 3.1 and above)
    <li>One of the most well-documented Katcha libraries in the open source community</li>
</ul>
<h2>How to Use Katcha for .NET: Step-by-Step</h2>
<h3>Creating a Katcha API Key</h3>
<p>Before you can use Katcha in your web application, you must first create a Katcha API key (a pair of site and secret keys). Creating Katcha API key is very straight-forward. Steps are explained <a href="https://docs.katcha.eu/">here</a></p>
<ol>
    <li>After Signing Up please copy <strong>Site Key</strong> and <strong>Secret Key</strong> which you would need to specify in your application's web.config file.</li>
</ol>
<h3>Installation</h3>
<p>The best and the recommended way to install the latest version of Katcha for .NET is through Nuget. From the <a href="http://docs.nuget.org/consume/package-manager-console">Nuget's Package Manager Console</a> in your Visual Studio .NET IDE, simply execute the following command:</p>
<p>DotNet Framework</p>
<pre><code>PM&gt; Install-Package Katcha.Net</code></pre>
<p>DotNet Core Framework</p>
<pre><code>PM&gt; Install-Package Katcha.NetCore</code></pre>
<h3>Set Configuration</h3>
<p><strong>ASP.NET Web Forms / ASP.NET MVC 5</strong></p>
<p>In the <strong>appSettings</strong> section of your <strong>web.config</strong> file, add the following keys:</p>
<pre><code>&lt;appSettings&gt;
&lt;add key="KatchaSiteKey" value="Your site key" /&gt;
&lt;add key="KatchaSecretKey" value="Your secret key" /&gt;
&lt;add key="KatchaVerificationUrl" value="Katcha Verification URL (https://verify.example/verify)" /&gt;
&lt;add key="KatchaWidgetScriptUrl" value="Katcha widget script url (https://widget.katcha.eu/1/api.js)" /&gt;
&lt;/appSettings&gt;
</code></pre>
<p><strong>ASP.NET Core</strong></p>
<p>In <strong>appsettings.json</strong>, add the following JSON properties:</p>
<pre><code>"Katcha":{ 
    "SiteKey": "Your site key",
    "SecretKey": "Your secret key",
    "VerificationUrl": "Katcha Verification URL (https://verify.example/verify)",
    "WidgetScriptUrl": "Katcha widget script url (https://widget.katcha.eu/1/api.js)"
} 
</code></pre>
<p>In the <strong>ConfigureServices</strong> method of the <strong>Startup</strong> class, add the following line of code:</p>
<pre><code class="language-cs">using Katcha.NetCore.Configuration;
...
KatchaConfigurationManager.SetConfiguration(Configuration);</pre></code>
<h3>Render Katcha Widget</h3>
<p>You can either use the Katcha.Net.UI.Controls.KatchaWidget web control (ASP.NET Web Forms) or call the KatchaWidget method of HTML helper (ASP.NET MVC 5 / ASP.NET Core) to render Katcha widget:</p>
<p><strong>ASP.NET Web Forms</strong></p>
<pre><code>&lt;%@ Register Assembly="Katcha.Net" Namespace="Katcha.Net.UI.Controls" TagPrefix="cc1" %&gt;
...
&lt;cc1:KatchaWidget ID="Katcha1" runat="server" /&gt;
</code></pre>
<p><strong>ASP.NET MVC 5</strong></p>
<pre><code>@using Katcha.Net.Mvc;</code></pre>

<p><strong>ASP.NET Core</strong></p>
<pre><code>@using Katcha.NetCore.Mvc;</code></pre>

<p><strong>Both Asp .Net and ASP.NET Core</strong></p>
<pre><code>
...
@Html.KatchaWidget()
</code></pre>

<p>The above code by default renders both the API script as well as the widget. There are times when you want to render the API script and the widget separately such as the need to render multiple widgets on a page. The following is an example of how to achieve this:</p>
<p><strong>ASP.NET Web Forms</strong></p>
<pre><code>&lt;%@ Register Assembly="Katcha.Net" Namespace="Katcha.Net.UI.Controls" TagPrefix="cc1" %&gt;
...
&lt;cc1:KatchaApiScript ID="KatchaApiScript1" runat="server" /&gt;
&lt;cc1:KatchaWidget ID="KatchaWidget1" RenderApiScript="false" runat="server" /&gt;
&lt;cc1:KatchaWidget ID="KatchaWidget2" RenderApiScript="false" runat="server" /&gt;
</code></pre>
<p><strong>ASP.NET MVC 5</strong></p>
<pre><code>@using Katcha.Net.Mvc;</code></pre>

<p><strong>ASP.NET Core</strong></p>
<pre><code>@using Katcha.NetCore.Mvc;</code></pre>

<p><strong>Both Asp .Net and ASP.NET Core</strong></p>
<pre><code>
...
@Html.KatchaApiScript()
@Html.KatchaWidget(rednderApiScript:false)
@Html.KatchaWidget(rednderApiScript:false)
</code></pre>

<h3>Verify Katcha Response</h3>
<p>When your end-user submits the form that contains the Katcha widget, you can easily verify Katcha response with few lines of code:</p>
<p><strong>ASP.NET Web Form</strong></p>
<pre><code class="language-cs">if (String.IsNullOrEmpty(Katcha1.Response))
{
    lblMessage.Text = "Captcha cannot be empty.";
}
else
{
    var result = Katcha1.Verify();
    if (result.Success)
    {
        Response.Redirect("Welcome.aspx");
    }
    else
    {
        lblMessage.Text = "Error(s): Challenge is not solved properly";
    }
}
</code></pre>
<p><strong>ASP.NET MVC 5 </strong></p>
<pre><code class="language-cs">using Katcha.Net.Mvc;</code></pre>
<p><strong>ASP.NET Core</strong></p>
<pre><code class="language-cs">using Katcha.NetCore.Mvc;</code></pre>

<p><strong>Both Asp .Net and ASP.NET Core</strong></p>
<pre><code>
...

if (!this.VerifyKatchaResponse().Success)
{
    ModelState.AddModelError("", "Incorrect captcha answer.");
}

//Or Method Two
KatchaVerificationHelper KatchaHelper = this.GetKatchaVerificationHelper();
if (String.IsNullOrEmpty(KatchaHelper.Response))
{
    ModelState.AddModelError("", "Captcha answer cannot be empty.");
    return View(model);
}
KatchaVerificationResult KatchaResult = KatchaHelper.VerifyKatchaResponse();
if (!KatchaResult.Success)
{
    ModelState.AddModelError("", "Incorrect captcha answer.");
}

</code></pre>
<h2>Attributes</h2>
<p>The attributes are used to control the behavior and appearance of the Katcha widget. They are specified in one of the three ways:</p>
<ul>
    <li>As API parameters (ASP.NET MVC and ASP.NET Core helper methods)</li>
    <li>As properties of a web control (ASP.NET Web Control)</li>
    <li>Configuration (web.config / appsettings.json)
</ul>
<p>Assigning a value through method or property takes precedence over configuration. Of course, you don't need to set any attribute anywhere unless its requried. The following is the entire list of the attributes:</p>
<table>
    <tr>
        <th>Attribute</th>
        <th>Description</th>
        <th>Type</th>
        <th>Values</th>
        <th>Default Value</th>
        <th>Configuration Key</th>
        <th>Required</th>
    </tr>    
    <tr>
        <td><strong>Site Key</strong></td>
        <td>Site key for Katcha. It is required for rendering the widget.</td>
        <td><code>String</code></td>        
        <td><em>The site key associated with the site you register in <a href="https://www.google.com/Katcha/admin">Google Katcha Admin Console</a>.</em></td>
        <td><em>No default value. Must be provided.</em</td>
        <td><code>SiteKey</td>
        <td>Yes</td>
    </tr>    
    <tr>
        <td><strong>Secret Key</strong></td>
        <td>Secret key for the Katcha. It is required for verifying Katcha response.</td>
        <td><code>String</code></td>
        <td><em>The secret key associated with the site you register in <a href="https://www.google.com/Katcha/admin">Google Katcha Admin Console</a>.</em></td>
        <td><em>No default value. Must be provided.</em</td>
        <td><code>SecretKey</td>
        <td>Yes</td>
    </tr>      
    <tr>
        <td><strong>Verification URL</strong></td>
        <td>Katcha URL to be called in back-end and check wether challenge is solved properly or not</td>
        <td><code>String</code></td>
        <td>-</td>
        <td>No default value. Must be provided.</td>
        <td><code>VerificationUrl</td>
        <td>Yes</td>
    </tr>      
    <tr>
        <td><strong>Widget Script URL</strong></td>
        <td>Katcha URL from which front-end scripts are downloaded</td>
        <td><code>String</code></td>
        <td>-</td>
        <td>No default value. Must be provided.</td>
        <td><code>KatchaLanguage</code></td>
        <td>Yes</td>
    </tr>    
</table>
<h2>Tooling</h2>
<p>The current version of the repo is created using <a href="https://visualstudio.microsoft.com/vs/community/">Microsoft Visual Studio 2019 Community Edition</a> with <a href="https://dotnet.microsoft.com/download/dotnet-framework/net45" target="_blank">.NET Framework 4.5</a> and <a href="https://dotnet.microsoft.com/download/dotnet-core/3.1">.NET Core 3.1</a> as compilation targets.
<h2>Issues</h2>
If you find a bug in the library or you have an idea about a new feature, please try to search in the existing list of <a href="https://docs.katcha.eu/plugins">issues</a>. If the bug or idea is not listed and addressed there, please <a href="https://docs.katcha.eu/plugins">open a new issue</a>.
