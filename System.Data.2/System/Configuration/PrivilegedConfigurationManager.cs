using System;
using System.Security.Permissions;

namespace System.Configuration
{
	// Token: 0x02000334 RID: 820
	[ConfigurationPermission(SecurityAction.Assert, Unrestricted = true)]
	internal static class PrivilegedConfigurationManager
	{
		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06003376 RID: 13174 RVA: 0x0013D7C4 File Offset: 0x0013CBC4
		internal static ConnectionStringSettingsCollection ConnectionStrings
		{
			get
			{
				return ConfigurationManager.ConnectionStrings;
			}
		}

		// Token: 0x06003377 RID: 13175 RVA: 0x0013D7D8 File Offset: 0x0013CBD8
		internal static object GetSection(string sectionName)
		{
			return ConfigurationManager.GetSection(sectionName);
		}
	}
}
