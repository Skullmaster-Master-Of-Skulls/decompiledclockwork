using System;
using System.Collections;

namespace System.Web.Util
{
	// Token: 0x020001F6 RID: 502
	internal class EmptyCollection : ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x060018E0 RID: 6368 RVA: 0x000030B5 File Offset: 0x000012B5
		private EmptyCollection()
		{
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x060018E1 RID: 6369 RVA: 0x0004CB02 File Offset: 0x0004AD02
		internal static EmptyCollection Instance
		{
			get
			{
				return EmptyCollection.s_theEmptyCollection;
			}
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x00004335 File Offset: 0x00002535
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this;
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x060018E3 RID: 6371 RVA: 0x00007722 File Offset: 0x00005922
		public int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x060018E4 RID: 6372 RVA: 0x000097B7 File Offset: 0x000079B7
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x060018E5 RID: 6373 RVA: 0x00004335 File Offset: 0x00002535
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x00006164 File Offset: 0x00004364
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x060018E7 RID: 6375 RVA: 0x0000298D File Offset: 0x00000B8D
		object IEnumerator.Current
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x00007722 File Offset: 0x00005922
		bool IEnumerator.MoveNext()
		{
			return false;
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x00006164 File Offset: 0x00004364
		void IEnumerator.Reset()
		{
		}

		// Token: 0x04001793 RID: 6035
		private static EmptyCollection s_theEmptyCollection = new EmptyCollection();
	}
}
