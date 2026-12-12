using System;

namespace iTextSharp.text
{
	/// <summary>
	/// Signals that an error has occurred in a Document.
	/// </summary>
	/// <seealso cref="T:iTextSharp.text.BadElementException" />
	/// <seealso cref="T:iTextSharp.text.Document" />
	/// <seealso cref="T:iTextSharp.text.DocWriter" />
	/// <seealso cref="T:iTextSharp.text.IDocListener" />
	// Token: 0x02000214 RID: 532
	public class DocumentException : Exception
	{
		/// <summary>
		/// Constructs a new DocumentException
		/// </summary>
		/// <overloads>
		/// Has two overloads.
		/// </overloads>
		// Token: 0x060014B9 RID: 5305 RVA: 0x000755F5 File Offset: 0x000745F5
		public DocumentException()
		{
		}

		/// <summary>
		/// Construct a new DocumentException
		/// </summary>
		/// <param name="message">error message</param>
		// Token: 0x060014BA RID: 5306 RVA: 0x000755FD File Offset: 0x000745FD
		public DocumentException(string message)
			: base(message)
		{
		}
	}
}
