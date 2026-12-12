using System;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;

namespace System.Web.Configuration
{
	/// <summary>Configures the ASP.NET event-buffering settings for event providers. This class cannot be inherited.</summary>
	// Token: 0x020006AC RID: 1708
	public sealed class BufferModeSettings : ConfigurationElement
	{
		// Token: 0x060052CB RID: 21195 RVA: 0x00123614 File Offset: 0x00121814
		static BufferModeSettings()
		{
			BufferModeSettings._properties.Add(BufferModeSettings._propName);
			BufferModeSettings._properties.Add(BufferModeSettings._propMaxBufferSize);
			BufferModeSettings._properties.Add(BufferModeSettings._propMaxFlushSize);
			BufferModeSettings._properties.Add(BufferModeSettings._propUrgentFlushThreshold);
			BufferModeSettings._properties.Add(BufferModeSettings._propRegularFlushInterval);
			BufferModeSettings._properties.Add(BufferModeSettings._propUrgentFlushInterval);
			BufferModeSettings._properties.Add(BufferModeSettings._propMaxBufferThreads);
		}

		// Token: 0x060052CC RID: 21196 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal BufferModeSettings()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.BufferModeSettings" /> class using specified settings.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.BufferModeSettings" /> object being created.</param>
		/// <param name="maxBufferSize">The maximum number of events buffered at one time. The value must be greater than zero.</param>
		/// <param name="maxFlushSize">The maximum number of events per buffer flush. Must be greater than zero.</param>
		/// <param name="urgentFlushThreshold">The number of events buffered before a buffer flush is triggered. The value must be greater than zero and less than or equal to <paramref name="maxBufferSize" />.</param>
		/// <param name="regularFlushInterval">The standard amount of time between buffer flushes. The value can be made infinite by setting it to <see cref="F:System.Int32.MaxValue" /> ticks.</param>
		/// <param name="urgentFlushInterval">The minimum length of time that can pass between buffer flushes. The value must be less than or equal to <paramref name="regularFlushInterval" />.</param>
		/// <param name="maxBufferThreads">The maximum number of buffer-flushing threads that can be active at one time.</param>
		// Token: 0x060052CD RID: 21197 RVA: 0x001237EF File Offset: 0x001219EF
		public BufferModeSettings(string name, int maxBufferSize, int maxFlushSize, int urgentFlushThreshold, TimeSpan regularFlushInterval, TimeSpan urgentFlushInterval, int maxBufferThreads)
			: this()
		{
			this.Name = name;
			this.MaxBufferSize = maxBufferSize;
			this.MaxFlushSize = maxFlushSize;
			this.UrgentFlushThreshold = urgentFlushThreshold;
			this.RegularFlushInterval = regularFlushInterval;
			this.UrgentFlushInterval = urgentFlushInterval;
			this.MaxBufferThreads = maxBufferThreads;
		}

		// Token: 0x1700178C RID: 6028
		// (get) Token: 0x060052CE RID: 21198 RVA: 0x0012382C File Offset: 0x00121A2C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return BufferModeSettings._properties;
			}
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Web.Configuration.BufferModeSettings" /> object.</summary>
		/// <returns>The name of the <see cref="T:System.Web.Configuration.BufferModeSettings" /> object. The default value is an empty string.</returns>
		// Token: 0x1700178D RID: 6029
		// (get) Token: 0x060052CF RID: 21199 RVA: 0x00123833 File Offset: 0x00121A33
		// (set) Token: 0x060052D0 RID: 21200 RVA: 0x00123845 File Offset: 0x00121A45
		[ConfigurationProperty("name", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[BufferModeSettings._propName];
			}
			set
			{
				base[BufferModeSettings._propName] = value;
			}
		}

		/// <summary>Gets or sets the maximum number of events that can be buffered at one time.</summary>
		/// <returns>The maximum number of events that can be buffered at one time.</returns>
		// Token: 0x1700178E RID: 6030
		// (get) Token: 0x060052D1 RID: 21201 RVA: 0x00123853 File Offset: 0x00121A53
		// (set) Token: 0x060052D2 RID: 21202 RVA: 0x00123865 File Offset: 0x00121A65
		[ConfigurationProperty("maxBufferSize", IsRequired = true, DefaultValue = 2147483647)]
		[TypeConverter(typeof(InfiniteIntConverter))]
		[IntegerValidator(MinValue = 1)]
		public int MaxBufferSize
		{
			get
			{
				return (int)base[BufferModeSettings._propMaxBufferSize];
			}
			set
			{
				base[BufferModeSettings._propMaxBufferSize] = value;
			}
		}

