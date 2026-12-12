using System;

namespace NCrontab
{
	// Token: 0x02000130 RID: 304
	internal interface ICrontabField
	{
		// Token: 0x060007D7 RID: 2007
		int GetFirst();

		// Token: 0x060007D8 RID: 2008
		int Next(int start);

		// Token: 0x060007D9 RID: 2009
		bool Contains(int value);
	}
}
