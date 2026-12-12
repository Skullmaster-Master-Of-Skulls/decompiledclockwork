using System;

namespace System.Web.Util
{
	// Token: 0x0200020D RID: 525
	internal class CaseInsensitiveStringSet : StringSet
	{
		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x060019A5 RID: 6565 RVA: 0x000097B7 File Offset: 0x000079B7
		protected override bool CaseInsensitive
		{
			get
			{
				return true;
			}
		}
	}
}
