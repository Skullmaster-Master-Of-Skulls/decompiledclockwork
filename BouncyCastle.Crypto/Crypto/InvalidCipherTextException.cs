using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020004BA RID: 1210
	[Serializable]
	public class InvalidCipherTextException : CryptoException
	{
		// Token: 0x06002114 RID: 8468 RVA: 0x000AC3C0 File Offset: 0x000AB3C0
		public InvalidCipherTextException()
		{
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x000AC3D4 File Offset: 0x000AB3D4
		public InvalidCipherTextException(string message)
			: base(message)
		{
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x000AC3E8 File Offset: 0x000AB3E8
		public InvalidCipherTextException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
