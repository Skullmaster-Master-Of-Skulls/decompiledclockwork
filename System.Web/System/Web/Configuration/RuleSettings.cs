using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures the ASP.NET event rules. This class cannot be inherited.</summary>
	// Token: 0x0200074A RID: 1866
	public sealed class RuleSettings : ConfigurationElement
	{
		// Token: 0x060059C5 RID: 22981 RVA: 0x00139674 File Offset: 0x00137874
		static RuleSettings()
		{
			RuleSettings._properties.Add(RuleSettings._propName);
			RuleSettings._properties.Add(RuleSettings._propEventName);
			RuleSettings._properties.Add(RuleSettings._propProvider);
			RuleSettings._properties.Add(RuleSettings._propProfile);
			RuleSettings._properties.Add(RuleSettings._propMinInstances);
			RuleSettings._properties.Add(RuleSettings._propMaxLimit);
			RuleSettings._properties.Add(RuleSettings._propMinInterval);
			RuleSettings._properties.Add(RuleSettings._propCustom);
		}

		// Token: 0x060059C6 RID: 22982 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal RuleSettings()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.RuleSettings" /> class using default settings; however, the name, event name, and provider are specified.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.RuleSettings" /> object to create.</param>
		/// <param name="eventName">The name of the <see cref="T:System.Web.Configuration.EventMappingSettings" /> object this rule applies to.</param>
		/// <param name="provider">The name of the <see cref="T:System.Configuration.ProviderSettings" /> object this rule applies to.</param>
		// Token: 0x060059C7 RID: 22983 RVA: 0x00139842 File Offset: 0x00137A42
		public RuleSettings(string name, string eventName, string provider)
			: this()
		{
			this.Name = name;
			this.EventName = eventName;
			this.Provider = provider;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.RuleSettings" /> class where all values except those of the <see cref="P:System.Web.Configuration.RuleSettings.Custom" /> class are specified.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.RuleSettings" /> object to create.</param>
		/// <param name="eventName">The name of the <see cref="T:System.Web.Configuration.EventMappingSettings" /> object this rule applies to.</param>
		/// <param name="provider">The name of the <see cref="T:System.Configuration.ProviderSettings" /> object this rule applies to.</param>
		/// <param name="profile">The name of the <see cref="T:System.Web.Configuration.ProfileSettings" /> object this rule applies to.</param>
		/// <param name="minInstances">The minimum number of occurrences of the same type of event that can occur before the event is raised to the provider. </param>
		/// <param name="maxLimit">The maximum number of times events of the same type can be raised.</param>
		/// <param name="minInterval">The minimum time interval between two events of the same type.</param>
		// Token: 0x060059C8 RID: 22984 RVA: 0x0013985F File Offset: 0x00137A5F
		public RuleSettings(string name, string eventName, string provider, string profile, int minInstances, int maxLimit, TimeSpan minInterval)
			: this(name, eventName, provider)
		{
			this.Profile = profile;
			this.MinInstances = minInstances;
			this.MaxLimit = maxLimit;
			this.MinInterval = minInterval;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.BufferModeSettings" /> class where all values are specified.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.RuleSettings" /> object to create.</param>
		/// <param name="eventName">The name of the <see cref="T:System.Web.Configuration.EventMappingSettings" /> object this rule applies to.</param>
		/// <param name="provider">The name of the <see cref="T:System.Configuration.ProviderSettings" /> object this rule applies to.</param>
		/// <param name="profile">The name of the <see cref="T:System.Web.Configuration.ProfileSettings" /> object this rule applies to.</param>
		/// <param name="minInstances">The minimum number of occurrences of an event of the same type before the event is fired to the provider. </param>
		/// <param name="maxLimit">The maximum number of times events of the same type are fired.</param>
		/// <param name="minInterval">The minimum time interval between two events of the same type.</param>
		/// <param name="custom">The fully qualified type of a custom class that implements <see cref="T:System.Web.Management.IWebEventCustomEvaluator" />.</param>
		// Token: 0x060059C9 RID: 22985 RVA: 0x0013988A File Offset: 0x00137A8A
		public RuleSettings(string name, string eventName, string provider, string profile, int minInstances, int maxLimit, TimeSpan minInterval, string custom)
			: this(name, eventName, provider)
		{
			this.Profile = profile;
			this.MinInstances = minInstances;
			this.MaxLimit = maxLimit;
			this.MinInterval = minInterval;
			this.Custom = custom;
		}

		// Token: 0x170019FC RID: 6652
		// (get) Token: 0x060059CA RID: 22986 RVA: 0x001398BD File Offset: 0x00137ABD
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return RuleSettings._properties;
			}
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Web.Configuration.RuleSettings" /> object.</summary>
		/// <returns>The name of the <see cref="T:System.Web.Configuration.RuleSettings" /> object. The default value is an empty string ("").</returns>
		// Token: 0x170019FD RID: 6653
		// (get) Token: 0x060059CB RID: 22987 RVA: 0x001398C4 File Offset: 0x00137AC4
		// (set) Token: 0x060059CC RID: 22988 RVA: 0x001398D6 File Offset: 0x00137AD6
		[ConfigurationProperty("name", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[RuleSettings._propName];
			}
			set
			{
				base[RuleSettings._propName] = value;
			}
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Web.Configuration.EventMappingSettings" /> object this rule applies to.</summary>
		/// <returns>The name of the <see cref="T:System.Web.Configuration.EventMappingSettings" /> object this rule applies to.</returns>
		// Token: 0x170019FE RID: 6654
		// (get) Token: 0x060059CD RID: 22989 RVA: 0x001398E4 File Offset: 0x00137AE4
		// (set) Token: 0x060059CE RID: 22990 RVA: 0x001398F6 File Offset: 0x00137AF6
		[ConfigurationProperty("eventName", IsRequired = true, DefaultValue = "")]
		public string EventName
		{
			get
			{
				return (string)base[RuleSettings._propEventName];
			}
			set
			{
				base[RuleSettings._propEventName] = value;
			}
		}

		/// <summary>Gets or sets the fully qualified type of a custom class that implements <see cref="T:System.Web.Management.IWebEventCustomEvaluator" />.</summary>
		/// <returns>The fully qualified type of a custom class that implements <see cref="T:System.Web.Management.IWebEventCustomEvaluator" />.</returns>
		// Token: 0x170019FF RID: 6655
		// (get) Token: 0x060059CF RID: 22991 RVA: 0x00139904 File Offset: 0x00137B04
		// (set) Token: 0x060059D0 RID: 22992 RVA: 0x00139916 File Offset: 0x00137B16
		[ConfigurationProperty("custom", DefaultValue = "")]
		public string Custom
		{
			get
			{
				return (string)base[RuleSettings._propCustom];
			}
			set
			{
				base[RuleSettings._propCustom] = value;
			}
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Web.Configuration.ProfileSettings" /> object this rule applies to.</summary>
		/// <returns>The name of the <see cref="T:System.Web.Configuration.ProfileSettings" /> object this rule applies to.</returns>
		// Token: 0x17001A00 RID: 6656
		// (get) Token: 0x060059D1 RID: 22993 RVA: 0x00139924 File Offset: 0x00137B24
		// (set) Token: 0x060059D2 RID: 22994 RVA: 0x00139936 File Offset: 0x00137B36
		[ConfigurationProperty("profile", DefaultValue = "")]
		public string Profile
		{
			get
			{
				return (string)base[RuleSettings._propProfile];
			}
			set
			{
				base[RuleSettings._propProfile] = value;
			}
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Configuration.ProviderSettings" /> object this rule applies to.</summary>
		/// <returns>The name of the <see cref="T:System.Configuration.ProviderSettings" /> object this rule applies to.</returns>
		// Token: 0x17001A01 RID: 6657
		// (get) Token: 0x060059D3 RID: 22995 RVA: 0x00139944 File Offset: 0x00137B44
		// (set) Token: 0x060059D4 RID: 22996 RVA: 0x00139956 File Offset: 0x00137B56
		[ConfigurationProperty("provider", DefaultValue = "")]
		public string Provider
		{
			get
			{
				return (string)base[RuleSettings._propProvider];
			}
			set
			{
				base[RuleSettings._propProvider] = value;
			}
		}

		/// <summary>Gets or sets the minimum number of occurrences of the same type of event before the event is raised to the provider.</summary>
		/// <returns>The minimum number of occurrences of the same type of event before the event is raised to the provider. The default value is 1.</returns>
		// Token: 0x17001A02 RID: 6658
		// (get) Token: 0x060059D5 RID: 22997 RVA: 0x00139964 File Offset: 0x00137B64
		// (set) Token: 0x060059D6 RID: 22998 RVA: 0x00139976 File Offset: 0x00137B76
		[ConfigurationProperty("minInstances", DefaultValue = 1)]
		[IntegerValidator(MinValue = 1)]
		public int MinInstances
		{
			get
			{
				return (int)base[RuleSettings._propMinInstances];
			}
			set
			{
				base[RuleSettings._propMinInstances] = value;
			}
		}

		/// <summary>Gets or sets the maximum number of times events of the same type are raised.</summary>
		/// <returns>The maximum number of times events of the same type are raised. The default value is <see cref="F:System.Int32.MaxValue" />.</returns>
		// Token: 0x17001A03 RID: 6659
		// (get) Token: 0x060059D7 RID: 22999 RVA: 0x00139989 File Offset: 0x00137B89
		// (set) Token: 0x060059D8 RID: 23000 RVA: 0x0013999B File Offset: 0x00137B9B
		[ConfigurationProperty("maxLimit", DefaultValue = 2147483647)]
		[TypeConverter(typeof(InfiniteIntConverter))]
		[IntegerValidator(MinValue = 0)]
		public int MaxLimit
		{
			get
			{
				return (int)base[RuleSettings._propMaxLimit];
			}
			set
			{
				base[RuleSettings._propMaxLimit] = value;
			}
		}

		/// <summary>Gets or sets the minimum time interval between two events of the same type.</summary>
		/// <returns>The minimum time interval between two events of the same type. The default value is 0 ticks.</returns>
		// Token: 0x17001A04 RID: 6660
		// (get) Token: 0x060059D9 RID: 23001 RVA: 0x001399AE File Offset: 0x00137BAE
		// (set) Token: 0x060059DA RID: 23002 RVA: 0x001399C0 File Offset: 0x00137BC0
		[ConfigurationProperty("minInterval", DefaultValue = "00:00:00")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		public TimeSpan MinInterval
		{
			get
			{
				return (TimeSpan)base[RuleSettings._propMinInterval];
			}
			set
			{
				base[RuleSettings._propMinInterval] = value;
			}
		}

		// Token: 0x04002FAB RID: 12203
		internal static int DEFAULT_MIN_INSTANCES = 1;

		// Token: 0x04002FAC RID: 12204
		internal static int DEFAULT_MAX_LIMIT = int.MaxValue;

		// Token: 0x04002FAD RID: 12205
		internal static TimeSpan DEFAULT_MIN_INTERVAL = TimeSpan.Zero;

		// Token: 0x04002FAE RID: 12206
		internal static string DEFAULT_CUSTOM_EVAL = null;

		// Token: 0x04002FAF RID: 12207
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002FB0 RID: 12208
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002FB1 RID: 12209
		private static readonly ConfigurationProperty _propEventName = new ConfigurationProperty("eventName", typeof(string), string.Empty, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04002FB2 RID: 12210
		private static readonly ConfigurationProperty _propProvider = new ConfigurationProperty("provider", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002FB3 RID: 12211
		private static readonly ConfigurationProperty _propProfile = new ConfigurationProperty("profile", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002FB4 RID: 12212
		private static readonly ConfigurationProperty _propMinInstances = new ConfigurationProperty("minInstances", typeof(int), RuleSettings.DEFAULT_MIN_INSTANCES, null, StdValidatorsAndConverters.NonZeroPositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002FB5 RID: 12213
		private static readonly ConfigurationProperty _propMaxLimit = new ConfigurationProperty("maxLimit", typeof(int), RuleSettings.DEFAULT_MAX_LIMIT, new InfiniteIntConverter(), StdValidatorsAndConverters.PositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002FB6 RID: 12214
		private static readonly ConfigurationProperty _propMinInterval = new ConfigurationProperty("minInterval", typeof(TimeSpan), RuleSettings.DEFAULT_MIN_INTERVAL, StdValidatorsAndConverters.InfiniteTimeSpanConverter, null, ConfigurationPropertyOptions.None);

		// Token: 0x04002FB7 RID: 12215
		private static readonly ConfigurationProperty _propCustom = new ConfigurationProperty("custom", typeof(string), string.Empty, ConfigurationPropertyOptions.None);
	}
}
