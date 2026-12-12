using System;

namespace iTextSharp.text.exceptions
{
	/// Typed exception used when creating PDF syntax that isn't valid.
	/// @since 2.1.6
	// Token: 0x02000335 RID: 821
	public class IllegalPdfSyntaxException : ArgumentException
	{
		/// Creates an exception saying the PDF syntax isn't correct.
		/// @param	message	some extra info about the exception
		// Token: 0x06001D9F RID: 7583 RVA: 0x000B1ED8 File Offset: 0x000B0ED8
		public IllegalPdfSyntaxException(string message)
			: base(message)
		{
		}
	}
}
