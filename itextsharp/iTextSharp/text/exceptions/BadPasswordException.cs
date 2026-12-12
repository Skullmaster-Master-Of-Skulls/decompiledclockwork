using System;
using System.IO;

namespace iTextSharp.text.exceptions
{
	/// Typed exception used when opening an existing PDF document.
	/// Gets thrown when the document isn't a valid PDF document.
	/// @since 2.1.5 It was written for iText 2.0.8, but moved to another package
	// Token: 0x02000292 RID: 658
	public class BadPasswordException : IOException
	{
		/// Creates an exception saying the user password was incorrect.
		// Token: 0x060018E7 RID: 6375 RVA: 0x00092BD0 File Offset: 0x00091BD0
		public BadPasswordException(string message)
			: base(message)
		{
		}
	}
}
