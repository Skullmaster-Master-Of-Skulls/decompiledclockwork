using System;
using System.Collections;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200019C RID: 412
	public class SecurityElementCollection : ICollection, IEnumerable
	{
		// Token: 0x170002DD RID: 733
		public ISecurityElement this[int index]
		{
			get
			{
				if (index < 0 || index >= this._elements.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this._elements[index] as ISecurityElement;
			}
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x0003B2E4 File Offset: 0x0003A2E4
		public void Add(ISecurityElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (this._elements.Contains(element))
			{
				throw new ArgumentException(SR.GetString("WSE2294"));
			}
			if (this._container != null)
			{
				element.Container = this._container;
			}
			this._elements.Add(element);
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x0003B33E File Offset: 0x0003A33E
		public void Clear()
		{
			this._elements.Clear();
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x0003B34B File Offset: 0x0003A34B
		void ICollection.CopyTo(Array array, int index)
		{
			this._elements.CopyTo(array, index);
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x0003B35A File Offset: 0x0003A35A
		public void CopyTo(ISecurityElement[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000D18 RID: 3352 RVA: 0x0003B364 File Offset: 0x0003A364
		public int Count
		{
			get
			{
				return this._elements.Count;
			}
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0003B371 File Offset: 0x0003A371
		public IEnumerator GetEnumerator()
		{
			return this._elements.GetEnumerator();
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000D1A RID: 3354 RVA: 0x0003B37E File Offset: 0x0003A37E
		public bool IsSynchronized
		{
			get
			{
				return this._elements.IsSynchronized;
			}
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x0003B38B File Offset: 0x0003A38B
		public void Remove(ISecurityElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.Container = null;
			this._elements.Remove(element);
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000D1C RID: 3356 RVA: 0x0003B3AE File Offset: 0x0003A3AE
		public object SyncRoot
		{
			get
			{
				return this._elements.SyncRoot;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (set) Token: 0x06000D1D RID: 3357 RVA: 0x0003B3BB File Offset: 0x0003A3BB
		internal Security Container
		{
			set
			{
				this._container = value;
			}
		}

		// Token: 0x040007D3 RID: 2003
		private ArrayList _elements = new ArrayList();

		// Token: 0x040007D4 RID: 2004
		private Security _container;
	}
}
