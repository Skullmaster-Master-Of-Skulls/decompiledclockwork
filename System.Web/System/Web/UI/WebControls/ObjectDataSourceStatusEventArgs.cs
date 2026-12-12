using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.ObjectDataSource.Selected" />, <see cref="E:System.Web.UI.WebControls.ObjectDataSource.Inserted" />, <see cref="E:System.Web.UI.WebControls.ObjectDataSource.Updated" />, and <see cref="E:System.Web.UI.WebControls.ObjectDataSource.Deleted" /> events of the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control.</summary>
	// Token: 0x0200048F RID: 1167
	public class ObjectDataSourceStatusEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs" /> class using the specified output parameters and return value.</summary>
		/// <param name="returnValue">An object that represents a return value for the completed database operation. </param>
		/// <param name="outputParameters">An <see cref="T:System.Collections.IDictionary" /> of name/value pairs of parameter objects. </param>
		// Token: 0x060039B3 RID: 14771 RVA: 0x000BAAD4 File Offset: 0x000B8CD4
		public ObjectDataSourceStatusEventArgs(object returnValue, IDictionary outputParameters)
			: this(returnValue, outputParameters, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs" /> class using the specified output parameters, return value, and exception.</summary>
		/// <param name="returnValue">An object that represents a return value for the completed database operation. </param>
		/// <param name="outputParameters">An <see cref="T:System.Collections.IDictionary" /> of name/value pairs of parameter objects. </param>
		/// <param name="exception">An <see cref="T:System.Exception" /> that wraps any internal exceptions thrown during the method call. </param>
		// Token: 0x060039B4 RID: 14772 RVA: 0x000BAADF File Offset: 0x000B8CDF
		public ObjectDataSourceStatusEventArgs(object returnValue, IDictionary outputParameters, Exception exception)
		{
			this._returnValue = returnValue;
			this._outputParameters = outputParameters;
			this._exception = exception;
		}

		/// <summary>Gets a collection that contains business object method parameters and their values.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> of name/value pairs that represent the business object method parameters and their corresponding values.</returns>
		// Token: 0x170010CD RID: 4301
		// (get) Token: 0x060039B5 RID: 14773 RVA: 0x000BAB03 File Offset: 0x000B8D03
		public IDictionary OutputParameters
		{
			get
			{
				return this._outputParameters;
			}
		}

		/// <summary>Gets a wrapper for any exceptions that are thrown by the method that is called by the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control during a data operation.</summary>
		/// <returns>An <see cref="T:System.Exception" /> that wraps any exceptions thrown by the business object in its <see cref="P:System.Exception.InnerException" />.</returns>
		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x060039B6 RID: 14774 RVA: 0x000BAB0B File Offset: 0x000B8D0B
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		/// <summary>Gets or sets a value indicating whether an exception that was thrown by the business object has been handled.</summary>
		/// <returns>
		///     <see langword="true" /> if an exception thrown by the business object has been handled and should not be thrown by the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x060039B7 RID: 14775 RVA: 0x000BAB13 File Offset: 0x000B8D13
		// (set) Token: 0x060039B8 RID: 14776 RVA: 0x000BAB1B File Offset: 0x000B8D1B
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

		/// <summary>Gets the return value that is returned by the business object method, if any, as an object.</summary>
		/// <returns>An object that represents the return value returned by the business object method; otherwise, <see langword="null" />, if the business object method returns no value.</returns>
		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x060039B9 RID: 14777 RVA: 0x000BAB24 File Offset: 0x000B8D24
		public object ReturnValue
		{
			get
			{
				return this._returnValue;
			}
		}

		/// <summary>Gets or sets the number of rows that are affected by the data operation.</summary>
		/// <returns>The number of rows affected by the data operation.</returns>
		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x060039BA RID: 14778 RVA: 0x000BAB2C File Offset: 0x000B8D2C
		// (set) Token: 0x060039BB RID: 14779 RVA: 0x000BAB34 File Offset: 0x000B8D34
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
			set
			{
				this._affectedRows = value;
			}
		}

		// Token: 0x040022BB RID: 8891
		private object _returnValue;

		// Token: 0x040022BC RID: 8892
		private IDictionary _outputParameters;

		// Token: 0x040022BD RID: 8893
		private Exception _exception;

		// Token: 0x040022BE RID: 8894
		private bool _exceptionHandled;

		// Token: 0x040022BF RID: 8895
		private int _affectedRows = -1;
	}
}
