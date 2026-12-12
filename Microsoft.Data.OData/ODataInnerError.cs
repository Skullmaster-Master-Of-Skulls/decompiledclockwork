using System;
using System.Diagnostics;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class representing implementation specific debugging information to help determine the cause of the error.
	/// </summary>
	// Token: 0x0200023A RID: 570
	[DebuggerDisplay("{Message}")]
	[Serializable]
	public sealed class ODataInnerError
	{
		/// <summary>Initializes a new instance of the <see cref="T:Microsoft.Data.OData.ODataInnerError" /> class with default values.</summary>
		// Token: 0x06001244 RID: 4676 RVA: 0x00044EB7 File Offset: 0x000430B7
		public ODataInnerError()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:Microsoft.Data.OData.ODataInnerError" /> class with exception object.</summary>
		/// <param name="exception">The <see cref="T:System.Exception" /> used to create the inner error.</param>
		// Token: 0x06001245 RID: 4677 RVA: 0x00044EC0 File Offset: 0x000430C0
		public ODataInnerError(Exception exception)
		{
			ExceptionUtils.CheckArgumentNotNull<Exception>(exception, "exception");
			this.Message = exception.Message ?? string.Empty;
			this.TypeName = exception.GetType().FullName;
			this.StackTrace = exception.StackTrace;
			if (exception.InnerException != null)
			{
				this.InnerError = new ODataInnerError(exception.InnerException);
			}
		}

		/// <summary>Gets or sets the error message.</summary>
		/// <returns>The error message.</returns>
		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06001246 RID: 4678 RVA: 0x00044F29 File Offset: 0x00043129
		// (set) Token: 0x06001247 RID: 4679 RVA: 0x00044F31 File Offset: 0x00043131
		public string Message { get; set; }

		/// <summary>Gets or sets the type name of this error, for example, the type name of an exception.</summary>
		/// <returns>The type name of this error.</returns>
		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06001248 RID: 4680 RVA: 0x00044F3A File Offset: 0x0004313A
		// (set) Token: 0x06001249 RID: 4681 RVA: 0x00044F42 File Offset: 0x00043142
		public string TypeName { get; set; }

		/// <summary>Gets or sets the stack trace for this error.</summary>
		/// <returns>The stack trace for this error.</returns>
		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x00044F4B File Offset: 0x0004314B
		// (set) Token: 0x0600124B RID: 4683 RVA: 0x00044F53 File Offset: 0x00043153
		public string StackTrace { get; set; }

		/// <summary>Gets or sets the nested implementation specific debugging information. </summary>
		/// <returns>The nested implementation specific debugging information.</returns>
		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x00044F5C File Offset: 0x0004315C
		// (set) Token: 0x0600124D RID: 4685 RVA: 0x00044F64 File Offset: 0x00043164
		public ODataInnerError InnerError { get; set; }
	}
}
