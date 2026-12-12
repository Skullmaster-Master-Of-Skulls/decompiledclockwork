using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Configures a <see cref="T:System.Web.Configuration.CustomError" /> section to map an ASP.NET error code to a custom page. This class cannot be inherited.</summary>
	// Token: 0x020006CB RID: 1739
	public sealed class CustomError : ConfigurationElement
	{
		// Token: 0x060053D1 RID: 21457 RVA: 0x001265D0 File Offset: 0x001247D0
		static CustomError()
		{
			CustomError._properties.Add(CustomError._propStatusCode);
			CustomError._properties.Add(CustomError._propRedirect);
		}

		// Token: 0x060053D2 RID: 21458 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal CustomError()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.CustomError" /> class. </summary>
		/// <param name="statusCode">The HTTP status code that will result in redirection to the error page.</param>
		/// <param name="redirect">The URL of the custom page mapped to the error code.</param>
		// Token: 0x060053D3 RID: 21459 RVA: 0x0012664E File Offset: 0x0012484E
		public CustomError(int statusCode, string redirect)
			: this()
		{
			this.StatusCode = statusCode;
			this.Redirect = redirect;
		}

		/// <summary>Compares <see cref="T:System.Web.Configuration.CustomError" /> errors.</summary>
		/// <param name="customError">The error to compare against.</param>
		/// <returns>
		///     <see langword="true" /> if the errors  are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x060053D4 RID: 21460 RVA: 0x00126664 File Offset: 0x00124864
		public override bool Equals(object customError)
		{
			CustomError customError2 = customError as CustomError;
			return customError2 != null && customError2.StatusCode == this.StatusCode && customError2.Redirect == this.Redirect;
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.CustomError" /> object hash code.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.CustomError" /> object hash code.</returns>
		// Token: 0x060053D5 RID: 21461 RVA: 0x0012669C File Offset: 0x0012489C
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this.StatusCode, this.Redirect.GetHashCode());
		}

		// Token: 0x170017E5 RID: 6117
		// (get) Token: 0x060053D6 RID: 21462 RVA: 0x001266B4 File Offset: 0x001248B4
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CustomError._properties;
			}
		}

		/// <summary>Gets or sets the HTTP error status code.</summary>
		/// <returns>The HTTP error status code that causes the redirection to the custom error page.</returns>
		// Token: 0x170017E6 RID: 6118
		// (get) Token: 0x060053D7 RID: 21463 RVA: 0x001266BB File Offset: 0x001248BB
		// (set) Token: 0x060053D8 RID: 21464 RVA: 0x001266CD File Offset: 0x001248CD
		[ConfigurationProperty("statusCode", IsRequired = true, IsKey = true)]
		[IntegerValidator(MinValue = 100, MaxValue = 999)]
		public int StatusCode
		{
			get
			{
				return (int)base[CustomError._propStatusCode];
			}
			set
			{
				base[CustomError._propStatusCode] = value;
			}
		}

		/// <summary>Gets or sets the redirection URL.</summary>
		/// <returns>The URL to which the application is redirected when an error occurs.</returns>
		// Token: 0x170017E7 RID: 6119
		// (get) Token: 0x060053D9 RID: 21465 RVA: 0x001266E0 File Offset: 0x001248E0
		// (set) Token: 0x060053DA RID: 21466 RVA: 0x001266F2 File Offset: 0x001248F2
		[ConfigurationProperty("redirect", IsRequired = true)]
		[StringValidator(MinLength = 1)]
		public string Redirect
		{
			get
			{
				return (string)base[CustomError._propRedirect];
			}
			set
			{
				base[CustomError._propRedirect] = value;
			}
		}

		// Token: 0x04002C1D RID: 11293
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002C1E RID: 11294
		private static readonly ConfigurationProperty _propStatusCode = new ConfigurationProperty("statusCode", typeof(int), null, null, new IntegerValidator(100, 999), ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002C1F RID: 11295
		private static readonly ConfigurationProperty _propRedirect = new ConfigurationProperty("redirect", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);
	}
}
