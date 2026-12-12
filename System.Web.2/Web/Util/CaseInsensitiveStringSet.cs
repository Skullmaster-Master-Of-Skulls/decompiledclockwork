using System;

namespace System.Web.Util
{
	// Token: 0x02000773 RID: 1907
	internal class CaseInsensitiveStringSet : StringSet
	{
		// Token: 0x170017C1 RID: 6081
		// (get) Token: 0x06005C64 RID: 23652 RVA: 0x00172583 File Offset: 0x00171583
		protected override bool CaseInsensitive
		{
			get
			{
				return true;
			}
		}
	}
}
