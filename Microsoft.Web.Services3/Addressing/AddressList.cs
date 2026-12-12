using System;
using System.Collections;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x02000011 RID: 17
	public class AddressList : ICollection, IEnumerable
	{
		// Token: 0x17000012 RID: 18
		public Address this[int index]
		{
			get
			{
				if (index < 0 || index >= this._list.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this._list[index] as Address;
			}
			set
			{
				if (index < 0 || index >= this._list.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				this._list[index] = value;
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003EF4 File Offset: 0x00002EF4
		public int Add(Address address)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			return this._list.Add(address);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003F16 File Offset: 0x00002F16
		void ICollection.CopyTo(Array array, int index)
		{
			this._list.CopyTo(array, index);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003F25 File Offset: 0x00002F25
		public void CopyTo(Address[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003F2F File Offset: 0x00002F2F
		public bool Contains(Address address)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			return this._list.Contains(address);
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00003F51 File Offset: 0x00002F51
		public int Count
		{
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003F5E File Offset: 0x00002F5E
		public IEnumerator GetEnumerator()
		{
			return this._list.GetEnumerator();
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003F6B File Offset: 0x00002F6B
		public int IndexOf(Address address)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			return this._list.IndexOf(address);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003F8D File Offset: 0x00002F8D
		public void Insert(int index, Address address)
		{
			if (index < 0 || index > this._list.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			this._list.Insert(index, address);
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00003FCD File Offset: 0x00002FCD
		public bool IsFixedSize
		{
			get
			{
				return this._list.IsFixedSize;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00003FDA File Offset: 0x00002FDA
		public bool IsReadOnly
		{
			get
			{
				return this._list.IsReadOnly;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00003FE7 File Offset: 0x00002FE7
		public bool IsSynchronized
		{
			get
			{
				return this._list.IsSynchronized;
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00003FF4 File Offset: 0x00002FF4
		public void Remove(Address address)
		{
			this._list.Remove(address);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004002 File Offset: 0x00003002
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this._list.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this._list.RemoveAt(index);
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600008A RID: 138 RVA: 0x0000402D File Offset: 0x0000302D
		public object SyncRoot
		{
			get
			{
				return this._list.SyncRoot;
			}
		}

		// Token: 0x0400031A RID: 794
		private ArrayList _list = new ArrayList();
	}
}
