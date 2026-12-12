using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006C5 RID: 1733
	internal class ConfigsHelper
	{
		// Token: 0x060053B8 RID: 21432 RVA: 0x001261A4 File Offset: 0x001243A4
		internal static void GetRegistryStringAttribute(ref string val, ConfigurationElement config, string propName)
		{
			if (!HandlerBase.CheckAndReadRegistryValue(ref val, false))
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_registry_config"), config.ElementInformation.Properties[propName].Source, config.ElementInformation.Properties[propName].LineNumber);
			}
		}
	}
}
