using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.WebControls.DataGridItem" /> objects in a <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
	// Token: 0x020003BF RID: 959
	public class DataGridItemCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataGridItemCollection" /> class.</summary>
		/// <param name="items">A <see cref="T:System.Collections.ArrayList" /> that contains the items with which to initialize the collection. </param>
		// Token: 0x06002E5E RID: 11870 RVA: 0x00097F13 File Offset: 0x00096113
		public DataGridItemCollection(ArrayList items)
		{
			this.items = items;
		}

		/// <summary>Gets the number of <see cref="T:System.Web.UI.WebControls.DataGridItem" /> objects in the collection.</summary>
		/// <returns>The number of <see cref="T:System.Web.UI.WebControls.DataGridItem" /> objects in the collection.</returns>
		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06002E5F RID: 11871 RVA: 0x00097F22 File Offset: 0x00096122
		public int Count
		{
			get
			{
				return this.items.Count;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Web.UI.WebControls.DataGridItem" /> objects in the <see cref="T:System.Web.UI.WebControls.DataGridItemCollection" /> collection can be modified.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06002E60 RID: 11872 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether access to the <see cref="T:System.Web.UI.WebControls.DataGridItemCollection" /> collection is synchronized (thread-safe).</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06002E61 RID: 11873 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the object that can be used to synchronize access to the <see cref="T:System.Web.UI.WebControls.DataGridItemCollection" /> collection.</summary>
		/// <returns>A <see cref="T:System.Object" /> that can be used to synchronize access to the collection.</returns>
		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06002E62 RID: 11874 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.DataGridItem" /> object at the specified index in the collection.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.UI.WebControls.DataGridItem" /> to retrieve from the collection. </param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.DataGridItem" /> at the specified index in the collection.</returns>
		// Token: 0x17000D3F RID: 3391
		public DataGridItem this[int index]
		{
			get
			{
				return (DataGridItem)this.items[index];
			}
		}

		/// <summary>Copies all the items from this <see cref="T:System.Web.UI.WebControls.DataGridItemCollection" /> collection to the specified <see cref="T:System.Array" />, starting at the specified index in the <see cref="T:System.Array" />.</summary>
		/// <param name="array">A zero-based <see cref="T:System.Array" /> that receives the copied items from the <see cref="T:System.Web.UI.WebControls.DataGridItemCollection" />. </param>
		/// <param name="index">The first position in the specified <see cref="T:System.Array" /> to receive the copied contents. </param>
		// Token: 0x06002E64 RID: 11876 RVA: 0x00097F44 File Offset: 0x00096144
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		/// <summary>Returns a <see cref="T:System.Collections.IEnumerator" />-implemented object that contains all the <see cref="T:System.Web.UI.WebControls.DataGridItem" /> objects in the <see cref="T:System.Web.UI.WebControls.DataGridItemCollection" /> collection.</summary>
		/// <returns>A <see cref="T:System.Collections.IEnumerator" />-implemented object that contains all <see cref="T:System.Web.UI.WebControls.DataGridItem" /> objects in the <see cref="T:System.Web.UI.WebControls.DataGridItemCollection" />.</returns>
		// Token: 0x06002E65 RID: 11877 RVA: 0x00097F74 File Offset: 0x00096174
		public IEnumerator GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x04001FEC RID: 8172
		private ArrayList items;
	}
}
