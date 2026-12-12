using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000456 RID: 1110
	public abstract class ECPointFormat
	{
		// Token: 0x040012CC RID: 4812
		public const byte uncompressed = 0;

		// Token: 0x040012CD RID: 4813
		public const byte ansiX962_compressed_prime = 1;

		// Token: 0x040012CE RID: 4814
		public const byte ansiX962_compressed_char2 = 2;
	}
}
