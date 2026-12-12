using System;

namespace Microsoft.Web.Services3.Collections
{
	// Token: 0x02000051 RID: 81
	internal class DoubleLink
	{
		// Token: 0x060002FC RID: 764 RVA: 0x0000BD84 File Offset: 0x0000AD84
		internal DoubleLink()
		{
			this._prev = this;
			this._next = this;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000BDA7 File Offset: 0x0000ADA7
		internal DoubleLink(object item)
			: this()
		{
			this.Item = item;
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002FE RID: 766 RVA: 0x0000BDB6 File Offset: 0x0000ADB6
		internal DoubleLink Next
		{
			get
			{
				return this._next;
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000BDBE File Offset: 0x0000ADBE
		internal void InsertAfter(DoubleLink after)
		{
			this._prev = after;
			this._next = after._next;
			after._next = this;
			this._next._prev = this;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000BDE6 File Offset: 0x0000ADE6
		internal void InsertBefore(DoubleLink before)
		{
			this._prev = before._prev;
			this._next = before;
			before._prev = this;
			this._prev._next = this;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000BE10 File Offset: 0x0000AE10
		internal void Remove()
		{
			this._prev._next = this._next;
			this._next._prev = this._prev;
			this._prev = this;
			this._next = this;
		}

		// Token: 0x040003D0 RID: 976
		internal DoubleLink _next;

		// Token: 0x040003D1 RID: 977
		internal DoubleLink _prev;

		// Token: 0x040003D2 RID: 978
		internal object Item;
	}
}
