using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemUpdating" /> event.</summary>
	// Token: 0x020003EA RID: 1002
	public class DetailsViewUpdateEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DetailsViewUpdateEventArgs" /> class.</summary>
		/// <param name="commandArgument">An optional command argument passed to the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</param>
		// Token: 0x06003073 RID: 12403 RVA: 0x0009E42B File Offset: 0x0009C62B
		public DetailsViewUpdateEventArgs(object commandArgument)
			: base(false)
		{
			this._commandArgument = commandArgument;
		}

		/// <summary>Gets the command argument for the update operation passed to the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>The command argument for the update operation passed to the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06003074 RID: 12404 RVA: 0x0009E43B File Offset: 0x0009C63B
		public object CommandArgument
		{
			get
			{
				return this._commandArgument;
			}
		}

		/// <summary>Gets a dictionary that contains the key field name/value pairs for the record to update.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains a dictionary of key field name/value pairs for the record to update.</returns>
		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06003075 RID: 12405 RVA: 0x0009E443 File Offset: 0x0009C643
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

		/// <summary>Gets a dictionary that contains the new field name/value pairs for the record to update.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains a dictionary of the new field name/value pairs for the record to update.</returns>
		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x06003076 RID: 12406 RVA: 0x0009E45E File Offset: 0x0009C65E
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

		/// <summary>Gets a dictionary that contains the original field name/value pairs for the record to update.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains a dictionary of the original field name/value pairs for the record to update.</returns>
		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06003077 RID: 12407 RVA: 0x0009E479 File Offset: 0x0009C679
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

		// Token: 0x0400208C RID: 8332
		private object _commandArgument;

		// Token: 0x0400208D RID: 8333
		private OrderedDictionary _values;

		// Token: 0x0400208E RID: 8334
		private OrderedDictionary _keys;

		// Token: 0x0400208F RID: 8335
		private OrderedDictionary _oldValues;
	}
}
