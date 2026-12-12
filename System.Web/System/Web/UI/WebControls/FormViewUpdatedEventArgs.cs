using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.FormView.ItemUpdated" /> event.</summary>
	// Token: 0x0200040F RID: 1039
	public class FormViewUpdatedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FormViewUpdatedEventArgs" /> class.</summary>
		/// <param name="affectedRows">The number of rows affected by the update operation.</param>
		/// <param name="e">An <see cref="T:System.Exception" /> that represents the exception raised when the update operation was performed. If no exception is raised, use <see langword="null" /> for this parameter.</param>
		// Token: 0x06003236 RID: 12854 RVA: 0x000A3685 File Offset: 0x000A1885
		public FormViewUpdatedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
			this._keepInEditMode = false;
		}

		/// <summary>Gets the number of rows affected by the update operation.</summary>
		/// <returns>The number of rows affected by the update operation.</returns>
		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06003237 RID: 12855 RVA: 0x000A36A9 File Offset: 0x000A18A9
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		/// <summary>Gets the exception (if any) that was raised during the update operation.</summary>
		/// <returns>An <see cref="T:System.Exception" /> object that represents the exception that was raised during the update operation.</returns>
		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06003238 RID: 12856 RVA: 0x000A36B1 File Offset: 0x000A18B1
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		/// <summary>Gets or sets a value indicating whether an exception that was raised during the update operation was handled in the event handler.</summary>
		/// <returns>
		///     <see langword="true" /> if the exception was handled in the event handler; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06003239 RID: 12857 RVA: 0x000A36B9 File Offset: 0x000A18B9
		// (set) Token: 0x0600323A RID: 12858 RVA: 0x000A36C1 File Offset: 0x000A18C1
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

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.WebControls.FormView" /> control should remain in edit mode after an update operation.</summary>
		/// <returns>
		///     <see langword="true" /> to remain in edit mode after an update operation; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x0600323B RID: 12859 RVA: 0x000A36CA File Offset: 0x000A18CA
		// (set) Token: 0x0600323C RID: 12860 RVA: 0x000A36D2 File Offset: 0x000A18D2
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

		/// <summary>Gets a dictionary that contains the original key field name/value pairs for the updated record.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains a dictionary of the original key field name/value pairs for the updated record.</returns>
		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x0600323D RID: 12861 RVA: 0x000A36DB File Offset: 0x000A18DB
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
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains a dictionary of the new field name/value pairs for the updated record.</returns>
		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x0600323E RID: 12862 RVA: 0x000A36F6 File Offset: 0x000A18F6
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

		/// <summary>Gets a dictionary that contains the original non-key field name/value pairs for the updated record.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains a dictionary of the original field name/value pairs for the updated record.</returns>
		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x0600323F RID: 12863 RVA: 0x000A3711 File Offset: 0x000A1911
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

		// Token: 0x06003240 RID: 12864 RVA: 0x000A372C File Offset: 0x000A192C
		internal void SetKeys(IOrderedDictionary keys)
		{
			this._keys = keys;
		}

		// Token: 0x06003241 RID: 12865 RVA: 0x000A3735 File Offset: 0x000A1935
		internal void SetNewValues(IOrderedDictionary newValues)
		{
			this._values = newValues;
		}

		// Token: 0x06003242 RID: 12866 RVA: 0x000A373E File Offset: 0x000A193E
		internal void SetOldValues(IOrderedDictionary oldValues)
		{
			this._oldValues = oldValues;
		}

		// Token: 0x04002107 RID: 8455
		private int _affectedRows;

		// Token: 0x04002108 RID: 8456
		private Exception _exception;

		// Token: 0x04002109 RID: 8457
		private bool _exceptionHandled;

		// Token: 0x0400210A RID: 8458
		private bool _keepInEditMode;

		// Token: 0x0400210B RID: 8459
		private IOrderedDictionary _values;

		// Token: 0x0400210C RID: 8460
		private IOrderedDictionary _keys;

		// Token: 0x0400210D RID: 8461
		private IOrderedDictionary _oldValues;
	}
}
