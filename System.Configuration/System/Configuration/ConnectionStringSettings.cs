using System;

namespace System.Configuration
{
	/// <summary>Represents a single, named connection string in the connection strings configuration file section.</summary>
	// Token: 0x0200004A RID: 74
	public sealed class ConnectionStringSettings : ConfigurationElement
	{
		// Token: 0x06000313 RID: 787 RVA: 0x000126E8 File Offset: 0x000108E8
		static ConnectionStringSettings()
		{
			ConnectionStringSettings._properties.Add(ConnectionStringSettings._propName);
			ConnectionStringSettings._properties.Add(ConnectionStringSettings._propConnectionString);
			ConnectionStringSettings._properties.Add(ConnectionStringSettings._propProviderName);
		}

		/// <summary>Initializes a new instance of a <see cref="T:System.Configuration.ConnectionStringSettings" /> class.</summary>
		// Token: 0x06000314 RID: 788 RVA: 0x0001278B File Offset: 0x0001098B
		public ConnectionStringSettings()
		{
		}

		/// <summary>Initializes a new instance of a <see cref="T:System.Configuration.ConnectionStringSettings" /> class.</summary>
		/// <param name="name">The name of the connection string.</param>
		/// <param name="connectionString">The connection string.</param>
		// Token: 0x06000315 RID: 789 RVA: 0x00012793 File Offset: 0x00010993
		public ConnectionStringSettings(string name, string connectionString)
			: this()
		{
			this.Name = name;
			this.ConnectionString = connectionString;
		}

		/// <summary>Initializes a new instance of a <see cref="T:System.Configuration.ConnectionStringSettings" /> object.</summary>
		/// <param name="name">The name of the connection string.</param>
		/// <param name="connectionString">The connection string.</param>
		/// <param name="providerName">The name of the provider to use with the connection string.</param>
		// Token: 0x06000316 RID: 790 RVA: 0x000127A9 File Offset: 0x000109A9
		public ConnectionStringSettings(string name, string connectionString, string providerName)
			: this()
		{
			this.Name = name;
			this.ConnectionString = connectionString;
			this.ProviderName = providerName;
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000317 RID: 791 RVA: 0x000127C6 File Offset: 0x000109C6
		internal string Key
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000318 RID: 792 RVA: 0x000127CE File Offset: 0x000109CE
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ConnectionStringSettings._properties;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Configuration.ConnectionStringSettings" /> name.</summary>
		/// <returns>The string value assigned to the <see cref="P:System.Configuration.ConnectionStringSettings.Name" /> property.</returns>
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000319 RID: 793 RVA: 0x000127D5 File Offset: 0x000109D5
		// (set) Token: 0x0600031A RID: 794 RVA: 0x000127E7 File Offset: 0x000109E7
		[ConfigurationProperty("name", Options = ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey, DefaultValue = "")]
		public string Name
		{
			get
			{
				return (string)base[ConnectionStringSettings._propName];
			}
			set
			{
				base[ConnectionStringSettings._propName] = value;
			}
		}

		/// <summary>Gets or sets the connection string.</summary>
		/// <returns>The string value assigned to the <see cref="P:System.Configuration.ConnectionStringSettings.ConnectionString" /> property.</returns>
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600031B RID: 795 RVA: 0x000127F5 File Offset: 0x000109F5
		// (set) Token: 0x0600031C RID: 796 RVA: 0x00012807 File Offset: 0x00010A07
		[ConfigurationProperty("connectionString", Options = ConfigurationPropertyOptions.IsRequired, DefaultValue = "")]
		public string ConnectionString
		{
			get
			{
				return (string)base[ConnectionStringSettings._propConnectionString];
			}
			set
			{
				base[ConnectionStringSettings._propConnectionString] = value;
			}
		}

		/// <summary>Returns a string representation of the object.</summary>
		/// <returns>A string representation of the object.</returns>
		// Token: 0x0600031D RID: 797 RVA: 0x00012815 File Offset: 0x00010A15
		public override string ToString()
		{
			return this.ConnectionString;
		}

		/// <summary>Gets or sets the provider name property.</summary>
		/// <returns>The <see cref="P:System.Configuration.ConnectionStringSettings.ProviderName" /> property.</returns>
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600031E RID: 798 RVA: 0x0001281D File Offset: 0x00010A1D
		// (set) Token: 0x0600031F RID: 799 RVA: 0x0001282F File Offset: 0x00010A2F
		[ConfigurationProperty("providerName", DefaultValue = "System.Data.SqlClient")]
		public string ProviderName
		{
			get
			{
				return (string)base[ConnectionStringSettings._propProviderName];
			}
			set
			{
				base[ConnectionStringSettings._propProviderName] = value;
			}
		}

		// Token: 0x04000239 RID: 569
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x0400023A RID: 570
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, ConfigurationProperty.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x0400023B RID: 571
		private static readonly ConfigurationProperty _propConnectionString = new ConfigurationProperty("connectionString", typeof(string), "", ConfigurationPropertyOptions.IsRequired);

		// Token: 0x0400023C RID: 572
		private static readonly ConfigurationProperty _propProviderName = new ConfigurationProperty("providerName", typeof(string), string.Empty, ConfigurationPropertyOptions.None);
	}
}
