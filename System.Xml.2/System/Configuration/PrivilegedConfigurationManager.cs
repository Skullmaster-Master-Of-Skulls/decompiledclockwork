using System;
using System.Security.Permissions;

namespace System.Configuration
{
	// Token: 0x020002F6 RID: 758
	[ConfigurationPermission(SecurityAction.Assert, Unrestricted = true)]
	internal static class PrivilegedConfigurationManager
	{
		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06002D75 RID: 11637 RVA: 0x000ECA24 File Offset: 0x000EAC24
		internal static ConnectionStringSettingsCollection ConnectionStrings
		{
			get
			{
				return ConfigurationManager.ConnectionStrings;
			}
		}

		// Token: 0x06002D76 RID: 11638 RVA: 0x000ECA2B File Offset: 0x000EAC2B
		internal static object GetSection(string sectionName)
		{
			return ConfigurationManager.GetSection(sectionName);
		}
	}
}
