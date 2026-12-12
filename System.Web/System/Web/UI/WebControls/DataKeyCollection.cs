using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection that contains the key field of each record in a data source. This class cannot be inherited.</summary>
	// Token: 0x020003CA RID: 970
	public sealed class DataKeyCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataKeyCollection" /> class.</summary>
		/// <param name="keys">A <see cref="T:System.Collections.ArrayList" /> that contains key fields from the data source. </param>
		// Token: 0x06002EAB RID: 11947 RVA: 0x00098A06 File Offset: 0x00096C06
		public DataKeyCollection(ArrayList keys)
		{
			this.keys = keys;
		}

		/// <summary>Gets the number of items in the collection.</summary>
		/// <returns>The number of items in the collection.</returns>
		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06002EAC RID: 11948 RVA: 0x00098A15 File Offset: 0x00096C15
		public int Count
		{
			get
			{
				return this.keys.Count;
			}
		}

		/// <summary>Gets a value indicating whether items in the <see cref="T:System.Web.UI.WebControls.DataKeyCollection" /> can be modified.</summary>
		/// <returns>
		///     <see langword="false" /> for all cases.</returns>
		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06002EAD RID: 11949 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.DataKeyCollection" /> is synchronized (thread-safe).</summary>
		/// <returns>
		///     <see langword="false" /> for all cases.</returns>
		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06002EAE RID: 11950 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the object used to synchronize access to the <see cref="T:System.Web.UI.WebControls.DataKeyCollection" />.</summary>
		/// <returns>A <see cref="T:System.Object" /> that can be used to synchronize access to the collection.</returns>
		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06002EAF RID: 11951 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets the key field at the specified index in the collection.</summary>
		/// <param name="index">The zero-based index of the key field to retrieve from the collection. </param>
		/// <returns>The key field at the specified index in the collection.</returns>
		// Token: 0x17000D5D RID: 3421
		public object this[int index]
		{
			get
			{
				return this.keys[index];
			}
		}

		/// <summary>Copies all the items from the <see cref="T:System.Web.UI.WebControls.DataKeyCollection" /> to the specified <see cref="T:System.Array" /> object, starting at the specified index in the <see cref="T:System.Array" /> object.</summary>
		/// <param name="array">A zero-based <see cref="T:System.Array" /> object that receives the copied items from the <see cref="T:System.Web.UI.WebControls.DataKeyCollection" />. </param>
		/// <param name="index">The first position in the specified <see cref="T:System.Array" /> object to receive the copied contents. </param>
		// Token: 0x06002EB1 RID: 11953 RVA: 0x00098A30 File Offset: 0x00096C30
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		/// <summary>Creates a <see cref="T:System.Collections.IEnumerator" /> implemented object that contains all key fields in the <see cref="T:System.Web.UI.WebControls.DataKeyCollection" />.</summary>
		/// <returns>A <see cref="T:System.Collections.IEnumerator" /> implemented object that contains all key fields in the <see cref="T:System.Web.UI.WebControls.DataKeyCollection" />.</returns>
		// Token: 0x06002EB2 RID: 11954 RVA: 0x00098A60 File Offset: 0x00096C60
		public IEnumerator GetEnumerator()
		{
			return this.keys.GetEnumerator();
		}

		// Token: 0x04001FFE RID: 8190
		private ArrayList keys;
	}
}
