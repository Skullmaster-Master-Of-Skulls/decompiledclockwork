using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures the SQL cache dependencies databases for an ASP.NET application. This class cannot be inherited. </summary>
	// Token: 0x02000754 RID: 1876
	public sealed class SqlCacheDependencyDatabase : ConfigurationElement
	{
		// Token: 0x06005A72 RID: 23154 RVA: 0x0013B094 File Offset: 0x00139294
		static SqlCacheDependencyDatabase()
		{
			SqlCacheDependencyDatabase._properties.Add(SqlCacheDependencyDatabase._propName);
			SqlCacheDependencyDatabase._properties.Add(SqlCacheDependencyDatabase._propConnectionStringName);
			SqlCacheDependencyDatabase._properties.Add(SqlCacheDependencyDatabase._propPollTime);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.SqlCacheDependencyDatabase" /> class. </summary>
		/// <param name="name">A string that specifies the name used by <see cref="T:System.Web.Configuration.SqlCacheDependencyDatabase" /> to identify the database.</param>
		/// <param name="connectionStringName">A string that specifies the name of the connection string in the <see langword="connectionStrings" /> section to use to connect to this database.</param>
		/// <param name="pollTime">The database polling time, in milliseconds. </param>
		// Token: 0x06005A73 RID: 23155 RVA: 0x0013B163 File Offset: 0x00139363
		public SqlCacheDependencyDatabase(string name, string connectionStringName, int pollTime)
		{
			this.Name = name;
			this.ConnectionStringName = connectionStringName;
			this.PollTime = pollTime;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.SqlCacheDependencyDatabase" /> class with the passed parameters.</summary>
		/// <param name="name">A string that specifies the name used by <see cref="T:System.Web.Configuration.SqlCacheDependencyDatabase" /> to identify the database.</param>
		/// <param name="connectionStringName">A string that specifies the name of the connection string in the <see langword="connectionStrings" /> section to use to connect to this database.</param>
		// Token: 0x06005A74 RID: 23156 RVA: 0x0013B180 File Offset: 0x00139380
		public SqlCacheDependencyDatabase(string name, string connectionStringName)
		{
			this.Name = name;
			this.ConnectionStringName = connectionStringName;
		}

		// Token: 0x06005A75 RID: 23157 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal SqlCacheDependencyDatabase()
		{
		}

		// Token: 0x17001A54 RID: 6740
		// (get) Token: 0x06005A76 RID: 23158 RVA: 0x0013B196 File Offset: 0x00139396
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SqlCacheDependencyDatabase._properties;
			}
		}

		// Token: 0x17001A55 RID: 6741
		// (get) Token: 0x06005A77 RID: 23159 RVA: 0x0013B19D File Offset: 0x0013939D
		protected override ConfigurationElementProperty ElementProperty
		{
			get
			{
				return SqlCacheDependencyDatabase.s_elemProperty;
			}
		}

		// Token: 0x06005A78 RID: 23160 RVA: 0x0013B1A4 File Offset: 0x001393A4
		private static void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("sqlCacheDependencyDatabase");
			}
			SqlCacheDependencyDatabase sqlCacheDependencyDatabase = (SqlCacheDependencyDatabase)value;
			if (sqlCacheDependencyDatabase.PollTime != 0 && sqlCacheDependencyDatabase.PollTime < 500)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_sql_cache_dep_polltime"), sqlCacheDependencyDatabase.ElementInformation.Properties["pollTime"].Source, sqlCacheDependencyDatabase.ElementInformation.Properties["pollTime"].LineNumber);
			}
		}

		// Token: 0x06005A79 RID: 23161 RVA: 0x0013B21F File Offset: 0x0013941F
		internal void CheckDefaultPollTime(int value)
		{
			if (base.ElementInformation.Properties["pollTime"].ValueOrigin == PropertyValueOrigin.Default)
			{
				this.defaultPollTime = value;
			}
		}

		/// <summary>Gets or sets the name of the database. </summary>
		/// <returns>A string that specifies the name used by <see cref="T:System.Web.Configuration.SqlCacheDependencyDatabase" /> to identify the database.</returns>
		// Token: 0x17001A56 RID: 6742
		// (get) Token: 0x06005A7A RID: 23162 RVA: 0x0013B244 File Offset: 0x00139444
		// (set) Token: 0x06005A7B RID: 23163 RVA: 0x0013B256 File Offset: 0x00139456
		[ConfigurationProperty("name", IsRequired = true, IsKey = true)]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[SqlCacheDependencyDatabase._propName];
			}
			set
			{
				base[SqlCacheDependencyDatabase._propName] = value;
			}
		}

		/// <summary>Gets or sets the connection name for the database.</summary>
		/// <returns>A string that specifies the name of a database connection string within the <see langword="connectionStrings" /> configuration section.</returns>
		// Token: 0x17001A57 RID: 6743
		// (get) Token: 0x06005A7C RID: 23164 RVA: 0x0013B264 File Offset: 0x00139464
		// (set) Token: 0x06005A7D RID: 23165 RVA: 0x0013B276 File Offset: 0x00139476
		[ConfigurationProperty("connectionStringName", IsRequired = true)]
		[StringValidator(MinLength = 1)]
		public string ConnectionStringName
		{
			get
			{
				return (string)base[SqlCacheDependencyDatabase._propConnectionStringName];
			}
			set
			{
				base[SqlCacheDependencyDatabase._propConnectionStringName] = value;
			}
		}

		/// <summary>Gets or sets the frequency with which the <see cref="T:System.Web.Caching.SqlCacheDependency" /> polls the database table for changes.</summary>
		/// <returns>The database polling time, in milliseconds. </returns>
		// Token: 0x17001A58 RID: 6744
		// (get) Token: 0x06005A7E RID: 23166 RVA: 0x0013B284 File Offset: 0x00139484
		// (set) Token: 0x06005A7F RID: 23167 RVA: 0x0013B2B9 File Offset: 0x001394B9
		[ConfigurationProperty("pollTime", DefaultValue = 60000)]
		public int PollTime
		{
			get
			{
				if (base.ElementInformation.Properties["pollTime"].ValueOrigin == PropertyValueOrigin.Default)
				{
					return this.defaultPollTime;
				}
				return (int)base[SqlCacheDependencyDatabase._propPollTime];
			}
			set
			{
				base[SqlCacheDependencyDatabase._propPollTime] = value;
			}
		}

		// Token: 0x04002FEE RID: 12270
		private static readonly ConfigurationElementProperty s_elemProperty = new ConfigurationElementProperty(new CallbackValidator(typeof(SqlCacheDependencyDatabase), new ValidatorCallback(SqlCacheDependencyDatabase.Validate)));

		// Token: 0x04002FEF RID: 12271
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002FF0 RID: 12272
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002FF1 RID: 12273
		private static readonly ConfigurationProperty _propConnectionStringName = new ConfigurationProperty("connectionStringName", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04002FF2 RID: 12274
		private static readonly ConfigurationProperty _propPollTime = new ConfigurationProperty("pollTime", typeof(int), 60000, ConfigurationPropertyOptions.None);

		// Token: 0x04002FF3 RID: 12275
		private int defaultPollTime;
	}
}
