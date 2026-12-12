using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemDeleted" /> event.</summary>
	// Token: 0x020003D8 RID: 984
	public class DetailsViewDeletedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DetailsViewDeletedEventArgs" /> class.</summary>
		/// <param name="affectedRows">The number of rows affected by the delete operation.</param>
		/// <param name="e">An <see cref="T:System.Exception" /> that represents the exception raised when the delete operation was performed. If no exception is raised, use <see langword="null" /> for this parameter.</param>
		// Token: 0x0600301B RID: 12315 RVA: 0x0009E0BE File Offset: 0x0009C2BE
		public DetailsViewDeletedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
		}

		/// <summary>Gets the number of rows affected by the delete operation.</summary>
		/// <returns>The number of rows affected by the delete operation.</returns>
		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x0600301C RID: 12316 RVA: 0x0009E0DB File Offset: 0x0009C2DB
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		/// <summary>Gets the exception (if any) that was raised during the delete operation.</summary>
		/// <returns>An <see cref="T:System.Exception" /> that represents the exception that was raised during the delete operation.</returns>
		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x0600301D RID: 12317 RVA: 0x0009E0E3 File Offset: 0x0009C2E3
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		/// <summary>Gets or sets a value indicating whether an exception that was raised during the delete operation was handled in the event handler.</summary>
		/// <returns>
		///     <see langword="true" /> if the exception was handled in the event handler; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x0600301E RID: 12318 RVA: 0x0009E0EB File Offset: 0x0009C2EB
		// (set) Token: 0x0600301F RID: 12319 RVA: 0x0009E0F3 File Offset: 0x0009C2F3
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

		/// <summary>Gets an ordered dictionary of key field name/value pairs that contains the names and values of the key fields of the deleted items.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains an ordered dictionary of key field name/value pairs used to match the item to delete.</returns>
		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x06003020 RID: 12320 RVA: 0x0009E0FC File Offset: 0x0009C2FC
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
		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06003021 RID: 12321 RVA: 0x0009E117 File Offset: 0x0009C317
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

		// Token: 0x06003022 RID: 12322 RVA: 0x0009E132 File Offset: 0x0009C332
		internal void SetKeys(IOrderedDictionary keys)
		{
			this._keys = keys;
		}

		// Token: 0x06003023 RID: 12323 RVA: 0x0009E13B File Offset: 0x0009C33B
		internal void SetValues(IOrderedDictionary values)
		{
			this._values = values;
		}

		// Token: 0x0400206B RID: 8299
		private int _affectedRows;

		// Token: 0x0400206C RID: 8300
		private Exception _exception;

		// Token: 0x0400206D RID: 8301
		private bool _exceptionHandled;

		// Token: 0x0400206E RID: 8302
		private IOrderedDictionary _keys;

		// Token: 0x0400206F RID: 8303
		private IOrderedDictionary _values;
	}
}
