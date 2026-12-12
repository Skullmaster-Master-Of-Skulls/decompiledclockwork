using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.IO
{
	// Token: 0x02000637 RID: 1591
	[Serializable]
	public class StreamOverflowException : IOException
	{
		// Token: 0x06003205 RID: 12805 RVA: 0x0010D32C File Offset: 0x0010C32C
		public StreamOverflowException()
		{
		}

		// Token: 0x06003206 RID: 12806 RVA: 0x0010D340 File Offset: 0x0010C340
		public StreamOverflowException(string message)
			: base(message)
		{
		}

		// Token: 0x06003207 RID: 12807 RVA: 0x0010D354 File Offset: 0x0010C354
		public StreamOverflowException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
