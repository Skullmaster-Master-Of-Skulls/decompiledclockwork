using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020004B8 RID: 1208
	[Serializable]
	public class CryptoException : Exception
	{
		// Token: 0x0600210E RID: 8462 RVA: 0x000AC340 File Offset: 0x000AB340
		public CryptoException()
		{
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x000AC354 File Offset: 0x000AB354
		public CryptoException(string message)
			: base(message)
		{
		}

		// Token: 0x06002110 RID: 8464 RVA: 0x000AC368 File Offset: 0x000AB368
		public CryptoException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
