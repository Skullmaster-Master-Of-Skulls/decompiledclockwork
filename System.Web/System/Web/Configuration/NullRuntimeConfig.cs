using System;

namespace System.Web.Configuration
{
	// Token: 0x0200071D RID: 1821
	internal class NullRuntimeConfig : RuntimeConfig
	{
		// Token: 0x060057A7 RID: 22439 RVA: 0x00133018 File Offset: 0x00131218
		internal NullRuntimeConfig()
			: base(null, true)
		{
		}

		// Token: 0x060057A8 RID: 22440 RVA: 0x0000298D File Offset: 0x00000B8D
		protected override object GetSectionObject(string sectionName)
		{
			return null;
		}
	}
}
