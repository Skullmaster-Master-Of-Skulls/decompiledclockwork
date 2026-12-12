using System;
using System.Collections.Generic;
using System.Configuration;

namespace System.Data.SqlClient
{
	// Token: 0x0200023D RID: 573
	internal class SqlColumnEncryptionEnclaveProviderConfigurationManager
	{
		// Token: 0x06002341 RID: 9025 RVA: 0x000F39D8 File Offset: 0x000F2DD8
		public SqlColumnEncryptionEnclaveProviderConfigurationManager(SqlColumnEncryptionEnclaveProviderConfigurationSection configSection)
		{
			if (configSection != null && configSection.Providers != null && configSection.Providers.Count > 0)
			{
				foreach (object obj in configSection.Providers)
				{
					ProviderSettings providerSettings = (ProviderSettings)obj;
					string text = providerSettings.Name.ToLowerInvariant();
					SqlColumnEncryptionEnclaveProvider sqlColumnEncryptionEnclaveProvider;
					try
					{
						Type type = Type.GetType(providerSettings.Type, true);
						sqlColumnEncryptionEnclaveProvider = (SqlColumnEncryptionEnclaveProvider)Activator.CreateInstance(type);
					}
					catch (Exception ex)
					{
						throw SQL.CannotCreateSqlColumnEncryptionEnclaveProvider(text, providerSettings.Type, ex);
					}
					this._enclaveProviders[text] = sqlColumnEncryptionEnclaveProvider;
				}
			}
		}

		// Token: 0x06002342 RID: 9026 RVA: 0x000F3ACC File Offset: 0x000F2ECC
		public SqlColumnEncryptionEnclaveProvider GetSqlColumnEncryptionEnclaveProvider(string SqlColumnEncryptionEnclaveProviderName)
		{
			if (string.IsNullOrEmpty(SqlColumnEncryptionEnclaveProviderName))
			{
				throw SQL.SqlColumnEncryptionEnclaveProviderNameCannotBeEmpty();
			}
			SqlColumnEncryptionEnclaveProviderName = SqlColumnEncryptionEnclaveProviderName.ToLowerInvariant();
			SqlColumnEncryptionEnclaveProvider sqlColumnEncryptionEnclaveProvider = null;
			this._enclaveProviders.TryGetValue(SqlColumnEncryptionEnclaveProviderName, out sqlColumnEncryptionEnclaveProvider);
			return sqlColumnEncryptionEnclaveProvider;
		}

		// Token: 0x0400155D RID: 5469
		private readonly Dictionary<string, SqlColumnEncryptionEnclaveProvider> _enclaveProviders = new Dictionary<string, SqlColumnEncryptionEnclaveProvider>();
	}
}