		/// <summary>Gets or sets the maximum number of events per flush.</summary>
		/// <returns>The maximum number of events per flush.</returns>
		// Token: 0x1700178F RID: 6031
		// (get) Token: 0x060052D3 RID: 21203 RVA: 0x00123878 File Offset: 0x00121A78
		// (set) Token: 0x060052D4 RID: 21204 RVA: 0x0012388A File Offset: 0x00121A8A
		[ConfigurationProperty("maxFlushSize", IsRequired = true, DefaultValue = 2147483647)]
		[TypeConverter(typeof(InfiniteIntConverter))]
		[IntegerValidator(MinValue = 1)]
		public int MaxFlushSize
		{
			get
			{
				return (int)base[BufferModeSettings._propMaxFlushSize];
			}
			set
			{
				base[BufferModeSettings._propMaxFlushSize] = value;
			}
		}

		/// <summary>Gets or sets the number of events that can be buffered before a flush is triggered.</summary>
		/// <returns>The number of events that can be buffered before a flush is triggered.</returns>
		// Token: 0x17001790 RID: 6032
		// (get) Token: 0x060052D5 RID: 21205 RVA: 0x0012389D File Offset: 0x00121A9D
		// (set) Token: 0x060052D6 RID: 21206 RVA: 0x001238AF File Offset: 0x00121AAF
		[ConfigurationProperty("urgentFlushThreshold", IsRequired = true, DefaultValue = 2147483647)]
		[TypeConverter(typeof(InfiniteIntConverter))]
		[IntegerValidator(MinValue = 1)]
		public int UrgentFlushThreshold
		{
			get
			{
				return (int)base[BufferModeSettings._propUrgentFlushThreshold];
			}
			set
			{
				base[BufferModeSettings._propUrgentFlushThreshold] = value;
			}
		}

