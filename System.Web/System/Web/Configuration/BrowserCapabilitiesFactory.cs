using System;
using System.Collections;
using System.Collections.Specialized;
using System.Web.UI;

namespace System.Web.Configuration
{
	/// <summary>Provides methods used internally by the configuration system to produce request-specific instances of the <see cref="T:System.Web.HttpBrowserCapabilities" /> class that are publicly accessed through the ASP.NET-intrinsic <see langword="Request.Browser" /> property.</summary>
	// Token: 0x020006A4 RID: 1700
	public class BrowserCapabilitiesFactory : BrowserCapabilitiesFactoryBase
	{
		/// <summary>Used internally by the configuration system to produce request-specific instances of the <see cref="T:System.Web.HttpBrowserCapabilities" /> class that are publicly accessed through the ASP.NET-intrinsic <see langword="Request.Browser" /> property.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051D6 RID: 20950 RVA: 0x0011B868 File Offset: 0x00119A68
		public override void ConfigureBrowserCapabilities(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			this.DefaultProcess(headers, browserCaps);
			if (!base.IsBrowserUnknown(browserCaps))
			{
				return;
			}
			this.DefaultDefaultProcess(headers, browserCaps);
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Ie gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051D7 RID: 20951 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void IeProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Ie browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Ie browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051D8 RID: 20952 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void IeProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x060051D9 RID: 20953 RVA: 0x0011B888 File Offset: 0x00119A88
		private bool IeProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "MSIE (?'version'(?'major'\\d+)(\\.(?'minor'\\d+)?)(?'letters'\\w*))(?'extra'[^)]*)"))
			{
				return false;
			}
			text = browserCaps[string.Empty];
			bool flag = regexWorker.ProcessRegex(text, "IEMobile");
			if (flag)
			{
				return false;
			}
			regexWorker.ProcessRegex(browserCaps[string.Empty], "Trident/(?'layoutVersion'\\d+)");
			capabilities["browser"] = "IE";
			capabilities["layoutEngine"] = "Trident";
			capabilities["layoutEngineVersion"] = regexWorker["${layoutVersion}"];
			capabilities["extra"] = regexWorker["${extra}"];
			capabilities["isColor"] = "true";
			capabilities["letters"] = regexWorker["${letters}"];
			capabilities["majorversion"] = regexWorker["${major}"];
			capabilities["minorversion"] = regexWorker["${minor}"];
			capabilities["screenBitDepth"] = "8";
			capabilities["type"] = regexWorker["IE${major}"];
			capabilities["version"] = regexWorker["${version}"];
			browserCaps.AddBrowser("IE");
			this.IeProcessGateways(headers, browserCaps);
			this.IebetaProcess(headers, browserCaps);
			bool flag2 = true;
			if (!this.Ie6plusProcess(headers, browserCaps))
			{
				flag2 = false;
			}
			this.IeProcessBrowsers(flag2, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Microsoft Internet Explorer version 6 and later gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051DA RID: 20954 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Ie6plusProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Microsoft Internet Explorer version 6 and later browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Internet Explorer version 6 and later browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051DB RID: 20955 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Ie6plusProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x060051DC RID: 20956 RVA: 0x0011BA08 File Offset: 0x00119C08
		private bool Ie6plusProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = (string)capabilities["majorversion"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "^[6-9]|\\d{2,}$"))
			{
				return false;
			}
			capabilities["jscriptversion"] = "5.6";
			capabilities["msdomversion"] = regexWorker["${majorversion}.${minorversion}"];
			capabilities["ExchangeOmaSupported"] = "true";
			capabilities["activexcontrols"] = "true";
			capabilities["backgroundsounds"] = "true";
			capabilities["javaapplets"] = "true";
			capabilities["supportsVCard"] = "true";
			capabilities["supportsAccessKeyAttribute"] = "true";
			capabilities["vbscript"] = "true";
			browserCaps.AddBrowser("IE6Plus");
			this.Ie6plusProcessGateways(headers, browserCaps);
			bool flag = true;
			if (!this.Ie6to9Process(headers, browserCaps) && !this.Ie10plusProcess(headers, browserCaps))
			{
				flag = false;
			}
			this.Ie6plusProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Ie6to9 gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051DD RID: 20957 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Ie6to9ProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Ie6to9 browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Ie6to9 browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051DE RID: 20958 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Ie6to9ProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x060051DF RID: 20959 RVA: 0x0011BB14 File Offset: 0x00119D14
		private bool Ie6to9Process(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = (string)capabilities["majorversion"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "^[6-9]$"))
			{
				return false;
			}
			browserCaps.AddBrowser("IE6to9");
			this.Ie6to9ProcessGateways(headers, browserCaps);
			bool flag = true;
			if (!this.Ie7Process(headers, browserCaps) && !this.Ie8Process(headers, browserCaps) && !this.Ie9Process(headers, browserCaps))
			{
				flag = false;
			}
			this.Ie6to9ProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the IE7 gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051E0 RID: 20960 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Ie7ProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the IE7 browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the IE7 browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051E1 RID: 20961 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Ie7ProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x060051E2 RID: 20962 RVA: 0x0011BB94 File Offset: 0x00119D94
		private bool Ie7Process(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = (string)capabilities["majorversion"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "^7$"))
			{
				return false;
			}
			capabilities["jscriptversion"] = "5.7";
			browserCaps.AddBrowser("IE7");
			this.Ie7ProcessGateways(headers, browserCaps);
			bool flag = false;
			this.Ie7ProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the IE8 gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051E3 RID: 20963 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Ie8ProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the IE8 browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the IE8 browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051E4 RID: 20964 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Ie8ProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x060051E5 RID: 20965 RVA: 0x0011BC04 File Offset: 0x00119E04
		private bool Ie8Process(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = (string)capabilities["majorversion"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "^8$"))
			{
				return false;
			}
			capabilities["jscriptversion"] = "6.0";
			browserCaps.AddBrowser("IE8");
			this.Ie8ProcessGateways(headers, browserCaps);
			bool flag = false;
			this.Ie8ProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Microsoft Internet Explorer version 9 gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051E6 RID: 20966 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Ie9ProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Microsoft Internet Explorer version 9 and later browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Internet Explorer version 9 browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051E7 RID: 20967 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Ie9ProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x060051E8 RID: 20968 RVA: 0x0011BC74 File Offset: 0x00119E74
		private bool Ie9Process(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = (string)capabilities["majorversion"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "^9$"))
			{
				return false;
			}
			capabilities["jscriptversion"] = "6.0";
			browserCaps.AddBrowser("IE9");
			this.Ie9ProcessGateways(headers, browserCaps);
			bool flag = false;
			this.Ie9ProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Microsoft Internet Explorer version 10 and later gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051E9 RID: 20969 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Ie10plusProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Microsoft Internet Explorer version 10 and later browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Internet Explorer 10 and later browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051EA RID: 20970 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Ie10plusProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x060051EB RID: 20971 RVA: 0x0011BCE4 File Offset: 0x00119EE4
		private bool Ie10plusProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = (string)capabilities["majorversion"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "\\d{2,}"))
			{
				return false;
			}
			capabilities["jscriptversion"] = "6.0";
			browserCaps.AddBrowser("IE10Plus");
			this.Ie10plusProcessGateways(headers, browserCaps);
			bool flag = false;
			this.Ie10plusProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Iebeta gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051EC RID: 20972 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void IebetaProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Iebeta browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Iebeta browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051ED RID: 20973 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void IebetaProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x060051EE RID: 20974 RVA: 0x0011BD54 File Offset: 0x00119F54
		private bool IebetaProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = (string)capabilities["letters"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "^([bB]|ab)"))
			{
				return false;
			}
			capabilities["beta"] = "true";
			this.IebetaProcessGateways(headers, browserCaps);
			bool flag = false;
			this.IebetaProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>[Supported in the .NET Framework 4.5.1 and later versions] Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Internetexplorer gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051EF RID: 20975 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void InternetexplorerProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>[Supported in the .NET Framework 4.5.1 and later versions] Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Internetexplorer browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Internetexplorer browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051F0 RID: 20976 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void InternetexplorerProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x060051F1 RID: 20977 RVA: 0x0011BDB8 File Offset: 0x00119FB8
		private bool InternetexplorerProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Trident/(?'layoutVersion'[7-9]|0*[1-9]\\d+)(\\.\\d+)?;(.*;)?\\s*rv:(?'version'(?'major'\\d+)(\\.(?'minor'\\d+)))"))
			{
				return false;
			}
			text = browserCaps[string.Empty];
			bool flag = regexWorker.ProcessRegex(text, "IEMobile");
			if (flag)
			{
				return false;
			}
			flag = regexWorker.ProcessRegex(text, "MSIE ");
			if (flag)
			{
				return false;
			}
			capabilities["browser"] = "InternetExplorer";
			capabilities["version"] = regexWorker["${version}"];
			capabilities["majorversion"] = regexWorker["${major}"];
			capabilities["minorversion"] = regexWorker["${minor}"];
			capabilities["layoutEngine"] = "Trident";
			capabilities["layoutEngineVersion"] = regexWorker["${layoutVersion}"];
			capabilities["type"] = regexWorker["InternetExplorer${major}"];
			browserCaps.AddBrowser("InternetExplorer");
			this.InternetexplorerProcessGateways(headers, browserCaps);
			bool flag2 = false;
			this.InternetexplorerProcessBrowsers(flag2, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Blackberry gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051F2 RID: 20978 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void BlackberryProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Blackberry browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Blackberry browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051F3 RID: 20979 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void BlackberryProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x060051F4 RID: 20980 RVA: 0x0011BED0 File Offset: 0x0011A0D0
		private bool BlackberryProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "BlackBerry(?'deviceName'\\w+)/(?'version'(?'major'\\d+)(\\.(?'minor'\\d+)?)\\w*)"))
			{
				return false;
			}
			capabilities["layoutEngine"] = "BlackBerry";
			capabilities["browser"] = "BlackBerry";
			capabilities["majorversion"] = regexWorker["${major}"];
			capabilities["minorversion"] = regexWorker["${minor}"];
			capabilities["type"] = regexWorker["BlackBerry${major}"];
			capabilities["mobileDeviceModel"] = regexWorker["${deviceName}"];
			capabilities["isMobileDevice"] = "true";
			capabilities["version"] = regexWorker["${version}"];
			capabilities["ecmascriptversion"] = "3.0";
			capabilities["javascript"] = "true";
			capabilities["javascriptversion"] = "1.3";
			capabilities["w3cdomversion"] = "1.0";
			capabilities["supportsAccesskeyAttribute"] = "true";
			capabilities["tagwriter"] = "System.Web.UI.HtmlTextWriter";
			capabilities["cookies"] = "true";
			capabilities["frames"] = "true";
			capabilities["javaapplets"] = "true";
			capabilities["supportsCallback"] = "true";
			capabilities["supportsDivNoWrap"] = "false";
			capabilities["supportsFileUpload"] = "true";
			capabilities["supportsMultilineTextBoxDisplay"] = "true";
			capabilities["supportsXmlHttp"] = "true";
			capabilities["tables"] = "true";
			capabilities["canInitiateVoiceCall"] = "true";
			browserCaps.AddBrowser("BlackBerry");
			this.BlackberryProcessGateways(headers, browserCaps);
			bool flag = false;
			this.BlackberryProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Opera gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051F5 RID: 20981 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void OperaProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Opera browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Opera browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051F6 RID: 20982 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void OperaProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x060051F7 RID: 20983 RVA: 0x0011C0C8 File Offset: 0x0011A2C8
		private bool OperaProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Opera[ /](?'version'(?'major'\\d+)(\\.(?'minor'\\d+)?)(?'letters'\\w*))"))
			{
				return false;
			}
			regexWorker.ProcessRegex(browserCaps[string.Empty], "Presto/(?'layoutVersion'\\d+)");
			capabilities["browser"] = "Opera";
			capabilities["majorversion"] = regexWorker["${major}"];
			capabilities["minorversion"] = regexWorker["${minor}"];
			capabilities["type"] = regexWorker["Opera${major}"];
			capabilities["version"] = regexWorker["${version}"];
			capabilities["layoutEngine"] = "Presto";
			capabilities["layoutEngineVersion"] = regexWorker["${layoutVersion}"];
			capabilities["ecmascriptversion"] = "3.0";
			capabilities["javascript"] = "true";
			capabilities["javascriptversion"] = "1.5";
			capabilities["letters"] = regexWorker["${letters}"];
			capabilities["w3cdomversion"] = "1.0";
			capabilities["tagwriter"] = "System.Web.UI.HtmlTextWriter";
			capabilities["cookies"] = "true";
			capabilities["frames"] = "true";
			capabilities["javaapplets"] = "true";
			capabilities["supportsAccesskeyAttribute"] = "true";
			capabilities["supportsCallback"] = "true";
			capabilities["supportsFileUpload"] = "true";
			capabilities["supportsMultilineTextBoxDisplay"] = "true";
			capabilities["supportsXmlHttp"] = "true";
			capabilities["tables"] = "true";
			capabilities["inputType"] = "keyboard";
			capabilities["isColor"] = "true";
			capabilities["isMobileDevice"] = "false";
			capabilities["maximumRenderedPageSize"] = "300000";
			capabilities["screenBitDepth"] = "8";
			capabilities["supportsBold"] = "true";
			capabilities["supportsCss"] = "true";
			capabilities["supportsDivNoWrap"] = "true";
			capabilities["supportsFontName"] = "true";
			capabilities["supportsFontSize"] = "true";
			capabilities["supportsImageSubmit"] = "true";
			capabilities["supportsItalic"] = "true";
			browserCaps.AddBrowser("Opera");
			this.OperaProcessGateways(headers, browserCaps);
			this.OperaminiProcess(headers, browserCaps);
			this.OperamobileProcess(headers, browserCaps);
			bool flag = true;
			if (!this.Opera8plusProcess(headers, browserCaps))
			{
				flag = false;
			}
			this.OperaProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Opera Mini gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051F8 RID: 20984 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void OperaminiProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Opera Mini browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Opera Mini browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051F9 RID: 20985 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void OperaminiProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x060051FA RID: 20986 RVA: 0x0011C39C File Offset: 0x0011A59C
		private bool OperaminiProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Opera Mini"))
			{
				return false;
			}
			capabilities["isMobileDevice"] = "true";
			this.OperaminiProcessGateways(headers, browserCaps);
			bool flag = false;
			this.OperaminiProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Opera Mobile gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051FB RID: 20987 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void OperamobileProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Opera Mobile browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Opera Mobile browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051FC RID: 20988 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void OperamobileProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x060051FD RID: 20989 RVA: 0x0011C3FC File Offset: 0x0011A5FC
		private bool OperamobileProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Opera Mobi"))
			{
				return false;
			}
			capabilities["isMobileDevice"] = "true";
			this.OperamobileProcessGateways(headers, browserCaps);
			bool flag = false;
			this.OperamobileProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Opera version 8 and later gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051FE RID: 20990 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Opera8plusProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Opera version 8 and later browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Opera version 8 and later browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x060051FF RID: 20991 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Opera8plusProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005200 RID: 20992 RVA: 0x0011C45C File Offset: 0x0011A65C
		private bool Opera8plusProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = (string)capabilities["majorversion"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "^[8-9]|\\d{2,}$"))
			{
				return false;
			}
			capabilities["supportsMaintainScrollPositionOnPostback"] = "true";
			browserCaps.AddBrowser("Opera8Plus");
			this.Opera8plusProcessGateways(headers, browserCaps);
			bool flag = true;
			if (!this.Opera8to9Process(headers, browserCaps) && !this.Opera10Process(headers, browserCaps))
			{
				flag = false;
			}
			this.Opera8plusProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Opera8to9 gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005201 RID: 20993 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Opera8to9ProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Opera8to9 browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Opera8to9 browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005202 RID: 20994 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Opera8to9ProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005203 RID: 20995 RVA: 0x0011C4E4 File Offset: 0x0011A6E4
		private bool Opera8to9Process(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = (string)capabilities["majorversion"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "^[8-9]$"))
			{
				return false;
			}
			text = (string)capabilities["Version"];
			bool flag = regexWorker.ProcessRegex(text, "^9.80$");
			if (flag)
			{
				return false;
			}
			browserCaps.AddBrowser("Opera8to9");
			this.Opera8to9ProcessGateways(headers, browserCaps);
			bool flag2 = false;
			this.Opera8to9ProcessBrowsers(flag2, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Opera10 gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005204 RID: 20996 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Opera10ProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Opera10 browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Opera10 browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005205 RID: 20997 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Opera10ProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005206 RID: 20998 RVA: 0x0011C568 File Offset: 0x0011A768
		private bool Opera10Process(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Opera/10\\.|Version/10\\."))
			{
				return false;
			}
			capabilities["version"] = "10.00";
			capabilities["majorversion"] = "10";
			capabilities["minorversion"] = "00";
			browserCaps.AddBrowser("Opera10");
			this.Opera10ProcessGateways(headers, browserCaps);
			bool flag = false;
			this.Opera10ProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Google Chrome gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005207 RID: 20999 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void ChromeProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Google Chrome browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Crawler browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005208 RID: 21000 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void ChromeProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005209 RID: 21001 RVA: 0x0011C5F4 File Offset: 0x0011A7F4
		private bool ChromeProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Chrome/(?'version'(?'major'\\d+)(\\.(?'minor'\\d+)?)\\w*)"))
			{
				return false;
			}
			capabilities["browser"] = "Chrome";
			capabilities["majorversion"] = regexWorker["${major}"];
			capabilities["minorversion"] = regexWorker["${minor}"];
			capabilities["type"] = regexWorker["Chrome${major}"];
			capabilities["version"] = regexWorker["${version}"];
			capabilities["ecmascriptversion"] = "3.0";
			capabilities["javascript"] = "true";
			capabilities["javascriptversion"] = "1.7";
			capabilities["w3cdomversion"] = "1.0";
			capabilities["supportsAccesskeyAttribute"] = "true";
			capabilities["tagwriter"] = "System.Web.UI.HtmlTextWriter";
			capabilities["cookies"] = "true";
			capabilities["frames"] = "true";
			capabilities["javaapplets"] = "true";
			capabilities["supportsCallback"] = "true";
			capabilities["supportsDivNoWrap"] = "false";
			capabilities["supportsFileUpload"] = "true";
			capabilities["supportsMaintainScrollPositionOnPostback"] = "true";
			capabilities["supportsMultilineTextBoxDisplay"] = "true";
			capabilities["supportsXmlHttp"] = "true";
			capabilities["tables"] = "true";
			browserCaps.AddBrowser("Chrome");
			this.ChromeProcessGateways(headers, browserCaps);
			bool flag = false;
			this.ChromeProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Default gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600520A RID: 21002 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void DefaultProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Default browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Default browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600520B RID: 21003 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void DefaultProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600520C RID: 21004 RVA: 0x0011C7B8 File Offset: 0x0011A9B8
		private bool DefaultProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			capabilities["activexcontrols"] = "false";
			capabilities["aol"] = "false";
			capabilities["backgroundsounds"] = "false";
			capabilities["beta"] = "false";
			capabilities["browser"] = "Unknown";
			capabilities["canCombineFormsInDeck"] = "true";
			capabilities["canInitiateVoiceCall"] = "false";
			capabilities["canRenderAfterInputOrSelectElement"] = "true";
			capabilities["canRenderEmptySelects"] = "true";
			capabilities["canRenderInputAndSelectElementsTogether"] = "true";
			capabilities["canRenderMixedSelects"] = "true";
			capabilities["canRenderOneventAndPrevElementsTogether"] = "true";
			capabilities["canRenderPostBackCards"] = "true";
			capabilities["canRenderSetvarZeroWithMultiSelectionList"] = "true";
			capabilities["canSendMail"] = "true";
			capabilities["cdf"] = "false";
			capabilities["cookies"] = "true";
			capabilities["crawler"] = "false";
			capabilities["defaultSubmitButtonLimit"] = "1";
			capabilities["ecmascriptversion"] = "0.0";
			capabilities["frames"] = "false";
			capabilities["gatewayMajorVersion"] = "0";
			capabilities["gatewayMinorVersion"] = "0";
			capabilities["gatewayVersion"] = "None";
			capabilities["hasBackButton"] = "true";
			capabilities["hidesRightAlignedMultiselectScrollbars"] = "false";
			capabilities["inputType"] = "telephoneKeypad";
			capabilities["isColor"] = "false";
			capabilities["isMobileDevice"] = "false";
			capabilities["javaapplets"] = "false";
			capabilities["javascript"] = "false";
			capabilities["jscriptversion"] = "0.0";
			capabilities["majorversion"] = "0";
			capabilities["maximumHrefLength"] = "10000";
			capabilities["maximumRenderedPageSize"] = "2000";
			capabilities["maximumSoftkeyLabelLength"] = "5";
			capabilities["minorversion"] = "0";
			capabilities["mobileDeviceManufacturer"] = "Unknown";
			capabilities["mobileDeviceModel"] = "Unknown";
			capabilities["msdomversion"] = "0.0";
			capabilities["numberOfSoftkeys"] = "0";
			capabilities["platform"] = "Unknown";
			capabilities["preferredImageMime"] = "image/gif";
			capabilities["preferredRenderingMime"] = "text/html";
			capabilities["preferredRenderingType"] = "html32";
			capabilities["rendersBreakBeforeWmlSelectAndInput"] = "false";
			capabilities["rendersBreaksAfterHtmlLists"] = "true";
			capabilities["rendersBreaksAfterWmlAnchor"] = "false";
			capabilities["rendersBreaksAfterWmlInput"] = "false";
			capabilities["rendersWmlDoAcceptsInline"] = "true";
			capabilities["rendersWmlSelectsAsMenuCards"] = "false";
			capabilities["requiredMetaTagNameValue"] = "";
			capabilities["requiresAbsolutePostbackUrl"] = "false";
			capabilities["requiresAdaptiveErrorReporting"] = "false";
			capabilities["requiresAttributeColonSubstitution"] = "false";
			capabilities["requiresContentTypeMetaTag"] = "false";
			capabilities["requiresControlStateInSession"] = "false";
			capabilities["requiresDBCSCharacter"] = "false";
			capabilities["requiresFullyQualifiedRedirectUrl"] = "false";
			capabilities["requiresLeadingPageBreak"] = "false";
			capabilities["requiresNoBreakInFormatting"] = "false";
			capabilities["requiresOutputOptimization"] = "false";
			capabilities["requiresPhoneNumbersAsPlainText"] = "false";
			capabilities["requiresPostRedirectionHandling"] = "false";
			capabilities["requiresSpecialViewStateEncoding"] = "false";
			capabilities["requiresUniqueFilePathSuffix"] = "false";
			capabilities["requiresUniqueHtmlCheckboxNames"] = "false";
			capabilities["requiresUniqueHtmlInputNames"] = "false";
			capabilities["requiresUrlEncodedPostfieldValues"] = "false";
			capabilities["requiresXhtmlCssSuppression"] = "false";
			capabilities["screenBitDepth"] = "1";
			capabilities["supportsAccesskeyAttribute"] = "false";
			capabilities["supportsBodyColor"] = "true";
			capabilities["supportsBold"] = "false";
			capabilities["supportsCallback"] = "false";
			capabilities["supportsCacheControlMetaTag"] = "true";
			capabilities["supportsCss"] = "false";
			capabilities["supportsDivAlign"] = "true";
			capabilities["supportsDivNoWrap"] = "false";
			capabilities["supportsEmptyStringInCookieValue"] = "true";
			capabilities["supportsFileUpload"] = "false";
			capabilities["supportsFontColor"] = "true";
			capabilities["supportsFontName"] = "false";
			capabilities["supportsFontSize"] = "false";
			capabilities["supportsImageSubmit"] = "false";
			capabilities["supportsIModeSymbols"] = "false";
			capabilities["supportsInputIStyle"] = "false";
			capabilities["supportsInputMode"] = "false";
			capabilities["supportsItalic"] = "false";
			capabilities["supportsJPhoneMultiMediaAttributes"] = "false";
			capabilities["supportsJPhoneSymbols"] = "false";
			capabilities["SupportsMaintainScrollPositionOnPostback"] = "false";
			capabilities["supportsMultilineTextBoxDisplay"] = "false";
			capabilities["supportsQueryStringInFormAction"] = "true";
			capabilities["supportsRedirectWithCookie"] = "true";
			capabilities["supportsSelectMultiple"] = "true";
			capabilities["supportsUncheck"] = "true";
			capabilities["supportsVCard"] = "false";
			capabilities["tables"] = "false";
			capabilities["tagwriter"] = "System.Web.UI.Html32TextWriter";
			capabilities["type"] = "Unknown";
			capabilities["vbscript"] = "false";
			capabilities["version"] = "0.0";
			capabilities["w3cdomversion"] = "0.0";
			capabilities["win16"] = "false";
			capabilities["win32"] = "false";
			browserCaps.AddBrowser("Default");
			this.DefaultProcessGateways(headers, browserCaps);
			this.CrawlerProcess(headers, browserCaps);
			this.PlatformProcess(headers, browserCaps);
			this.WinProcess(headers, browserCaps);
			bool flag = true;
			if (!this.BlackberryProcess(headers, browserCaps) && !this.OperaProcess(headers, browserCaps) && !this.GenericdownlevelProcess(headers, browserCaps) && !this.MozillaProcess(headers, browserCaps) && !this.UcbrowserProcess(headers, browserCaps))
			{
				flag = false;
			}
			this.DefaultProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Mozilla Firefox gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600520D RID: 21005 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void FirefoxProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Mozilla Firefox browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Firefox browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600520E RID: 21006 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void FirefoxProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600520F RID: 21007 RVA: 0x0011CEDC File Offset: 0x0011B0DC
		private bool FirefoxProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Firefox\\/(?'version'(?'major'\\d+)(\\.(?'minor'\\d+)?)\\w*)"))
			{
				return false;
			}
			regexWorker.ProcessRegex(browserCaps[string.Empty], "Gecko/(?'layoutVersion'\\d+)");
			capabilities["browser"] = "Firefox";
			capabilities["majorversion"] = regexWorker["${major}"];
			capabilities["minorversion"] = regexWorker["${minor}"];
			capabilities["version"] = regexWorker["${version}"];
			capabilities["type"] = regexWorker["Firefox${major}"];
			capabilities["layoutEngine"] = "Gecko";
			capabilities["layoutEngineVersion"] = regexWorker["${layoutVersion}"];
			capabilities["supportsAccesskeyAttribute"] = "true";
			capabilities["javaapplets"] = "true";
			capabilities["supportsDivNoWrap"] = "false";
			browserCaps.AddBrowser("Firefox");
			this.FirefoxProcessGateways(headers, browserCaps);
			bool flag = true;
			if (!this.Firefox3plusProcess(headers, browserCaps))
			{
				flag = false;
			}
			this.FirefoxProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Mozilla Firefox version 3 and later gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005210 RID: 21008 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Firefox3plusProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Mozilla Firefox version 3 and later browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Mozilla Firefox version 3 and later browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005211 RID: 21009 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Firefox3plusProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005212 RID: 21010 RVA: 0x0011D018 File Offset: 0x0011B218
		private bool Firefox3plusProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = (string)capabilities["majorversion"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "[3-9]|\\d{2,}"))
			{
				return false;
			}
			capabilities["javascriptversion"] = "1.8";
			browserCaps.AddBrowser("Firefox3Plus");
			this.Firefox3plusProcessGateways(headers, browserCaps);
			bool flag = true;
			if (!this.Firefox3Process(headers, browserCaps))
			{
				flag = false;
			}
			this.Firefox3plusProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Mozilla Firefox3 gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005213 RID: 21011 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Firefox3ProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Mozilla Firefox 3 browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Firefox3 browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005214 RID: 21012 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Firefox3ProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005215 RID: 21013 RVA: 0x0011D094 File Offset: 0x0011B294
		private bool Firefox3Process(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = (string)capabilities["majorversion"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "^3$"))
			{
				return false;
			}
			browserCaps.AddBrowser("Firefox3");
			this.Firefox3ProcessGateways(headers, browserCaps);
			bool flag = true;
			if (!this.Firefox35Process(headers, browserCaps))
			{
				flag = false;
			}
			this.Firefox3ProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Firefox35 gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005216 RID: 21014 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Firefox35ProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Mozilla Firefox35 browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Firefox35 browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005217 RID: 21015 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Firefox35ProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005218 RID: 21016 RVA: 0x0011D100 File Offset: 0x0011B300
		private bool Firefox35Process(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = (string)capabilities["minorversion"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "^[5-9]"))
			{
				return false;
			}
			browserCaps.AddBrowser("Firefox35");
			this.Firefox35ProcessGateways(headers, browserCaps);
			bool flag = false;
			this.Firefox35ProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Crawler gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005219 RID: 21017 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void CrawlerProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Crawler browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Crawler browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600521A RID: 21018 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void CrawlerProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600521B RID: 21019 RVA: 0x0011D160 File Offset: 0x0011B360
		private bool CrawlerProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "crawler|Crawler|Googlebot|bingbot"))
			{
				return false;
			}
			capabilities["crawler"] = "true";
			this.CrawlerProcessGateways(headers, browserCaps);
			bool flag = false;
			this.CrawlerProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platform gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600521C RID: 21020 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PlatformProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platform browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Platform browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600521D RID: 21021 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PlatformProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600521E RID: 21022 RVA: 0x0011D1C0 File Offset: 0x0011B3C0
		private bool PlatformProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			this.PlatformProcessGateways(headers, browserCaps);
			bool flag = true;
			if (!this.PlatformwinntProcess(headers, browserCaps) && !this.Platformwin2000bProcess(headers, browserCaps) && !this.Platformwin95Process(headers, browserCaps) && !this.Platformwin98Process(headers, browserCaps) && !this.Platformwin16Process(headers, browserCaps) && !this.PlatformwinceProcess(headers, browserCaps) && !this.Platformmac68kProcess(headers, browserCaps) && !this.PlatformmacppcProcess(headers, browserCaps) && !this.PlatformunixProcess(headers, browserCaps) && !this.PlatformwebtvProcess(headers, browserCaps))
			{
				flag = false;
			}
			this.PlatformProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwinnt gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600521F RID: 21023 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PlatformwinntProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwinnt browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Platformwinnt browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005220 RID: 21024 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PlatformwinntProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005221 RID: 21025 RVA: 0x0011D264 File Offset: 0x0011B464
		private bool PlatformwinntProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Windows NT|WinNT|Windows XP"))
			{
				return false;
			}
			text = browserCaps[string.Empty];
			bool flag = regexWorker.ProcessRegex(text, "WinCE|Windows CE");
			if (flag)
			{
				return false;
			}
			capabilities["platform"] = "WinNT";
			this.PlatformwinntProcessGateways(headers, browserCaps);
			bool flag2 = true;
			if (!this.PlatformwinxpProcess(headers, browserCaps) && !this.Platformwin2000aProcess(headers, browserCaps))
			{
				flag2 = false;
			}
			this.PlatformwinntProcessBrowsers(flag2, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwinxp gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005222 RID: 21026 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PlatformwinxpProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwinxp browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Platformwinxp browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005223 RID: 21027 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PlatformwinxpProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005224 RID: 21028 RVA: 0x0011D2F8 File Offset: 0x0011B4F8
		private bool PlatformwinxpProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Windows (NT 5\\.1|XP)"))
			{
				return false;
			}
			capabilities["platform"] = "WinXP";
			this.PlatformwinxpProcessGateways(headers, browserCaps);
			bool flag = false;
			this.PlatformwinxpProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwin2000a gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005225 RID: 21029 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Platformwin2000aProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwin2000a browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Platformwin2000a browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005226 RID: 21030 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Platformwin2000aProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005227 RID: 21031 RVA: 0x0011D358 File Offset: 0x0011B558
		private bool Platformwin2000aProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Windows NT 5\\.0"))
			{
				return false;
			}
			capabilities["platform"] = "Win2000";
			this.Platformwin2000aProcessGateways(headers, browserCaps);
			bool flag = false;
			this.Platformwin2000aProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwin2000b gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005228 RID: 21032 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Platformwin2000bProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwin2000b browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Platformwin2000b browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005229 RID: 21033 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Platformwin2000bProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600522A RID: 21034 RVA: 0x0011D3B8 File Offset: 0x0011B5B8
		private bool Platformwin2000bProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Windows 2000"))
			{
				return false;
			}
			capabilities["platform"] = "Win2000";
			this.Platformwin2000bProcessGateways(headers, browserCaps);
			bool flag = false;
			this.Platformwin2000bProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwin95 gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600522B RID: 21035 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Platformwin95ProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwin95 browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Platformwin95 browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600522C RID: 21036 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Platformwin95ProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600522D RID: 21037 RVA: 0x0011D418 File Offset: 0x0011B618
		private bool Platformwin95Process(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Win(dows )?95"))
			{
				return false;
			}
			capabilities["platform"] = "Win95";
			this.Platformwin95ProcessGateways(headers, browserCaps);
			bool flag = false;
			this.Platformwin95ProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwin98 gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600522E RID: 21038 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Platformwin98ProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwin98 browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Platformwin98 browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600522F RID: 21039 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Platformwin98ProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005230 RID: 21040 RVA: 0x0011D478 File Offset: 0x0011B678
		private bool Platformwin98Process(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Win(dows )?98"))
			{
				return false;
			}
			capabilities["platform"] = "Win98";
			this.Platformwin98ProcessGateways(headers, browserCaps);
			bool flag = false;
			this.Platformwin98ProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwin16 gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005231 RID: 21041 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Platformwin16ProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwin16 browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Platformwin16 browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005232 RID: 21042 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Platformwin16ProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005233 RID: 21043 RVA: 0x0011D4D8 File Offset: 0x0011B6D8
		private bool Platformwin16Process(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Win(dows 3\\.1|16)"))
			{
				return false;
			}
			capabilities["platform"] = "Win16";
			this.Platformwin16ProcessGateways(headers, browserCaps);
			bool flag = false;
			this.Platformwin16ProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwince gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005234 RID: 21044 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PlatformwinceProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwince browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Platformwince browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005235 RID: 21045 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PlatformwinceProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005236 RID: 21046 RVA: 0x0011D538 File Offset: 0x0011B738
		private bool PlatformwinceProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Win(dows )?CE"))
			{
				return false;
			}
			capabilities["platform"] = "WinCE";
			this.PlatformwinceProcessGateways(headers, browserCaps);
			bool flag = false;
			this.PlatformwinceProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformmac68k gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005237 RID: 21047 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Platformmac68kProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformmac68k browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Platformmac68k browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005238 RID: 21048 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Platformmac68kProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005239 RID: 21049 RVA: 0x0011D598 File Offset: 0x0011B798
		private bool Platformmac68kProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Mac(_68(000|K)|intosh.*68K)"))
			{
				return false;
			}
			capabilities["platform"] = "Mac68K";
			this.Platformmac68kProcessGateways(headers, browserCaps);
			bool flag = false;
			this.Platformmac68kProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformmacppc gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600523A RID: 21050 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PlatformmacppcProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformmacppc browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Platformmacppc browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600523B RID: 21051 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PlatformmacppcProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600523C RID: 21052 RVA: 0x0011D5F8 File Offset: 0x0011B7F8
		private bool PlatformmacppcProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Mac(_PowerPC|intosh.*PPC|_PPC)|PPC Mac"))
			{
				return false;
			}
			capabilities["platform"] = "MacPPC";
			this.PlatformmacppcProcessGateways(headers, browserCaps);
			bool flag = false;
			this.PlatformmacppcProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformunix gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600523D RID: 21053 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PlatformunixProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformunix browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Platformunix browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600523E RID: 21054 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PlatformunixProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600523F RID: 21055 RVA: 0x0011D658 File Offset: 0x0011B858
		private bool PlatformunixProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "X11"))
			{
				return false;
			}
			capabilities["platform"] = "UNIX";
			this.PlatformunixProcessGateways(headers, browserCaps);
			bool flag = false;
			this.PlatformunixProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwebtv gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005240 RID: 21056 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PlatformwebtvProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Platformwebtv browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Platformwebtv browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005241 RID: 21057 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PlatformwebtvProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005242 RID: 21058 RVA: 0x0011D6B8 File Offset: 0x0011B8B8
		private bool PlatformwebtvProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "WebTV"))
			{
				return false;
			}
			capabilities["platform"] = "WebTV";
			this.PlatformwebtvProcessGateways(headers, browserCaps);
			bool flag = false;
			this.PlatformwebtvProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Win gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005243 RID: 21059 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void WinProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Win browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Win browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005244 RID: 21060 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void WinProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005245 RID: 21061 RVA: 0x0011D718 File Offset: 0x0011B918
		private bool WinProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			this.WinProcessGateways(headers, browserCaps);
			bool flag = true;
			if (!this.Win32Process(headers, browserCaps) && !this.Win16Process(headers, browserCaps))
			{
				flag = false;
			}
			this.WinProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Win32 gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005246 RID: 21062 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Win32ProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Win32 browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Win32 browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005247 RID: 21063 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Win32ProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005248 RID: 21064 RVA: 0x0011D76C File Offset: 0x0011B96C
		private bool Win32Process(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Win(dows )?(9[58]|NT|32)"))
			{
				return false;
			}
			capabilities["win32"] = "true";
			this.Win32ProcessGateways(headers, browserCaps);
			bool flag = false;
			this.Win32ProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Win16 gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005249 RID: 21065 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Win16ProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Win16 browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Win16 browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600524A RID: 21066 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Win16ProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600524B RID: 21067 RVA: 0x0011D7CC File Offset: 0x0011B9CC
		private bool Win16Process(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "16bit|Win(dows 3\\.1|16)"))
			{
				return false;
			}
			capabilities["win16"] = "true";
			this.Win16ProcessGateways(headers, browserCaps);
			bool flag = false;
			this.Win16ProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Genericdownlevel gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600524C RID: 21068 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void GenericdownlevelProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Genericdownlevel browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Genericdownlevel browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600524D RID: 21069 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void GenericdownlevelProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600524E RID: 21070 RVA: 0x0011D82C File Offset: 0x0011BA2C
		private bool GenericdownlevelProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "^Generic Downlevel$"))
			{
				return false;
			}
			capabilities["cookies"] = "false";
			capabilities["ecmascriptversion"] = "1.0";
			capabilities["tables"] = "true";
			capabilities["type"] = "Downlevel";
			browserCaps.Adapters["System.Web.UI.WebControls.Menu, System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"] = "System.Web.UI.WebControls.Adapters.MenuAdapter";
			browserCaps.AddBrowser("GenericDownlevel");
			this.GenericdownlevelProcessGateways(headers, browserCaps);
			bool flag = false;
			this.GenericdownlevelProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Mozilla gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600524F RID: 21071 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void MozillaProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Mozilla browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Mozilla browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005250 RID: 21072 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void MozillaProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005251 RID: 21073 RVA: 0x0011D8DC File Offset: 0x0011BADC
		private bool MozillaProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Mozilla"))
			{
				return false;
			}
			capabilities["browser"] = "Mozilla";
			capabilities["cookies"] = "true";
			capabilities["ecmascriptversion"] = "3.0";
			capabilities["frames"] = "true";
			capabilities["inputType"] = "keyboard";
			capabilities["isColor"] = "true";
			capabilities["isMobileDevice"] = "false";
			capabilities["javascript"] = "true";
			capabilities["javascriptversion"] = "1.5";
			capabilities["maximumRenderedPageSize"] = "300000";
			capabilities["screenBitDepth"] = "8";
			capabilities["supportsBold"] = "true";
			capabilities["supportsCallback"] = "true";
			capabilities["supportsCss"] = "true";
			capabilities["supportsDivNoWrap"] = "true";
			capabilities["supportsFileUpload"] = "true";
			capabilities["supportsFontName"] = "true";
			capabilities["supportsFontSize"] = "true";
			capabilities["supportsImageSubmit"] = "true";
			capabilities["supportsItalic"] = "true";
			capabilities["supportsMaintainScrollPositionOnPostback"] = "true";
			capabilities["supportsMultilineTextBoxDisplay"] = "true";
			capabilities["supportsXmlHttp"] = "true";
			capabilities["tables"] = "true";
			capabilities["tagwriter"] = "System.Web.UI.HtmlTextWriter";
			capabilities["type"] = "Mozilla";
			capabilities["w3cdomversion"] = "1.0";
			browserCaps.AddBrowser("Mozilla");
			this.MozillaProcessGateways(headers, browserCaps);
			bool flag = true;
			if (!this.IeProcess(headers, browserCaps) && !this.InternetexplorerProcess(headers, browserCaps) && !this.FirefoxProcess(headers, browserCaps) && !this.WebkitProcess(headers, browserCaps) && !this.IemobileProcess(headers, browserCaps))
			{
				flag = false;
			}
			this.MozillaProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the WebKit gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005252 RID: 21074 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void WebkitProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the WebKit browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the WebKit browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005253 RID: 21075 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void WebkitProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005254 RID: 21076 RVA: 0x0011DB1C File Offset: 0x0011BD1C
		private bool WebkitProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "AppleWebKit"))
			{
				return false;
			}
			regexWorker.ProcessRegex(browserCaps[string.Empty], "AppleWebKit/(?'layoutVersion'\\d+)");
			capabilities["layoutEngine"] = "WebKit";
			capabilities["layoutEngineVersion"] = regexWorker["${layoutVersion}"];
			browserCaps.AddBrowser("WebKit");
			this.WebkitProcessGateways(headers, browserCaps);
			this.WebkitmobileProcess(headers, browserCaps);
			bool flag = true;
			if (!this.ChromeProcess(headers, browserCaps) && !this.SafariProcess(headers, browserCaps))
			{
				flag = false;
			}
			this.WebkitProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the WebKit Mobile gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005255 RID: 21077 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void WebkitmobileProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the WebKit Mobile browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the WebKit Mobile browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005256 RID: 21078 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void WebkitmobileProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005257 RID: 21079 RVA: 0x0011DBD4 File Offset: 0x0011BDD4
		private bool WebkitmobileProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Mobile( Safari)?/(?'iOSVersion'[^ ]+)"))
			{
				return false;
			}
			regexWorker.ProcessRegex(browserCaps[string.Empty], "Mozilla/5.0 \\((?'deviceName'[^;]+)");
			capabilities["mobileDeviceModel"] = regexWorker["${deviceName}"];
			capabilities["isMobileDevice"] = "true";
			capabilities["ecmascriptversion"] = "3.0";
			capabilities["javascript"] = "true";
			capabilities["javascriptversion"] = "1.6";
			capabilities["w3cdomversion"] = "1.0";
			capabilities["supportsAccesskeyAttribute"] = "true";
			capabilities["tagwriter"] = "System.Web.UI.HtmlTextWriter";
			capabilities["cookies"] = "true";
			capabilities["frames"] = "true";
			capabilities["supportsCallback"] = "true";
			capabilities["supportsDivNoWrap"] = "false";
			capabilities["supportsFileUpload"] = "true";
			capabilities["supportsMaintainScrollPositionOnPostback"] = "true";
			capabilities["supportsMultilineTextBoxDisplay"] = "true";
			capabilities["supportsXmlHttp"] = "true";
			capabilities["tables"] = "true";
			this.WebkitmobileProcessGateways(headers, browserCaps);
			bool flag = false;
			this.WebkitmobileProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Iemobile gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005258 RID: 21080 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void IemobileProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Iemobile browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Iemobile browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005259 RID: 21081 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void IemobileProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600525A RID: 21082 RVA: 0x0011DD50 File Offset: 0x0011BF50
		private bool IemobileProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "IEMobile.(?'version'(?'major'\\d+)(\\.(?'minor'\\d+)?)\\w*)"))
			{
				return false;
			}
			regexWorker.ProcessRegex(browserCaps[string.Empty], "MSIE (?'msieMajorVersion'\\d+)");
			capabilities["layoutEngine"] = "Trident";
			capabilities["browser"] = "IEMobile";
			capabilities["majorversion"] = regexWorker["${major}"];
			capabilities["minorversion"] = regexWorker["${minor}"];
			capabilities["type"] = regexWorker["IEMobile${msieMajorVersion}"];
			capabilities["isMobileDevice"] = "true";
			capabilities["version"] = regexWorker["${version}"];
			capabilities["jscriptversion"] = "5.6";
			capabilities["msdomversion"] = regexWorker["${majorversion}.${minorversion}"];
			capabilities["supportsAccesskeyAttribute"] = "true";
			capabilities["javaapplets"] = "true";
			capabilities["supportsDivNoWrap"] = "false";
			capabilities["vbscript"] = "true";
			capabilities["inputType"] = "virtualKeyboard";
			capabilities["numberOfSoftkeys"] = "2";
			browserCaps.AddBrowser("IEMobile");
			this.IemobileProcessGateways(headers, browserCaps);
			this.MonoProcess(headers, browserCaps);
			this.PixelsProcess(headers, browserCaps);
			this.OsProcess(headers, browserCaps);
			this.CpuProcess(headers, browserCaps);
			this.VoiceProcess(headers, browserCaps);
			bool flag = true;
			if (!this.WindowsphoneProcess(headers, browserCaps))
			{
				flag = false;
			}
			this.IemobileProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Windows Phone gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600525B RID: 21083 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void WindowsphoneProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Windows Phone browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Windows Phone browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600525C RID: 21084 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void WindowsphoneProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600525D RID: 21085 RVA: 0x0011DF0C File Offset: 0x0011C10C
		private bool WindowsphoneProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Windows Phone OS"))
			{
				return false;
			}
			capabilities["javaapplets"] = "false";
			capabilities["jscriptversion"] = "5.7";
			browserCaps.AddBrowser("WindowsPhone");
			this.WindowsphoneProcessGateways(headers, browserCaps);
			bool flag = false;
			this.WindowsphoneProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Mono gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600525E RID: 21086 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void MonoProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Mono browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Mono browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600525F RID: 21087 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void MonoProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005260 RID: 21088 RVA: 0x0011DF88 File Offset: 0x0011C188
		private bool MonoProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = headers["UA-COLOR"];
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			text = headers["UA-COLOR"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "mono(?'colorDepth'\\d+)"))
			{
				return false;
			}
			browserCaps.DisableOptimizedCacheKey();
			capabilities["isColor"] = "false";
			capabilities["screenBitDepth"] = regexWorker["${colorDepth}"];
			this.MonoProcessGateways(headers, browserCaps);
			bool flag = false;
			this.MonoProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Pixels gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005261 RID: 21089 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PixelsProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Pixels browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Pixels browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005262 RID: 21090 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PixelsProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005263 RID: 21091 RVA: 0x0011E01C File Offset: 0x0011C21C
		private bool PixelsProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = headers["UA-PIXELS"];
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			text = headers["UA-PIXELS"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "(?'screenWidth'\\d+)x(?'screenHeight'\\d+)"))
			{
				return false;
			}
			browserCaps.DisableOptimizedCacheKey();
			capabilities["screenPixelsHeight"] = regexWorker["${screenHeight}"];
			capabilities["screenPixelsWidth"] = regexWorker["${screenWidth}"];
			this.PixelsProcessGateways(headers, browserCaps);
			bool flag = false;
			this.PixelsProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the OS gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005264 RID: 21092 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void OSProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the OS browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the OS browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005265 RID: 21093 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void OSProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005266 RID: 21094 RVA: 0x0011E0B4 File Offset: 0x0011C2B4
		private bool OsProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = headers["UA-OS"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "(?'os'.+)"))
			{
				return false;
			}
			browserCaps.DisableOptimizedCacheKey();
			capabilities["platform"] = regexWorker["${os}"];
			this.OSProcessGateways(headers, browserCaps);
			bool flag = false;
			this.OSProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Cpu gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005267 RID: 21095 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void CpuProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Cpu browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Cpu browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005268 RID: 21096 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void CpuProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005269 RID: 21097 RVA: 0x0011E120 File Offset: 0x0011C320
		private bool CpuProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = headers["UA-CPU"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "(?'cpu'.+)"))
			{
				return false;
			}
			browserCaps.DisableOptimizedCacheKey();
			capabilities["cpu"] = regexWorker["${cpu}"];
			this.CpuProcessGateways(headers, browserCaps);
			bool flag = false;
			this.CpuProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Voice gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600526A RID: 21098 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void VoiceProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Voice browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Voice browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600526B RID: 21099 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void VoiceProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600526C RID: 21100 RVA: 0x0011E18C File Offset: 0x0011C38C
		private bool VoiceProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = headers["UA-VOICE"];
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			text = headers["UA-VOICE"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "(?i:TRUE)"))
			{
				return false;
			}
			browserCaps.DisableOptimizedCacheKey();
			capabilities["canInitiateVoiceCall"] = "true";
			this.VoiceProcessGateways(headers, browserCaps);
			bool flag = false;
			this.VoiceProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Iphone gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600526D RID: 21101 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void IphoneProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Iphone browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Iephone browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600526E RID: 21102 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void IphoneProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600526F RID: 21103 RVA: 0x0011E208 File Offset: 0x0011C408
		private bool IphoneProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "iPhone"))
			{
				return false;
			}
			capabilities["isMobileDevice"] = "true";
			capabilities["mobileDeviceManufacturer"] = "Apple";
			capabilities["mobileDeviceModel"] = "IPhone";
			capabilities["canInitiateVoiceCall"] = "true";
			this.IphoneProcessGateways(headers, browserCaps);
			bool flag = false;
			this.IphoneProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Apple Ipod gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005270 RID: 21104 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void IpodProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Apple Ipod browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Ipod browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005271 RID: 21105 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void IpodProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005272 RID: 21106 RVA: 0x0011E298 File Offset: 0x0011C498
		private bool IpodProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "iPod"))
			{
				return false;
			}
			capabilities["isMobileDevice"] = "true";
			capabilities["mobileDeviceManufacturer"] = "Apple";
			capabilities["mobileDeviceModel"] = "IPod";
			this.IpodProcessGateways(headers, browserCaps);
			bool flag = false;
			this.IpodProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Apple iPad gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005273 RID: 21107 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void IpadProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Apple iPad browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Apple iPad browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005274 RID: 21108 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void IpadProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005275 RID: 21109 RVA: 0x0011E318 File Offset: 0x0011C518
		private bool IpadProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "iPad"))
			{
				return false;
			}
			capabilities["isMobileDevice"] = "true";
			capabilities["mobileDeviceManufacturer"] = "Apple";
			capabilities["mobileDeviceModel"] = "IPad";
			this.IpadProcessGateways(headers, browserCaps);
			bool flag = false;
			this.IpadProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Safari gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005276 RID: 21110 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void SafariProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Safari browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Safari browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005277 RID: 21111 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void SafariProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005278 RID: 21112 RVA: 0x0011E398 File Offset: 0x0011C598
		private bool SafariProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Safari"))
			{
				return false;
			}
			text = browserCaps[string.Empty];
			bool flag = regexWorker.ProcessRegex(text, "Chrome");
			if (flag)
			{
				return false;
			}
			text = browserCaps[string.Empty];
			flag = regexWorker.ProcessRegex(text, "Android");
			if (flag)
			{
				return false;
			}
			capabilities["browser"] = "Safari";
			capabilities["type"] = "Safari";
			browserCaps.AddBrowser("Safari");
			this.SafariProcessGateways(headers, browserCaps);
			this.IphoneProcess(headers, browserCaps);
			this.IpodProcess(headers, browserCaps);
			this.IpadProcess(headers, browserCaps);
			bool flag2 = true;
			if (!this.Safari3plusProcess(headers, browserCaps))
			{
				flag2 = false;
			}
			this.SafariProcessBrowsers(flag2, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Apple Safari version 3 and later gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005279 RID: 21113 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Safari3plusProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Apple Safari version 3 and later browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Apple Safari version 3 and later browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600527A RID: 21114 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Safari3plusProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600527B RID: 21115 RVA: 0x0011E478 File Offset: 0x0011C678
		private bool Safari3plusProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "Version/(?'version'(?'major'[3-9]|\\d{2,})(\\.(?'minor'\\d+)?)\\w*)"))
			{
				return false;
			}
			capabilities["version"] = regexWorker["${version}"];
			capabilities["majorversion"] = regexWorker["${major}"];
			capabilities["minorversion"] = regexWorker["${minor}"];
			capabilities["type"] = regexWorker["Safari${major}"];
			capabilities["ecmascriptversion"] = "3.0";
			capabilities["javascript"] = "true";
			capabilities["javascriptversion"] = "1.6";
			capabilities["w3cdomversion"] = "1.0";
			capabilities["tagwriter"] = "System.Web.UI.HtmlTextWriter";
			capabilities["cookies"] = "true";
			capabilities["frames"] = "true";
			capabilities["javaapplets"] = "true";
			capabilities["supportsAccesskeyAttribute"] = "true";
			capabilities["supportsCallback"] = "true";
			capabilities["supportsDivNoWrap"] = "false";
			capabilities["supportsFileUpload"] = "true";
			capabilities["supportsMaintainScrollPositionOnPostback"] = "true";
			capabilities["supportsMultilineTextBoxDisplay"] = "true";
			capabilities["supportsXmlHttp"] = "true";
			capabilities["tables"] = "true";
			browserCaps.AddBrowser("Safari3Plus");
			this.Safari3plusProcessGateways(headers, browserCaps);
			bool flag = true;
			if (!this.Safari3to4Process(headers, browserCaps))
			{
				flag = false;
			}
			this.Safari3plusProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Apple Safari3to4 gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600527C RID: 21116 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Safari3to4ProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Apple Safari3to4 browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Safari3to4 browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600527D RID: 21117 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Safari3to4ProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600527E RID: 21118 RVA: 0x0011E638 File Offset: 0x0011C838
		private bool Safari3to4Process(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = (string)capabilities["majorversion"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "^[3-4]$"))
			{
				return false;
			}
			browserCaps.AddBrowser("Safari3to4");
			this.Safari3to4ProcessGateways(headers, browserCaps);
			bool flag = true;
			if (!this.Safari4Process(headers, browserCaps))
			{
				flag = false;
			}
			this.Safari3to4ProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Apple Safari4 gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x0600527F RID: 21119 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Safari4ProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the Apple Safari4 browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Safari4 browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005280 RID: 21120 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Safari4ProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005281 RID: 21121 RVA: 0x0011E6A4 File Offset: 0x0011C8A4
		private bool Safari4Process(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = (string)capabilities["majorversion"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "^4$"))
			{
				return false;
			}
			capabilities["javascriptversion"] = "1.7";
			browserCaps.AddBrowser("Safari4");
			this.Safari4ProcessGateways(headers, browserCaps);
			bool flag = false;
			this.Safari4ProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the UC Browser gateway handling the current request.</summary>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005282 RID: 21122 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void UcbrowserProcessGateways(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the UC Browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the UC Browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005283 RID: 21123 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void UcbrowserProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005284 RID: 21124 RVA: 0x0011E714 File Offset: 0x0011C914
		private bool UcbrowserProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = browserCaps[string.Empty];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "(UC Browser |UCWEB)(?'version'(?'major'\\d+)(\\.(?'minor'[\\d\\.]+)?)\\w*)"))
			{
				return false;
			}
			capabilities["browser"] = "UCBrowser";
			capabilities["majorversion"] = regexWorker["${major}"];
			capabilities["minorversion"] = regexWorker["${minor}"];
			capabilities["isMobileDevice"] = "true";
			capabilities["version"] = regexWorker["${version}"];
			capabilities["ecmascriptversion"] = "3.0";
			capabilities["javascript"] = "true";
			capabilities["javascriptversion"] = "1.5";
			capabilities["tagwriter"] = "System.Web.UI.HtmlTextWriter";
			capabilities["cookies"] = "true";
			capabilities["frames"] = "true";
			capabilities["supportsCallback"] = "true";
			capabilities["supportsFileUpload"] = "true";
			capabilities["supportsMultilineTextBoxDisplay"] = "true";
			capabilities["supportsXmlHttp"] = "true";
			capabilities["tables"] = "true";
			browserCaps.AddBrowser("UCBrowser");
			this.UcbrowserProcessGateways(headers, browserCaps);
			bool flag = false;
			this.UcbrowserProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the DefaultDefault browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the Default browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005285 RID: 21125 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void DefaultDefaultProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005286 RID: 21126 RVA: 0x0011E880 File Offset: 0x0011CA80
		private bool DefaultDefaultProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			capabilities["ecmascriptversion"] = "0.0";
			capabilities["javascript"] = "false";
			capabilities["jscriptversion"] = "0.0";
			bool flag = true;
			if (!this.DefaultWmlProcess(headers, browserCaps) && !this.DefaultXhtmlmpProcess(headers, browserCaps))
			{
				flag = false;
			}
			this.DefaultDefaultProcessBrowsers(flag, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the DefaultWml browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the DefaultWml browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005287 RID: 21127 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void DefaultWmlProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x06005288 RID: 21128 RVA: 0x0011E8E8 File Offset: 0x0011CAE8
		private bool DefaultWmlProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = headers["Accept"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "text/vnd\\.wap\\.wml|text/hdml"))
			{
				return false;
			}
			text = headers["Accept"];
			bool flag = regexWorker.ProcessRegex(text, "application/xhtml\\+xml; profile|application/vnd\\.wap\\.xhtml\\+xml");
			if (flag)
			{
				return false;
			}
			browserCaps.DisableOptimizedCacheKey();
			capabilities["preferredRenderingMime"] = "text/vnd.wap.wml";
			capabilities["preferredRenderingType"] = "wml11";
			bool flag2 = false;
			this.DefaultWmlProcessBrowsers(flag2, headers, browserCaps);
			return true;
		}

		/// <summary>Initializes an <see cref="T:System.Web.HttpBrowserCapabilities" /> object that represents the capabilities of the DefaultXhtmlmp browser making the current request.</summary>
		/// <param name="ignoreApplicationBrowsers">
		///       <see langword="true" /> to ignore definitions for the DefaultXhtmlmp browser in application-level browser definition files; otherwise, <see langword="false" />.</param>
		/// <param name="headers">The collection of headers included in the current request.</param>
		/// <param name="browserCaps">The <see cref="T:System.Web.HttpBrowserCapabilities" /> object to initialize.</param>
		// Token: 0x06005289 RID: 21129 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void DefaultXhtmlmpProcessBrowsers(bool ignoreApplicationBrowsers, NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
		}

		// Token: 0x0600528A RID: 21130 RVA: 0x0011E974 File Offset: 0x0011CB74
		private bool DefaultXhtmlmpProcess(NameValueCollection headers, HttpBrowserCapabilities browserCaps)
		{
			IDictionary capabilities = browserCaps.Capabilities;
			string text = headers["Accept"];
			RegexWorker regexWorker = new RegexWorker(browserCaps);
			if (!regexWorker.ProcessRegex(text, "application/xhtml\\+xml; profile|application/vnd\\.wap\\.xhtml\\+xml"))
			{
				return false;
			}
			text = headers["Accept"];
			bool flag = regexWorker.ProcessRegex(text, "text/hdml");
			if (flag)
			{
				return false;
			}
			text = headers["Accept"];
			flag = regexWorker.ProcessRegex(text, "text/vnd\\.wap\\.wml");
			if (flag)
			{
				return false;
			}
			browserCaps.DisableOptimizedCacheKey();
			capabilities["preferredRenderingMime"] = "text/html";
			capabilities["preferredRenderingType"] = "xhtml-mp";
			browserCaps.HtmlTextWriter = "System.Web.UI.XhtmlTextWriter";
			bool flag2 = false;
			this.DefaultXhtmlmpProcessBrowsers(flag2, headers, browserCaps);
			return true;
		}

		/// <summary>Used internally by the configuration system to produce request-specific instances of <see cref="T:System.Web.HttpBrowserCapabilities" /> that are publicly accessed through the ASP.NET-intrinsic <see langword="Request.Browser" /> property.</summary>
		/// <param name="dictionary">A collection of request headers.</param>
		// Token: 0x0600528B RID: 21131 RVA: 0x0011EA28 File Offset: 0x0011CC28
		protected override void PopulateMatchedHeaders(IDictionary dictionary)
		{
			base.PopulateMatchedHeaders(dictionary);
			dictionary[""] = null;
			dictionary["UA-COLOR"] = null;
			dictionary["UA-PIXELS"] = null;
			dictionary["UA-OS"] = null;
			dictionary["UA-CPU"] = null;
			dictionary["UA-VOICE"] = null;
			dictionary["Accept"] = null;
		}

		/// <summary>Used internally by the configuration system to produce request-specific instances of <see cref="T:System.Web.HttpBrowserCapabilities" /> that are publicly accessed through the ASP.NET-intrinsic <see langword="Request.Browser" /> property. </summary>
		/// <param name="dictionary">A collection of browser capabilities.</param>
		// Token: 0x0600528C RID: 21132 RVA: 0x0011EA90 File Offset: 0x0011CC90
		protected override void PopulateBrowserElements(IDictionary dictionary)
		{
			base.PopulateBrowserElements(dictionary);
			dictionary["Default"] = new Triplet(null, string.Empty, 0);
			dictionary["BlackBerry"] = new Triplet("Default", string.Empty, 1);
			dictionary["Opera"] = new Triplet("Default", string.Empty, 1);
			dictionary["Opera8Plus"] = new Triplet("Opera", string.Empty, 2);
			dictionary["Opera8to9"] = new Triplet("Opera8plus", string.Empty, 3);
			dictionary["Opera10"] = new Triplet("Opera8plus", string.Empty, 3);
			dictionary["GenericDownlevel"] = new Triplet("Default", string.Empty, 1);
			dictionary["Mozilla"] = new Triplet("Default", string.Empty, 1);
			dictionary["IE"] = new Triplet("Mozilla", string.Empty, 2);
			dictionary["IE6Plus"] = new Triplet("Ie", string.Empty, 3);
			dictionary["IE6to9"] = new Triplet("Ie6plus", string.Empty, 4);
			dictionary["IE7"] = new Triplet("Ie6to9", string.Empty, 5);
			dictionary["IE8"] = new Triplet("Ie6to9", string.Empty, 5);
			dictionary["IE9"] = new Triplet("Ie6to9", string.Empty, 5);
			dictionary["IE10Plus"] = new Triplet("Ie6plus", string.Empty, 4);
			dictionary["InternetExplorer"] = new Triplet("Mozilla", string.Empty, 2);
			dictionary["Firefox"] = new Triplet("Mozilla", string.Empty, 2);
			dictionary["Firefox3Plus"] = new Triplet("Firefox", string.Empty, 3);
			dictionary["Firefox3"] = new Triplet("Firefox3plus", string.Empty, 4);
			dictionary["Firefox35"] = new Triplet("Firefox3", string.Empty, 5);
			dictionary["WebKit"] = new Triplet("Mozilla", string.Empty, 2);
			dictionary["Chrome"] = new Triplet("Webkit", string.Empty, 3);
			dictionary["Safari"] = new Triplet("Webkit", string.Empty, 3);
			dictionary["Safari3Plus"] = new Triplet("Safari", string.Empty, 4);
			dictionary["Safari3to4"] = new Triplet("Safari3plus", string.Empty, 5);
			dictionary["Safari4"] = new Triplet("Safari3to4", string.Empty, 6);
			dictionary["IEMobile"] = new Triplet("Mozilla", string.Empty, 2);
			dictionary["WindowsPhone"] = new Triplet("Iemobile", string.Empty, 3);
			dictionary["UCBrowser"] = new Triplet("Default", string.Empty, 1);
		}
	}
}
