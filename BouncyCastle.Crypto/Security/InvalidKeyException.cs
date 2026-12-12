using System;

namespace Org.BouncyCastle.Security
{
	// Token: 0x020005FA RID: 1530
	[Serializable]
	public class InvalidKeyException : KeyException
	{
		// Token: 0x0600303E RID: 12350 RVA: 0x00104520 File Offset: 0x00103520
		public InvalidKeyException()
		{
		}

		// Token: 0x0600303F RID: 12351 RVA: 0x00104534 File Offset: 0x00103534
		public InvalidKeyException(string message)
			: base(message)
		{
		}

		// Token: 0x06003040 RID: 12352 RVA: 0x00104548 File Offset: 0x00103548
		public InvalidKeyException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
