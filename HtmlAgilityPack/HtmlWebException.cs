using System;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents an exception thrown by the HtmlWeb utility class.
	/// </summary>
	// Token: 0x02000018 RID: 24
	public class HtmlWebException : Exception
	{
		/// <summary>
		/// Creates an instance of the HtmlWebException.
		/// </summary>
		/// <param name="message">The exception's message.</param>
		// Token: 0x060001D0 RID: 464 RVA: 0x0000F8A1 File Offset: 0x0000DAA1
		public HtmlWebException(string message)
			: base(message)
		{
		}
	}
}
