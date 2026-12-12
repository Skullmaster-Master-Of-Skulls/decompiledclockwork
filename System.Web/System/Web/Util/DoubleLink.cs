using System;

namespace System.Web.Util
{
	// Token: 0x020001F3 RID: 499
	internal class DoubleLink
	{
		// Token: 0x060018CF RID: 6351 RVA: 0x0004C960 File Offset: 0x0004AB60
		internal DoubleLink()
		{
			this._prev = this;
			this._next = this;
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x0004C983 File Offset: 0x0004AB83
		internal DoubleLink(object item)
			: this()
		{
			this.Item = item;
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x060018D1 RID: 6353 RVA: 0x0004C992 File Offset: 0x0004AB92
		internal DoubleLink Next
		{
			get
			{
				return this._next;
			}
		}

		// Token: 0x060018D2 RID: 6354 RVA: 0x0004C99A File Offset: 0x0004AB9A
		internal void InsertAfter(DoubleLink after)
		{
			this._prev = after;
			this._next = after._next;
			after._next = this;
			this._next._prev = this;
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x0004C9C2 File Offset: 0x0004ABC2
		internal void InsertBefore(DoubleLink before)
		{
			this._prev = before._prev;
			this._next = before;
			before._prev = this;
			this._prev._next = this;
		}

		// Token: 0x060018D4 RID: 6356 RVA: 0x0004C9EC File Offset: 0x0004ABEC
		internal void Remove()
		{
			this._prev._next = this._next;
			this._next._prev = this._prev;
			this._prev = this;
			this._next = this;
		}

		// Token: 0x0400178E RID: 6030
		internal DoubleLink _next;

		// Token: 0x0400178F RID: 6031
		internal DoubleLink _prev;

		// Token: 0x04001790 RID: 6032
		internal object Item;
	}
}
