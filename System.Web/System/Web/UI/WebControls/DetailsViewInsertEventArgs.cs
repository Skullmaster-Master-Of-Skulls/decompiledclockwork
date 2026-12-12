using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemInserting" /> event.</summary>
	// Token: 0x020003DE RID: 990
	public class DetailsViewInsertEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DetailsViewInsertEventArgs" /> class.</summary>
		/// <param name="commandArgument">An optional command argument passed to the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</param>
		// Token: 0x0600303D RID: 12349 RVA: 0x0009E20C File Offset: 0x0009C40C
		public DetailsViewInsertEventArgs(object commandArgument)
			: base(false)
		{
			this._commandArgument = commandArgument;
		}

		/// <summary>Gets the command argument for the insert operation passed to the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>The command argument for the insert operation passed to the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x0600303E RID: 12350 RVA: 0x0009E21C File Offset: 0x0009C41C
		public object CommandArgument
		{
			get
			{
				return this._commandArgument;
			}
		}

		/// <summary>Gets a dictionary that contains the field name/value pairs for the record to insert.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains a dictionary of key field name/value pairs for the record to insert.</returns>
		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x0600303F RID: 12351 RVA: 0x0009E224 File Offset: 0x0009C424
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

		// Token: 0x04002078 RID: 8312
		private object _commandArgument;

		// Token: 0x04002079 RID: 8313
		private OrderedDictionary _values;
	}
}
