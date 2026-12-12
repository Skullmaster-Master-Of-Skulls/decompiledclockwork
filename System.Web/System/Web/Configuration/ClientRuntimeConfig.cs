using System;
using System.Configuration;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x020006B7 RID: 1719
	internal class ClientRuntimeConfig : RuntimeConfig
	{
		// Token: 0x06005325 RID: 21285 RVA: 0x001245BF File Offset: 0x001227BF
		internal ClientRuntimeConfig()
			: base(null, false)
		{
		}

		// Token: 0x06005326 RID: 21286 RVA: 0x001245C9 File Offset: 0x001227C9
		[ConfigurationPermission(SecurityAction.Assert, Unrestricted = true)]
		protected override object GetSectionObject(string sectionName)
		{
			return ConfigurationManager.GetSection(sectionName);
		}
	}
}
