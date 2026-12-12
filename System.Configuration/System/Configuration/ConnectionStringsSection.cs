using System;

namespace System.Configuration
{
	/// <summary>Provides programmatic access to the connection strings configuration-file section.</summary>
	// Token: 0x0200004C RID: 76
	public sealed class ConnectionStringsSection : ConfigurationSection
	{
		// Token: 0x0600032F RID: 815 RVA: 0x00012902 File Offset: 0x00010B02
		static ConnectionStringsSection()
		{
			ConnectionStringsSection._properties.Add(ConnectionStringsSection._propConnectionStrings);
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00012934 File Offset: 0x00010B34
		protected internal override object GetRuntimeObject()
		{
			this.SetReadOnly();
			return this;
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0001293D File Offset: 0x00010B3D
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ConnectionStringsSection._properties;
			}
		}

		/// <summary>Gets a <see cref="T:System.Configuration.ConnectionStringSettingsCollection" /> collection of <see cref="T:System.Configuration.ConnectionStringSettings" /> objects.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConnectionStringSettingsCollection" /> collection of <see cref="T:System.Configuration.ConnectionStringSettings" /> objects.</returns>
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000333 RID: 819 RVA: 0x00012944 File Offset: 0x00010B44
		[ConfigurationProperty("", Options = ConfigurationPropertyOptions.IsDefaultCollection)]
		public ConnectionStringSettingsCollection ConnectionStrings
		{
			get
			{
				return (ConnectionStringSettingsCollection)base[ConnectionStringsSection._propConnectionStrings];
			}
		}

		// Token: 0x0400023E RID: 574
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x0400023F RID: 575
		private static readonly ConfigurationProperty _propConnectionStrings = new ConfigurationProperty(null, typeof(ConnectionStringSettingsCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
