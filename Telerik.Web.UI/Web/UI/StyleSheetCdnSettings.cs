using System;
using System.ComponentModel;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// RadStyleSheetManager CDN settings
	/// </summary>
	// Token: 0x02001AAD RID: 6829
	public class StyleSheetCdnSettings : CdnSettings
	{
		// Token: 0x0601081A RID: 67610 RVA: 0x003B019A File Offset: 0x003AE39A
		internal StyleSheetCdnSettings()
			: base("StyleSheetCdnSettings", new StateBag())
		{
		}

		// Token: 0x0601081B RID: 67611 RVA: 0x003B01AC File Offset: 0x003AE3AC
		internal StyleSheetCdnSettings(string keyPrefix, StateBag ownerViewState)
			: base(keyPrefix, ownerViewState)
		{
		}

		/// <summary>
		/// Gets or sets a value indicating whether to use the Telerik CDN network to load control skins.
		/// </summary>
		/// <value>
		/// 	<see cref="F:Telerik.Web.UI.TelerikCdnMode.Disabled">TelerikCdnMode.Disabled</see> if the skins should be loaded from the assembly or registered manually;
		/// 	<see cref="F:Telerik.Web.UI.TelerikCdnMode.Enabled">TelerikCdnMode.Enabled</see> if the Telerik CDN should be used.
		/// 	<see cref="F:Telerik.Web.UI.TelerikCdnMode.Auto">TelerikCdnMode.Auto</see> value is determined from ScriptManager.EnableCdn for .NET 4.0; For earlier versions of ASP.NET the value is set to Disabled.
		/// </value>
		/// <remarks>
		/// 	<para>
		/// 	By default the Telerik CDN is not used. If you enable it the skins will be loaded from the Telerik CDN.
		/// 	</para>
		///
		/// 	<para>
		/// 	The Telerik CDN is hosted on Amazon CloudFront. This is a global content delivery service with edge
		/// 	locations in US, Europe and Asia. It automatically routes requests to the nearest location,
		/// 	so content is delivered with the best possible performance.
		/// 	</para>
		///
		/// 	<para>
		/// 	The Telerik CDN uses the following host names:
		/// 	</para>
		///
		/// 	<list type="table">
		/// 		<listheader>
		/// 			<term>Host name (HTTP)</term>
		/// 			<description>Served content</description>
		/// 		</listheader>
		/// 		<item>
		/// 			<term>aspnet-scripts.telerikstatic.com</term>
		/// 			<description>Telerik ASP.NET controls scripts</description>
		/// 		</item>
		/// 		<item>
		/// 			<term>aspnet-skins.telerikstatic.com</term>
		/// 			<description>Telerik ASP.NET controls skins and images</description>
		/// 		</item>
		/// 	</list>
		///
		/// 	<list type="table">
		/// 		<listheader>
		/// 			<term>Host name (HTTPS)</term>
		/// 			<description>Served content</description>
		/// 		</listheader>
		/// 		<item>
		/// 			<term>https://d2i2wahzwrm1n5.cloudfront.net</term>
		/// 			<description>Telerik ASP.NET controls scripts</description>
		/// 		</item>
		/// 		<item>
		/// 			<term>https://d35islomi5rx1v.cloudfront.net</term>
		/// 			<description>Telerik ASP.NET controls skins and images</description>
		/// 		</item>
		/// 	</list>
		///
		/// 	<para>
		/// 	RadStyleSheetManager only manages the control skins.
		/// 	See <see cref="T:Telerik.Web.UI.RadScriptManager">RadScriptManager</see> for enabling CDN support for the control scripts.
		/// 	</para>
		///
		/// 	<para>
		/// 	You can globally configure CDN-related settings from web.config by using the following application settings:
		/// 	</para>
		///
		/// 	<list type="table">
		/// 		<listheader>
		/// 			<term>Application setting</term>
		/// 			<description>Maps to</description>
		/// 		</listheader>
		/// 		<item>
		/// 			<term>Telerik.StyleSheetManager.TelerikCdn</term>
		/// 			<description>StyleSheetManager.CdnSettings.TelerikCdn</description>
		/// 		</item>
		/// 		<item>
		/// 			<term>Telerik.StyleSheetManager.TelerikCdn.BaseUrl</term>
		/// 			<description>StyleSheetManager.CdnSettings.BaseUrl</description>
		/// 		</item>
		/// 		<item>
		/// 			<term>Telerik.StyleSheetManager.TelerikCdn.BaseSecureUrl</term>
		/// 			<description>StyleSheetManager.CdnSettings.BaseSecureUrl</description>
		/// 		</item>
		/// 	</list>
		///
		/// 	<para>
		/// 	For example:
		/// 	</para>
		///
		/// 	<para>
		/// 		&lt;appSettings&gt;&lt;br /&gt;
		/// 		&lt;add key="Telerik.StyleSheetManager.TelerikCdn" value="Enabled" /&gt;&lt;br /&gt;
		/// 		&lt;add key="Telerik.StyleSheetManager.TelerikCdn.BaseUrl" value="http://myserver" /&gt;&lt;br /&gt;
		/// 		&lt;add key="Telerik.StyleSheetManager.TelerikCdn.BaseSecureUrl" value="https://myserver" /&gt;&lt;br /&gt;
		/// 		&lt;/appSettings&gt;&lt;br /&gt;
		/// 	</para>
		///
		/// 	<para>
		/// 	<strong>Note:</strong>
		/// 	Ensure that your customers have unlimited access to the <strong>telerikstatic.com</strong> domain before turning on this feature.
		/// 	</para>
		/// </remarks>
		// Token: 0x17005030 RID: 20528
		// (get) Token: 0x0601081C RID: 67612 RVA: 0x003B01B6 File Offset: 0x003AE3B6
		// (set) Token: 0x0601081D RID: 67613 RVA: 0x003B01BE File Offset: 0x003AE3BE
		[NotifyParentProperty(true)]
		[Description("Enables or disables the usage of the Telerik CDN for loading control skins.")]
		[Category("Behavior")]
		[DefaultValue(TelerikCdnMode.Auto)]
		public override TelerikCdnMode TelerikCdn
		{
			get
			{
				return base.TelerikCdn;
			}
			set
			{
				base.TelerikCdn = value;
			}
		}

		/// <summary>
		/// Gets or sets the base URL of the CDN that hosts the control skins.
		/// </summary>
		/// <value>
		/// The base URL of the CDN for HTTP connections. The default value is <strong>http://aspnet-skins.telerikstatic.com</strong>
		/// </value>
		/// <remarks>
		/// 	<para>
		/// 	In order to obtain the URL for a specific resource, RadStyleSheetManager will combine the
		/// 	base URL with the suite name (ajax) and the current version.
		/// 	For example: http://aspnet-skins.telerikstatic.com/ajax/2009.3.1207/Default/Menu.Default.css
		/// 	</para>
		///
		/// 	<para>
		/// 	If the browser supports it, the RadScriptManager will serve a gzip compressed version from the "ajaxz" folder.
		/// 	</para>
		///
		/// 	See <see cref="P:Telerik.Web.UI.StyleSheetCdnSettings.TelerikCdn">TelerikCdn</see> for detailed description of the Telerik CDN network.
		/// </remarks>
		// Token: 0x17005031 RID: 20529
		// (get) Token: 0x0601081E RID: 67614 RVA: 0x003B01C7 File Offset: 0x003AE3C7
		// (set) Token: 0x0601081F RID: 67615 RVA: 0x003B01E7 File Offset: 0x003AE3E7
		[DefaultValue("http://aspnet-skins.telerikstatic.com")]
		[Description("Base URL of the CDN that hosts the control skins.")]
		[Category("Behavior")]
		[NotifyParentProperty(true)]
		public override string BaseUrl
		{
			get
			{
				return (string)(base.ViewState["BaseUrl"] ?? "http://aspnet-skins.telerikstatic.com");
			}
			set
			{
				base.ViewState["BaseUrl"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the base secure (HTTPS) URL of the CDN that hosts the control skins.
		/// </summary>
		/// <value>
		/// The base secure (HTTPS) URL of the CDN for HTTP connections. The default value is <strong>https://d35islomi5rx1v.cloudfront.net</strong>
		/// </value>
		/// <remarks>
		/// 	<para>
		/// 	The BaseSecureUrl will be used when the page is served over a secure connection.
		/// 	</para>
		///
		/// 	<para>
		/// 	In order to obtain the URL for a specific resource, RadStyleSheetManager will combine the
		/// 	base URL with the suite name (ajax) and the current version.
		/// 	For example: https://d35islomi5rx1v.cloudfront.net/ajax/2009.3.1207/Default/Menu.Default.css
		/// 	</para>
		///
		/// 	<para>
		/// 	If the browser supports it, the RadStyleSheetManager will serve a gzip compressed version from the "ajaxz" folder.
		/// 	</para>
		///
		/// 	See <see cref="P:Telerik.Web.UI.StyleSheetCdnSettings.TelerikCdn">TelerikCdn</see> for detailed description of the Telerik CDN network.
		/// </remarks>
		// Token: 0x17005032 RID: 20530
		// (get) Token: 0x06010820 RID: 67616 RVA: 0x003B01FA File Offset: 0x003AE3FA
		// (set) Token: 0x06010821 RID: 67617 RVA: 0x003B021A File Offset: 0x003AE41A
		[DefaultValue("https://d35islomi5rx1v.cloudfront.net")]
		[Category("Behavior")]
		[NotifyParentProperty(true)]
		[Description("Base secure (HTTPS) URL of the CDN that hosts the control skins.")]
		public override string BaseSecureUrl
		{
			get
			{
				return (string)(base.ViewState["BaseSecureUrl"] ?? "https://d35islomi5rx1v.cloudfront.net");
			}
			set
			{
				base.ViewState["BaseSecureUrl"] = value;
			}
		}

		// Token: 0x17005033 RID: 20531
		// (get) Token: 0x06010822 RID: 67618 RVA: 0x003B022D File Offset: 0x003AE42D
		protected override string TelerikCdnAppSettingsKey
		{
			get
			{
				return "Telerik.StyleSheetManager.TelerikCdn";
			}
		}

		// Token: 0x17005034 RID: 20532
		// (get) Token: 0x06010823 RID: 67619 RVA: 0x003B0234 File Offset: 0x003AE434
		protected override string BaseUrlAppSettingsKey
		{
			get
			{
				return "Telerik.StyleSheetManager.TelerikCdn.BaseUrl";
			}
		}

		// Token: 0x17005035 RID: 20533
		// (get) Token: 0x06010824 RID: 67620 RVA: 0x003B023B File Offset: 0x003AE43B
		protected override string BaseSecureUrlAppSettingsKey
		{
			get
			{
				return "Telerik.StyleSheetManager.TelerikCdn.BaseSecureUrl";
			}
		}

		// Token: 0x17005036 RID: 20534
		// (get) Token: 0x06010825 RID: 67621 RVA: 0x003B0242 File Offset: 0x003AE442
		protected override string TelerikCombinedResourceAppSettingsKey
		{
			get
			{
				return "Telerik.StyleSheetManager.TelerikCdn.CombinedResource";
			}
		}
	}
}
