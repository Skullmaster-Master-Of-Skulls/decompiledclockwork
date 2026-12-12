using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Configures Passport-based authentication in ASP.NET applications.</summary>
	// Token: 0x02000727 RID: 1831
	[Obsolete("This type is obsolete. The Passport authentication product is no longer supported and has been superseded by Live ID.")]
	public sealed class PassportAuthentication : ConfigurationElement
	{
		// Token: 0x06005843 RID: 22595 RVA: 0x00134AA8 File Offset: 0x00132CA8
		static PassportAuthentication()
		{
			PassportAuthentication._properties.Add(PassportAuthentication._propRedirectUrl);
		}

		// Token: 0x17001988 RID: 6536
		// (get) Token: 0x06005845 RID: 22597 RVA: 0x00134B12 File Offset: 0x00132D12
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return PassportAuthentication._properties;
			}
		}

		/// <summary>Gets or sets the URL to which the request is redirected.</summary>
		/// <returns>The URL of the page to which the request is redirected.</returns>
		// Token: 0x17001989 RID: 6537
		// (get) Token: 0x06005846 RID: 22598 RVA: 0x00134B19 File Offset: 0x00132D19
		// (set) Token: 0x06005847 RID: 22599 RVA: 0x00134B2B File Offset: 0x00132D2B
		[ConfigurationProperty("redirectUrl", DefaultValue = "internal")]
		[StringValidator]
		public string RedirectUrl
		{
			get
			{
				return (string)base[PassportAuthentication._propRedirectUrl];
			}
			set
			{
				base[PassportAuthentication._propRedirectUrl] = value;
			}
		}

		// Token: 0x1700198A RID: 6538
		// (get) Token: 0x06005848 RID: 22600 RVA: 0x00134B39 File Offset: 0x00132D39
		protected override ConfigurationElementProperty ElementProperty
		{
			get
			{
				return PassportAuthentication.s_elemProperty;
			}
		}

		// Token: 0x06005849 RID: 22601 RVA: 0x00134B40 File Offset: 0x00132D40
		private static void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("passport");
			}
			PassportAuthentication passportAuthentication = (PassportAuthentication)value;
			if (StringUtil.StringStartsWith(passportAuthentication.RedirectUrl, "\\\\") || (passportAuthentication.RedirectUrl.Length > 1 && passportAuthentication.RedirectUrl[1] == ':'))
			{
				throw new ConfigurationErrorsException(SR.GetString("Auth_bad_url"));
			}
		}

		// Token: 0x04002EE6 RID: 12006
		private static readonly ConfigurationElementProperty s_elemProperty = new ConfigurationElementProperty(new CallbackValidator(typeof(PassportAuthentication), new ValidatorCallback(PassportAuthentication.Validate)));

		// Token: 0x04002EE7 RID: 12007
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002EE8 RID: 12008
		private static readonly ConfigurationProperty _propRedirectUrl = new ConfigurationProperty("redirectUrl", typeof(string), "internal", ConfigurationPropertyOptions.None);
	}
}
