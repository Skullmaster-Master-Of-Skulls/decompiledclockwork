using System;

namespace System.Web.Security
{
	// Token: 0x020005CE RID: 1486
	[Serializable]
	internal class AnonymousIdData
	{
		// Token: 0x06004B52 RID: 19282 RVA: 0x000FF815 File Offset: 0x000FDA15
		internal AnonymousIdData(string id, DateTime dt)
		{
			this.ExpireDate = dt;
			this.AnonymousId = ((dt > DateTime.UtcNow) ? id : null);
		}

		// Token: 0x0400289F RID: 10399
		internal string AnonymousId;

		// Token: 0x040028A0 RID: 10400
		internal DateTime ExpireDate;
	}
}
