using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemInserted" /> event.</summary>
	// Token: 0x020003DC RID: 988
	public class DetailsViewInsertedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DetailsViewInsertedEventArgs" /> class.</summary>
		/// <param name="affectedRows">The number of rows affected by the insert operation.</param>
		/// <param name="e">An <see cref="T:System.Exception" /> that represents the exception raised when the insert operation was performed. If no exception was raised, use <see langword="null" /> for this parameter.</param>
		// Token: 0x06003030 RID: 12336 RVA: 0x0009E192 File Offset: 0x0009C392
		public DetailsViewInsertedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
			this._keepInInsertMode = false;
		}

		/// <summary>Gets the number of rows affected by the insert operation.</summary>
		/// <returns>The number of rows affected by the insert operation.</returns>
		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06003031 RID: 12337 RVA: 0x0009E1B6 File Offset: 0x0009C3B6
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		/// <summary>Gets the exception (if any) that was raised during the insert operation.</summary>
		/// <returns>An <see cref="T:System.Exception" /> that represents the exception that was raised during the insert operation.</returns>
		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x06003032 RID: 12338 RVA: 0x0009E1BE File Offset: 0x0009C3BE
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		/// <summary>Gets or sets a value indicating whether an exception that was raised during the insert operation was handled in the event handler.</summary>
		/// <returns>
		///     <see langword="true" /> if the exception was handled in the event handler; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x06003033 RID: 12339 RVA: 0x0009E1C6 File Offset: 0x0009C3C6
		// (set) Token: 0x06003034 RID: 12340 RVA: 0x0009E1CE File Offset: 0x0009C3CE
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

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control should remain in insert mode after an insert operation.</summary>
		/// <returns>
		///     <see langword="true" /> to remain in insert mode after an insert operation; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x06003035 RID: 12341 RVA: 0x0009E1D7 File Offset: 0x0009C3D7
		// (set) Token: 0x06003036 RID: 12342 RVA: 0x0009E1DF File Offset: 0x0009C3DF
		public bool KeepInInsertMode
		{
			get
			{
				return this._keepInInsertMode;
			}
			set
			{
				this._keepInInsertMode = value;
			}
		}

		/// <summary>Gets a dictionary that contains the field name/value pairs for the inserted record.</summary>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains a dictionary of key field name/value pairs for the inserted record.</returns>
		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x06003037 RID: 12343 RVA: 0x0009E1E8 File Offset: 0x0009C3E8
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

		// Token: 0x06003038 RID: 12344 RVA: 0x0009E203 File Offset: 0x0009C403
		internal void SetValues(IOrderedDictionary values)
		{
			this._values = values;
		}

		// Token: 0x04002073 RID: 8307
		private int _affectedRows;

		// Token: 0x04002074 RID: 8308
		private Exception _exception;

		// Token: 0x04002075 RID: 8309
		private bool _exceptionHandled;

		// Token: 0x04002076 RID: 8310
		private bool _keepInInsertMode;

		// Token: 0x04002077 RID: 8311
		private IOrderedDictionary _values;
	}
}
