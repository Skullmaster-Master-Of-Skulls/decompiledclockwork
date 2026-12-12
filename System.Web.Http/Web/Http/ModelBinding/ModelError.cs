using System;

namespace System.Web.Http.ModelBinding
{
	/// <summary>Represents an error that occurs during model binding.</summary>
	// Token: 0x0200014D RID: 333
	[Serializable]
	public class ModelError
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ModelBinding.ModelError" /> class by using the specified exception.</summary>
		/// <param name="exception">The exception.</param>
		// Token: 0x06000846 RID: 2118 RVA: 0x0001ADAA File Offset: 0x00018FAA
		public ModelError(Exception exception)
			: this(exception, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ModelBinding.ModelError" /> class by using the specified exception and error message.</summary>
		/// <param name="exception">The exception.</param>
		/// <param name="errorMessage">The error message</param>
		// Token: 0x06000847 RID: 2119 RVA: 0x0001ADB4 File Offset: 0x00018FB4
		public ModelError(Exception exception, string errorMessage)
			: this(errorMessage)
		{
			if (exception == null)
			{
				throw Error.ArgumentNull("exception");
			}
			this.Exception = exception;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ModelBinding.ModelError" /> class by using the specified error message.</summary>
		/// <param name="errorMessage">The error message</param>
		// Token: 0x06000848 RID: 2120 RVA: 0x0001ADD2 File Offset: 0x00018FD2
		public ModelError(string errorMessage)
		{
			this.ErrorMessage = errorMessage ?? string.Empty;
		}

		/// <summary>Gets or sets the exception object.</summary>
		/// <returns>The exception object.</returns>
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x0001ADEA File Offset: 0x00018FEA
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x0001ADF2 File Offset: 0x00018FF2
		public Exception Exception { get; private set; }

		/// <summary>Gets or sets the error message.</summary>
		/// <returns>The error message.</returns>
		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x0001ADFB File Offset: 0x00018FFB
		// (set) Token: 0x0600084C RID: 2124 RVA: 0x0001AE03 File Offset: 0x00019003
		public string ErrorMessage { get; private set; }
	}
}
