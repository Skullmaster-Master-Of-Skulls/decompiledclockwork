using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemDeleting" /> event. </summary>
	// Token: 0x020003DA RID: 986
	public class DetailsViewDeleteEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DetailsViewDeleteEventArgs" /> class.</summary>
		/// <param name="rowIndex">The index of the row being deleted.</param>
		// Token: 0x06003028 RID: 12328 RVA: 0x0009E144 File Offset: 0x0009C344
		public DetailsViewDeleteEventArgs(int rowIndex)
			: base(false)
		{
			this._rowIndex = rowIndex;
		}

		/// <summary>Gets the index of the row being deleted.</summary>
		/// <returns>The index of the row being deleted.</returns>
		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06003029 RID: 12329 RVA: 0x0009E154 File Offset: 0x0009C354
		public int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		/// <summary>Gets an ordered dictionary of key field name/value pairs that contains the names and values of the key fields of the deleted items.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains an ordered dictionary of key field name/value pairs used to match the item to delete.</returns>
		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x0600302A RID: 12330 RVA: 0x0009E15C File Offset: 0x0009C35C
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
		/// <returns>A <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains a dictionary of the non-key field name/value pairs for the item to delete.</returns>
		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x0600302B RID: 12331 RVA: 0x0009E177 File Offset: 0x0009C377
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

		// Token: 0x04002070 RID: 8304
		private int _rowIndex;

		// Token: 0x04002071 RID: 8305
		private OrderedDictionary _keys;

		// Token: 0x04002072 RID: 8306
		private OrderedDictionary _values;
	}
}
