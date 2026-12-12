using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> objects in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
	// Token: 0x020003E7 RID: 999
	public class DetailsViewRowCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DetailsViewRowCollection" /> class using the specified <see cref="T:System.Collections.ArrayList" /> object.</summary>
		/// <param name="rows">An <see cref="T:System.Collections.ArrayList" /> that contains the <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> objects with which to initialize the collection.</param>
		// Token: 0x06003059 RID: 12377 RVA: 0x0009E2FD File Offset: 0x0009C4FD
		public DetailsViewRowCollection(ArrayList rows)
		{
			this._rows = rows;
		}

		/// <summary>Gets the number of items in the <see cref="T:System.Web.UI.WebControls.DetailsViewRowCollection" /> object.</summary>
		/// <returns>The number of items in the <see cref="T:System.Web.UI.WebControls.DetailsViewRowCollection" />.</returns>
		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x0600305A RID: 12378 RVA: 0x0009E30C File Offset: 0x0009C50C
		public int Count
		{
			get
			{
				return this._rows.Count;
			}
		}

		/// <summary>Gets a value indicating whether the rows in the <see cref="T:System.Web.UI.WebControls.DetailsViewRowCollection" /> object can be modified.</summary>
		/// <returns>Always returns <see langword="false" />.</returns>
		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x0600305B RID: 12379 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.DetailsViewRowCollection" /> object is synchronized (thread safe).</summary>
		/// <returns>Always returns <see langword="false" />.</returns>
		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x0600305C RID: 12380 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the object used to synchronize access to the collection.</summary>
		/// <returns>A <see cref="T:System.Object" /> that can be used to synchronize access to the collection.</returns>
		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x0600305D RID: 12381 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> object from the collection at the specified index.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> to retrieve from the collection.</param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> at the specified index in the collection.</returns>
		// Token: 0x17000DF1 RID: 3569
		public DetailsViewRow this[int index]
		{
			get
			{
				return (DetailsViewRow)this._rows[index];
			}
		}

		/// <summary>Copies all the items from this <see cref="T:System.Web.UI.WebControls.DetailsViewRowCollection" /> object to the specified <see cref="T:System.Array" /> object, starting at the specified index in the <see cref="T:System.Array" />.</summary>
		/// <param name="array">A zero-based <see cref="T:System.Array" /> that receives the copied items from the <see cref="T:System.Web.UI.WebControls.DetailsViewRowCollection" />.</param>
		/// <param name="index">The first index in the specified <see cref="T:System.Array" /> to receive the copied contents.</param>
		// Token: 0x0600305F RID: 12383 RVA: 0x00095A9D File Offset: 0x00093C9D
		public void CopyTo(DetailsViewRow[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		/// <summary>Copies all the items from this <see cref="T:System.Web.UI.WebControls.DetailsViewRowCollection" /> object to the specified <see cref="T:System.Array" /> object, starting at the specified index in the <see cref="T:System.Array" />.</summary>
		/// <param name="array">A zero-based <see cref="T:System.Array" /> that receives the copied items from the <see cref="T:System.Web.UI.WebControls.DetailsViewRowCollection" />.</param>
		/// <param name="index">The first index in the specified <see cref="T:System.Array" /> to receive the copied contents.</param>
		// Token: 0x06003060 RID: 12384 RVA: 0x0009E32C File Offset: 0x0009C52C
		void ICollection.CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		/// <summary>Returns an enumerator that contains all <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> objects in the <see cref="T:System.Web.UI.WebControls.DetailsViewRowCollection" /> object.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" />-implemented object that contains all <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> objects in the <see cref="T:System.Web.UI.WebControls.DetailsViewRowCollection" />.</returns>
		// Token: 0x06003061 RID: 12385 RVA: 0x0009E35C File Offset: 0x0009C55C
		public IEnumerator GetEnumerator()
		{
			return this._rows.GetEnumerator();
		}

		// Token: 0x04002084 RID: 8324
		private ArrayList _rows;
	}
}
