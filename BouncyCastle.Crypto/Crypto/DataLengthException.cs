using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020004B9 RID: 1209
	[Serializable]
	public class DataLengthException : CryptoException
	{
		// Token: 0x06002111 RID: 8465 RVA: 0x000AC380 File Offset: 0x000AB380
		public DataLengthException()
		{
		}

		// Token: 0x06002112 RID: 8466 RVA: 0x000AC394 File Offset: 0x000AB394
		public DataLengthException(string message)
			: base(message)
		{
		}

		// Token: 0x06002113 RID: 8467 RVA: 0x000AC3A8 File Offset: 0x000AB3A8
		public DataLengthException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
