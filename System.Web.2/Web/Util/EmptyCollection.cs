using System;
using System.Collections;

namespace System.Web.Util
{
	// Token: 0x0200075F RID: 1887
	internal class EmptyCollection : ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x06005BD4 RID: 23508 RVA: 0x001706DE File Offset: 0x0016F6DE
		private EmptyCollection()
		{
		}

		// Token: 0x170017AA RID: 6058
		// (get) Token: 0x06005BD5 RID: 23509 RVA: 0x001706E6 File Offset: 0x0016F6E6
		internal static EmptyCollection Instance
		{
			get
			{
				return EmptyCollection.s_theEmptyCollection;
			}
		}

		// Token: 0x06005BD6 RID: 23510 RVA: 0x001706ED File Offset: 0x0016F6ED
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this;
		}

		// Token: 0x170017AB RID: 6059
		// (get) Token: 0x06005BD7 RID: 23511 RVA: 0x001706F0 File Offset: 0x0016F6F0
		public int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170017AC RID: 6060
		// (get) Token: 0x06005BD8 RID: 23512 RVA: 0x001706F3 File Offset: 0x0016F6F3
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170017AD RID: 6061
		// (get) Token: 0x06005BD9 RID: 23513 RVA: 0x001706F6 File Offset: 0x0016F6F6
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06005BDA RID: 23514 RVA: 0x001706F9 File Offset: 0x0016F6F9
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x170017AE RID: 6062
		// (get) Token: 0x06005BDB RID: 23515 RVA: 0x001706FB File Offset: 0x0016F6FB
		object IEnumerator.Current
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06005BDC RID: 23516 RVA: 0x001706FE File Offset: 0x0016F6FE
		bool IEnumerator.MoveNext()
		{
			return false;
		}

		// Token: 0x06005BDD RID: 23517 RVA: 0x00170701 File Offset: 0x0016F701
		void IEnumerator.Reset()
		{
		}

		// Token: 0x04003121 RID: 12577
		private static EmptyCollection s_theEmptyCollection = new EmptyCollection();
	}
}
