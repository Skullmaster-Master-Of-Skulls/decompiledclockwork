using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures the output cache settings for application pages . This class cannot be inherited.</summary>
	// Token: 0x02000721 RID: 1825
	public sealed class OutputCacheSettingsSection : ConfigurationSection
	{
		// Token: 0x060057E6 RID: 22502 RVA: 0x00133789 File Offset: 0x00131989
		static OutputCacheSettingsSection()
		{
			OutputCacheSettingsSection._properties.Add(OutputCacheSettingsSection._propOutputCacheProfiles);
		}

		// Token: 0x1700195B RID: 6491
		// (get) Token: 0x060057E8 RID: 22504 RVA: 0x001337BF File Offset: 0x001319BF
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return OutputCacheSettingsSection._properties;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Configuration.OutputCacheProfileCollection" />.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.OutputCacheProfileCollection" /> of <see cref="T:System.Web.Configuration.OutputCacheProfile" /> objects</returns>
		// Token: 0x1700195C RID: 6492
		// (get) Token: 0x060057E9 RID: 22505 RVA: 0x001337C6 File Offset: 0x001319C6
		[ConfigurationProperty("outputCacheProfiles")]
		public OutputCacheProfileCollection OutputCacheProfiles
		{
			get
			{
				return (OutputCacheProfileCollection)base[OutputCacheSettingsSection._propOutputCacheProfiles];
			}
		}

		// Token: 0x04002EB2 RID: 11954
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002EB3 RID: 11955
		private static readonly ConfigurationProperty _propOutputCacheProfiles = new ConfigurationProperty("outputCacheProfiles", typeof(OutputCacheProfileCollection), null, ConfigurationPropertyOptions.None);
	}
}
