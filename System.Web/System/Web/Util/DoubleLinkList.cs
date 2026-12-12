using System;

namespace System.Web.Util
{
	// Token: 0x020001F4 RID: 500
	internal class DoubleLinkList : DoubleLink
	{
		// Token: 0x060018D5 RID: 6357 RVA: 0x0004CA2B File Offset: 0x0004AC2B
		internal DoubleLinkList()
		{
		}

		// Token: 0x060018D6 RID: 6358 RVA: 0x0004CA33 File Offset: 0x0004AC33
		internal bool IsEmpty()
		{
			return this._next == this;
		}

		// Token: 0x060018D7 RID: 6359 RVA: 0x0004CA3E File Offset: 0x0004AC3E
		internal virtual void InsertHead(DoubleLink entry)
		{
			entry.InsertAfter(this);
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x0004CA47 File Offset: 0x0004AC47
		internal virtual void InsertTail(DoubleLink entry)
		{
			entry.InsertBefore(this);
		}

		// Token: 0x060018D9 RID: 6361 RVA: 0x0004CA50 File Offset: 0x0004AC50
		internal DoubleLinkListEnumerator GetEnumerator()
		{
			return new DoubleLinkListEnumerator(this);
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x060018DA RID: 6362 RVA: 0x0004CA58 File Offset: 0x0004AC58
		internal int Length
		{
			get
			{
				int num = 0;
				DoubleLinkListEnumerator enumerator = this.GetEnumerator();
				while (enumerator.MoveNext())
				{
					num++;
				}
				return num;
			}
		}
	}
}
