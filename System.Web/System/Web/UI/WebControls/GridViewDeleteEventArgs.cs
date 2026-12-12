using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.GridView.RowDeleting" /> event.</summary>
	// Token: 0x0200041B RID: 1051
	public class GridViewDeleteEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.GridViewDeleteEventArgs" /> class.</summary>
		/// <param name="rowIndex">The index of the row that contains the Delete button that raised the event. </param>
		// Token: 0x06003378 RID: 13176 RVA: 0x000A8C40 File Offset: 0x000A6E40
		public GridViewDeleteEventArgs(int rowIndex)
			: base(false)
		{
			this._rowIndex = rowIndex;
		}

		/// <summary>Gets the index of the row being deleted.</summary>
		/// <returns>The zero-based index of the row being deleted.</returns>
		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x06003379 RID: 13177 RVA: 0x000A8C50 File Offset: 0x000A6E50
		public int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		/// <summary>Gets a dictionary of field name/value pairs that represent the primary key of the row to delete.</summary>
		/// <returns>A dictionary that contains field name/value pairs that represent the primary key of the row to delete.</returns>
		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x0600337A RID: 13178 RVA: 0x000A8C58 File Offset: 0x000A6E58
		public IOrderedDictionary Keys
		{
			get
			{
				if (this._keys == null)
				{
					this._keys = new OrderedDictionary();
				}
				return this._keys;
			}
		}

		/// <summary>Gets a dictionary of the non-key field name/value pairs for the row to delete.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> object that contains the non-key field name/value pairs of the row to delete.</returns>
		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x0600337B RID: 13179 RVA: 0x000A8C73 File Offset: 0x000A6E73
		public IOrderedDictionary Values
		{
			get
			{
				if (this._values == null)
				{
					this._values = new OrderedDictionary();
				}
				return this._values;
			}
		}

		// Token: 0x04002164 RID: 8548
		private int _rowIndex;

		// Token: 0x04002165 RID: 8549
		private OrderedDictionary _keys;

		// Token: 0x04002166 RID: 8550
		private OrderedDictionary _values;
	}
}
