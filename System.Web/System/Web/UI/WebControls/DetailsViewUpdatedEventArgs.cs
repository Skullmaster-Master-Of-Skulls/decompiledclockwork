using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemUpdated" /> event.</summary>
	// Token: 0x020003E8 RID: 1000
	public class DetailsViewUpdatedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DetailsViewUpdatedEventArgs" /> class.</summary>
		/// <param name="affectedRows">The number of rows affected by the update operation.</param>
		/// <param name="e">An <see cref="T:System.Exception" /> that represents the exception raised when the update operation was performed. If no exception is raised, use <see langword="null" /> for this parameter.</param>
		// Token: 0x06003062 RID: 12386 RVA: 0x0009E369 File Offset: 0x0009C569
		public DetailsViewUpdatedEventArgs(int affectedRows, Exception e)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
			this._keepInEditMode = false;
		}

		/// <summary>Gets the number of rows affected by the update operation.</summary>
		/// <returns>The number of rows affected by the update operation.</returns>
		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06003063 RID: 12387 RVA: 0x0009E38D File Offset: 0x0009C58D
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		/// <summary>Gets the exception (if any) that was raised during the update operation.</summary>
		/// <returns>An <see cref="T:System.Exception" /> that represents the exception that was raised during the update operation.</returns>
		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06003064 RID: 12388 RVA: 0x0009E395 File Offset: 0x0009C595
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
		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06003065 RID: 12389 RVA: 0x0009E39D File Offset: 0x0009C59D
		// (set) Token: 0x06003066 RID: 12390 RVA: 0x0009E3A5 File Offset: 0x0009C5A5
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

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control should remain in edit mode after an update operation.</summary>
		/// <returns>
		///     <see langword="true" /> to remain in edit mode after an update operation; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06003067 RID: 12391 RVA: 0x0009E3AE File Offset: 0x0009C5AE
		// (set) Token: 0x06003068 RID: 12392 RVA: 0x0009E3B6 File Offset: 0x0009C5B6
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
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains a dictionary of key field name/value pairs for the updated record.</returns>
		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06003069 RID: 12393 RVA: 0x0009E3BF File Offset: 0x0009C5BF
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
		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x0600306A RID: 12394 RVA: 0x0009E3DA File Offset: 0x0009C5DA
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
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> that contains a dictionary of the original field name/value pairs for the updated record.</returns>
		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x0600306B RID: 12395 RVA: 0x0009E3F5 File Offset: 0x0009C5F5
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

		// Token: 0x0600306C RID: 12396 RVA: 0x0009E410 File Offset: 0x0009C610
		internal void SetKeys(IOrderedDictionary keys)
		{
			this._keys = keys;
		}

		// Token: 0x0600306D RID: 12397 RVA: 0x0009E419 File Offset: 0x0009C619
		internal void SetNewValues(IOrderedDictionary newValues)
		{
			this._values = newValues;
		}

		// Token: 0x0600306E RID: 12398 RVA: 0x0009E422 File Offset: 0x0009C622
		internal void SetOldValues(IOrderedDictionary oldValues)
		{
			this._oldValues = oldValues;
		}

		// Token: 0x04002085 RID: 8325
		private int _affectedRows;

		// Token: 0x04002086 RID: 8326
		private Exception _exception;

		// Token: 0x04002087 RID: 8327
		private bool _exceptionHandled;

		// Token: 0x04002088 RID: 8328
		private bool _keepInEditMode;

		// Token: 0x04002089 RID: 8329
		private IOrderedDictionary _values;

		// Token: 0x0400208A RID: 8330
		private IOrderedDictionary _keys;

		// Token: 0x0400208B RID: 8331
		private IOrderedDictionary _oldValues;
	}
}
