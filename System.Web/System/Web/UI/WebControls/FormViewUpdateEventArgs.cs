using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.FormView.ItemUpdating" /> event.</summary>
	// Token: 0x02000411 RID: 1041
	public class FormViewUpdateEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FormViewUpdateEventArgs" /> class.</summary>
		/// <param name="commandArgument">An optional command argument passed to the <see cref="T:System.Web.UI.WebControls.FormView" /> control.</param>
		// Token: 0x06003247 RID: 12871 RVA: 0x000A3747 File Offset: 0x000A1947
		public FormViewUpdateEventArgs(object commandArgument)
			: base(false)
		{
			this._commandArgument = commandArgument;
		}

		/// <summary>Gets the command argument for the update operation passed to the <see cref="T:System.Web.UI.WebControls.FormView" /> control.</summary>
		/// <returns>The command argument for the update operation passed to the <see cref="T:System.Web.UI.WebControls.FormView" /> control.</returns>
		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06003248 RID: 12872 RVA: 0x000A3757 File Offset: 0x000A1957
		public object CommandArgument
		{
			get
			{
				return this._commandArgument;
			}
		}

		/// <summary>Gets a dictionary that contains the original key field name/value pairs for the record to update.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains a dictionary of the original key field name/value pairs for the record to update.</returns>
		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06003249 RID: 12873 RVA: 0x000A375F File Offset: 0x000A195F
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
		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x0600324A RID: 12874 RVA: 0x000A377A File Offset: 0x000A197A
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

		/// <summary>Gets a dictionary that contains the original non-key field name/value pairs for the record to update.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains a dictionary of the original non-key field name/value pairs for the record to update.</returns>
		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x0600324B RID: 12875 RVA: 0x000A3795 File Offset: 0x000A1995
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

		// Token: 0x0400210E RID: 8462
		private object _commandArgument;

		// Token: 0x0400210F RID: 8463
		private OrderedDictionary _values;

		// Token: 0x04002110 RID: 8464
		private OrderedDictionary _keys;

		// Token: 0x04002111 RID: 8465
		private OrderedDictionary _oldValues;
	}
}
