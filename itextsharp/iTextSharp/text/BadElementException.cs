using System;

namespace iTextSharp.text
{
	/// <summary>
	/// Signals an attempt to create an Element that hasn't got the right form.
	/// </summary>
	/// <seealso cref="T:iTextSharp.text.Cell" />
	/// <seealso cref="T:iTextSharp.text.Table" />
	// Token: 0x02000228 RID: 552
	public class BadElementException : DocumentException
	{
		// Token: 0x06001581 RID: 5505 RVA: 0x0007B249 File Offset: 0x0007A249
		public BadElementException()
		{
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x0007B251 File Offset: 0x0007A251
		public BadElementException(string message)
			: base(message)
		{
		}
	}
}
