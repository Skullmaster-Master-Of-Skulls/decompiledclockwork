using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures the SQL cache dependencies for an ASP.NET application. This class cannot be inherited. </summary>
	// Token: 0x02000756 RID: 1878
	public sealed class SqlCacheDependencySection : ConfigurationSection
	{
		// Token: 0x06005A90 RID: 23184 RVA: 0x0013B308 File Offset: 0x00139508
		static SqlCacheDependencySection()
		{
			SqlCacheDependencySection._properties.Add(SqlCacheDependencySection._propEnabled);
			SqlCacheDependencySection._properties.Add(SqlCacheDependencySection._propPollTime);
			SqlCacheDependencySection._properties.Add(SqlCacheDependencySection._propDatabases);
		}

		// Token: 0x17001A5C RID: 6748
		// (get) Token: 0x06005A92 RID: 23186 RVA: 0x0013B3D0 File Offset: 0x001395D0
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SqlCacheDependencySection._properties;
			}
		}

		// Token: 0x17001A5D RID: 6749
		// (get) Token: 0x06005A93 RID: 23187 RVA: 0x0013B3D7 File Offset: 0x001395D7
		protected override ConfigurationElementProperty ElementProperty
		{
			get
			{
				return SqlCacheDependencySection.s_elemProperty;
			}
		}

		// Token: 0x06005A94 RID: 23188 RVA: 0x0013B3E0 File Offset: 0x001395E0
		private static void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("sqlCacheDependency");
			}
			SqlCacheDependencySection sqlCacheDependencySection = (SqlCacheDependencySection)value;
			int pollTime = sqlCacheDependencySection.PollTime;
			if (pollTime != 0 && pollTime < 500)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_sql_cache_dep_polltime"), sqlCacheDependencySection.ElementInformation.Properties["pollTime"].Source, sqlCacheDependencySection.ElementInformation.Properties["pollTime"].LineNumber);
			}
		}

		// Token: 0x06005A95 RID: 23189 RVA: 0x0013B458 File Offset: 0x00139658
		protected override void PostDeserialize()
		{
			int pollTime = this.PollTime;
			foreach (object obj in this.Databases)
			{
				SqlCacheDependencyDatabase sqlCacheDependencyDatabase = (SqlCacheDependencyDatabase)obj;
				sqlCacheDependencyDatabase.CheckDefaultPollTime(pollTime);
			}
		}

		/// <summary>Gets or sets a value indicating whether the database table should be monitored for changes.</summary>
		/// <returns>
		///     <see langword="true" /> if SQL cache monitoring is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001A5E RID: 6750
		// (get) Token: 0x06005A96 RID: 23190 RVA: 0x0013B4B8 File Offset: 0x001396B8
		// (set) Token: 0x06005A97 RID: 23191 RVA: 0x0013B4CA File Offset: 0x001396CA
		[ConfigurationProperty("enabled", DefaultValue = true)]
		public bool Enabled
		{
			get
			{
				return (bool)base[SqlCacheDependencySection._propEnabled];
			}
			set
			{
				base[SqlCacheDependencySection._propEnabled] = value;
			}
		}

		/// <summary>Gets or sets the frequency with which the <see cref="T:System.Web.Caching.SqlCacheDependency" /> polls the database table for changes.</summary>
		/// <returns>The SQL cache dependency polling time, in milliseconds. The default is 500.</returns>
		// Token: 0x17001A5F RID: 6751
		// (get) Token: 0x06005A98 RID: 23192 RVA: 0x0013B4DD File Offset: 0x001396DD
		// (set) Token: 0x06005A99 RID: 23193 RVA: 0x0013B4EF File Offset: 0x001396EF
		[ConfigurationProperty("pollTime", DefaultValue = 60000)]
		public int PollTime
		{
			get
			{
				return (int)base[SqlCacheDependencySection._propPollTime];
			}
			set
			{
				base[SqlCacheDependencySection._propPollTime] = value;
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Web.Configuration.SqlCacheDependencyDatabase" /> objects stored within the <see cref="T:System.Web.Configuration.SqlCacheDependencySection" />.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.SqlCacheDependencyDatabaseCollection" /> of <see cref="T:System.Web.Configuration.SqlCacheDependencyDatabase" /> objects</returns>
		// Token: 0x17001A60 RID: 6752
		// (get) Token: 0x06005A9A RID: 23194 RVA: 0x0013B502 File Offset: 0x00139702
		[ConfigurationProperty("databases")]
		public SqlCacheDependencyDatabaseCollection Databases
		{
			get
			{
				return (SqlCacheDependencyDatabaseCollection)base[SqlCacheDependencySection._propDatabases];
			}
		}

		// Token: 0x04002FF5 RID: 12277
		private static readonly ConfigurationElementProperty s_elemProperty = new ConfigurationElementProperty(new CallbackValidator(typeof(SqlCacheDependencySection), new ValidatorCallback(SqlCacheDependencySection.Validate)));

		// Token: 0x04002FF6 RID: 12278
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002FF7 RID: 12279
		private static readonly ConfigurationProperty _propEnabled = new ConfigurationProperty("enabled", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002FF8 RID: 12280
		private static readonly ConfigurationProperty _propPollTime = new ConfigurationProperty("pollTime", typeof(int), 60000, ConfigurationPropertyOptions.None);

		// Token: 0x04002FF9 RID: 12281
		private static readonly ConfigurationProperty _propDatabases = new ConfigurationProperty("databases", typeof(SqlCacheDependencyDatabaseCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
