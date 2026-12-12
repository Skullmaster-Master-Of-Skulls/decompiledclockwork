using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Maps a URL that is displayed to users to the URL of a page in your Web application. This class cannot be inherited.</summary>
	// Token: 0x02000768 RID: 1896
	public sealed class UrlMapping : ConfigurationElement
	{
		// Token: 0x06005B67 RID: 23399 RVA: 0x0013CE48 File Offset: 0x0013B048
		static UrlMapping()
		{
			UrlMapping._properties.Add(UrlMapping._propUrl);
			UrlMapping._properties.Add(UrlMapping._propMappedUrl);
		}

		// Token: 0x06005B68 RID: 23400 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal UrlMapping()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.UrlMapping" /> class.</summary>
		/// <param name="url">The URL to be displayed to the user.</param>
		/// <param name="mappedUrl">A URL that exists in your Web application.</param>
		// Token: 0x06005B69 RID: 23401 RVA: 0x0013CEDD File Offset: 0x0013B0DD
		public UrlMapping(string url, string mappedUrl)
		{
			base[UrlMapping._propUrl] = url;
			base[UrlMapping._propMappedUrl] = mappedUrl;
		}

		// Token: 0x17001ACF RID: 6863
		// (get) Token: 0x06005B6A RID: 23402 RVA: 0x0013CEFD File Offset: 0x0013B0FD
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return UrlMapping._properties;
			}
		}

		/// <summary>Gets the URL that is displayed to the user.</summary>
		/// <returns>The URL that is displayed to the user.</returns>
		// Token: 0x17001AD0 RID: 6864
		// (get) Token: 0x06005B6B RID: 23403 RVA: 0x0013CF04 File Offset: 0x0013B104
		[ConfigurationProperty("url", IsRequired = true, IsKey = true)]
		public string Url
		{
			get
			{
				return (string)base[UrlMapping._propUrl];
			}
		}

		/// <summary>A URL in your Web application.</summary>
		/// <returns>The URL in your Web application that has been mapped to the value specified by the <see cref="P:System.Web.Configuration.UrlMapping.Url" /> property. </returns>
		// Token: 0x17001AD1 RID: 6865
		// (get) Token: 0x06005B6C RID: 23404 RVA: 0x0013CF16 File Offset: 0x0013B116
		[ConfigurationProperty("mappedUrl", IsRequired = true)]
		public string MappedUrl
		{
			get
			{
				return (string)base[UrlMapping._propMappedUrl];
			}
		}

		// Token: 0x06005B6D RID: 23405 RVA: 0x0013CF28 File Offset: 0x0013B128
		private static void ValidateUrl(object value)
		{
			StdValidatorsAndConverters.NonEmptyStringValidator.Validate(value);
			string text = (string)value;
			if (!UrlPath.IsAppRelativePath(text))
			{
				throw new ConfigurationErrorsException(SR.GetString("UrlMappings_only_app_relative_url_allowed", new object[] { text }));
			}
		}

		// Token: 0x04003034 RID: 12340
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04003035 RID: 12341
		private static readonly ConfigurationProperty _propUrl = new ConfigurationProperty("url", typeof(string), null, StdValidatorsAndConverters.WhiteSpaceTrimStringConverter, new CallbackValidator(typeof(string), new ValidatorCallback(UrlMapping.ValidateUrl)), ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04003036 RID: 12342
		private static readonly ConfigurationProperty _propMappedUrl = new ConfigurationProperty("mappedUrl", typeof(string), null, StdValidatorsAndConverters.WhiteSpaceTrimStringConverter, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);
	}
}
