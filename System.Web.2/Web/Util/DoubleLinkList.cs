using System;

namespace System.Web.Util
{
	// Token: 0x0200075D RID: 1885
	internal class DoubleLinkList : DoubleLink
	{
		// Token: 0x06005BC9 RID: 23497 RVA: 0x00170605 File Offset: 0x0016F605
		internal DoubleLinkList()
		{
		}

		// Token: 0x06005BCA RID: 23498 RVA: 0x0017060D File Offset: 0x0016F60D
		internal bool IsEmpty()
		{
			return this._next == this;
		}

		// Token: 0x06005BCB RID: 23499 RVA: 0x00170618 File Offset: 0x0016F618
		internal virtual void InsertHead(DoubleLink entry)
		{
			entry.InsertAfter(this);
		}

		// Token: 0x06005BCC RID: 23500 RVA: 0x00170621 File Offset: 0x0016F621
		internal virtual void InsertTail(DoubleLink entry)
		{
			entry.InsertBefore(this);
		}

		// Token: 0x06005BCD RID: 23501 RVA: 0x0017062A File Offset: 0x0016F62A
		internal DoubleLinkListEnumerator GetEnumerator()
		{
			return new DoubleLinkListEnumerator(this);
		}

		// Token: 0x170017A8 RID: 6056
		// (get) Token: 0x06005BCE RID: 23502 RVA: 0x00170634 File Offset: 0x0016F634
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
