using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures ASP.NET profiles that determine how health-monitoring events are sent to event providers. This class cannot be inherited.</summary>
	// Token: 0x020006ED RID: 1773
	public sealed class HealthMonitoringSection : ConfigurationSection
	{
		// Token: 0x0600551E RID: 21790 RVA: 0x001296AC File Offset: 0x001278AC
		static HealthMonitoringSection()
		{
			HealthMonitoringSection._properties.Add(HealthMonitoringSection._propHeartbeatInterval);
			HealthMonitoringSection._properties.Add(HealthMonitoringSection._propEnabled);
			HealthMonitoringSection._properties.Add(HealthMonitoringSection._propBufferModes);
			HealthMonitoringSection._properties.Add(HealthMonitoringSection._propProviders);
			HealthMonitoringSection._properties.Add(HealthMonitoringSection._propProfileSettingsCollection);
			HealthMonitoringSection._properties.Add(HealthMonitoringSection._propRuleSettingsCollection);
			HealthMonitoringSection._properties.Add(HealthMonitoringSection._propEventMappingSettingsCollection);
		}

		// Token: 0x17001843 RID: 6211
		// (get) Token: 0x06005520 RID: 21792 RVA: 0x0012981D File Offset: 0x00127A1D
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HealthMonitoringSection._properties;
			}
		}

		/// <summary>Gets or sets the interval used by the application domain when it raises the <see cref="T:System.Web.Management.WebHeartbeatEvent" /> event.</summary>
		/// <returns>The interval used by the application domain when it raises the <see cref="T:System.Web.Management.WebHeartbeatEvent" /> event.</returns>
		// Token: 0x17001844 RID: 6212
		// (get) Token: 0x06005521 RID: 21793 RVA: 0x00129824 File Offset: 0x00127A24
		// (set) Token: 0x06005522 RID: 21794 RVA: 0x00129836 File Offset: 0x00127A36
		[ConfigurationProperty("heartbeatInterval", DefaultValue = "00:00:00")]
		[TypeConverter(typeof(TimeSpanSecondsConverter))]
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "24.20:31:23")]
		public TimeSpan HeartbeatInterval
		{
			get
			{
				return (TimeSpan)base[HealthMonitoringSection._propHeartbeatInterval];
			}
			set
			{
				base[HealthMonitoringSection._propHeartbeatInterval] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether health monitoring is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if health monitoring is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001845 RID: 6213
		// (get) Token: 0x06005523 RID: 21795 RVA: 0x00129849 File Offset: 0x00127A49
		// (set) Token: 0x06005524 RID: 21796 RVA: 0x0012985B File Offset: 0x00127A5B
		[ConfigurationProperty("enabled", DefaultValue = true)]
		public bool Enabled
		{
			get
			{
				return (bool)base[HealthMonitoringSection._propEnabled];
			}
			set
			{
				base[HealthMonitoringSection._propEnabled] = value;
			}
		}

		/// <summary>Gets a collection of objects that specify the settings for the buffer modes.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.BufferModesCollection" /> collection of <see cref="T:System.Web.Configuration.BufferModeSettings" /> objects.</returns>
		// Token: 0x17001846 RID: 6214
		// (get) Token: 0x06005525 RID: 21797 RVA: 0x0012986E File Offset: 0x00127A6E
		[ConfigurationProperty("bufferModes")]
		public BufferModesCollection BufferModes
		{
			get
			{
				return (BufferModesCollection)base[HealthMonitoringSection._propBufferModes];
			}
		}

		/// <summary>Gets a <see cref="T:System.Configuration.ProviderSettingsCollection" /> collection of <see cref="T:System.Configuration.ProviderSettings" /> objects.</summary>
		/// <returns>A <see cref="T:System.Configuration.ProviderSettingsCollection" /> collection. The default is an empty <see cref="T:System.Configuration.ProviderSettingsCollection" /> collection.</returns>
		// Token: 0x17001847 RID: 6215
		// (get) Token: 0x06005526 RID: 21798 RVA: 0x00129880 File Offset: 0x00127A80
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[HealthMonitoringSection._propProviders];
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Configuration.ProfileSettingsCollection" /> collection of <see cref="T:System.Web.Configuration.ProfileSettings" /> objects.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.ProfileSettingsCollection" /> collection of <see cref="T:System.Web.Configuration.ProfileSettings" /> objects. The default is an empty <see cref="T:System.Web.Configuration.ProfileSettingsCollection" /> collection.</returns>
		// Token: 0x17001848 RID: 6216
		// (get) Token: 0x06005527 RID: 21799 RVA: 0x00129892 File Offset: 0x00127A92
		[ConfigurationProperty("profiles")]
		public ProfileSettingsCollection Profiles
		{
			get
			{
				return (ProfileSettingsCollection)base[HealthMonitoringSection._propProfileSettingsCollection];
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Configuration.RuleSettingsCollection" /> collection of <see cref="T:System.Web.Configuration.RuleSettings" /> objects.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.RuleSettingsCollection" /> collection. The default is an empty <see cref="T:System.Web.Configuration.RuleSettingsCollection" /> collection</returns>
		// Token: 0x17001849 RID: 6217
		// (get) Token: 0x06005528 RID: 21800 RVA: 0x001298A4 File Offset: 0x00127AA4
		[ConfigurationProperty("rules")]
		public RuleSettingsCollection Rules
		{
			get
			{
				return (RuleSettingsCollection)base[HealthMonitoringSection._propRuleSettingsCollection];
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Configuration.EventMappingSettingsCollection" /> collection of <see cref="T:System.Web.Configuration.EventMappingSettings" /> objects.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.EventMappingSettingsCollection" /> collection of <see cref="T:System.Web.Configuration.EventMappingSettings" /> objects. The default is an empty <see cref="T:System.Web.Configuration.EventMappingSettingsCollection" /> collection.</returns>
		// Token: 0x1700184A RID: 6218
		// (get) Token: 0x06005529 RID: 21801 RVA: 0x001298B6 File Offset: 0x00127AB6
		[ConfigurationProperty("eventMappings")]
		public EventMappingSettingsCollection EventMappings
		{
			get
			{
				return (EventMappingSettingsCollection)base[HealthMonitoringSection._propEventMappingSettingsCollection];
			}
		}

		// Token: 0x04002C98 RID: 11416
		private const int MAX_HEARTBEAT_VALUE = 2147483;

		// Token: 0x04002C99 RID: 11417
		private const bool DEFAULT_HEALTH_MONITORING_ENABLED = true;

		// Token: 0x04002C9A RID: 11418
		private const int DEFAULT_HEARTBEATINTERVAL = 0;

		// Token: 0x04002C9B RID: 11419
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002C9C RID: 11420
		private static readonly ConfigurationProperty _propHeartbeatInterval = new ConfigurationProperty("heartbeatInterval", typeof(TimeSpan), TimeSpan.FromSeconds(0.0), StdValidatorsAndConverters.TimeSpanSecondsConverter, new TimeSpanValidator(TimeSpan.Zero, TimeSpan.FromSeconds(2147483.0)), ConfigurationPropertyOptions.None);

		// Token: 0x04002C9D RID: 11421
		private static readonly ConfigurationProperty _propEnabled = new ConfigurationProperty("enabled", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002C9E RID: 11422
		private static readonly ConfigurationProperty _propBufferModes = new ConfigurationProperty("bufferModes", typeof(BufferModesCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002C9F RID: 11423
		private static readonly ConfigurationProperty _propProviders = new ConfigurationProperty("providers", typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002CA0 RID: 11424
		private static readonly ConfigurationProperty _propProfileSettingsCollection = new ConfigurationProperty("profiles", typeof(ProfileSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002CA1 RID: 11425
		private static readonly ConfigurationProperty _propRuleSettingsCollection = new ConfigurationProperty("rules", typeof(RuleSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002CA2 RID: 11426
		private static readonly ConfigurationProperty _propEventMappingSettingsCollection = new ConfigurationProperty("eventMappings", typeof(EventMappingSettingsCollection), null, ConfigurationPropertyOptions.None);
	}
}
