using System;
using System.Configuration;

namespace System.Data.SqlClient
{
	// Token: 0x0200023C RID: 572
	internal class SqlColumnEncryptionEnclaveProviderConfigurationSection : ConfigurationSection
	{
		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x0600233F RID: 9023 RVA: 0x000F39A4 File Offset: 0x000F2DA4
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base["providers"];
			}
		}
	}
}
