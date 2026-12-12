using System;

namespace System.Web.Util
{
	// Token: 0x020000C5 RID: 197
	internal class DoubleLink
	{
		// Token: 0x060008EB RID: 2283 RVA: 0x000289E8 File Offset: 0x000279E8
		internal DoubleLink()
		{
			this._prev = this;
			this._next = this;
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x00028A0B File Offset: 0x00027A0B
		internal DoubleLink(object item)
			: this()
		{
			this.Item = item;
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x00028A1A File Offset: 0x00027A1A
		internal DoubleLink Next
		{
			get
			{
				return this._next;
			}
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00028A22 File Offset: 0x00027A22
		internal void InsertAfter(DoubleLink after)
		{
			this._prev = after;
			this._next = after._next;
			after._next = this;
			this._next._prev = this;
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00028A4A File Offset: 0x00027A4A
		internal void InsertBefore(DoubleLink before)
		{
			this._prev = before._prev;
			this._next = before;
			before._prev = this;
			this._prev._next = this;
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00028A74 File Offset: 0x00027A74
		internal void Remove()
		{
			this._prev._next = this._next;
			this._next._prev = this._prev;
			this._prev = this;
			this._next = this;
		}

		// Token: 0x04001226 RID: 4646
		internal DoubleLink _next;

		// Token: 0x04001227 RID: 4647
		internal DoubleLink _prev;

		// Token: 0x04001228 RID: 4648
		internal object Item;
	}
}
