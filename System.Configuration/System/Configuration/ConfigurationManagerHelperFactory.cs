using System;
using System.Configuration.Internal;
using System.Security.Permissions;

namespace System.Configuration
{
	// Token: 0x0200002F RID: 47
	internal static class ConfigurationManagerHelperFactory
	{
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000242 RID: 578 RVA: 0x000107F8 File Offset: 0x0000E9F8
		internal static IConfigurationManagerHelper Instance
		{
			get
			{
				if (ConfigurationManagerHelperFactory.s_instance == null)
				{
					ConfigurationManagerHelperFactory.s_instance = ConfigurationManagerHelperFactory.CreateConfigurationManagerHelper();
				}
				return ConfigurationManagerHelperFactory.s_instance;
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00010816 File Offset: 0x0000EA16
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		private static IConfigurationManagerHelper CreateConfigurationManagerHelper()
		{
			return TypeUtil.CreateInstance<IConfigurationManagerHelper>("System.Configuration.Internal.ConfigurationManagerHelper, System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089");
		}

		// Token: 0x040001DE RID: 478
		private const string ConfigurationManagerHelperTypeString = "System.Configuration.Internal.ConfigurationManagerHelper, System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";

		// Token: 0x040001DF RID: 479
		private static volatile IConfigurationManagerHelper s_instance;
	}
}
