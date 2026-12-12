using System;
using System.ComponentModel;
using System.Configuration;
using System.Web.UI;

namespace System.Web.Configuration
{
	/// <summary>Configures the output cache profile that can be used by the application pages. This class cannot be inherited.</summary>
	// Token: 0x0200071E RID: 1822
	public sealed class OutputCacheProfile : ConfigurationElement
	{
		// Token: 0x060057A9 RID: 22441 RVA: 0x00133024 File Offset: 0x00131224
		static OutputCacheProfile()
		{
			OutputCacheProfile._properties.Add(OutputCacheProfile._propName);
			OutputCacheProfile._properties.Add(OutputCacheProfile._propEnabled);
			OutputCacheProfile._properties.Add(OutputCacheProfile._propDuration);
			OutputCacheProfile._properties.Add(OutputCacheProfile._propLocation);
			OutputCacheProfile._properties.Add(OutputCacheProfile._propSqlDependency);
			OutputCacheProfile._properties.Add(OutputCacheProfile._propVaryByCustom);
			OutputCacheProfile._properties.Add(OutputCacheProfile._propVaryByControl);
			OutputCacheProfile._properties.Add(OutputCacheProfile._propVaryByContentEncoding);
			OutputCacheProfile._properties.Add(OutputCacheProfile._propVaryByHeader);
			OutputCacheProfile._properties.Add(OutputCacheProfile._propVaryByParam);
			OutputCacheProfile._properties.Add(OutputCacheProfile._propNoStore);
		}

		// Token: 0x060057AA RID: 22442 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal OutputCacheProfile()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.OutputCacheProfile" /> class.</summary>
		/// <param name="name">The name value to use.</param>
		// Token: 0x060057AB RID: 22443 RVA: 0x00133227 File Offset: 0x00131427
		public OutputCacheProfile(string name)
		{
			this.Name = name;
		}

