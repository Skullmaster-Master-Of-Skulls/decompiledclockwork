using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020004BB RID: 1211
	[Serializable]
	public class MaxBytesExceededException : CryptoException
	{
		// Token: 0x06002117 RID: 8471 RVA: 0x000AC400 File Offset: 0x000AB400
		public MaxBytesExceededException()
		{
		}

		// Token: 0x06002118 RID: 8472 RVA: 0x000AC414 File Offset: 0x000AB414
		public MaxBytesExceededException(string message)
			: base(message)
		{
		}

		// Token: 0x06002119 RID: 8473 RVA: 0x000AC428 File Offset: 0x000AB428
		public MaxBytesExceededException(string message, Exception e)
			: base(message, e)
		{
		}
	}
}
