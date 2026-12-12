using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.GridView.RowUpdating" /> event.</summary>
	// Token: 0x0200042B RID: 1067
	public class GridViewUpdateEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.GridViewUpdateEventArgs" /> class.</summary>
		/// <param name="rowIndex">The index of the row being updated.</param>
		// Token: 0x060033CB RID: 13259 RVA: 0x000A8F2E File Offset: 0x000A712E
		public GridViewUpdateEventArgs(int rowIndex)
			: base(false)
		{
			this._rowIndex = rowIndex;
		}

		/// <summary>Gets a dictionary of field name/value pairs that represent the primary key of the row to update.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> object containing field name/value pairs that represent the primary key of the row to update.</returns>
		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x060033CC RID: 13260 RVA: 0x000A8F3E File Offset: 0x000A713E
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

		/// <summary>Gets a dictionary containing the revised values of the non-key field name/value pairs in the row to update.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> object containing the revised values of the non-key field name/value pairs in the row to update.</returns>
		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x060033CD RID: 13261 RVA: 0x000A8F59 File Offset: 0x000A7159
		public IOrderedDictionary NewValues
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

		/// <summary>Gets a dictionary containing the original field name/value pairs in the row to update.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> object that contains the original values of the field name/value pairs in the row to update.</returns>
		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x060033CE RID: 13262 RVA: 0x000A8F74 File Offset: 0x000A7174
		public IOrderedDictionary OldValues
		{
			get
			{
				if (this._oldValues == null)
				{
					this._oldValues = new OrderedDictionary();
				}
				return this._oldValues;
			}
		}

		/// <summary>Gets the index of the row being updated.</summary>
		/// <returns>The index of the row being updated.</returns>
		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x060033CF RID: 13263 RVA: 0x000A8F8F File Offset: 0x000A718F
		public int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x0400217A RID: 8570
		private int _rowIndex;

		// Token: 0x0400217B RID: 8571
		private OrderedDictionary _values;

		// Token: 0x0400217C RID: 8572
		private OrderedDictionary _keys;

		// Token: 0x0400217D RID: 8573
		private OrderedDictionary _oldValues;
	}
}
