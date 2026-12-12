using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Defines configuration settings that are used to support the security infrastructure of a Web application. This class cannot be inherited.</summary>
	// Token: 0x0200074E RID: 1870
	public sealed class SecurityPolicySection : ConfigurationSection
	{
		// Token: 0x06005A2E RID: 23086 RVA: 0x0013A388 File Offset: 0x00138588
		static SecurityPolicySection()
		{
			SecurityPolicySection._properties.Add(SecurityPolicySection._propTrustLevels);
		}

		// Token: 0x17001A34 RID: 6708
		// (get) Token: 0x06005A30 RID: 23088 RVA: 0x0013A3BA File Offset: 0x001385BA
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SecurityPolicySection._properties;
			}
		}

		/// <summary>Gets the <see cref="P:System.Web.Configuration.SecurityPolicySection.TrustLevels" /> collection.</summary>
		/// <returns>A collection of <see cref="P:System.Web.Configuration.SecurityPolicySection.TrustLevels" /> objects. </returns>
		// Token: 0x17001A35 RID: 6709
		// (get) Token: 0x06005A31 RID: 23089 RVA: 0x0013A3C1 File Offset: 0x001385C1
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public TrustLevelCollection TrustLevels
		{
			get
			{
				return (TrustLevelCollection)base[SecurityPolicySection._propTrustLevels];
			}
		}

		// Token: 0x04002FC2 RID: 12226
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002FC3 RID: 12227
		private static readonly ConfigurationProperty _propTrustLevels = new ConfigurationProperty(null, typeof(TrustLevelCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
