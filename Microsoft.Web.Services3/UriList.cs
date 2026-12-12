using System;
using System.Collections;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000059 RID: 89
	public class UriList : ICollection, IEnumerable
	{
		// Token: 0x170000A4 RID: 164
		public Uri this[int index]
		{
			get
			{
				if (index < 0 || index >= this._uriList.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this._uriList[index] as Uri;
			}
			set
			{
				if (index < 0 || index >= this._uriList.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._uriList[index] = value;
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0000C363 File Offset: 0x0000B363
		public int Add(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			return this._uriList.Add(uri);
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000C385 File Offset: 0x0000B385
		void ICollection.CopyTo(Array array, int index)
		{
			this._uriList.CopyTo(array, index);
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000C394 File Offset: 0x0000B394
		public void CopyTo(Uri[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0 || index > array.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000C3C1 File Offset: 0x0000B3C1
		public bool Contains(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			return this._uriList.Contains(uri);
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0000C3E3 File Offset: 0x0000B3E3
		public int Count
		{
			get
			{
				return this._uriList.Count;
			}
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000C3F0 File Offset: 0x0000B3F0
		public IEnumerator GetEnumerator()
		{
			return this._uriList.GetEnumerator();
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000C3FD File Offset: 0x0000B3FD
		public int IndexOf(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			return this._uriList.IndexOf(uri);
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000C41F File Offset: 0x0000B41F
		public void Insert(int index, Uri uri)
		{
			if (index < 0 || index > this._uriList.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			this._uriList.Insert(index, uri);
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0000C45F File Offset: 0x0000B45F
		public bool IsFixedSize
		{
			get
			{
				return this._uriList.IsFixedSize;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600032B RID: 811 RVA: 0x0000C46C File Offset: 0x0000B46C
		public bool IsReadOnly
		{
			get
			{
				return this._uriList.IsReadOnly;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600032C RID: 812 RVA: 0x0000C479 File Offset: 0x0000B479
		public bool IsSynchronized
		{
			get
			{
				return this._uriList.IsSynchronized;
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000C486 File Offset: 0x0000B486
		public void Remove(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			this._uriList.Remove(uri);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0000C4A8 File Offset: 0x0000B4A8
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this._uriList.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this._uriList.RemoveAt(index);
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0000C4D3 File Offset: 0x0000B4D3
		public object SyncRoot
		{
			get
			{
				return this._uriList.SyncRoot;
			}
		}

		// Token: 0x040003DC RID: 988
		private ArrayList _uriList = new ArrayList();
	}
}
