using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x020004C5 RID: 1221
	internal class SwitchesDictionarySectionHandler : DictionarySectionHandler
	{
		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06002D8D RID: 11661 RVA: 0x000CD26C File Offset: 0x000CB46C
		protected override string KeyAttributeName
		{
			get
			{
				return "name";
			}
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06002D8E RID: 11662 RVA: 0x000CD273 File Offset: 0x000CB473
		internal override bool ValueRequired
		{
			get
			{
				return true;
			}
		}
	}
}
