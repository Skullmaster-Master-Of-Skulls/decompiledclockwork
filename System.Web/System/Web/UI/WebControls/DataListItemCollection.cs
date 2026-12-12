using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the collection of <see cref="T:System.Web.UI.WebControls.DataListItem" /> objects in the <see cref="T:System.Web.UI.WebControls.DataList" /> control. This class cannot be inherited.</summary>
	// Token: 0x020003CF RID: 975
	public sealed class DataListItemCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataListItemCollection" /> class.</summary>
		/// <param name="items">A <see cref="T:System.Collections.ArrayList" /> object that contains the items with which to initialize the collection. </param>
		// Token: 0x06002F22 RID: 12066 RVA: 0x00099FD2 File Offset: 0x000981D2
		public DataListItemCollection(ArrayList items)
		{
			this.items = items;
		}

		/// <summary>Gets the number of <see cref="T:System.Web.UI.WebControls.DataListItem" /> objects in the collection.</summary>
		/// <returns>The number of <see cref="T:System.Web.UI.WebControls.DataListItem" /> objects in the collection.</returns>
		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06002F23 RID: 12067 RVA: 0x00099FE1 File Offset: 0x000981E1
		public int Count
		{
			get
			{
				return this.items.Count;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Web.UI.WebControls.DataListItem" /> objects in the <see cref="T:System.Web.UI.WebControls.DataListItemCollection" /> can be modified.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06002F24 RID: 12068 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether access to the <see cref="T:System.Web.UI.WebControls.DataListItemCollection" /> is synchronized (thread-safe).</summary>
		/// <returns>
		///     <see langword="false" /> for all cases.</returns>
		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06002F25 RID: 12069 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the object that can be used to synchronize access to the <see cref="T:System.Web.UI.WebControls.DataListItemCollection" /> collection.</summary>
		/// <returns>A <see cref="T:System.Object" /> that can be used to synchronize access to the collection.</returns>
		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06002F26 RID: 12070 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.DataListItem" /> object at the specified index in the collection.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.UI.WebControls.DataListItem" /> in the collection to retrieve. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DataListItem" /> object in the collection at the specified index.</returns>
		// Token: 0x17000D8B RID: 3467
		public DataListItem this[int index]
		{
			get
			{
				return (DataListItem)this.items[index];
			}
		}

		/// <summary>Copies all the items from this <see cref="T:System.Web.UI.WebControls.DataListItemCollection" /> collection to the specified <see cref="T:System.Array" /> object, starting at the specified index in the <see cref="T:System.Array" /> object.</summary>
		/// <param name="array">A zero-based <see cref="T:System.Array" /> object that receives the copied items from the <see cref="T:System.Web.UI.WebControls.DataListItemCollection" /> collection. </param>
		/// <param name="index">The first position in the specified <see cref="T:System.Array" /> object to receive the copied contents. </param>
		// Token: 0x06002F28 RID: 12072 RVA: 0x0009A004 File Offset: 0x00098204
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		/// <summary>Returns a <see cref="T:System.Collections.IEnumerator" /> interface that contains all <see cref="T:System.Web.UI.WebControls.DataListItem" /> objects in the <see cref="T:System.Web.UI.WebControls.DataListItemCollection" />.</summary>
		/// <returns>A <see cref="T:System.Collections.IEnumerator" /> interface that contains all <see cref="T:System.Web.UI.WebControls.DataListItem" /> objects in the <see cref="T:System.Web.UI.WebControls.DataListItemCollection" />.</returns>
		// Token: 0x06002F29 RID: 12073 RVA: 0x0009A034 File Offset: 0x00098234
		public IEnumerator GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x04002024 RID: 8228
		private ArrayList items;
	}
}
