using System;
using System.Configuration;
using System.Globalization;
using System.Text;
using System.Web.Compilation;
using System.Web.Util;
using System.Xml;

namespace System.Web.Configuration
{
	/// <summary>Defines configuration settings that are used to support the globalization infrastructure of Web applications. This class cannot be inherited.</summary>
	// Token: 0x020006E7 RID: 1767
	public sealed class GlobalizationSection : ConfigurationSection
	{
		// Token: 0x060054DC RID: 21724 RVA: 0x001286B0 File Offset: 0x001268B0
		static GlobalizationSection()
		{
			GlobalizationSection._properties.Add(GlobalizationSection._propRequestEncoding);
			GlobalizationSection._properties.Add(GlobalizationSection._propResponseEncoding);
			GlobalizationSection._properties.Add(GlobalizationSection._propFileEncoding);
			GlobalizationSection._properties.Add(GlobalizationSection._propCulture);
			GlobalizationSection._properties.Add(GlobalizationSection._propUICulture);
			GlobalizationSection._properties.Add(GlobalizationSection._propEnableClientBasedCulture);
			GlobalizationSection._properties.Add(GlobalizationSection._propResponseHeaderEncoding);
			GlobalizationSection._properties.Add(GlobalizationSection._propResourceProviderFactoryType);
			GlobalizationSection._properties.Add(GlobalizationSection._propEnableBestFitResponseEncoding);
		}

