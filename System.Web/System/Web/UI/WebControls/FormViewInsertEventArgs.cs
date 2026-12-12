using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.FormView.ItemInserting" /> event.</summary>
	// Token: 0x02000406 RID: 1030
	public class FormViewInsertEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FormViewInsertEventArgs" /> class.</summary>
		/// <param name="commandArgument">An optional command argument passed to the <see cref="T:System.Web.UI.WebControls.FormView" /> control.</param>
		// Token: 0x06003217 RID: 12823 RVA: 0x000A3510 File Offset: 0x000A1710
		public FormViewInsertEventArgs(object commandArgument)
			: base(false)
		{
			this._commandArgument = commandArgument;
		}

		/// <summary>Gets the command argument for the insert operation passed to the <see cref="T:System.Web.UI.WebControls.FormView" /> control.</summary>
		/// <returns>The command argument for the insert operation passed to the <see cref="T:System.Web.UI.WebControls.FormView" /> control.</returns>
		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x06003218 RID: 12824 RVA: 0x000A3520 File Offset: 0x000A1720
		public object CommandArgument
		{
			get
			{
				return this._commandArgument;
			}
		}

		/// <summary>Gets a dictionary that contains the field name/value pairs for the record to insert.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains a dictionary of key field name/value pairs for the record to insert.</returns>
		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x06003219 RID: 12825 RVA: 0x000A3528 File Offset: 0x000A1728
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

		// Token: 0x040020FA RID: 8442
		private object _commandArgument;

		// Token: 0x040020FB RID: 8443
		private OrderedDictionary _values;
	}
}