		// Token: 0x17001943 RID: 6467
		// (get) Token: 0x060057AC RID: 22444 RVA: 0x00133236 File Offset: 0x00131436
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return OutputCacheProfile._properties;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.OutputCacheProfile" /> name.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.OutputCacheProfile" /> name.</returns>
		// Token: 0x17001944 RID: 6468
		// (get) Token: 0x060057AD RID: 22445 RVA: 0x0013323D File Offset: 0x0013143D
		// (set) Token: 0x060057AE RID: 22446 RVA: 0x0013324F File Offset: 0x0013144F
		[ConfigurationProperty("name", IsRequired = true, IsKey = true, DefaultValue = "")]
		[TypeConverter(typeof(WhiteSpaceTrimStringConverter))]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[OutputCacheProfile._propName];
			}
			set
			{
				base[OutputCacheProfile._propName] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether caching is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if caching is enabled; otherwise, <see langword="false" />. The default value is <see langword="false" />. </returns>
		// Token: 0x17001945 RID: 6469
		// (get) Token: 0x060057AF RID: 22447 RVA: 0x0013325D File Offset: 0x0013145D
		// (set) Token: 0x060057B0 RID: 22448 RVA: 0x0013326F File Offset: 0x0013146F
		[ConfigurationProperty("enabled", DefaultValue = true)]
		public bool Enabled
		{
			get
			{
				return (bool)base[OutputCacheProfile._propEnabled];
			}
			set
			{
				base[OutputCacheProfile._propEnabled] = value;
			}
		}

		/// <summary>Gets or sets the time duration during which the page or control is cached.</summary>
		/// <returns>The time duration in seconds.</returns>
		// Token: 0x17001946 RID: 6470
		// (get) Token: 0x060057B1 RID: 22449 RVA: 0x00133282 File Offset: 0x00131482
		// (set) Token: 0x060057B2 RID: 22450 RVA: 0x00133294 File Offset: 0x00131494
		[ConfigurationProperty("duration", DefaultValue = -1)]
		public int Duration
		{
			get
			{
				return (int)base[OutputCacheProfile._propDuration];
			}
			set
			{
				base[OutputCacheProfile._propDuration] = value;
			}
		}

		/// <summary>Gets or sets the output cache location.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.OutputCacheLocation" /> enumeration values. The default is <see langword="Any" />.</returns>
		// Token: 0x17001947 RID: 6471
		// (get) Token: 0x060057B3 RID: 22451 RVA: 0x001332A7 File Offset: 0x001314A7
		// (set) Token: 0x060057B4 RID: 22452 RVA: 0x001332B9 File Offset: 0x001314B9
		[ConfigurationProperty("location")]
		public OutputCacheLocation Location
		{
			get
			{
				return (OutputCacheLocation)base[OutputCacheProfile._propLocation];
			}
			set
			{
				base[OutputCacheProfile._propLocation] = value;
			}
		}

		/// <summary>Gets or sets the <see cref="P:System.Web.Configuration.OutputCacheProfile.SqlDependency" /> property. </summary>
		/// <returns>The <see cref="P:System.Web.Configuration.OutputCacheProfile.SqlDependency" /> value.</returns>
		// Token: 0x17001948 RID: 6472
		// (get) Token: 0x060057B5 RID: 22453 RVA: 0x001332CC File Offset: 0x001314CC
		// (set) Token: 0x060057B6 RID: 22454 RVA: 0x001332DE File Offset: 0x001314DE
		[ConfigurationProperty("sqlDependency")]
		public string SqlDependency
		{
			get
			{
				return (string)base[OutputCacheProfile._propSqlDependency];
			}
			set
			{
				base[OutputCacheProfile._propSqlDependency] = value;
			}
		}

		/// <summary>Gets or sets the <see cref="P:System.Web.Configuration.OutputCacheProfile.VaryByCustom" /> property.</summary>
		/// <returns>The <see cref="P:System.Web.Configuration.OutputCacheProfile.VaryByCustom" /> value.</returns>
		// Token: 0x17001949 RID: 6473
		// (get) Token: 0x060057B7 RID: 22455 RVA: 0x001332EC File Offset: 0x001314EC
		// (set) Token: 0x060057B8 RID: 22456 RVA: 0x001332FE File Offset: 0x001314FE
		[ConfigurationProperty("varyByCustom")]
		public string VaryByCustom
		{
			get
			{
				return (string)base[OutputCacheProfile._propVaryByCustom];
			}
			set
			{
				base[OutputCacheProfile._propVaryByCustom] = value;
			}
		}

		/// <summary>Gets or sets the <see cref="P:System.Web.Configuration.OutputCacheProfile.VaryByControl" /> property.</summary>
		/// <returns>The <see cref="P:System.Web.Configuration.OutputCacheProfile.VaryByControl" /> value.</returns>
		// Token: 0x1700194A RID: 6474
		// (get) Token: 0x060057B9 RID: 22457 RVA: 0x0013330C File Offset: 0x0013150C
		// (set) Token: 0x060057BA RID: 22458 RVA: 0x0013331E File Offset: 0x0013151E
		[ConfigurationProperty("varyByControl")]
		public string VaryByControl
		{
			get
			{
				return (string)base[OutputCacheProfile._propVaryByControl];
			}
			set
			{
				base[OutputCacheProfile._propVaryByControl] = value;
			}
		}

		/// <summary>Gets or sets the semicolon-delimited set of content encodings to be cached.</summary>
		/// <returns>The list of content encodings.</returns>
		// Token: 0x1700194B RID: 6475
		// (get) Token: 0x060057BB RID: 22459 RVA: 0x0013332C File Offset: 0x0013152C
		// (set) Token: 0x060057BC RID: 22460 RVA: 0x0013333E File Offset: 0x0013153E
		[ConfigurationProperty("varyByContentEncoding")]
		public string VaryByContentEncoding
		{
			get
			{
				return (string)base[OutputCacheProfile._propVaryByContentEncoding];
			}
			set
			{
				base[OutputCacheProfile._propVaryByContentEncoding] = value;
			}
		}

		/// <summary>Gets or sets the <see cref="P:System.Web.Configuration.OutputCacheProfile.VaryByHeader" /> property.</summary>
		/// <returns>The <see cref="P:System.Web.Configuration.OutputCacheProfile.VaryByHeader" /> value.</returns>
		// Token: 0x1700194C RID: 6476
		// (get) Token: 0x060057BD RID: 22461 RVA: 0x0013334C File Offset: 0x0013154C
		// (set) Token: 0x060057BE RID: 22462 RVA: 0x0013335E File Offset: 0x0013155E
		[ConfigurationProperty("varyByHeader")]
		public string VaryByHeader
		{
			get
			{
				return (string)base[OutputCacheProfile._propVaryByHeader];
			}
			set
			{
				base[OutputCacheProfile._propVaryByHeader] = value;
			}
		}

		/// <summary>Gets or sets the <see cref="P:System.Web.Configuration.OutputCacheProfile.VaryByParam" /> property.</summary>
		/// <returns>The <see cref="P:System.Web.Configuration.OutputCacheProfile.VaryByParam" /> value.</returns>
		// Token: 0x1700194D RID: 6477
		// (get) Token: 0x060057BF RID: 22463 RVA: 0x0013336C File Offset: 0x0013156C
		// (set) Token: 0x060057C0 RID: 22464 RVA: 0x0013337E File Offset: 0x0013157E
		[ConfigurationProperty("varyByParam")]
		public string VaryByParam
		{
			get
			{
				return (string)base[OutputCacheProfile._propVaryByParam];
			}
			set
			{
				base[OutputCacheProfile._propVaryByParam] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether secondary storage is enabled. </summary>
		/// <returns>
		///     <see langword="true" /> if secondary storage is enabled; otherwise, <see langword="false" />. The default value is <see langword="false" />. </returns>
		// Token: 0x1700194E RID: 6478
		// (get) Token: 0x060057C1 RID: 22465 RVA: 0x0013338C File Offset: 0x0013158C
		// (set) Token: 0x060057C2 RID: 22466 RVA: 0x0013339E File Offset: 0x0013159E
		[ConfigurationProperty("noStore", DefaultValue = false)]
		public bool NoStore
		{
			get
			{
				return (bool)base[OutputCacheProfile._propNoStore];
			}
			set
			{
				base[OutputCacheProfile._propNoStore] = value;
			}
		}

		// Token: 0x04002E94 RID: 11924
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002E95 RID: 11925
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, StdValidatorsAndConverters.WhiteSpaceTrimStringConverter, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002E96 RID: 11926
		private static readonly ConfigurationProperty _propEnabled = new ConfigurationProperty("enabled", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002E97 RID: 11927
		private static readonly ConfigurationProperty _propDuration = new ConfigurationProperty("duration", typeof(int), -1, ConfigurationPropertyOptions.None);

		// Token: 0x04002E98 RID: 11928
		private static readonly ConfigurationProperty _propLocation = new ConfigurationProperty("location", typeof(OutputCacheLocation), (OutputCacheLocation)(-1), ConfigurationPropertyOptions.None);

		// Token: 0x04002E99 RID: 11929
		private static readonly ConfigurationProperty _propSqlDependency = new ConfigurationProperty("sqlDependency", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002E9A RID: 11930
		private static readonly ConfigurationProperty _propVaryByCustom = new ConfigurationProperty("varyByCustom", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002E9B RID: 11931
		private static readonly ConfigurationProperty _propVaryByContentEncoding = new ConfigurationProperty("varyByContentEncoding", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002E9C RID: 11932
		private static readonly ConfigurationProperty _propVaryByHeader = new ConfigurationProperty("varyByHeader", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002E9D RID: 11933
		private static readonly ConfigurationProperty _propVaryByParam = new ConfigurationProperty("varyByParam", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002E9E RID: 11934
		private static readonly ConfigurationProperty _propNoStore = new ConfigurationProperty("noStore", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002E9F RID: 11935
		private static readonly ConfigurationProperty _propVaryByControl = new ConfigurationProperty("varyByControl", typeof(string), null, ConfigurationPropertyOptions.None);
	}
}
