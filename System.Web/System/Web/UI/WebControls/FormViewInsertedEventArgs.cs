using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.FormView.ItemInserted" /> event.</summary>
	// Token: 0x02000404 RID: 1028
	public class FormViewInsertedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FormViewInsertedEventArgs" /> class.</summary>
		/// <param name="affectedRows">The number of rows affected by the insert operation.</param>
		/// <param name="e">An <see cref="T:System.Exception" /> that represents the exception raised when the insert operation was performed. If no exception was raised, use <see langword="null" /> for this parameter.</param>
		// Token: 0x0600320A RID: 12810 RVA: 0x000A3496 File Offset: 0x000A1696
		public FormViewInsertedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
			this._keepInInsertMode = false;
		}

		/// <summary>Gets the number of rows affected by the insert operation.</summary>
		/// <returns>The number of rows affected by the insert operation.</returns>
		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x0600320B RID: 12811 RVA: 0x000A34BA File Offset: 0x000A16BA
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		/// <summary>Gets the exception (if any) that was raised during the insert operation.</summary>
		/// <returns>An <see cref="T:System.Exception" /> that represents the exception that was raised during the insert operation.</returns>
		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x0600320C RID: 12812 RVA: 0x000A34C2 File Offset: 0x000A16C2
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
		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x0600320D RID: 12813 RVA: 0x000A34CA File Offset: 0x000A16CA
		// (set) Token: 0x0600320E RID: 12814 RVA: 0x000A34D2 File Offset: 0x000A16D2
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

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.WebControls.FormView" /> control should remain in insert mode after an insert operation.</summary>
		/// <returns>
		///     <see langword="true" /> to remain in insert mode after an insert operation; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x0600320F RID: 12815 RVA: 0x000A34DB File Offset: 0x000A16DB
		// (set) Token: 0x06003210 RID: 12816 RVA: 0x000A34E3 File Offset: 0x000A16E3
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
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> object that contains a dictionary of key field name/value pairs for the inserted record.</returns>
		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06003211 RID: 12817 RVA: 0x000A34EC File Offset: 0x000A16EC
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

		// Token: 0x06003212 RID: 12818 RVA: 0x000A3507 File Offset: 0x000A1707
		internal void SetValues(IOrderedDictionary values)
		{
			this._values = values;
		}

		// Token: 0x040020F5 RID: 8437
		private int _affectedRows;

		// Token: 0x040020F6 RID: 8438
		private Exception _exception;

		// Token: 0x040020F7 RID: 8439
		private bool _exceptionHandled;

		// Token: 0x040020F8 RID: 8440
		private bool _keepInInsertMode;

		// Token: 0x040020F9 RID: 8441
		private IOrderedDictionary _values;
	}
}
