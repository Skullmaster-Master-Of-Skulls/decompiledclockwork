using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents the configuration section for connection management. This class cannot be inherited.</summary>
	// Token: 0x0200032D RID: 813
	public sealed class ConnectionManagementSection : ConfigurationSection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.ConnectionManagementSection" /> class.</summary>
		// Token: 0x06001D19 RID: 7449 RVA: 0x0008AA99 File Offset: 0x00088C99
		public ConnectionManagementSection()
		{
			this.properties.Add(this.connectionManagement);
		}

		/// <summary>Gets the collection of connection management objects in the section.</summary>
		/// <returns>A <see cref="T:System.Net.Configuration.ConnectionManagementElementCollection" /> that contains the connection management information for the local computer.</returns>
		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06001D1A RID: 7450 RVA: 0x0008AAD5 File Offset: 0x00088CD5
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public ConnectionManagementElementCollection ConnectionManagement
		{
			get
			{
				return (ConnectionManagementElementCollection)base[this.connectionManagement];
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06001D1B RID: 7451 RVA: 0x0008AAE8 File Offset: 0x00088CE8
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04001C0D RID: 7181
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C0E RID: 7182
		private readonly ConfigurationProperty connectionManagement = new ConfigurationProperty(null, typeof(ConnectionManagementElementCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
