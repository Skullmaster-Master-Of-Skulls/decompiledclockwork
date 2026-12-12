using System;

namespace Microsoft.Web.Services3.Referral
{
	// Token: 0x0200014D RID: 333
	public class For
	{
		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x0002C8E6 File Offset: 0x0002B8E6
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x0002C8EE File Offset: 0x0002B8EE
		public Uri Exact
		{
			get
			{
				return this._exact;
			}
			set
			{
				if (null != value && null != this._prefix)
				{
					throw new ArgumentException(SR.GetString("WSE606"), "Exact");
				}
				this._exact = value;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x0002C923 File Offset: 0x0002B923
		// (set) Token: 0x06000A6E RID: 2670 RVA: 0x0002C92B File Offset: 0x0002B92B
		public Uri Prefix
		{
			get
			{
				return this._prefix;
			}
			set
			{
				if (null != value && null != this._exact)
				{
					throw new ArgumentException(SR.GetString("WSE606"), "Exact");
				}
				this._prefix = value;
			}
		}

		// Token: 0x040006CD RID: 1741
		private Uri _exact;

		// Token: 0x040006CE RID: 1742
		private Uri _prefix;
	}
}
