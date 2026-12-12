using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures the global cache settings for an ASP.NET application. This class cannot be inherited.</summary>
	// Token: 0x020006AF RID: 1711
	public sealed class CacheSection : ConfigurationSection
	{
		// Token: 0x060052F6 RID: 21238 RVA: 0x00123CD4 File Offset: 0x00121ED4
		static CacheSection()
		{
			CacheSection._properties.Add(CacheSection._propProviders);
			CacheSection._properties.Add(CacheSection._propDefaultProvider);
			CacheSection._properties.Add(CacheSection._propDisableMemoryCollection);
			CacheSection._properties.Add(CacheSection._propDisableExpiration);
			CacheSection._properties.Add(CacheSection._propPrivateBytesLimit);
			CacheSection._properties.Add(CacheSection._propPercentagePhysicalMemoryUsedLimit);
			CacheSection._properties.Add(CacheSection._propPrivateBytesPollTime);
		}

		/// <summary>Gets the provider settings collection.</summary>
		/// <returns>The provider settings collection.</returns>
		// Token: 0x1700179C RID: 6044
		// (get) Token: 0x060052F8 RID: 21240 RVA: 0x00123E66 File Offset: 0x00122066
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[CacheSection._propProviders];
			}
		}

		/// <summary>Gets or sets the default provider.</summary>
		/// <returns>The default provider.</returns>
		// Token: 0x1700179D RID: 6045
		// (get) Token: 0x060052F9 RID: 21241 RVA: 0x00123E78 File Offset: 0x00122078
		// (set) Token: 0x060052FA RID: 21242 RVA: 0x00123E8A File Offset: 0x0012208A
		[ConfigurationProperty("defaultProvider", DefaultValue = null)]
		[StringValidator(MinLength = 1)]
		public string DefaultProvider
		{
			get
			{
				return (string)base[CacheSection._propDefaultProvider];
			}
			set
			{
				base[CacheSection._propDefaultProvider] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the cache memory collection is disabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the cache memory collection is disabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700179E RID: 6046
		// (get) Token: 0x060052FB RID: 21243 RVA: 0x00123E98 File Offset: 0x00122098
		// (set) Token: 0x060052FC RID: 21244 RVA: 0x00123EAA File Offset: 0x001220AA
		[ConfigurationProperty("disableMemoryCollection", DefaultValue = false)]
		public bool DisableMemoryCollection
		{
			get
			{
				return (bool)base[CacheSection._propDisableMemoryCollection];
			}
			set
			{
				base[CacheSection._propDisableMemoryCollection] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the cache expiration is disabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the cache expiration is disabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700179F RID: 6047
		// (get) Token: 0x060052FD RID: 21245 RVA: 0x00123EBD File Offset: 0x001220BD
		// (set) Token: 0x060052FE RID: 21246 RVA: 0x00123ECF File Offset: 0x001220CF
		[ConfigurationProperty("disableExpiration", DefaultValue = false)]
		public bool DisableExpiration
		{
			get
			{
				return (bool)base[CacheSection._propDisableExpiration];
			}
			set
			{
				base[CacheSection._propDisableExpiration] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the maximum size of the working-process private space.</summary>
		/// <returns>The maximum number, in bytes, of the private space allocated to the working process. The default value is 0.</returns>
		// Token: 0x170017A0 RID: 6048
		// (get) Token: 0x060052FF RID: 21247 RVA: 0x00123EE2 File Offset: 0x001220E2
		// (set) Token: 0x06005300 RID: 21248 RVA: 0x00123EF4 File Offset: 0x001220F4
		[ConfigurationProperty("privateBytesLimit", DefaultValue = 0L)]
		[LongValidator(MinValue = 0L)]
		public long PrivateBytesLimit
		{
			get
			{
				return (long)base[CacheSection._propPrivateBytesLimit];
			}
			set
			{
				base[CacheSection._propPrivateBytesLimit] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the maximum percentage of virtual memory usage.</summary>
		/// <returns>The maximum percentage of virtual memory usage. The default value is 90%.</returns>
		// Token: 0x170017A1 RID: 6049
		// (get) Token: 0x06005301 RID: 21249 RVA: 0x00123F07 File Offset: 0x00122107
		// (set) Token: 0x06005302 RID: 21250 RVA: 0x00123F19 File Offset: 0x00122119
		[ConfigurationProperty("percentagePhysicalMemoryUsedLimit", DefaultValue = 0)]
		[IntegerValidator(MinValue = 0, MaxValue = 100)]
		public int PercentagePhysicalMemoryUsedLimit
		{
			get
			{
				return (int)base[CacheSection._propPercentagePhysicalMemoryUsedLimit];
			}
			set
			{
				base[CacheSection._propPercentagePhysicalMemoryUsedLimit] = value;
			}
		}

		// Token: 0x170017A2 RID: 6050
		// (get) Token: 0x06005303 RID: 21251 RVA: 0x00123F2C File Offset: 0x0012212C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CacheSection._properties;
			}
		}

		/// <summary>Gets or sets a value indicating the time interval between polling for the worker-process memory usage.</summary>
		/// <returns>The time interval between polling for the worker process memory usage. The default value is 2 minutes.</returns>
		// Token: 0x170017A3 RID: 6051
		// (get) Token: 0x06005304 RID: 21252 RVA: 0x00123F33 File Offset: 0x00122133
		// (set) Token: 0x06005305 RID: 21253 RVA: 0x00123F45 File Offset: 0x00122145
		[ConfigurationProperty("privateBytesPollTime", DefaultValue = "00:02:00")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		public TimeSpan PrivateBytesPollTime
		{
			get
			{
				return (TimeSpan)base[CacheSection._propPrivateBytesPollTime];
			}
			set
			{
				base[CacheSection._propPrivateBytesPollTime] = value;
			}
		}

		// Token: 0x04002B7A RID: 11130
		internal static TimeSpan DefaultPrivateBytesPollTime = new TimeSpan(0, 2, 0);

		// Token: 0x04002B7B RID: 11131
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002B7C RID: 11132
		private static readonly ConfigurationProperty _propDisableMemoryCollection = new ConfigurationProperty("disableMemoryCollection", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002B7D RID: 11133
		private static readonly ConfigurationProperty _propDisableExpiration = new ConfigurationProperty("disableExpiration", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002B7E RID: 11134
		private static readonly ConfigurationProperty _propPrivateBytesLimit = new ConfigurationProperty("privateBytesLimit", typeof(long), 0L, null, new LongValidator(0L, long.MaxValue), ConfigurationPropertyOptions.None);

		// Token: 0x04002B7F RID: 11135
		private static readonly ConfigurationProperty _propPercentagePhysicalMemoryUsedLimit = new ConfigurationProperty("percentagePhysicalMemoryUsedLimit", typeof(int), 0, null, new IntegerValidator(0, 100), ConfigurationPropertyOptions.None);

		// Token: 0x04002B80 RID: 11136
		private static readonly ConfigurationProperty _propPrivateBytesPollTime = new ConfigurationProperty("privateBytesPollTime", typeof(TimeSpan), CacheSection.DefaultPrivateBytesPollTime, StdValidatorsAndConverters.InfiniteTimeSpanConverter, StdValidatorsAndConverters.PositiveTimeSpanValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002B81 RID: 11137
		private static readonly ConfigurationProperty _propProviders = new ConfigurationProperty("providers", typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002B82 RID: 11138
		private static readonly ConfigurationProperty _propDefaultProvider = new ConfigurationProperty("defaultProvider", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);
	}
}
