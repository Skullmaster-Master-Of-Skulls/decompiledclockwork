using System;
using System.Collections;

namespace System.Web.Util
{
	// Token: 0x02000783 RID: 1923
	internal class SingleObjectCollection : ICollection, IEnumerable
	{
		// Token: 0x06005CC5 RID: 23749 RVA: 0x00173EB0 File Offset: 0x00172EB0
		public SingleObjectCollection(object o)
		{
			this._object = o;
		}

		// Token: 0x06005CC6 RID: 23750 RVA: 0x00173EBF File Offset: 0x00172EBF
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new SingleObjectCollection.SingleObjectEnumerator(this._object);
		}

		// Token: 0x170017CE RID: 6094
		// (get) Token: 0x06005CC7 RID: 23751 RVA: 0x00173ECC File Offset: 0x00172ECC
		public int Count
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x170017CF RID: 6095
		// (get) Token: 0x06005CC8 RID: 23752 RVA: 0x00173ECF File Offset: 0x00172ECF
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170017D0 RID: 6096
		// (get) Token: 0x06005CC9 RID: 23753 RVA: 0x00173ED2 File Offset: 0x00172ED2
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06005CCA RID: 23754 RVA: 0x00173ED5 File Offset: 0x00172ED5
		public void CopyTo(Array array, int index)
		{
			array.SetValue(this._object, index);
		}

		// Token: 0x04003191 RID: 12689
		private object _object;

		// Token: 0x02000784 RID: 1924
		private class SingleObjectEnumerator : IEnumerator
		{
			// Token: 0x06005CCB RID: 23755 RVA: 0x00173EE4 File Offset: 0x00172EE4
			public SingleObjectEnumerator(object o)
			{
				this._object = o;
			}

			// Token: 0x170017D1 RID: 6097
			// (get) Token: 0x06005CCC RID: 23756 RVA: 0x00173EF3 File Offset: 0x00172EF3
			public object Current
			{
				get
				{
					return this._object;
				}
			}

			// Token: 0x06005CCD RID: 23757 RVA: 0x00173EFB File Offset: 0x00172EFB
			public bool MoveNext()
			{
				if (!this.done)
				{
					this.done = true;
					return true;
				}
				return false;
			}

			// Token: 0x06005CCE RID: 23758 RVA: 0x00173F0F File Offset: 0x00172F0F
			public void Reset()
			{
				this.done = false;
			}

			// Token: 0x04003192 RID: 12690
			private object _object;

			// Token: 0x04003193 RID: 12691
			private bool done;
		}
	}
}
