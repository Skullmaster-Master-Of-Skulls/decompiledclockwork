using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin.BuilderProperties
{
	/// <summary>
	/// Wraps the host.Addresses list.
	/// </summary>
	// Token: 0x0200003E RID: 62
	public struct AddressCollection : IEnumerable<Address>, IEnumerable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.BuilderProperties.AddressCollection" /> class.
		/// </summary>
		/// <param name="list">The address list to set to the collection.</param>
		// Token: 0x060001B1 RID: 433 RVA: 0x00006736 File Offset: 0x00004936
		public AddressCollection(IList<IDictionary<string, object>> list)
		{
			this._list = list;
		}

		/// <summary>
		/// Gets the underlying address list.
		/// </summary>
		/// <returns>The underlying address list.</returns>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x0000673F File Offset: 0x0000493F
		public IList<IDictionary<string, object>> List
		{
			get
			{
				return this._list;
			}
		}

		/// <summary>
		/// Gets the number of elements in the collection.
		/// </summary>
		/// <returns>The number of elements in the collection.</returns>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00006747 File Offset: 0x00004947
		public int Count
		{
			get
			{
				return this._list.Count;
			}
		}

		/// <summary>
		/// Gets the item with the specified index from the collection.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <returns>The item with the specified index.</returns>
		// Token: 0x17000073 RID: 115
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

		/// <summary>
		/// Adds the specified address to the collection.
		/// </summary>
		/// <param name="address">The address to add to the collection.</param>
		// Token: 0x060001B6 RID: 438 RVA: 0x0000677C File Offset: 0x0000497C
		public void Add(Address address)
		{
			this._list.Add(address.Dictionary);
		}

		/// <summary>
		/// Gets the enumerator that iterates through the collection.
		/// </summary>
		/// <returns>The enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x060001B7 RID: 439 RVA: 0x00006790 File Offset: 0x00004990
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Address>)this).GetEnumerator();
		}

		/// <summary>
		/// Gets the enumerator that iterates through the collection.
		/// </summary>
		/// <returns>The enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x060001B8 RID: 440 RVA: 0x000068E0 File Offset: 0x00004AE0
		public IEnumerator<Address> GetEnumerator()
		{
			foreach (IDictionary<string, object> entry in this.List)
			{
				yield return new Address(entry);
			}
			yield break;
		}

		/// <summary>
		/// Creates a new empty instance of <see cref="T:Microsoft.Owin.BuilderProperties.AddressCollection" />.
		/// </summary>
		/// <returns>A new empty instance of <see cref="T:Microsoft.Owin.BuilderProperties.AddressCollection" />.</returns>
		// Token: 0x060001B9 RID: 441 RVA: 0x00006901 File Offset: 0x00004B01
		public static AddressCollection Create()
		{
			return new AddressCollection(new List<IDictionary<string, object>>());
		}

		/// <summary>
		/// Determines whether the current collection is equal to the specified collection.
		/// </summary>
		/// <param name="other">The other collection to compare to the current collection.</param>
		/// <returns>true if current collection is equal to the specified collection; otherwise, false.</returns>
		// Token: 0x060001BA RID: 442 RVA: 0x0000690D File Offset: 0x00004B0D
		public bool Equals(AddressCollection other)
		{
			return object.Equals(this._list, other._list);
		}

		/// <summary>
		/// Determines whether the current collection is equal to the specified object.
		/// </summary>
		/// <param name="obj">The object to compare to the current collection.</param>
		/// <returns>true if current collection is equal to the specified object; otherwise, false.</returns>
		// Token: 0x060001BB RID: 443 RVA: 0x00006921 File Offset: 0x00004B21
		public override bool Equals(object obj)
		{
			return obj is AddressCollection && this.Equals((AddressCollection)obj);
		}

		/// <summary>
		/// Gets the hash code for this instance.
		/// </summary>
		/// <returns>The hash code for this instance.</returns>
		// Token: 0x060001BC RID: 444 RVA: 0x00006939 File Offset: 0x00004B39
		public override int GetHashCode()
		{
			if (this._list == null)
			{
				return 0;
			}
			return this._list.GetHashCode();
		}

		/// <summary>
		/// Determines whether the first collection is equal to the second collection.
		/// </summary>
		/// <param name="left">The first collection to compare.</param>
		/// <param name="right">The second collection to compare.</param>
		/// <returns>true if both collections are equal; otherwise, false.</returns>
		// Token: 0x060001BD RID: 445 RVA: 0x00006950 File Offset: 0x00004B50
		public static bool operator ==(AddressCollection left, AddressCollection right)
		{
			return left.Equals(right);
		}

		/// <summary>
		/// Determines whether the first collection is not equal to the second collection.
		/// </summary>
		/// <param name="left">The first collection to compare.</param>
		/// <param name="right">The second collection to compare.</param>
		/// <returns>true if both collections are not equal; otherwise, false.</returns>
		// Token: 0x060001BE RID: 446 RVA: 0x0000695A File Offset: 0x00004B5A
		public static bool operator !=(AddressCollection left, AddressCollection right)
		{
			return !left.Equals(right);
		}

		// Token: 0x040000B1 RID: 177
		private readonly IList<IDictionary<string, object>> _list;
	}
}
