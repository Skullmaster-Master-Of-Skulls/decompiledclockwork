using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000464 RID: 1124
	public abstract class MaxFragmentLength
	{
		// Token: 0x06001DC8 RID: 7624 RVA: 0x0009DAB8 File Offset: 0x0009CAB8
		public static bool IsValid(byte maxFragmentLength)
		{
			return maxFragmentLength >= 1 && maxFragmentLength <= 4;
		}

		// Token: 0x04001346 RID: 4934
		public const byte pow2_9 = 1;

		// Token: 0x04001347 RID: 4935
		public const byte pow2_10 = 2;

		// Token: 0x04001348 RID: 4936
		public const byte pow2_11 = 3;

		// Token: 0x04001349 RID: 4937
		public const byte pow2_12 = 4;
	}
}
