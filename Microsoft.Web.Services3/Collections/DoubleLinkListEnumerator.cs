using System;
using System.Collections;

namespace Microsoft.Web.Services3.Collections
{
	// Token: 0x02000063 RID: 99
	internal class DoubleLinkListEnumerator : IEnumerator
	{
		// Token: 0x0600039E RID: 926 RVA: 0x0000E6EE File Offset: 0x0000D6EE
		internal DoubleLinkListEnumerator(DoubleLinkList list)
		{
			this._list = list;
			this._current = list;
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0000E704 File Offset: 0x0000D704
		public void Reset()
		{
			this._current = this._list;
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0000E712 File Offset: 0x0000D712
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

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x0000E742 File Offset: 0x0000D742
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

		// Token: 0x060003A2 RID: 930 RVA: 0x0000E76B File Offset: 0x0000D76B
		internal DoubleLink GetDoubleLink()
		{
			return this._current;
		}

		// Token: 0x040003FC RID: 1020
		private DoubleLinkList _list;

		// Token: 0x040003FD RID: 1021
		private DoubleLink _current;
	}
}
