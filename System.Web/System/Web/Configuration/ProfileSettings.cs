using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures the ASP.NET event profiles. This class cannot be inherited.</summary>
	// Token: 0x02000736 RID: 1846
	public sealed class ProfileSettings : ConfigurationElement
	{
		// Token: 0x06005911 RID: 22801 RVA: 0x00136D44 File Offset: 0x00134F44
		static ProfileSettings()
		{
			ProfileSettings._properties.Add(ProfileSettings._propName);
			ProfileSettings._properties.Add(ProfileSettings._propMinInstances);
			ProfileSettings._properties.Add(ProfileSettings._propMaxLimit);
			ProfileSettings._properties.Add(ProfileSettings._propMinInterval);
			ProfileSettings._properties.Add(ProfileSettings._propCustom);
		}

		// Token: 0x06005912 RID: 22802 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal ProfileSettings()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.ProfileSettings" /> class. using the specified name for the new instance of the class.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.ProfileSettings" /> object to create.</param>
		// Token: 0x06005913 RID: 22803 RVA: 0x00136E68 File Offset: 0x00135068
		public ProfileSettings(string name)
			: this()
		{
			this.Name = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.ProfileSettings" /> class, using specified settings for the new instance of the class.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.ProfileSettings" /> object to create.</param>
		/// <param name="minInstances">The minimum number of event occurrences before the event is raised to the provider. </param>
		/// <param name="maxLimit">The maximum number of times events of the same type are raised.</param>
		/// <param name="minInterval">A <see cref="T:System.TimeSpan" /> that specifies the minimum length of the interval between the times when two events of the same type are raised.</param>
		// Token: 0x06005914 RID: 22804 RVA: 0x00136E77 File Offset: 0x00135077
		public ProfileSettings(string name, int minInstances, int maxLimit, TimeSpan minInterval)
			: this(name)
		{
			this.MinInstances = minInstances;
			this.MaxLimit = maxLimit;
			this.MinInterval = minInterval;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.BufferModeSettings" /> class, using the specified settings for the new instance of the class.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.ProfileSettings" /> object to create.</param>
		/// <param name="minInstances">The minimum number of event occurrences before the event is raised to the provider. </param>
		/// <param name="maxLimit">The maximum number of times events of the same type are raised.</param>
		/// <param name="minInterval">A <see cref="T:System.TimeSpan" /> that specifies the minimum interval between two events of the same type.</param>
		/// <param name="custom">The fully qualified type of a custom class that implements <see cref="T:System.Web.Management.IWebEventCustomEvaluator" />.</param>
		// Token: 0x06005915 RID: 22805 RVA: 0x00136E96 File Offset: 0x00135096
		public ProfileSettings(string name, int minInstances, int maxLimit, TimeSpan minInterval, string custom)
			: this(name)
		{
			this.MinInstances = minInstances;
			this.MaxLimit = maxLimit;
			this.MinInterval = minInterval;
			this.Custom = custom;
		}

		// Token: 0x170019CF RID: 6607
		// (get) Token: 0x06005916 RID: 22806 RVA: 0x00136EBD File Offset: 0x001350BD
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProfileSettings._properties;
			}
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Web.Configuration.ProfileSettings" /> object.</summary>
		/// <returns>The name of the <see cref="T:System.Web.Configuration.ProfileSettings" /> object. The default is an empty string("").</returns>
		// Token: 0x170019D0 RID: 6608
		// (get) Token: 0x06005917 RID: 22807 RVA: 0x00136EC4 File Offset: 0x001350C4
		// (set) Token: 0x06005918 RID: 22808 RVA: 0x00136ED6 File Offset: 0x001350D6
		[ConfigurationProperty("name", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[ProfileSettings._propName];
			}
			set
			{
				base[ProfileSettings._propName] = value;
			}
		}

		/// <summary>Gets or sets the minimum number of event occurrences before the event is raised to the provider.</summary>
		/// <returns>The minimum number of event occurrences before the event is fired to the provider. The default is <see langword="1" />.</returns>
		// Token: 0x170019D1 RID: 6609
		// (get) Token: 0x06005919 RID: 22809 RVA: 0x00136EE4 File Offset: 0x001350E4
		// (set) Token: 0x0600591A RID: 22810 RVA: 0x00136EF6 File Offset: 0x001350F6
		[ConfigurationProperty("minInstances", DefaultValue = 1)]
		[IntegerValidator(MinValue = 1)]
		public int MinInstances
		{
			get
			{
				return (int)base[ProfileSettings._propMinInstances];
			}
			set
			{
				base[ProfileSettings._propMinInstances] = value;
			}
		}

		/// <summary>Gets or sets the maximum number of times events of the same type are raised.</summary>
		/// <returns>The maximum number of times events of the same type are raised. The default is <see cref="F:System.Int32.MaxValue" />.</returns>
		// Token: 0x170019D2 RID: 6610
		// (get) Token: 0x0600591B RID: 22811 RVA: 0x00136F09 File Offset: 0x00135109
		// (set) Token: 0x0600591C RID: 22812 RVA: 0x00136F1B File Offset: 0x0013511B
		[ConfigurationProperty("maxLimit", DefaultValue = 2147483647)]
		[TypeConverter(typeof(InfiniteIntConverter))]
		[IntegerValidator(MinValue = 0)]
		public int MaxLimit
		{
			get
			{
				return (int)base[ProfileSettings._propMaxLimit];
			}
			set
			{
				base[ProfileSettings._propMaxLimit] = value;
			}
		}

		/// <summary>Gets or sets the minimum interval between two events of the same type.</summary>
		/// <returns>A <see cref="T:System.TimeSpan" /> that specifies the minimum interval between two events of the same type. The default is <see cref="F:System.TimeSpan.Zero" />.</returns>
		// Token: 0x170019D3 RID: 6611
		// (get) Token: 0x0600591D RID: 22813 RVA: 0x00136F2E File Offset: 0x0013512E
		// (set) Token: 0x0600591E RID: 22814 RVA: 0x00136F40 File Offset: 0x00135140
		[ConfigurationProperty("minInterval", DefaultValue = "00:00:00")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		public TimeSpan MinInterval
		{
			get
			{
				return (TimeSpan)base[ProfileSettings._propMinInterval];
			}
			set
			{
				base[ProfileSettings._propMinInterval] = value;
			}
		}

		/// <summary>Gets or sets the fully qualified type of a custom class that implements the <see cref="T:System.Web.Management.IWebEventCustomEvaluator" /> interface.</summary>
		/// <returns>The fully qualified type of a custom class that implements the <see cref="T:System.Web.Management.IWebEventCustomEvaluator" /> interface. The default is an empty string ("").</returns>
		// Token: 0x170019D4 RID: 6612
		// (get) Token: 0x0600591F RID: 22815 RVA: 0x00136F53 File Offset: 0x00135153
		// (set) Token: 0x06005920 RID: 22816 RVA: 0x00136F65 File Offset: 0x00135165
		[ConfigurationProperty("custom", DefaultValue = "")]
		public string Custom
		{
			get
			{
				return (string)base[ProfileSettings._propCustom];
			}
			set
			{
				base[ProfileSettings._propCustom] = value;
			}
		}

		// Token: 0x04002F45 RID: 12101
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002F46 RID: 12102
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002F47 RID: 12103
		private static readonly ConfigurationProperty _propMinInstances = new ConfigurationProperty("minInstances", typeof(int), RuleSettings.DEFAULT_MIN_INSTANCES, null, StdValidatorsAndConverters.NonZeroPositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F48 RID: 12104
		private static readonly ConfigurationProperty _propMaxLimit = new ConfigurationProperty("maxLimit", typeof(int), RuleSettings.DEFAULT_MAX_LIMIT, new InfiniteIntConverter(), StdValidatorsAndConverters.PositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F49 RID: 12105
		private static readonly ConfigurationProperty _propMinInterval = new ConfigurationProperty("minInterval", typeof(TimeSpan), RuleSettings.DEFAULT_MIN_INTERVAL, StdValidatorsAndConverters.InfiniteTimeSpanConverter, null, ConfigurationPropertyOptions.None);

		// Token: 0x04002F4A RID: 12106
		private static readonly ConfigurationProperty _propCustom = new ConfigurationProperty("custom", typeof(string), string.Empty, ConfigurationPropertyOptions.None);
	}
}
