using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures the ASP.NET trace service. This class cannot be inherited.</summary>
	// Token: 0x02000761 RID: 1889
	public sealed class TraceSection : ConfigurationSection
	{
		// Token: 0x06005B0A RID: 23306 RVA: 0x0013C250 File Offset: 0x0013A450
		static TraceSection()
		{
			TraceSection._properties.Add(TraceSection._propEnabled);
			TraceSection._properties.Add(TraceSection._propLocalOnly);
			TraceSection._properties.Add(TraceSection._propMostRecent);
			TraceSection._properties.Add(TraceSection._propPageOutput);
			TraceSection._properties.Add(TraceSection._propRequestLimit);
			TraceSection._properties.Add(TraceSection._propMode);
			TraceSection._properties.Add(TraceSection._writeToDiagnosticTrace);
		}

		// Token: 0x17001AA8 RID: 6824
		// (get) Token: 0x06005B0C RID: 23308 RVA: 0x0013C3B7 File Offset: 0x0013A5B7
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TraceSection._properties;
			}
		}

		/// <summary>Gets or sets a value indicating whether the ASP.NET trace service is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if trace is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001AA9 RID: 6825
		// (get) Token: 0x06005B0D RID: 23309 RVA: 0x0013C3BE File Offset: 0x0013A5BE
		// (set) Token: 0x06005B0E RID: 23310 RVA: 0x0013C3D0 File Offset: 0x0013A5D0
		[ConfigurationProperty("enabled", DefaultValue = false)]
		public bool Enabled
		{
			get
			{
				return (bool)base[TraceSection._propEnabled];
			}
			set
			{
				base[TraceSection._propEnabled] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the most recent requests are always stored on the server.</summary>
		/// <returns>
		///     <see langword="true" /> if the most recent requests are always stored in the trace log; otherwise, <see langword="false" />. The default is<see langword=" false" />.</returns>
		// Token: 0x17001AAA RID: 6826
		// (get) Token: 0x06005B0F RID: 23311 RVA: 0x0013C3E3 File Offset: 0x0013A5E3
		// (set) Token: 0x06005B10 RID: 23312 RVA: 0x0013C3F5 File Offset: 0x0013A5F5
		[ConfigurationProperty("mostRecent", DefaultValue = false)]
		public bool MostRecent
		{
			get
			{
				return (bool)base[TraceSection._propMostRecent];
			}
			set
			{
				base[TraceSection._propMostRecent] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the ASP.NET trace viewer (Trace.axd) is available only to requests from the host Web server.</summary>
		/// <returns>
		///     <see langword="true" /> if the ASP.NET trace viewer (Trace.axd) is available only to requests from the host Web server; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001AAB RID: 6827
		// (get) Token: 0x06005B11 RID: 23313 RVA: 0x0013C408 File Offset: 0x0013A608
		// (set) Token: 0x06005B12 RID: 23314 RVA: 0x0013C41A File Offset: 0x0013A61A
		[ConfigurationProperty("localOnly", DefaultValue = true)]
		public bool LocalOnly
		{
			get
			{
				return (bool)base[TraceSection._propLocalOnly];
			}
			set
			{
				base[TraceSection._propLocalOnly] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the ASP.NET trace information is appended to the output of each page.</summary>
		/// <returns>
		///     <see langword="true" /> if the trace information is appended to each page; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17001AAC RID: 6828
		// (get) Token: 0x06005B13 RID: 23315 RVA: 0x0013C42D File Offset: 0x0013A62D
		// (set) Token: 0x06005B14 RID: 23316 RVA: 0x0013C43F File Offset: 0x0013A63F
		[ConfigurationProperty("pageOutput", DefaultValue = false)]
		public bool PageOutput
		{
			get
			{
				return (bool)base[TraceSection._propPageOutput];
			}
			set
			{
				base[TraceSection._propPageOutput] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the maximum number of requests to the application for which ASP.NET stores trace information. </summary>
		/// <returns>The maximum number of requests to store on the server. The default is 10.</returns>
		// Token: 0x17001AAD RID: 6829
		// (get) Token: 0x06005B15 RID: 23317 RVA: 0x0013C452 File Offset: 0x0013A652
		// (set) Token: 0x06005B16 RID: 23318 RVA: 0x0013C464 File Offset: 0x0013A664
		[ConfigurationProperty("requestLimit", DefaultValue = 10)]
		[IntegerValidator(MinValue = 0)]
		public int RequestLimit
		{
			get
			{
				return (int)base[TraceSection._propRequestLimit];
			}
			set
			{
				base[TraceSection._propRequestLimit] = value;
			}
		}

		/// <summary>Gets or sets the order in which ASP.NET trace information is displayed.</summary>
		/// <returns>One of the <see cref="T:System.Web.Configuration.TraceDisplayMode" /> values, indicating the order in which trace information is displayed.</returns>
		// Token: 0x17001AAE RID: 6830
		// (get) Token: 0x06005B17 RID: 23319 RVA: 0x0013C477 File Offset: 0x0013A677
		// (set) Token: 0x06005B18 RID: 23320 RVA: 0x0013C489 File Offset: 0x0013A689
		[ConfigurationProperty("traceMode", DefaultValue = TraceDisplayMode.SortByTime)]
		public TraceDisplayMode TraceMode
		{
			get
			{
				return (TraceDisplayMode)base[TraceSection._propMode];
			}
			set
			{
				base[TraceSection._propMode] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the messages emitted through the page trace are forwarded to an instance of the <see cref="T:System.Diagnostics.Trace" /> class.</summary>
		/// <returns>
		///     <see langword="true" /> if the trace messages are sent to the <see cref="T:System.Diagnostics.Trace" /> class; otherwise, <see langword="false" />. The default is<see langword=" false" />.</returns>
		// Token: 0x17001AAF RID: 6831
		// (get) Token: 0x06005B19 RID: 23321 RVA: 0x0013C49C File Offset: 0x0013A69C
		// (set) Token: 0x06005B1A RID: 23322 RVA: 0x0013C4AE File Offset: 0x0013A6AE
		[ConfigurationProperty("writeToDiagnosticsTrace", DefaultValue = false)]
		public bool WriteToDiagnosticsTrace
		{
			get
			{
				return (bool)base[TraceSection._writeToDiagnosticTrace];
			}
			set
			{
				base[TraceSection._writeToDiagnosticTrace] = value;
			}
		}

		// Token: 0x04003019 RID: 12313
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x0400301A RID: 12314
		private static readonly ConfigurationProperty _propEnabled = new ConfigurationProperty("enabled", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x0400301B RID: 12315
		private static readonly ConfigurationProperty _propLocalOnly = new ConfigurationProperty("localOnly", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x0400301C RID: 12316
		private static readonly ConfigurationProperty _propMostRecent = new ConfigurationProperty("mostRecent", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x0400301D RID: 12317
		private static readonly ConfigurationProperty _propPageOutput = new ConfigurationProperty("pageOutput", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x0400301E RID: 12318
		private static readonly ConfigurationProperty _propRequestLimit = new ConfigurationProperty("requestLimit", typeof(int), 10, null, StdValidatorsAndConverters.PositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x0400301F RID: 12319
		private static readonly ConfigurationProperty _propMode = new ConfigurationProperty("traceMode", typeof(TraceDisplayMode), TraceDisplayMode.SortByTime, ConfigurationPropertyOptions.None);

		// Token: 0x04003020 RID: 12320
		private static readonly ConfigurationProperty _writeToDiagnosticTrace = new ConfigurationProperty("writeToDiagnosticsTrace", typeof(bool), false, ConfigurationPropertyOptions.None);
	}
}
