using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.GridView.RowUpdated" /> event.</summary>
	// Token: 0x02000429 RID: 1065
	public class GridViewUpdatedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.GridViewUpdatedEventArgs" /> class.</summary>
		/// <param name="affectedRows">The number of rows that were affected by the update operation.</param>
		/// <param name="e">The exception that was raised when the update operation was performed. If no exception was raised, use <see langword="null" /> for this parameter.</param>
		// Token: 0x060033BA RID: 13242 RVA: 0x000A8E6C File Offset: 0x000A706C
		public GridViewUpdatedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
			this._keepInEditMode = false;
		}

		/// <summary>Gets the number of rows that were affected by the update operation.</summary>
		/// <returns>The number of rows that were affected by the update operation.</returns>
		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x060033BB RID: 13243 RVA: 0x000A8E90 File Offset: 0x000A7090
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		/// <summary>Gets the exception (if any) that was raised during the update operation.</summary>
		/// <returns>The exception that was raised during the update operation. If no exceptions were raised, this property returns <see langword="null" />.</returns>
		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x060033BC RID: 13244 RVA: 0x000A8E98 File Offset: 0x000A7098
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		/// <summary>Gets or sets a value that indicates whether an exception that was raised during the update operation was handled in the event handler.</summary>
		/// <returns>
		///     <see langword="true" /> if the exception was handled in the event handler; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x060033BD RID: 13245 RVA: 0x000A8EA0 File Offset: 0x000A70A0
		// (set) Token: 0x060033BE RID: 13246 RVA: 0x000A8EA8 File Offset: 0x000A70A8
		public bool ExceptionHandled
		{
			get
			{
				return this._exceptionHandled;
			}
			set
			{
				this._exceptionHandled = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Web.UI.WebControls.GridView" /> control should remain in edit mode after an update operation.</summary>
		/// <returns>
		///     <see langword="true" /> if the control will remain in edit mode after an update operation; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x060033BF RID: 13247 RVA: 0x000A8EB1 File Offset: 0x000A70B1
		// (set) Token: 0x060033C0 RID: 13248 RVA: 0x000A8EB9 File Offset: 0x000A70B9
		public bool KeepInEditMode
		{
			get
			{
				return this._keepInEditMode;
			}
			set
			{
				this._keepInEditMode = value;
			}
		}

		/// <summary>Gets a dictionary that contains the key field name/value pairs for the updated record.</summary>
		/// <returns>A dictionary of key field name/value pairs for the updated record.</returns>
		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x060033C1 RID: 13249 RVA: 0x000A8EC2 File Offset: 0x000A70C2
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

		/// <summary>Gets a dictionary that contains the new field name/value pairs for the updated record.</summary>
		/// <returns>A dictionary of the new field name/value pairs for the updated record.</returns>
		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x060033C2 RID: 13250 RVA: 0x000A8EDD File Offset: 0x000A70DD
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

		/// <summary>Gets a dictionary that contains the original field name/value pairs for the updated record.</summary>
		/// <returns>A dictionary of the original field name/value pairs for the updated record.</returns>
		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x060033C3 RID: 13251 RVA: 0x000A8EF8 File Offset: 0x000A70F8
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

		// Token: 0x060033C4 RID: 13252 RVA: 0x000A8F13 File Offset: 0x000A7113
		internal void SetKeys(IOrderedDictionary keys)
		{
			this._keys = keys;
		}

		// Token: 0x060033C5 RID: 13253 RVA: 0x000A8F1C File Offset: 0x000A711C
		internal void SetNewValues(IOrderedDictionary newValues)
		{
			this._values = newValues;
		}

		// Token: 0x060033C6 RID: 13254 RVA: 0x000A8F25 File Offset: 0x000A7125
		internal void SetOldValues(IOrderedDictionary oldValues)
		{
			this._oldValues = oldValues;
		}

		// Token: 0x04002173 RID: 8563
		private int _affectedRows;

		// Token: 0x04002174 RID: 8564
		private Exception _exception;

		// Token: 0x04002175 RID: 8565
		private bool _exceptionHandled;

		// Token: 0x04002176 RID: 8566
		private IOrderedDictionary _values;

		// Token: 0x04002177 RID: 8567
		private IOrderedDictionary _keys;

		// Token: 0x04002178 RID: 8568
		private IOrderedDictionary _oldValues;

		// Token: 0x04002179 RID: 8569
		private bool _keepInEditMode;
	}
}
