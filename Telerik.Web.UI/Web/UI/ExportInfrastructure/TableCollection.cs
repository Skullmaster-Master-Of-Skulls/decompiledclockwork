using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Telerik.Web.UI.ExportInfrastructure
{
	/// <summary>
	/// EI Table collection
	/// </summary>
	// Token: 0x02000A59 RID: 2649
	public class TableCollection : IEnumerable<Table>, IEnumerable
	{
		/// <summary>
		/// Returns the enumerator of the collection
		/// </summary>
		// Token: 0x060066D1 RID: 26321 RVA: 0x00180D01 File Offset: 0x0017EF01
		public IEnumerator<Table> GetEnumerator()
		{
			return this._tableCollection.GetEnumerator();
		}

		/// <summary>
		/// Returns the enumerator of the collection
		/// </summary>
		// Token: 0x060066D2 RID: 26322 RVA: 0x00180D13 File Offset: 0x0017EF13
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._tableCollection.GetEnumerator();
		}

		/// <summary>
		/// Return the total number of the Tables in the structure
		/// </summary>
		// Token: 0x170021D9 RID: 8665
		// (get) Token: 0x060066D3 RID: 26323 RVA: 0x00180D25 File Offset: 0x0017EF25
		public int Count
		{
			get
			{
				return this._tableCollection.Count;
			}
		}

		/// <summary>
		/// Adds new Table to the collection
		/// </summary>
		/// <param name="table">Table element</param>
		// Token: 0x060066D4 RID: 26324 RVA: 0x00180D32 File Offset: 0x0017EF32
		public void Add(Table table)
		{
			table.Index = this._tableCollection.Count;
			this._tableCollection.Add(table);
		}

		/// <summary>
		/// Returns a table by given index
		/// </summary>
		/// <param name="idx">Table index</param>
		/// <returns>Table object</returns>
		// Token: 0x170021DA RID: 8666
		public Table this[int idx]
		{
			get
			{
				if (this._tableCollection.Count < idx)
				{
					throw new IndexOutOfRangeException();
				}
				return this._tableCollection[idx];
			}
			set
			{
				if (this._tableCollection.Count < idx)
				{
					throw new IndexOutOfRangeException();
				}
				this._tableCollection[idx] = value;
			}
		}

		/// <summary>
		/// Returns a table by given Table name
		/// </summary>
		/// <param name="tableName">Table name</param>
		/// <returns>Table object</returns>
		// Token: 0x170021DB RID: 8667
		public Table this[string tableName]
		{
			get
			{
				return this._tableCollection.Where<Table>((Table item) => item.Title == tableName).FirstOrDefault<Table>();
			}
			set
			{
				if (this._tableCollection.Where<Table>((Table item) => item.Title == tableName).FirstOrDefault<Table>() == null)
				{
					throw new KeyNotFoundException();
				}
			}
		}

		// Token: 0x04001904 RID: 6404
		private List<Table> _tableCollection = new List<Table>();
	}
}
