using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.FormView.ItemDeleted" /> event.</summary>
	// Token: 0x02000400 RID: 1024
	public class FormViewDeletedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FormViewDeletedEventArgs" /> class.</summary>
		/// <param name="affectedRows">The number of rows affected by the delete operation.</param>
		/// <param name="e">An <see cref="T:System.Exception" /> that represents the exception raised when the delete operation was performed. If no exception is raised, use <see langword="null" /> for this parameter.</param>
		// Token: 0x060031F5 RID: 12789 RVA: 0x000A33C2 File Offset: 0x000A15C2
		public FormViewDeletedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
		}

		/// <summary>Gets the number of rows affected by the delete operation.</summary>
		/// <returns>The number of rows affected by the delete operation.</returns>
		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x060031F6 RID: 12790 RVA: 0x000A33DF File Offset: 0x000A15DF
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		/// <summary>Gets the exception (if any) that was raised during the delete operation.</summary>
		/// <returns>An <see cref="T:System.Exception" /> that represents the exception that was raised during the delete operation.</returns>
		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x060031F7 RID: 12791 RVA: 0x000A33E7 File Offset: 0x000A15E7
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
		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x060031F8 RID: 12792 RVA: 0x000A33EF File Offset: 0x000A15EF
		// (set) Token: 0x060031F9 RID: 12793 RVA: 0x000A33F7 File Offset: 0x000A15F7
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

		/// <summary>Gets an ordered dictionary of key field name/value pairs for the deleted record.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.OrderedDictionary" /> that contains key field name/value pairs for the deleted record.</returns>
		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x060031FA RID: 12794 RVA: 0x000A3400 File Offset: 0x000A1600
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

		/// <summary>Gets a dictionary of the non-key field name/value pairs for the deleted record.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.OrderedDictionary" /> that contains a dictionary of the non-key field name/value pairs for the deleted record.</returns>
		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x060031FB RID: 12795 RVA: 0x000A341B File Offset: 0x000A161B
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

		// Token: 0x060031FC RID: 12796 RVA: 0x000A3436 File Offset: 0x000A1636
		internal void SetKeys(IOrderedDictionary keys)
		{
			this._keys = keys;
		}

		// Token: 0x060031FD RID: 12797 RVA: 0x000A343F File Offset: 0x000A163F
		internal void SetValues(IOrderedDictionary values)
		{
			this._values = values;
		}

		// Token: 0x040020ED RID: 8429
		private int _affectedRows;

		// Token: 0x040020EE RID: 8430
		private Exception _exception;

		// Token: 0x040020EF RID: 8431
		private bool _exceptionHandled;

		// Token: 0x040020F0 RID: 8432
		private IOrderedDictionary _keys;

		// Token: 0x040020F1 RID: 8433
		private IOrderedDictionary _values;
	}
}
