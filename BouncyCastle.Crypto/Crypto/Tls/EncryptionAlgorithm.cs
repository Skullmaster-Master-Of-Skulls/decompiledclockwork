using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000457 RID: 1111
	public abstract class EncryptionAlgorithm
	{
		// Token: 0x040012CF RID: 4815
		public const int NULL = 0;

		// Token: 0x040012D0 RID: 4816
		public const int RC4_40 = 1;

		// Token: 0x040012D1 RID: 4817
		public const int RC4_128 = 2;

		// Token: 0x040012D2 RID: 4818
		public const int RC2_CBC_40 = 3;

		// Token: 0x040012D3 RID: 4819
		public const int IDEA_CBC = 4;

		// Token: 0x040012D4 RID: 4820
		public const int DES40_CBC = 5;

		// Token: 0x040012D5 RID: 4821
		public const int DES_CBC = 6;

		// Token: 0x040012D6 RID: 4822
		public const int cls_3DES_EDE_CBC = 7;

		// Token: 0x040012D7 RID: 4823
		public const int AES_128_CBC = 8;

		// Token: 0x040012D8 RID: 4824
		public const int AES_256_CBC = 9;

		// Token: 0x040012D9 RID: 4825
		public const int AES_128_GCM = 10;

		// Token: 0x040012DA RID: 4826
		public const int AES_256_GCM = 11;

		// Token: 0x040012DB RID: 4827
		public const int CAMELLIA_128_CBC = 12;

		// Token: 0x040012DC RID: 4828
		public const int CAMELLIA_256_CBC = 13;

		// Token: 0x040012DD RID: 4829
		public const int SEED_CBC = 14;

		// Token: 0x040012DE RID: 4830
		public const int AES_128_CCM = 15;

		// Token: 0x040012DF RID: 4831
		public const int AES_128_CCM_8 = 16;

		// Token: 0x040012E0 RID: 4832
		public const int AES_256_CCM = 17;

		// Token: 0x040012E1 RID: 4833
		public const int AES_256_CCM_8 = 18;

		// Token: 0x040012E2 RID: 4834
		public const int CAMELLIA_128_GCM = 19;

		// Token: 0x040012E3 RID: 4835
		public const int CAMELLIA_256_GCM = 20;

		// Token: 0x040012E4 RID: 4836
		public const int ESTREAM_SALSA20 = 100;

		// Token: 0x040012E5 RID: 4837
		public const int SALSA20 = 101;

		// Token: 0x040012E6 RID: 4838
		public const int AEAD_CHACHA20_POLY1305 = 102;
	}
}
