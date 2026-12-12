using System;

namespace iTextSharp.text.pdf.qrcode
{
	// Token: 0x0200015D RID: 349
	public sealed class WriterException : Exception
	{
		// Token: 0x06000D1C RID: 3356 RVA: 0x000483F3 File Offset: 0x000473F3
		public WriterException()
		{
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x000483FB File Offset: 0x000473FB
		public WriterException(string message)
			: base(message)
		{
		}
	}
}
