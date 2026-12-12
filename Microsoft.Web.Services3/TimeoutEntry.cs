using System;
using Microsoft.Web.Services3.Collections;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000052 RID: 82
	internal abstract class TimeoutEntry : DoubleLink
	{
		// Token: 0x06000302 RID: 770 RVA: 0x0000BE4F File Offset: 0x0000AE4F
		protected TimeoutEntry(TimeSpan lifetime)
		{
			this._expiry = DateTime.Now + lifetime;
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0000BE68 File Offset: 0x0000AE68
		// (set) Token: 0x06000304 RID: 772 RVA: 0x0000BE70 File Offset: 0x0000AE70
		protected DateTime Expiry
		{
			get
			{
				return this._expiry;
			}
			set
			{
				this._expiry = value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000BE79 File Offset: 0x0000AE79
		// (set) Token: 0x06000306 RID: 774 RVA: 0x0000BE81 File Offset: 0x0000AE81
		internal DoubleLinkList List
		{
			get
			{
				return this._list;
			}
			set
			{
				this._list = value;
			}
		}

		// Token: 0x06000307 RID: 775
		internal abstract bool Timeout(DateTime now);

		// Token: 0x040003D3 RID: 979
		private DateTime _expiry;

		// Token: 0x040003D4 RID: 980
		private DoubleLinkList _list;
	}
}
