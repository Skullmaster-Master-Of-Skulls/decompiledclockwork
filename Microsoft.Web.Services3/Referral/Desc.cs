using System;

namespace Microsoft.Web.Services3.Referral
{
	// Token: 0x0200014C RID: 332
	public class Desc
	{
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x0002C8A7 File Offset: 0x0002B8A7
		// (set) Token: 0x06000A69 RID: 2665 RVA: 0x0002C8AF File Offset: 0x0002B8AF
		public Uri RefAddr
		{
			get
			{
				return this._refAddr;
			}
			set
			{
				if (value != null && !GxaUri.IsAbsoluteUri(value))
				{
					throw new ArgumentException(SR.GetString("WSE603"), "RefAddr");
				}
				this._refAddr = value;
			}
		}

		// Token: 0x040006CC RID: 1740
		private Uri _refAddr;
	}
}
