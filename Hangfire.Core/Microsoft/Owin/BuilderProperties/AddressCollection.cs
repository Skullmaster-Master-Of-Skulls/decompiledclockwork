using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin.BuilderProperties
{
	// Token: 0x02000168 RID: 360
	internal struct AddressCollection : IEnumerable<Address>, IEnumerable
	{
		// Token: 0x060009F2 RID: 2546 RVA: 0x00020630 File Offset: 0x0001E830
		public AddressCollection(IList<IDictionary<string, object>> list)
		{
			this._list = list;
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x0002063C File Offset: 0x0001E83C
		public IList<IDictionary<string, object>> List
		{
			get
			{
				return this._list;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x00020644 File Offset: 0x0001E844
		public int Count
		{
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x170002DE RID: 734
		public Address this[int index]
		{
			get
			{
				return new Address(this._list[index]);
			}
			set
			{
				this._list[index] = value.Dictionary;
			}
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x00020680 File Offset: 0x0001E880
		public void Add(Address address)
		{
			this._list.Add(address.Dictionary);
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00020694 File Offset: 0x0001E894
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Address>)this).GetEnumerator();
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x000206A8 File Offset: 0x0001E8A8
		public IEnumerator<Address> GetEnumerator()
		{
			foreach (IDictionary<string, object> entry in this.List)
			{
				yield return new Address(entry);
			}
			yield break;
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x000206D0 File Offset: 0x0001E8D0
		public static AddressCollection Create()
		{
			return new AddressCollection(new List<IDictionary<string, object>>());
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x000206DC File Offset: 0x0001E8DC
		public bool Equals(AddressCollection other)
		{
			return object.Equals(this._list, other._list);
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x000206F0 File Offset: 0x0001E8F0
		public override bool Equals(object obj)
		{
			return obj is AddressCollection && this.Equals((AddressCollection)obj);
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x0002070C File Offset: 0x0001E90C
		public override int GetHashCode()
		{
			if (this._list == null)
			{
				return 0;
			}
			return this._list.GetHashCode();
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00020728 File Offset: 0x0001E928
		public static bool operator ==(AddressCollection left, AddressCollection right)
		{
			return left.Equals(right);
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00020734 File Offset: 0x0001E934
		public static bool operator !=(AddressCollection left, AddressCollection right)
		{
			return !left.Equals(right);
		}

		// Token: 0x0400031A RID: 794
		private readonly IList<IDictionary<string, object>> _list;
	}
}