		/// <summary>Gets or sets the amount of time between buffer flushes.</summary>
		/// <returns>The regular amount of time between buffer flushes.</returns>
		// Token: 0x17001791 RID: 6033
		// (get) Token: 0x060052D7 RID: 21207 RVA: 0x001238C2 File Offset: 0x00121AC2
		// (set) Token: 0x060052D8 RID: 21208 RVA: 0x001238D4 File Offset: 0x00121AD4
		[ConfigurationProperty("regularFlushInterval", IsRequired = true, DefaultValue = "00:00:01")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		public TimeSpan RegularFlushInterval
		{
			get
			{
				return (TimeSpan)base[BufferModeSettings._propRegularFlushInterval];
			}
			set
			{
				base[BufferModeSettings._propRegularFlushInterval] = value;
			}
		}

		/// <summary>Gets or sets the minimum amount of time that can pass between buffer flushes. </summary>
		/// <returns>The minimum amount of time that can pass between buffer flushes.</returns>
		// Token: 0x17001792 RID: 6034
		// (get) Token: 0x060052D9 RID: 21209 RVA: 0x001238E7 File Offset: 0x00121AE7
		// (set) Token: 0x060052DA RID: 21210 RVA: 0x001238F9 File Offset: 0x00121AF9
		[ConfigurationProperty("urgentFlushInterval", IsRequired = true, DefaultValue = "00:00:00")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		public TimeSpan UrgentFlushInterval
		{
			get
			{
				return (TimeSpan)base[BufferModeSettings._propUrgentFlushInterval];
			}
			set
			{
				base[BufferModeSettings._propUrgentFlushInterval] = value;
			}
		}

		/// <summary>Gets or sets the maximum number of flushing threads that can be active at one time.</summary>
		/// <returns>The maximum number of flushing threads that can be active at one time. The default is 1.</returns>
		// Token: 0x17001793 RID: 6035
		// (get) Token: 0x060052DB RID: 21211 RVA: 0x0012390C File Offset: 0x00121B0C
		// (set) Token: 0x060052DC RID: 21212 RVA: 0x0012391E File Offset: 0x00121B1E
		[ConfigurationProperty("maxBufferThreads", DefaultValue = 1)]
		[TypeConverter(typeof(InfiniteIntConverter))]
		[IntegerValidator(MinValue = 1)]
		public int MaxBufferThreads
		{
			get
			{
				return (int)base[BufferModeSettings._propMaxBufferThreads];
			}
			set
			{
				base[BufferModeSettings._propMaxBufferThreads] = value;
			}
		}

		// Token: 0x17001794 RID: 6036
		// (get) Token: 0x060052DD RID: 21213 RVA: 0x00123931 File Offset: 0x00121B31
		protected override ConfigurationElementProperty ElementProperty
		{
			get
			{
				return BufferModeSettings.s_elemProperty;
			}
		}

		// Token: 0x060052DE RID: 21214 RVA: 0x00123938 File Offset: 0x00121B38
		private static void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("bufferMode");
			}
			BufferModeSettings bufferModeSettings = (BufferModeSettings)value;
			if (bufferModeSettings.UrgentFlushThreshold > bufferModeSettings.MaxBufferSize)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_attribute1_must_less_than_or_equal_attribute2", new object[]
				{
					bufferModeSettings.UrgentFlushThreshold.ToString(CultureInfo.InvariantCulture),
					"urgentFlushThreshold",
					bufferModeSettings.MaxBufferSize.ToString(CultureInfo.InvariantCulture),
					"maxBufferSize"
				}), bufferModeSettings.ElementInformation.Properties["urgentFlushThreshold"].Source, bufferModeSettings.ElementInformation.Properties["urgentFlushThreshold"].LineNumber);
			}
			if (bufferModeSettings.MaxFlushSize > bufferModeSettings.MaxBufferSize)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_attribute1_must_less_than_or_equal_attribute2", new object[]
				{
					bufferModeSettings.MaxFlushSize.ToString(CultureInfo.InvariantCulture),
					"maxFlushSize",
					bufferModeSettings.MaxBufferSize.ToString(CultureInfo.InvariantCulture),
					"maxBufferSize"
				}), bufferModeSettings.ElementInformation.Properties["maxFlushSize"].Source, bufferModeSettings.ElementInformation.Properties["maxFlushSize"].LineNumber);
			}
			if (!(bufferModeSettings.UrgentFlushInterval < bufferModeSettings.RegularFlushInterval))
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_attribute1_must_less_than_attribute2", new object[]
				{
					bufferModeSettings.UrgentFlushInterval.ToString(),
					"urgentFlushInterval",
					bufferModeSettings.RegularFlushInterval.ToString(),
					"regularFlushInterval"
				}), bufferModeSettings.ElementInformation.Properties["urgentFlushInterval"].Source, bufferModeSettings.ElementInformation.Properties["urgentFlushInterval"].LineNumber);
			}
		}

		// Token: 0x04002B6B RID: 11115
		private static readonly ConfigurationElementProperty s_elemProperty = new ConfigurationElementProperty(new CallbackValidator(typeof(BufferModeSettings), new ValidatorCallback(BufferModeSettings.Validate)));

		// Token: 0x04002B6C RID: 11116
		private const int DefaultMaxBufferThreads = 1;

		// Token: 0x04002B6D RID: 11117
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002B6E RID: 11118
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002B6F RID: 11119
		private static readonly ConfigurationProperty _propMaxBufferSize = new ConfigurationProperty("maxBufferSize", typeof(int), int.MaxValue, new InfiniteIntConverter(), StdValidatorsAndConverters.NonZeroPositiveIntegerValidator, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04002B70 RID: 11120
		private static readonly ConfigurationProperty _propMaxFlushSize = new ConfigurationProperty("maxFlushSize", typeof(int), int.MaxValue, new InfiniteIntConverter(), StdValidatorsAndConverters.NonZeroPositiveIntegerValidator, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04002B71 RID: 11121
		private static readonly ConfigurationProperty _propUrgentFlushThreshold = new ConfigurationProperty("urgentFlushThreshold", typeof(int), int.MaxValue, new InfiniteIntConverter(), StdValidatorsAndConverters.NonZeroPositiveIntegerValidator, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04002B72 RID: 11122
		private static readonly ConfigurationProperty _propRegularFlushInterval = new ConfigurationProperty("regularFlushInterval", typeof(TimeSpan), TimeSpan.FromSeconds(1.0), StdValidatorsAndConverters.InfiniteTimeSpanConverter, StdValidatorsAndConverters.PositiveTimeSpanValidator, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04002B73 RID: 11123
		private static readonly ConfigurationProperty _propUrgentFlushInterval = new ConfigurationProperty("urgentFlushInterval", typeof(TimeSpan), TimeSpan.Zero, StdValidatorsAndConverters.InfiniteTimeSpanConverter, null, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04002B74 RID: 11124
		private static readonly ConfigurationProperty _propMaxBufferThreads = new ConfigurationProperty("maxBufferThreads", typeof(int), 1, new InfiniteIntConverter(), StdValidatorsAndConverters.NonZeroPositiveIntegerValidator, ConfigurationPropertyOptions.None);
	}
}
