using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Defines configuration settings that control the behavior of the application hosting environment. This class cannot be inherited.</summary>
	// Token: 0x020006EF RID: 1775
	public sealed class HostingEnvironmentSection : ConfigurationSection
	{
		// Token: 0x06005537 RID: 21815 RVA: 0x0012A2B4 File Offset: 0x001284B4
		static HostingEnvironmentSection()
		{
			HostingEnvironmentSection._properties.Add(HostingEnvironmentSection._propIdleTimeout);
			HostingEnvironmentSection._properties.Add(HostingEnvironmentSection._propShutdownTimeout);
			HostingEnvironmentSection._properties.Add(HostingEnvironmentSection._propShadowCopyBinAssemblies);
			HostingEnvironmentSection._properties.Add(HostingEnvironmentSection._propUrlMetadataSlidingExpiration);
		}

		// Token: 0x1700184D RID: 6221
		// (get) Token: 0x06005539 RID: 21817 RVA: 0x0012A3E1 File Offset: 0x001285E1
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HostingEnvironmentSection._properties;
			}
		}

		/// <summary>Gets or sets the amount of time, in seconds, to gracefully shut down the application.</summary>
		/// <returns>A <see cref="T:System.TimeSpan" /> that is the specified number of seconds to gracefully shut down the application. The default is 30 seconds.</returns>
		// Token: 0x1700184E RID: 6222
		// (get) Token: 0x0600553A RID: 21818 RVA: 0x0012A3E8 File Offset: 0x001285E8
		// (set) Token: 0x0600553B RID: 21819 RVA: 0x0012A3FA File Offset: 0x001285FA
		[ConfigurationProperty("shutdownTimeout", DefaultValue = "00:00:30")]
		[TypeConverter(typeof(TimeSpanSecondsConverter))]
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		public TimeSpan ShutdownTimeout
		{
			get
			{
				return (TimeSpan)base[HostingEnvironmentSection._propShutdownTimeout];
			}
			set
			{
				base[HostingEnvironmentSection._propShutdownTimeout] = value;
			}
		}

		/// <summary>Gets or sets the amount of time, in minutes, before unloading an inactive application.</summary>
		/// <returns>A <see cref="T:System.TimeSpan" /> that is the specified number of minutes before unloading an inactive application. </returns>
		// Token: 0x1700184F RID: 6223
		// (get) Token: 0x0600553C RID: 21820 RVA: 0x0012A40D File Offset: 0x0012860D
		// (set) Token: 0x0600553D RID: 21821 RVA: 0x0012A41F File Offset: 0x0012861F
		[ConfigurationProperty("idleTimeout", DefaultValue = "10675199.02:48:05.4775807")]
		[TypeConverter(typeof(TimeSpanMinutesOrInfiniteConverter))]
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		public TimeSpan IdleTimeout
		{
			get
			{
				return (TimeSpan)base[HostingEnvironmentSection._propIdleTimeout];
			}
			set
			{
				base[HostingEnvironmentSection._propIdleTimeout] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the assemblies of an application in Bin are shadow copied to the application's ASP.NET Temporary Files directory. </summary>
		/// <returns>
		///     <see langword="true" /> if the assemblies of an application in Bin are shadow copied to the application's ASP.NET Temporary Files directory; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001850 RID: 6224
		// (get) Token: 0x0600553E RID: 21822 RVA: 0x0012A432 File Offset: 0x00128632
		// (set) Token: 0x0600553F RID: 21823 RVA: 0x0012A444 File Offset: 0x00128644
		[ConfigurationProperty("shadowCopyBinAssemblies", DefaultValue = true)]
		public bool ShadowCopyBinAssemblies
		{
			get
			{
				return (bool)base[HostingEnvironmentSection._propShadowCopyBinAssemblies];
			}
			set
			{
				base[HostingEnvironmentSection._propShadowCopyBinAssemblies] = value;
			}
		}

		/// <summary>Gets or sets a value that determines how ASP.NET caches URL metadata.</summary>
		/// <returns>A value that determines how ASP.NET caches URL metadata. The default value is 1 minute.</returns>
		// Token: 0x17001851 RID: 6225
		// (get) Token: 0x06005540 RID: 21824 RVA: 0x0012A457 File Offset: 0x00128657
		// (set) Token: 0x06005541 RID: 21825 RVA: 0x0012A469 File Offset: 0x00128669
		[ConfigurationProperty("urlMetadataSlidingExpiration", DefaultValue = "00:01:00")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		public TimeSpan UrlMetadataSlidingExpiration
		{
			get
			{
				return (TimeSpan)base[HostingEnvironmentSection._propUrlMetadataSlidingExpiration];
			}
			set
			{
				base[HostingEnvironmentSection._propUrlMetadataSlidingExpiration] = value;
			}
		}

		// Token: 0x04002CAC RID: 11436
		internal const int DefaultShutdownTimeout = 30;

		// Token: 0x04002CAD RID: 11437
		internal static readonly TimeSpan DefaultIdleTimeout = TimeSpan.MaxValue;

		// Token: 0x04002CAE RID: 11438
		internal static readonly TimeSpan DefaultUrlMetadataSlidingExpiration = TimeSpan.FromMinutes(1.0);

		// Token: 0x04002CAF RID: 11439
		internal const string sectionName = "system.web/hostingEnvironment";

		// Token: 0x04002CB0 RID: 11440
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002CB1 RID: 11441
		private static readonly ConfigurationProperty _propIdleTimeout = new ConfigurationProperty("idleTimeout", typeof(TimeSpan), HostingEnvironmentSection.DefaultIdleTimeout, StdValidatorsAndConverters.TimeSpanMinutesOrInfiniteConverter, StdValidatorsAndConverters.PositiveTimeSpanValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002CB2 RID: 11442
		private static readonly ConfigurationProperty _propShutdownTimeout = new ConfigurationProperty("shutdownTimeout", typeof(TimeSpan), TimeSpan.FromSeconds(30.0), StdValidatorsAndConverters.TimeSpanSecondsConverter, StdValidatorsAndConverters.PositiveTimeSpanValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002CB3 RID: 11443
		private static readonly ConfigurationProperty _propShadowCopyBinAssemblies = new ConfigurationProperty("shadowCopyBinAssemblies", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002CB4 RID: 11444
		private static readonly ConfigurationProperty _propUrlMetadataSlidingExpiration = new ConfigurationProperty("urlMetadataSlidingExpiration", typeof(TimeSpan), HostingEnvironmentSection.DefaultUrlMetadataSlidingExpiration, StdValidatorsAndConverters.InfiniteTimeSpanConverter, new TimeSpanValidator(TimeSpan.Zero, TimeSpan.MaxValue), ConfigurationPropertyOptions.None);
	}
}
