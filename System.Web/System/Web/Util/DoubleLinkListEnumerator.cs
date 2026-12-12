using System;
using System.Collections;

namespace System.Web.Util
{
	// Token: 0x020001F5 RID: 501
	internal class DoubleLinkListEnumerator : IEnumerator
	{
		// Token: 0x060018DB RID: 6363 RVA: 0x0004CA7D File Offset: 0x0004AC7D
		internal DoubleLinkListEnumerator(DoubleLinkList list)
		{
			this._list = list;
			this._current = list;
		}

		// Token: 0x060018DC RID: 6364 RVA: 0x0004CA93 File Offset: 0x0004AC93
		public void Reset()
		{
			this._current = this._list;
		}

		// Token: 0x060018DD RID: 6365 RVA: 0x0004CAA1 File Offset: 0x0004ACA1
		public bool MoveNext()
		{
			if (this._current.Next == this._list)
			{
				this._current = null;
				return false;
			}
			this._current = this._current.Next;
			return true;
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x060018DE RID: 6366 RVA: 0x0004CAD1 File Offset: 0x0004ACD1
		public object Current
		{
			get
			{
				if (this._current == null || this._current == this._list)
				{
					throw new InvalidOperationException();
				}
				return this._current.Item;
			}
		}

		// Token: 0x060018DF RID: 6367 RVA: 0x0004CAFA File Offset: 0x0004ACFA
		internal DoubleLink GetDoubleLink()
		{
			return this._current;
		}

		// Token: 0x04001791 RID: 6033
		private DoubleLinkList _list;

		// Token: 0x04001792 RID: 6034
		private DoubleLink _current;
	}
}
