using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.GridView.RowDeleted" /> event.</summary>
	// Token: 0x02000419 RID: 1049
	public class GridViewDeletedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.GridViewDeletedEventArgs" /> class.</summary>
		/// <param name="affectedRows">The number of rows affected by the delete operation.</param>
		/// <param name="e">An <see cref="T:System.Exception" /> that represents the exception raised when the delete operation was performed. If no exception is raised, use <see langword="null" /> for this parameter.</param>
		// Token: 0x0600336B RID: 13163 RVA: 0x000A8BBA File Offset: 0x000A6DBA
		public GridViewDeletedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
		}

		/// <summary>Gets the number of rows affected by the delete operation.</summary>
		/// <returns>The number of rows affected by the delete operation.</returns>
		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x0600336C RID: 13164 RVA: 0x000A8BD7 File Offset: 0x000A6DD7
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		/// <summary>Gets the exception (if any) that was raised during the delete operation.</summary>
		/// <returns>An <see cref="T:System.Exception" /> that represents the exception that was raised during the delete operation.</returns>
		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x0600336D RID: 13165 RVA: 0x000A8BDF File Offset: 0x000A6DDF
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
		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x0600336E RID: 13166 RVA: 0x000A8BE7 File Offset: 0x000A6DE7
		// (set) Token: 0x0600336F RID: 13167 RVA: 0x000A8BEF File Offset: 0x000A6DEF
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
		/// <returns>A <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains an ordered dictionary of key field name/value pairs for the deleted record.</returns>
		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x06003370 RID: 13168 RVA: 0x000A8BF8 File Offset: 0x000A6DF8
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
		/// <returns>A <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains a dictionary of the non-key field name/value pairs for the deleted record.</returns>
		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x06003371 RID: 13169 RVA: 0x000A8C13 File Offset: 0x000A6E13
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

		// Token: 0x06003372 RID: 13170 RVA: 0x000A8C2E File Offset: 0x000A6E2E
		internal void SetKeys(IOrderedDictionary keys)
		{
			this._keys = keys;
		}

		// Token: 0x06003373 RID: 13171 RVA: 0x000A8C37 File Offset: 0x000A6E37
		internal void SetValues(IOrderedDictionary values)
		{
			this._values = values;
		}

		// Token: 0x0400215F RID: 8543
		private int _affectedRows;

		// Token: 0x04002160 RID: 8544
		private Exception _exception;

		// Token: 0x04002161 RID: 8545
		private bool _exceptionHandled;

		// Token: 0x04002162 RID: 8546
		private IOrderedDictionary _keys;

		// Token: 0x04002163 RID: 8547
		private IOrderedDictionary _values;
	}
}
