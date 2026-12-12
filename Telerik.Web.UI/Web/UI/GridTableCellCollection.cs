using System;
using System.Collections;

namespace Telerik.Web.UI
{
	/// <summary>
	/// A collection holding <see cref="T:Telerik.Web.UI.GridTableCell" /> objects.
	/// </summary>
	// Token: 0x02000B80 RID: 2944
	public class GridTableCellCollection : ICollection, IEnumerable
	{
		// Token: 0x06006F44 RID: 28484 RVA: 0x0019FFDE File Offset: 0x0019E1DE
		public GridTableCellCollection()
		{
			this.cells = new ArrayList();
		}

		// Token: 0x06006F45 RID: 28485 RVA: 0x0019FFF1 File Offset: 0x0019E1F1
		public GridTableCellCollection(ArrayList cellsCollection)
		{
			this.cells = cellsCollection;
		}

		// Token: 0x17002473 RID: 9331
		public GridTableCell this[int index]
		{
			get
			{
				return (GridTableCell)this.cells[index];
			}
		}

		// Token: 0x17002474 RID: 9332
		public GridTableCell this[string hierarchicalIndex]
		{
			get
			{
				GridTableCell gridTableCell = this.FindByHierarchicalIndex(hierarchicalIndex);
				if (gridTableCell == null)
				{
					throw new ArgumentOutOfRangeException("CellHierarchicalIndex");
				}
				return gridTableCell;
			}
		}

		// Token: 0x06006F48 RID: 28488 RVA: 0x001A0038 File Offset: 0x0019E238
		internal GridTableCell FindByHierarchicalIndex(string hierarchicalIndex)
		{
			GridTableCell gridTableCell = null;
			foreach (object obj in this.cells)
			{
				GridTableCell gridTableCell2 = (GridTableCell)obj;
				if (gridTableCell2.CellIndexHierarchical == hierarchicalIndex)
				{
					gridTableCell = gridTableCell2;
				}
			}
			return gridTableCell;
		}

		/// <summary>
		/// Adds the <see cref="T:Telerik.Web.UI.GridTableCell" /> at the end of the collection.
		/// </summary>
		/// <param name="cell">The <see cref="T:Telerik.Web.UI.GridTableCell" /> to be added.</param>
		// Token: 0x06006F49 RID: 28489 RVA: 0x001A00A0 File Offset: 0x0019E2A0
		public void Add(GridTableCell cell)
		{
			this.cells.Add(cell);
		}

		/// <summary>
		/// Adds a collection of <see cref="T:Telerik.Web.UI.GridTableCell" /> objects at the end of the colleciton.
		/// </summary>
		/// <param name="extraCells">The collection of <see cref="T:Telerik.Web.UI.GridTableCell" /> object to 
		/// be added at the end of the collection.</param>
		// Token: 0x06006F4A RID: 28490 RVA: 0x001A00AF File Offset: 0x0019E2AF
		public void AddRange(GridTableCellCollection extraCells)
		{
			this.cells.AddRange(extraCells);
		}

		/// <summary>
		/// Adds an Array of <see cref="T:Telerik.Web.UI.GridTableCell" /> objects at the end of the colleciton.
		/// </summary>
		/// <param name="extraCells">The Array of <see cref="T:Telerik.Web.UI.GridTableCell" /> object to 
		/// be added at the end of the Array.</param>
		// Token: 0x06006F4B RID: 28491 RVA: 0x001A00BD File Offset: 0x0019E2BD
		public void AddRange(GridTableCell[] extraCells)
		{
			this.cells.AddRange(extraCells);
		}

		/// <summary>
		/// Returns an enumerator that iterates through a collection.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> object that can be
		/// used to iterate through the collection.
		/// </returns>
		// Token: 0x06006F4C RID: 28492 RVA: 0x001A00CB File Offset: 0x0019E2CB
		public IEnumerator GetEnumerator()
		{
			return this.cells.GetEnumerator();
		}

		/// <summary>
		/// Copies the elements of the collection
		/// to an <see cref="T:System.Array" />, starting at a particular <see cref="T:System.Array" />
		/// index.
		/// </summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is
		/// the destination of the elements copied from collection
		/// The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which
		/// copying begins.</param>
		// Token: 0x06006F4D RID: 28493 RVA: 0x001A00D8 File Offset: 0x0019E2D8
		public void CopyTo(Array array, int index)
		{
			this.cells.CopyTo(array, index);
		}

		/// <summary>
		/// Gets the number of elements contained in the <see cref="T:System.Collections.ICollection" />.
		/// </summary>
		/// <returns>The number of elements contained in the <see cref="T:System.Collections.ICollection" />.
		/// </returns>
		/// <value></value>
		// Token: 0x17002475 RID: 9333
		// (get) Token: 0x06006F4E RID: 28494 RVA: 0x001A00E7 File Offset: 0x0019E2E7
		public int Count
		{
			get
			{
				return this.cells.Count;
			}
		}

		/// <summary>
		/// Gets a value indicating whether access to the collection
		/// is synchronized (thread safe).
		/// </summary>
		/// <returns>true if access to the collection
		/// is synchronized (thread safe); otherwise, false.</returns>
		/// <value></value>
		// Token: 0x17002476 RID: 9334
		// (get) Token: 0x06006F4F RID: 28495 RVA: 0x001A00F4 File Offset: 0x0019E2F4
		public bool IsSynchronized
		{
			get
			{
				return this.cells.IsSynchronized;
			}
		}

		/// <summary>
		/// Gets an object that can be used to synchronize access to the collection
		/// </summary>
		/// <returns>An object that can be used to synchronize access to the collection
		/// </returns>
		/// <value></value>
		// Token: 0x17002477 RID: 9335
		// (get) Token: 0x06006F50 RID: 28496 RVA: 0x001A0101 File Offset: 0x0019E301
		public object SyncRoot
		{
			get
			{
				return this.cells.SyncRoot;
			}
		}

		// Token: 0x04001E05 RID: 7685
		private ArrayList cells;
	}
}
