using System;

namespace Microsoft.Web.Services3.Referral
{
	// Token: 0x0200014E RID: 334
	public class If
	{
		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x0002C968 File Offset: 0x0002B968
		// (set) Token: 0x06000A71 RID: 2673 RVA: 0x0002C970 File Offset: 0x0002B970
		public long Ttl
		{
			get
			{
				return this._ttl;
			}
			set
			{
				if (value < 0L)
				{
					throw new ArgumentException(SR.GetString("WSE626"), "Ttl");
				}
				this._ttl = value;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x0002C993 File Offset: 0x0002B993
		public UriList Invalidates
		{
			get
			{
				return this._invalidates;
			}
		}

		// Token: 0x040006CF RID: 1743
		private long _ttl;

		// Token: 0x040006D0 RID: 1744
		private UriList _invalidates = new UriList();
	}
}
