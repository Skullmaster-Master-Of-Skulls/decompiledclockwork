using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures a partial-trust assembly. This class cannot be inherited.</summary>
	// Token: 0x02000725 RID: 1829
	public sealed class PartialTrustVisibleAssembly : ConfigurationElement
	{
		// Token: 0x0600582F RID: 22575 RVA: 0x0013499C File Offset: 0x00132B9C
		static PartialTrustVisibleAssembly()
		{
			PartialTrustVisibleAssembly._properties.Add(PartialTrustVisibleAssembly._propAssemblyName);
			PartialTrustVisibleAssembly._properties.Add(PartialTrustVisibleAssembly._propPublicKey);
		}

		// Token: 0x06005830 RID: 22576 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal PartialTrustVisibleAssembly()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.PartialTrustVisibleAssembly" /> class. </summary>
		/// <param name="assemblyName">The assembly name.</param>
		/// <param name="publicKey">The hexadecimal string representation of the public key that is associated with the assembly.</param>
		// Token: 0x06005831 RID: 22577 RVA: 0x00134A13 File Offset: 0x00132C13
		public PartialTrustVisibleAssembly(string assemblyName, string publicKey)
		{
			this.AssemblyName = assemblyName;
			this.PublicKey = publicKey;
		}

		// Token: 0x17001983 RID: 6531
		// (get) Token: 0x06005832 RID: 22578 RVA: 0x00134A29 File Offset: 0x00132C29
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return PartialTrustVisibleAssembly._properties;
			}
		}

		/// <summary>Gets or sets the assembly name.</summary>
		/// <returns>The assembly name. </returns>
		// Token: 0x17001984 RID: 6532
		// (get) Token: 0x06005833 RID: 22579 RVA: 0x00134A30 File Offset: 0x00132C30
		// (set) Token: 0x06005834 RID: 22580 RVA: 0x00134A42 File Offset: 0x00132C42
		[ConfigurationProperty("assemblyName", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string AssemblyName
		{
			get
			{
				return (string)base[PartialTrustVisibleAssembly._propAssemblyName];
			}
			set
			{
				base[PartialTrustVisibleAssembly._propAssemblyName] = value;
			}
		}

		/// <summary>Gets or sets the assembly public key.</summary>
		/// <returns>The hexadecimal string representation of the public key that is associated with the assembly.</returns>
		// Token: 0x17001985 RID: 6533
		// (get) Token: 0x06005835 RID: 22581 RVA: 0x00134A50 File Offset: 0x00132C50
		// (set) Token: 0x06005836 RID: 22582 RVA: 0x00134A62 File Offset: 0x00132C62
		[ConfigurationProperty("publicKey", IsRequired = true, IsKey = false, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string PublicKey
		{
			get
			{
				return (string)base[PartialTrustVisibleAssembly._propPublicKey];
			}
			set
			{
				base[PartialTrustVisibleAssembly._propPublicKey] = value;
			}
		}

		// Token: 0x04002EE2 RID: 12002
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002EE3 RID: 12003
		private static readonly ConfigurationProperty _propAssemblyName = new ConfigurationProperty("assemblyName", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002EE4 RID: 12004
		private static readonly ConfigurationProperty _propPublicKey = new ConfigurationProperty("publicKey", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);
	}
}
