using System;

namespace System.Web
{
	/// <summary>Represents an ASP.NET trace message and any associated data.</summary>
	// Token: 0x02000103 RID: 259
	public sealed class TraceContextRecord
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.TraceContextRecord" /> class. </summary>
		/// <param name="category">The trace category that receives the message.</param>
		/// <param name="msg">The trace message.</param>
		/// <param name="isWarning">
		///       <see langword="true" /> if the method associated with the <see cref="T:System.Web.TraceContextRecord" /> is the <see cref="Overload:System.Web.TraceContext.Warn" /> method;<see langword=" false" /> if the tracing method is the <see cref="Overload:System.Web.TraceContext.Write" /> method.</param>
		/// <param name="errorInfo">A <see cref="T:System.Exception" /> object that contains additional error information. </param>
		// Token: 0x06000F76 RID: 3958 RVA: 0x0002D656 File Offset: 0x0002B856
		public TraceContextRecord(string category, string msg, bool isWarning, Exception errorInfo)
		{
			this._category = category;
			this._message = msg;
			this._isWarning = isWarning;
			this._errorInfo = errorInfo;
		}

		/// <summary>Gets the user-defined category for the trace record.</summary>
		/// <returns>A string that represents a category for the trace record.</returns>
		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06000F77 RID: 3959 RVA: 0x0002D67B File Offset: 0x0002B87B
		public string Category
		{
			get
			{
				return this._category;
			}
		}

		/// <summary>Gets the <see cref="T:System.Exception" /> associated with the trace record, if one is available.</summary>
		/// <returns>A <see cref="T:System.Exception" /> associated with the trace record, if one exists, or <see langword="null" />.</returns>
		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06000F78 RID: 3960 RVA: 0x0002D683 File Offset: 0x0002B883
		public Exception ErrorInfo
		{
			get
			{
				return this._errorInfo;
			}
		}

		/// <summary>Gets the user-defined trace message.</summary>
		/// <returns>A string that represents a message for the trace record.</returns>
		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x0002D68B File Offset: 0x0002B88B
		public string Message
		{
			get
			{
				return this._message;
			}
		}

		/// <summary>Gets a value indicating whether the trace record is associated with a <see cref="Overload:System.Web.TraceContext.Warn" /> method call.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.TraceContextRecord" /> is associated with the <see cref="Overload:System.Web.TraceContext.Warn" /> method call; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06000F7A RID: 3962 RVA: 0x0002D693 File Offset: 0x0002B893
		public bool IsWarning
		{
			get
			{
				return this._isWarning;
			}
		}

		// Token: 0x040005EE RID: 1518
		private string _category;

		// Token: 0x040005EF RID: 1519
		private string _message;

		// Token: 0x040005F0 RID: 1520
		private Exception _errorInfo;

		// Token: 0x040005F1 RID: 1521
		private bool _isWarning;
	}
}
