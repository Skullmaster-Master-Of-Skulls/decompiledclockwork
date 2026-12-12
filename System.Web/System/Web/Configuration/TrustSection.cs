using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures the code-access security level that is applied to an application. This class cannot be inherited.</summary>
	// Token: 0x02000766 RID: 1894
	public sealed class TrustSection : ConfigurationSection
	{
		// Token: 0x06005B4D RID: 23373 RVA: 0x0013CBB8 File Offset: 0x0013ADB8
		static TrustSection()
		{
			TrustSection._properties.Add(TrustSection._propLevel);
			TrustSection._properties.Add(TrustSection._propOriginUrl);
			TrustSection._properties.Add(TrustSection._propProcessRequestInApplicationTrust);
			TrustSection._properties.Add(TrustSection._propLegacyCasModel);
			TrustSection._properties.Add(TrustSection._propPermissionSetName);
			TrustSection._properties.Add(TrustSection._propHostSecurityPolicyResolverType);
		}

		// Token: 0x17001AC0 RID: 6848
		// (get) Token: 0x06005B4F RID: 23375 RVA: 0x0013CCEB File Offset: 0x0013AEEB
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TrustSection._properties;
			}
		}

		/// <summary>Gets or sets the name of the security level under which the application will run. </summary>
		/// <returns>The name of the trust level. The default is <see langword="&quot;Full&quot;" />.</returns>
		// Token: 0x17001AC1 RID: 6849
		// (get) Token: 0x06005B50 RID: 23376 RVA: 0x0013CCF2 File Offset: 0x0013AEF2
		// (set) Token: 0x06005B51 RID: 23377 RVA: 0x0013CD04 File Offset: 0x0013AF04
		[ConfigurationProperty("level", IsRequired = true, DefaultValue = "Full")]
		[StringValidator(MinLength = 1)]
		public string Level
		{
			get
			{
				return (string)base[TrustSection._propLevel];
			}
			set
			{
				base[TrustSection._propLevel] = value;
			}
		}

		/// <summary>Specifies the URL of origin for an application.</summary>
		/// <returns>A well-formed HTTP URL or an empty string (""). The default is an empty string.</returns>
		// Token: 0x17001AC2 RID: 6850
		// (get) Token: 0x06005B52 RID: 23378 RVA: 0x0013CD12 File Offset: 0x0013AF12
		// (set) Token: 0x06005B53 RID: 23379 RVA: 0x0013CD24 File Offset: 0x0013AF24
		[ConfigurationProperty("originUrl", DefaultValue = "")]
		public string OriginUrl
		{
			get
			{
				return (string)base[TrustSection._propOriginUrl];
			}
			set
			{
				base[TrustSection._propOriginUrl] = value;
			}
		}

		/// <summary>Gets or set a value that indicates whether page requests are automatically restricted to the permissions that are configured in the trust policy file that is applied to the ASP.NET application.</summary>
		/// <returns>
		///     <see langword="true" /> if requests are automatically restricted to the permissions that are configured in the trust policy file; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001AC3 RID: 6851
		// (get) Token: 0x06005B54 RID: 23380 RVA: 0x0013CD32 File Offset: 0x0013AF32
		// (set) Token: 0x06005B55 RID: 23381 RVA: 0x0013CD44 File Offset: 0x0013AF44
		[ConfigurationProperty("processRequestInApplicationTrust", DefaultValue = true)]
		public bool ProcessRequestInApplicationTrust
		{
			get
			{
				return (bool)base[TrustSection._propProcessRequestInApplicationTrust];
			}
			set
			{
				base[TrustSection._propProcessRequestInApplicationTrust] = value;
			}
		}

		/// <summary>Gets or set a value that indicates whether the legacy code access security is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if legacy code access security is enabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17001AC4 RID: 6852
		// (get) Token: 0x06005B56 RID: 23382 RVA: 0x0013CD57 File Offset: 0x0013AF57
		// (set) Token: 0x06005B57 RID: 23383 RVA: 0x0013CD69 File Offset: 0x0013AF69
		[ConfigurationProperty("legacyCasModel", DefaultValue = false)]
		public bool LegacyCasModel
		{
			get
			{
				return (bool)base[TrustSection._propLegacyCasModel];
			}
			set
			{
				base[TrustSection._propLegacyCasModel] = value;
			}
		}

		/// <summary>Gets or sets the name of the permission set. </summary>
		/// <returns>The name of the permission set.</returns>
		// Token: 0x17001AC5 RID: 6853
		// (get) Token: 0x06005B58 RID: 23384 RVA: 0x0013CD7C File Offset: 0x0013AF7C
		// (set) Token: 0x06005B59 RID: 23385 RVA: 0x0013CD8E File Offset: 0x0013AF8E
		[ConfigurationProperty("permissionSetName", DefaultValue = "ASP.Net")]
		public string PermissionSetName
		{
			get
			{
				return (string)base[TrustSection._propPermissionSetName];
			}
			set
			{
				base[TrustSection._propPermissionSetName] = value;
			}
		}

		/// <summary>Gets or sets the custom security-policy resolution type.</summary>
		/// <returns>The custom security-policy resolution type.</returns>
		// Token: 0x17001AC6 RID: 6854
		// (get) Token: 0x06005B5A RID: 23386 RVA: 0x0013CD9C File Offset: 0x0013AF9C
		// (set) Token: 0x06005B5B RID: 23387 RVA: 0x0013CDAE File Offset: 0x0013AFAE
		[ConfigurationProperty("hostSecurityPolicyResolverType", DefaultValue = "")]
		public string HostSecurityPolicyResolverType
		{
			get
			{
				return (string)base[TrustSection._propHostSecurityPolicyResolverType];
			}
			set
			{
				base[TrustSection._propHostSecurityPolicyResolverType] = value;
			}
		}

		// Token: 0x0400302C RID: 12332
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x0400302D RID: 12333
		private static readonly ConfigurationProperty _propLevel = new ConfigurationProperty("level", typeof(string), "Full", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x0400302E RID: 12334
		private static readonly ConfigurationProperty _propOriginUrl = new ConfigurationProperty("originUrl", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x0400302F RID: 12335
		private static readonly ConfigurationProperty _propProcessRequestInApplicationTrust = new ConfigurationProperty("processRequestInApplicationTrust", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04003030 RID: 12336
		private static readonly ConfigurationProperty _propLegacyCasModel = new ConfigurationProperty("legacyCasModel", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04003031 RID: 12337
		private static readonly ConfigurationProperty _propPermissionSetName = new ConfigurationProperty("permissionSetName", typeof(string), "ASP.Net", ConfigurationPropertyOptions.None);

		// Token: 0x04003032 RID: 12338
		private static readonly ConfigurationProperty _propHostSecurityPolicyResolverType = new ConfigurationProperty("hostSecurityPolicyResolverType", typeof(string), string.Empty, ConfigurationPropertyOptions.None);
	}
}
