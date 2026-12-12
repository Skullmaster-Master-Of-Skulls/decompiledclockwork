using System;

namespace System.Web.Configuration
{
	// Token: 0x02000217 RID: 535
	internal class NullRuntimeConfig : RuntimeConfig
	{
		// Token: 0x06001CB2 RID: 7346 RVA: 0x00083426 File Offset: 0x00082426
		internal NullRuntimeConfig()
			: base(null, true)
		{
		}

		// Token: 0x06001CB3 RID: 7347 RVA: 0x00083430 File Offset: 0x00082430
		protected override object GetSectionObject(string sectionName)
		{
			return null;
		}
	}
}
