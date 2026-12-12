using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures a full trust assembly. This class cannot be inherited.</summary>
	// Token: 0x020006E3 RID: 1763
	public sealed class FullTrustAssembly : ConfigurationElement
	{
		// Token: 0x060054C2 RID: 21698 RVA: 0x001284B4 File Offset: 0x001266B4
		static FullTrustAssembly()
		{
			FullTrustAssembly._properties.Add(FullTrustAssembly._propAssemblyName);
			FullTrustAssembly._properties.Add(FullTrustAssembly._propVersion);
			FullTrustAssembly._properties.Add(FullTrustAssembly._propPublicKey);
		}

		// Token: 0x060054C3 RID: 21699 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal FullTrustAssembly()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.FullTrustAssembly" /> class.</summary>
		/// <param name="assemblyName">The assembly name.</param>
		/// <param name="version">The assembly version number.</param>
		/// <param name="publicKey">The hexadecimal string representation of the public key that is associated with the assembly.</param>
		// Token: 0x060054C4 RID: 21700 RVA: 0x0012855B File Offset: 0x0012675B
		public FullTrustAssembly(string assemblyName, string version, string publicKey)
		{
			this.AssemblyName = assemblyName;
			this.Version = version;
			this.PublicKey = publicKey;
		}

		// Token: 0x17001830 RID: 6192
		// (get) Token: 0x060054C5 RID: 21701 RVA: 0x00128578 File Offset: 0x00126778
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FullTrustAssembly._properties;
			}
		}

		/// <summary>Gets or sets the assembly name.</summary>
		/// <returns>The assembly name.</returns>
		// Token: 0x17001831 RID: 6193
		// (get) Token: 0x060054C6 RID: 21702 RVA: 0x0012857F File Offset: 0x0012677F
		// (set) Token: 0x060054C7 RID: 21703 RVA: 0x00128591 File Offset: 0x00126791
		[ConfigurationProperty("assemblyName", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string AssemblyName
		{
			get
			{
				return (string)base[FullTrustAssembly._propAssemblyName];
			}
			set
			{
				base[FullTrustAssembly._propAssemblyName] = value;
			}
		}

		/// <summary>Gets or sets the assembly version number.</summary>
		/// <returns>The assembly version number.</returns>
		// Token: 0x17001832 RID: 6194
		// (get) Token: 0x060054C8 RID: 21704 RVA: 0x0012859F File Offset: 0x0012679F
		// (set) Token: 0x060054C9 RID: 21705 RVA: 0x001285B1 File Offset: 0x001267B1
		[ConfigurationProperty("version", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Version
		{
			get
			{
				return (string)base[FullTrustAssembly._propVersion];
			}
			set
			{
				base[FullTrustAssembly._propVersion] = value;
			}
		}

		/// <summary>Gets or sets the assembly public key.</summary>
		/// <returns>The hexadecimal representation of the public key that is associated with the assembly.</returns>
		// Token: 0x17001833 RID: 6195
		// (get) Token: 0x060054CA RID: 21706 RVA: 0x001285BF File Offset: 0x001267BF
		// (set) Token: 0x060054CB RID: 21707 RVA: 0x001285D1 File Offset: 0x001267D1
		[ConfigurationProperty("publicKey", IsRequired = true, IsKey = false, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string PublicKey
		{
			get
			{
				return (string)base[FullTrustAssembly._propPublicKey];
			}
			set
			{
				base[FullTrustAssembly._propPublicKey] = value;
			}
		}

		// Token: 0x04002C7A RID: 11386
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002C7B RID: 11387
		private static readonly ConfigurationProperty _propAssemblyName = new ConfigurationProperty("assemblyName", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002C7C RID: 11388
		private static readonly ConfigurationProperty _propVersion = new ConfigurationProperty("version", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002C7D RID: 11389
		private static readonly ConfigurationProperty _propPublicKey = new ConfigurationProperty("publicKey", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);
	}
}
