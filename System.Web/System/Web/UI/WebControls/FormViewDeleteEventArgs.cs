using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.FormView.ItemDeleting" /> event.</summary>
	// Token: 0x02000402 RID: 1026
	public class FormViewDeleteEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FormViewDeleteEventArgs" /> class.</summary>
		/// <param name="rowIndex">The index of the row being deleted.</param>
		// Token: 0x06003202 RID: 12802 RVA: 0x000A3448 File Offset: 0x000A1648
		public FormViewDeleteEventArgs(int rowIndex)
			: base(false)
		{
			this._rowIndex = rowIndex;
		}

		/// <summary>Gets the index of the record being deleted from the data source.</summary>
		/// <returns>The index of the record being deleted from the data source.</returns>
		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06003203 RID: 12803 RVA: 0x000A3458 File Offset: 0x000A1658
		public int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		/// <summary>Gets an ordered dictionary of key field name/value pairs for the record to delete.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.OrderedDictionary" /> that contains the key field name/value pairs for the record to delete.</returns>
		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06003204 RID: 12804 RVA: 0x000A3460 File Offset: 0x000A1660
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

		/// <summary>Gets a dictionary of the non-key field name/value pairs for the item to delete.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.OrderedDictionary" /> that contains the non-key field name/value pairs for the item to delete.</returns>
		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x06003205 RID: 12805 RVA: 0x000A347B File Offset: 0x000A167B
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

		// Token: 0x040020F2 RID: 8434
		private int _rowIndex;

		// Token: 0x040020F3 RID: 8435
		private OrderedDictionary _keys;

		// Token: 0x040020F4 RID: 8436
		private OrderedDictionary _values;
	}
}
