using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures the <see langword="caching" /> group within a configuration file. This class cannot be inherited. </summary>
	// Token: 0x02000759 RID: 1881
	public sealed class SystemWebCachingSectionGroup : ConfigurationSectionGroup
	{
		/// <summary>Gets the <see langword="cache" /> section contained within the configuration.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.CacheSection" /> object.</returns>
		// Token: 0x17001A6D RID: 6765
		// (get) Token: 0x06005AAA RID: 23210 RVA: 0x0013B728 File Offset: 0x00139928
		[ConfigurationProperty("cache")]
		public CacheSection Cache
		{
			get
			{
				return (CacheSection)base.Sections["cache"];
			}
		}

		/// <summary>Gets the <see langword="outputCache" /> section contained within the configuration.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.OutputCacheSection" /> object.</returns>
		// Token: 0x17001A6E RID: 6766
		// (get) Token: 0x06005AAB RID: 23211 RVA: 0x0013B73F File Offset: 0x0013993F
		[ConfigurationProperty("outputCache")]
		public OutputCacheSection OutputCache
		{
			get
			{
				return (OutputCacheSection)base.Sections["outputCache"];
			}
		}

		/// <summary>Gets the <see langword="outputCacheSettings" /> section contained within the configuration.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.OutputCacheSettingsSection" /> object.</returns>
		// Token: 0x17001A6F RID: 6767
		// (get) Token: 0x06005AAC RID: 23212 RVA: 0x0013B756 File Offset: 0x00139956
		[ConfigurationProperty("outputCacheSettings")]
		public OutputCacheSettingsSection OutputCacheSettings
		{
			get
			{
				return (OutputCacheSettingsSection)base.Sections["outputCacheSettings"];
			}
		}

		/// <summary>Gets the <see langword="sqlCacheDependency" /> section contained within the configuration.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.SqlCacheDependencySection" /> object.</returns>
		// Token: 0x17001A70 RID: 6768
		// (get) Token: 0x06005AAD RID: 23213 RVA: 0x0013B76D File Offset: 0x0013996D
		[ConfigurationProperty("sqlCacheDependency")]
		public SqlCacheDependencySection SqlCacheDependency
		{
			get
			{
				return (SqlCacheDependencySection)base.Sections["sqlCacheDependency"];
			}
		}
	}
}
