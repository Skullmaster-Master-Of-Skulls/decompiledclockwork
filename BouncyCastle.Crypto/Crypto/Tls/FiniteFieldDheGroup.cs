using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200045A RID: 1114
	public abstract class FiniteFieldDheGroup
	{
		// Token: 0x06001DB3 RID: 7603 RVA: 0x0009D720 File Offset: 0x0009C720
		public static bool IsValid(byte group)
		{
			return group >= 0 && group <= 4;
		}

		// Token: 0x04001302 RID: 4866
		public const byte ffdhe2432 = 0;

		// Token: 0x04001303 RID: 4867
		public const byte ffdhe3072 = 1;

		// Token: 0x04001304 RID: 4868
		public const byte ffdhe4096 = 2;

		// Token: 0x04001305 RID: 4869
		public const byte ffdhe6144 = 3;

		// Token: 0x04001306 RID: 4870
		public const byte ffdhe8192 = 4;
	}
}
