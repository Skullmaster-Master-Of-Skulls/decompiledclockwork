using System;
using System.Runtime.Serialization;

namespace Spire.Pdf.Barcode
{
	/// <summary>
	/// Represents the general barcode exception class.
	/// </summary>
	// Token: 0x02000D84 RID: 3460
	public class PdfBarcodeException : ApplicationException
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006793 RID: 26515 RVA: 0x00542344 File Offset: 0x00541344
		public PdfBarcodeException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="message">User defined error message.</param>
		// Token: 0x06006794 RID: 26516 RVA: 0x00542358 File Offset: 0x00541358
		public PdfBarcodeException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="message">User defined error message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x06006795 RID: 26517 RVA: 0x0054236C File Offset: 0x0054136C
		public PdfBarcodeException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06006796 RID: 26518 RVA: 0x00542384 File Offset: 0x00541384
		protected PdfBarcodeException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
