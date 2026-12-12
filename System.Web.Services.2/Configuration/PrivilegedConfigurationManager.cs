using System;
using System.Security.Permissions;

namespace System.Configuration
{
	// Token: 0x02000138 RID: 312
	[ConfigurationPermission(SecurityAction.Assert, Unrestricted = true)]
	internal static class PrivilegedConfigurationManager
	{
		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x00045C37 File Offset: 0x00043E37
		internal static ConnectionStringSettingsCollection ConnectionStrings
		{
			get
			{
				return ConfigurationManager.ConnectionStrings;
			}
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00045C3E File Offset: 0x00043E3E
		internal static object GetSection(string sectionName)
		{
			return ConfigurationManager.GetSection(sectionName);
		}
	}
}