		// Token: 0x17001836 RID: 6198
		// (get) Token: 0x060054DE RID: 21726 RVA: 0x00128876 File Offset: 0x00126A76
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return GlobalizationSection._properties;
			}
		}

		/// <summary>Gets or sets a value specifying the content encoding of HTTP requests.</summary>
		/// <returns>The content encoding of HTTP requests. The default is UTF-8.</returns>
		// Token: 0x17001837 RID: 6199
		// (get) Token: 0x060054DF RID: 21727 RVA: 0x0012887D File Offset: 0x00126A7D
		// (set) Token: 0x060054E0 RID: 21728 RVA: 0x00128898 File Offset: 0x00126A98
		[ConfigurationProperty("requestEncoding", DefaultValue = "utf-8")]
		public Encoding RequestEncoding
		{
			get
			{
				if (this.requestEncodingCache == null)
				{
					this.requestEncodingCache = Encoding.UTF8;
				}
				return this.requestEncodingCache;
			}
			set
			{
				if (value != null)
				{
					base[GlobalizationSection._propRequestEncoding] = value.WebName;
					this.requestEncodingCache = value;
					return;
				}
				base[GlobalizationSection._propRequestEncoding] = value;
				this.requestEncodingCache = Encoding.UTF8;
			}
		}

		/// <summary>Gets or sets a value specifying the content encoding of HTTP responses.</summary>
		/// <returns>The content encoding of HTTP responses. The default is UTF-8.</returns>
		// Token: 0x17001838 RID: 6200
		// (get) Token: 0x060054E1 RID: 21729 RVA: 0x001288CD File Offset: 0x00126ACD
		// (set) Token: 0x060054E2 RID: 21730 RVA: 0x001288E8 File Offset: 0x00126AE8
		[ConfigurationProperty("responseEncoding", DefaultValue = "utf-8")]
		public Encoding ResponseEncoding
		{
			get
			{
				if (this.responseEncodingCache == null)
				{
					this.responseEncodingCache = Encoding.UTF8;
				}
				return this.responseEncodingCache;
			}
			set
			{
				if (value != null)
				{
					base[GlobalizationSection._propResponseEncoding] = value.WebName;
					this.responseEncodingCache = value;
					return;
				}
				base[GlobalizationSection._propResponseEncoding] = value;
				this.responseEncodingCache = Encoding.UTF8;
			}
		}

		/// <summary>Gets or sets a value specifying the header encoding of HTTP responses.</summary>
		/// <returns>The header encoding of HTTP responses. The default is UTF-8.</returns>
		// Token: 0x17001839 RID: 6201
		// (get) Token: 0x060054E3 RID: 21731 RVA: 0x0012891D File Offset: 0x00126B1D
		// (set) Token: 0x060054E4 RID: 21732 RVA: 0x00128938 File Offset: 0x00126B38
		[ConfigurationProperty("responseHeaderEncoding", DefaultValue = "utf-8")]
		public Encoding ResponseHeaderEncoding
		{
			get
			{
				if (this.responseHeaderEncodingCache == null)
				{
					this.responseHeaderEncodingCache = Encoding.UTF8;
				}
				return this.responseHeaderEncodingCache;
			}
			set
			{
				if (value != null)
				{
					base[GlobalizationSection._propResponseHeaderEncoding] = value.WebName;
					this.responseHeaderEncodingCache = value;
					return;
				}
				base[GlobalizationSection._propResponseHeaderEncoding] = value;
				this.responseHeaderEncodingCache = Encoding.UTF8;
			}
		}

		/// <summary>Gets or sets a value specifying the default encoding for .aspx, .asmx, and .asax file parsing.</summary>
		/// <returns>The default encoding value.</returns>
		// Token: 0x1700183A RID: 6202
		// (get) Token: 0x060054E5 RID: 21733 RVA: 0x0012896D File Offset: 0x00126B6D
		// (set) Token: 0x060054E6 RID: 21734 RVA: 0x00128988 File Offset: 0x00126B88
		[ConfigurationProperty("fileEncoding")]
		public Encoding FileEncoding
		{
			get
			{
				if (this.fileEncodingCache == null)
				{
					this.fileEncodingCache = Encoding.Default;
				}
				return this.fileEncodingCache;
			}
			set
			{
				if (value != null)
				{
					base[GlobalizationSection._propFileEncoding] = value.WebName;
					this.fileEncodingCache = value;
					return;
				}
				base[GlobalizationSection._propFileEncoding] = value;
				this.fileEncodingCache = Encoding.Default;
			}
		}

		/// <summary>Gets or sets a value specifying the default culture for processing incoming Web requests.</summary>
		/// <returns>The default culture for processing incoming Web requests.</returns>
		// Token: 0x1700183B RID: 6203
		// (get) Token: 0x060054E7 RID: 21735 RVA: 0x001289BD File Offset: 0x00126BBD
		// (set) Token: 0x060054E8 RID: 21736 RVA: 0x001289E3 File Offset: 0x00126BE3
		[ConfigurationProperty("culture", DefaultValue = "")]
		public string Culture
		{
			get
			{
				if (this.cultureCache == null)
				{
					this.cultureCache = (string)base[GlobalizationSection._propCulture];
				}
				return this.cultureCache;
			}
			set
			{
				base[GlobalizationSection._propCulture] = value;
				this.cultureCache = value;
			}
		}

		/// <summary>Gets or sets a value specifying the default culture for processing locale-dependent resource searches.</summary>
		/// <returns>The default culture for processing locale-dependent resource searches.</returns>
		// Token: 0x1700183C RID: 6204
		// (get) Token: 0x060054E9 RID: 21737 RVA: 0x001289F8 File Offset: 0x00126BF8
		// (set) Token: 0x060054EA RID: 21738 RVA: 0x00128A1E File Offset: 0x00126C1E
		[ConfigurationProperty("uiCulture", DefaultValue = "")]
		public string UICulture
		{
			get
			{
				if (this.uiCultureCache == null)
				{
					this.uiCultureCache = (string)base[GlobalizationSection._propUICulture];
				}
				return this.uiCultureCache;
			}
			set
			{
				base[GlobalizationSection._propUICulture] = value;
				this.uiCultureCache = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="P:System.Web.Configuration.GlobalizationSection.Culture" /> and <see cref="P:System.Web.Configuration.GlobalizationSection.UICulture" /> properties should be based on the <see cref="F:System.Net.HttpRequestHeader.AcceptLanguage" /> header field value that is sent by the client browser.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.Configuration.GlobalizationSection.Culture" /> and <see cref="P:System.Web.Configuration.GlobalizationSection.UICulture" /> should be based on the <see cref="F:System.Net.HttpRequestHeader.AcceptLanguage" /> header field value sent by the client browser; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700183D RID: 6205
		// (get) Token: 0x060054EB RID: 21739 RVA: 0x00128A33 File Offset: 0x00126C33
		// (set) Token: 0x060054EC RID: 21740 RVA: 0x00128A45 File Offset: 0x00126C45
		[ConfigurationProperty("enableClientBasedCulture", DefaultValue = false)]
		public bool EnableClientBasedCulture
		{
			get
			{
				return (bool)base[GlobalizationSection._propEnableClientBasedCulture];
			}
			set
			{
				base[GlobalizationSection._propEnableClientBasedCulture] = value;
			}
		}

		/// <summary>Gets or sets the factory type of the resource provider.</summary>
		/// <returns>The factory type of the resource provider.</returns>
		// Token: 0x1700183E RID: 6206
		// (get) Token: 0x060054ED RID: 21741 RVA: 0x00128A58 File Offset: 0x00126C58
		// (set) Token: 0x060054EE RID: 21742 RVA: 0x00128A6A File Offset: 0x00126C6A
		[ConfigurationProperty("resourceProviderFactoryType", DefaultValue = "")]
		public string ResourceProviderFactoryType
		{
			get
			{
				return (string)base[GlobalizationSection._propResourceProviderFactoryType];
			}
			set
			{
				base[GlobalizationSection._propResourceProviderFactoryType] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the best-fit character encoding for a response is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the best-fit character encoding for a response is enabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700183F RID: 6207
		// (get) Token: 0x060054EF RID: 21743 RVA: 0x00128A78 File Offset: 0x00126C78
		// (set) Token: 0x060054F0 RID: 21744 RVA: 0x00128A8A File Offset: 0x00126C8A
		[ConfigurationProperty("enableBestFitResponseEncoding", DefaultValue = false)]
		public bool EnableBestFitResponseEncoding
		{
			get
			{
				return (bool)base[GlobalizationSection._propEnableBestFitResponseEncoding];
			}
			set
			{
				base[GlobalizationSection._propEnableBestFitResponseEncoding] = value;
			}
		}

		// Token: 0x17001840 RID: 6208
		// (get) Token: 0x060054F1 RID: 21745 RVA: 0x00128AA0 File Offset: 0x00126CA0
		internal Type ResourceProviderFactoryTypeInternal
		{
			get
			{
				if (this._resourceProviderFactoryType == null && !string.IsNullOrEmpty(this.ResourceProviderFactoryType))
				{
					lock (this)
					{
						if (this._resourceProviderFactoryType == null)
						{
							Type type = ConfigUtil.GetType(this.ResourceProviderFactoryType, "resourceProviderFactoryType", this);
							ConfigUtil.CheckBaseType(typeof(ResourceProviderFactory), type, "resourceProviderFactoryType", this);
							this._resourceProviderFactoryType = type;
						}
					}
				}
				return this._resourceProviderFactoryType;
			}
		}

		// Token: 0x060054F2 RID: 21746 RVA: 0x00128B34 File Offset: 0x00126D34
		private void CheckCulture(string configCulture)
		{
			if (StringUtil.EqualsIgnoreCase(configCulture, HttpApplication.AutoCulture))
			{
				return;
			}
			if (StringUtil.StringStartsWithIgnoreCase(configCulture, HttpApplication.AutoCulture))
			{
				CultureInfo cultureInfo = new CultureInfo(configCulture.Substring(5));
				return;
			}
			new CultureInfo(configCulture);
		}

		// Token: 0x060054F3 RID: 21747 RVA: 0x00128B71 File Offset: 0x00126D71
		protected override void PreSerialize(XmlWriter writer)
		{
			this.PostDeserialize();
		}

		// Token: 0x060054F4 RID: 21748 RVA: 0x00128B7C File Offset: 0x00126D7C
		protected override void PostDeserialize()
		{
			ConfigurationPropertyCollection properties = this.Properties;
			ConfigurationProperty configurationProperty = null;
			int num = int.MaxValue;
			try
			{
				if (!string.IsNullOrEmpty((string)base[GlobalizationSection._propResponseEncoding]))
				{
					this.responseEncodingCache = Encoding.GetEncoding((string)base[GlobalizationSection._propResponseEncoding]);
				}
			}
			catch
			{
				configurationProperty = GlobalizationSection._propResponseEncoding;
				num = base.ElementInformation.Properties[configurationProperty.Name].LineNumber;
			}
			try
			{
				if (!string.IsNullOrEmpty((string)base[GlobalizationSection._propResponseHeaderEncoding]))
				{
					this.responseHeaderEncodingCache = Encoding.GetEncoding((string)base[GlobalizationSection._propResponseHeaderEncoding]);
				}
			}
			catch
			{
				if (num > base.ElementInformation.Properties[GlobalizationSection._propResponseHeaderEncoding.Name].LineNumber)
				{
					configurationProperty = GlobalizationSection._propResponseHeaderEncoding;
					num = base.ElementInformation.Properties[configurationProperty.Name].LineNumber;
				}
			}
			try
			{
				if (!string.IsNullOrEmpty((string)base[GlobalizationSection._propRequestEncoding]))
				{
					this.requestEncodingCache = Encoding.GetEncoding((string)base[GlobalizationSection._propRequestEncoding]);
				}
			}
			catch
			{
				if (num > base.ElementInformation.Properties[GlobalizationSection._propRequestEncoding.Name].LineNumber)
				{
					configurationProperty = GlobalizationSection._propRequestEncoding;
					num = base.ElementInformation.Properties[configurationProperty.Name].LineNumber;
				}
			}
			try
			{
				if (!string.IsNullOrEmpty((string)base[GlobalizationSection._propFileEncoding]))
				{
					this.fileEncodingCache = Encoding.GetEncoding((string)base[GlobalizationSection._propFileEncoding]);
				}
			}
			catch
			{
				if (num > base.ElementInformation.Properties[GlobalizationSection._propFileEncoding.Name].LineNumber)
				{
					configurationProperty = GlobalizationSection._propFileEncoding;
					num = base.ElementInformation.Properties[configurationProperty.Name].LineNumber;
				}
			}
			try
			{
				if (!string.IsNullOrEmpty((string)base[GlobalizationSection._propCulture]))
				{
					this.CheckCulture((string)base[GlobalizationSection._propCulture]);
				}
			}
			catch
			{
				if (num > base.ElementInformation.Properties[GlobalizationSection._propCulture.Name].LineNumber)
				{
					configurationProperty = GlobalizationSection._propCulture;
					num = base.ElementInformation.Properties[GlobalizationSection._propCulture.Name].LineNumber;
				}
			}
			try
			{
				if (!string.IsNullOrEmpty((string)base[GlobalizationSection._propUICulture]))
				{
					this.CheckCulture((string)base[GlobalizationSection._propUICulture]);
				}
			}
			catch
			{
				if (num > base.ElementInformation.Properties[GlobalizationSection._propUICulture.Name].LineNumber)
				{
					configurationProperty = GlobalizationSection._propUICulture;
					num = base.ElementInformation.Properties[GlobalizationSection._propUICulture.Name].LineNumber;
				}
			}
			if (configurationProperty != null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_value_for_globalization_attr", new object[] { configurationProperty.Name }), base.ElementInformation.Properties[configurationProperty.Name].Source, base.ElementInformation.Properties[configurationProperty.Name].LineNumber);
			}
		}

		// Token: 0x04002C7F RID: 11391
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002C80 RID: 11392
		private static readonly ConfigurationProperty _propRequestEncoding = new ConfigurationProperty("requestEncoding", typeof(string), Encoding.UTF8.WebName, ConfigurationPropertyOptions.None);

		// Token: 0x04002C81 RID: 11393
		private static readonly ConfigurationProperty _propResponseEncoding = new ConfigurationProperty("responseEncoding", typeof(string), Encoding.UTF8.WebName, ConfigurationPropertyOptions.None);

		// Token: 0x04002C82 RID: 11394
		private static readonly ConfigurationProperty _propFileEncoding = new ConfigurationProperty("fileEncoding", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002C83 RID: 11395
		private static readonly ConfigurationProperty _propCulture = new ConfigurationProperty("culture", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002C84 RID: 11396
		private static readonly ConfigurationProperty _propUICulture = new ConfigurationProperty("uiCulture", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002C85 RID: 11397
		private static readonly ConfigurationProperty _propEnableClientBasedCulture = new ConfigurationProperty("enableClientBasedCulture", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002C86 RID: 11398
		private static readonly ConfigurationProperty _propResponseHeaderEncoding = new ConfigurationProperty("responseHeaderEncoding", typeof(string), Encoding.UTF8.WebName, ConfigurationPropertyOptions.None);

		// Token: 0x04002C87 RID: 11399
		private static readonly ConfigurationProperty _propResourceProviderFactoryType = new ConfigurationProperty("resourceProviderFactoryType", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002C88 RID: 11400
		private static readonly ConfigurationProperty _propEnableBestFitResponseEncoding = new ConfigurationProperty("enableBestFitResponseEncoding", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002C89 RID: 11401
		private Encoding responseEncodingCache;

		// Token: 0x04002C8A RID: 11402
		private Encoding responseHeaderEncodingCache;

		// Token: 0x04002C8B RID: 11403
		private Encoding requestEncodingCache;

		// Token: 0x04002C8C RID: 11404
		private Encoding fileEncodingCache;

		// Token: 0x04002C8D RID: 11405
		private string cultureCache;

		// Token: 0x04002C8E RID: 11406
		private string uiCultureCache;

		// Token: 0x04002C8F RID: 11407
		private Type _resourceProviderFactoryType;
	}
}
