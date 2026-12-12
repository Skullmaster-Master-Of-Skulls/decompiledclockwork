using System;

namespace Spire.Pdf.Exceptions
{
	/// <summary>
	/// General exception class.
	/// </summary>
	// Token: 0x02000111 RID: 273
	public class PdfException : Exception
	{
		/// <summary>
		/// Initializes object by default error message.
		/// </summary>
		// Token: 0x060008F7 RID: 2295 RVA: 0x000AD420 File Offset: 0x000AC420
		public PdfException()
		{
		}

		/// <summary>
		/// Initializes object by specified error message.
		/// </summary>
		/// <param name="message">User defined error message.</param>
		// Token: 0x060008F8 RID: 2296 RVA: 0x000AD434 File Offset: 0x000AC434
		public PdfException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes object by specified error message and inner
		/// exception object.
		/// </summary>
		/// <param name="message">User defined error message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x060008F9 RID: 2297 RVA: 0x000AD448 File Offset: 0x000AC448
		public PdfException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
