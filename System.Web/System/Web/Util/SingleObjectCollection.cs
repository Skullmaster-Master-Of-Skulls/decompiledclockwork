using System;
using System.Collections;

namespace System.Web.Util
{
	// Token: 0x02000220 RID: 544
	internal class SingleObjectCollection : ICollection, IEnumerable
	{
		// Token: 0x06001A19 RID: 6681 RVA: 0x00051AA4 File Offset: 0x0004FCA4
		public SingleObjectCollection(object o)
		{
			this._object = o;
		}

		// Token: 0x06001A1A RID: 6682 RVA: 0x00051AB3 File Offset: 0x0004FCB3
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new SingleObjectCollection.SingleObjectEnumerator(this._object);
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06001A1B RID: 6683 RVA: 0x000097B7 File Offset: 0x000079B7
		public int Count
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06001A1C RID: 6684 RVA: 0x000097B7 File Offset: 0x000079B7
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06001A1D RID: 6685 RVA: 0x00004335 File Offset: 0x00002535
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001A1E RID: 6686 RVA: 0x00051AC0 File Offset: 0x0004FCC0
		public void CopyTo(Array array, int index)
		{
			array.SetValue(this._object, index);
		}

		// Token: 0x04001813 RID: 6163
		private object _object;

		// Token: 0x0200094A RID: 2378
		private class SingleObjectEnumerator : IEnumerator
		{
			// Token: 0x0600698B RID: 27019 RVA: 0x001773E8 File Offset: 0x001755E8
			public SingleObjectEnumerator(object o)
			{
				this._object = o;
			}

			// Token: 0x17001D22 RID: 7458
			// (get) Token: 0x0600698C RID: 27020 RVA: 0x001773F7 File Offset: 0x001755F7
			public object Current
			{
				get
				{
					return this._object;
				}
			}

			// Token: 0x0600698D RID: 27021 RVA: 0x001773FF File Offset: 0x001755FF
			public bool MoveNext()
			{
				if (!this.done)
				{
					this.done = true;
					return true;
				}
				return false;
			}

			// Token: 0x0600698E RID: 27022 RVA: 0x00177413 File Offset: 0x00175613
			public void Reset()
			{
				this.done = false;
			}

			// Token: 0x040037CA RID: 14282
			private object _object;

			// Token: 0x040037CB RID: 14283
			private bool done;
		}
	}
}
